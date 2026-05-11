using Microsoft.Identity.Client;
using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;

namespace SecureEmailApp.Utils;

public static class OAuthHelper
{
    private const string DefaultInteractiveRedirectUri = "https://login.microsoftonline.com/common/oauth2/nativeclient";

    private static readonly ConcurrentDictionary<string, IPublicClientApplication> AppCache = new();
    private static readonly object TokenCacheLock = new();
    private static readonly byte[] TokenCacheEntropy = Encoding.UTF8.GetBytes("SecureEmailApp-MSAL-TokenCache-v1");

    private static string? _lastSignedInUsername;
    public static event Action<string?>? SignedInAccountChanged;

    public static readonly string[] GraphMailSendScopes =
    [
        "https://graph.microsoft.com/Mail.Send",
        "offline_access",
    ];

    public static readonly string[] GraphMailReadScopes =
    [
        "https://graph.microsoft.com/Mail.Read",
        "offline_access",
    ];

    public static readonly string[] SmtpScopes =
    [
        "https://outlook.office365.com/SMTP.Send",
        "offline_access",
    ];

    public static readonly string[] ImapScopes =
    [
        "https://outlook.office365.com/IMAP.AccessAsUser.All",
        "offline_access",
    ];

    public static async Task<string> AcquireAccessTokenInteractiveAsync(
        string clientId,
        string tenant,
        string username,
        string[] scopes)
    {
        if (string.IsNullOrWhiteSpace(clientId))
        {
            throw new InvalidOperationException("未配置 OAuth ClientId。请在设置页填写 Azure 应用注册的 ClientId。");
        }

        if (string.IsNullOrWhiteSpace(username))
        {
            throw new InvalidOperationException("未配置邮箱账号（User 为空）。OAuth2 需要账号作为登录提示。");
        }

        var authority = $"https://login.microsoftonline.com/{(string.IsNullOrWhiteSpace(tenant) ? "consumers" : tenant.Trim())}";
        var app = GetOrCreateApp(clientId.Trim(), authority);

        var accounts = await app.GetAccountsAsync();
        
        // 严格匹配指定的 username，不回退到其他账号
        var account = accounts.FirstOrDefault(a => string.Equals(a.Username, username, StringComparison.OrdinalIgnoreCase));

        // 如果找到指定账号，先尝试静默登录
        if (account != null)
        {
            try
            {
                var silent = await app.AcquireTokenSilent(scopes, account).ExecuteAsync();
                NotifySignedInAccountChanged(silent.Account?.Username ?? account.Username);
                return silent.AccessToken;
            }
            catch (MsalUiRequiredException)
            {
                // Silent token not available; fall through to interactive login.
            }
            catch (MsalClientException ex) when (ex.ErrorCode == "invalid_grant")
            {
                // Token expired; fall through to interactive login.
            }
        }
        else
        {
            // 未找到指定账号，删除所有旧账号，避免污染
            foreach (var oldAccount in accounts)
            {
                try
                {
                    await app.RemoveAsync(oldAccount);
                }
                catch
                {
                    // Ignore
                }
            }
        }

        try
        {
            // 自动优先：先带 login_hint 交互登录，不强制每次弹账号选择。
            var result = await app
                .AcquireTokenInteractive(scopes)
                .WithLoginHint(username)
                .ExecuteAsync();

            NotifySignedInAccountChanged(result.Account?.Username ?? username);

            return result.AccessToken;
        }
        catch (MsalServiceException ex) when (
            ex.Message.Contains("redirect_uri", StringComparison.OrdinalIgnoreCase) ||
            ex.ErrorCode.Contains("redirect", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "交互式登录失败：redirect_uri 未正确配置。\r\n" +
                "请在 Azure 应用注册 -> 身份验证 中添加并保存重定向 URI（移动和桌面应用）：\r\n" +
                "1) http://localhost\r\n" +
                "2) https://login.microsoftonline.com/common/oauth2/nativeclient\r\n" +
                "并确保 App.config 中 OAuthRedirectUri 与已注册值一致。",
                ex);
        }
    }

    /// <summary>
    /// 清除所有 OAuth token 缓存和内存中的 MSAL app 实例。
    /// 切换账号时调用，确保不会复用旧账号 token。
    /// </summary>
    public static void ClearAllTokenCaches()
    {
        lock (TokenCacheLock)
        {
            // 1. 清理文件系统中的 token 缓存
            try
            {
                var baseDir = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                var cacheDir = Path.Combine(baseDir, "SecureEmailApp", "OAuth2");

                if (Directory.Exists(cacheDir))
                {
                    Directory.Delete(cacheDir, recursive: true);
                }
            }
            catch
            {
                // Ignore cache clear failures.
            }

            // 2. 清理所有内存中 app 的 account
            // （注意：不能用 .Result/.Wait() 因为可能导致死锁，所以这里只清文件，让下次打开时重新创建）
            
            // 3. 清空应用缓存字典，下次使用会创建全新实例
            AppCache.Clear();
            NotifySignedInAccountChanged(null);
        }
    }

    public static async Task<string?> GetCachedSignedInUsernameAsync(string clientId, string tenant, string? preferredUsername = null)
    {
        if (string.IsNullOrWhiteSpace(clientId))
        {
            return _lastSignedInUsername;
        }

        var authority = $"https://login.microsoftonline.com/{(string.IsNullOrWhiteSpace(tenant) ? "consumers" : tenant.Trim())}";
        var app = GetOrCreateApp(clientId.Trim(), authority);
        var accounts = await app.GetAccountsAsync();

        var matched = accounts.FirstOrDefault(a =>
            !string.IsNullOrWhiteSpace(preferredUsername) &&
            string.Equals(a.Username, preferredUsername, StringComparison.OrdinalIgnoreCase));

        var selected = matched ?? accounts.FirstOrDefault();
        var username = selected?.Username ?? _lastSignedInUsername;
        NotifySignedInAccountChanged(username);
        return username;
    }

    private static void NotifySignedInAccountChanged(string? username)
    {
        _lastSignedInUsername = username;
        SignedInAccountChanged?.Invoke(username);
    }

    /// <summary>
    /// 获取或创建 MSAL PublicClientApplication 单例，并注册 DPAPI 加密的 token 缓存。
    /// </summary>
    private static IPublicClientApplication GetOrCreateApp(string clientId, string authority)
    {
        var key = $"{clientId}|{authority}";
        return AppCache.GetOrAdd(key, _ =>
        {
            var builder = PublicClientApplicationBuilder
                .Create(clientId)
                .WithAuthority(authority);

            var redirectUri = (AppSettingsStore.Get("OAuthRedirectUri") ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(redirectUri))
            {
                builder = builder.WithRedirectUri(DefaultInteractiveRedirectUri);
            }
            else
            {
                builder = builder.WithRedirectUri(redirectUri);
            }

            var app = builder.Build();

            RegisterTokenCache(app, clientId, authority);
            return app;
        });
    }

    /// <summary>
    /// 为 MSAL app 的 token cache 注册 BeforeAccess/AfterAccess 事件，
    /// 支持从 DPAPI 加密的文件中反序列化/序列化 token。
    /// </summary>
    private static void RegisterTokenCache(IPublicClientApplication app, string clientId, string authority)
    {
        var cacheFile = GetTokenCacheFilePath(clientId, authority);

        app.UserTokenCache.SetBeforeAccess(args =>
        {
            lock (TokenCacheLock)
            {
                if (!File.Exists(cacheFile))
                {
                    return;
                }

                try
                {
                    var protectedBytes = File.ReadAllBytes(cacheFile);
                    var bytes = ProtectedData.Unprotect(protectedBytes, TokenCacheEntropy, DataProtectionScope.CurrentUser);
                    args.TokenCache.DeserializeMsalV3(bytes);
                }
                catch
                {
                    // Ignore cache corruption; MSAL will re-login
                }
            }
        });

        app.UserTokenCache.SetAfterAccess(args =>
        {
            if (!args.HasStateChanged)
            {
                return;
            }

            lock (TokenCacheLock)
            {
                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(cacheFile)!);
                    var bytes = args.TokenCache.SerializeMsalV3();
                    var protectedBytes = ProtectedData.Protect(bytes, TokenCacheEntropy, DataProtectionScope.CurrentUser);
                    File.WriteAllBytes(cacheFile, protectedBytes);
                }
                catch
                {
                    // Ignore cache write errors
                }
            }
        });
    }

    /// <summary>
    /// 生成稳定的 token cache 文件路径（LocalAppData\SecureEmailApp\OAuth2\msal_*.cache）。
    /// </summary>
    private static string GetTokenCacheFilePath(string clientId, string authority)
    {
        var baseDir = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var dir = Path.Combine(baseDir, "SecureEmailApp", "OAuth2");

        // 生成稳定的文件名
        var name = (clientId + "_" + authority)
            .Replace("https://", "", StringComparison.OrdinalIgnoreCase)
            .Replace("/", "_", StringComparison.Ordinal)
            .Replace(":", "_", StringComparison.Ordinal);

        if (name.Length > 120)
        {
            name = name.Substring(0, 120);
        }

        return Path.Combine(dir, $"msal_{name}.cache");
    }
}
