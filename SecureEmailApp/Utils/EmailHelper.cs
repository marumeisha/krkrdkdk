using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Net.Smtp;
using MailKit.Search;
using MailKit.Security;
using MimeKit;
using SecureEmailApp.Models;

namespace SecureEmailApp.Utils;

public static class EmailHelper
{
    // 用于检测账户切换
    private static string? _lastSmtpUser = null;
    private static string? _lastImapUser = null;

    public sealed record SmtpSettings(
        string Host,
        int Port,
        bool UseSsl,
        bool UseOAuth2,
        string OAuthClientId,
        string OAuthTenant,
        string User,
        string Password,
        string FromAddress,
        string FromDisplayName
    );

    public sealed record ImapSettings(
        string Host,
        int Port,
        bool UseSsl,
        bool UseOAuth2,
        string OAuthClientId,
        string OAuthTenant,
        string User,
        string Password
    );

    public static SmtpSettings LoadSmtpSettings()
    {
        var (useOAuth2, clientId, tenant) = LoadOAuthSettings();
        var host = AppSettingsStore.Get("SmtpHost") ?? "";
        var port = int.TryParse(AppSettingsStore.Get("SmtpPort"), out var p) ? p : 465;
        var useSsl = bool.TryParse(AppSettingsStore.Get("SmtpUseSsl"), out var s) && s;
        var user = AppSettingsStore.Get("SmtpUser") ?? "";
        var password = AppSettingsStore.Get("SmtpPassword") ?? "";
        var fromAddress = AppSettingsStore.Get("FromAddress");
        var fromDisplayName = AppSettingsStore.Get("FromDisplayName");

        return new SmtpSettings(
            host,
            port,
            useSsl,
            useOAuth2,
            clientId,
            tenant,
            user,
            password,
            string.IsNullOrWhiteSpace(fromAddress) ? user : fromAddress,
            fromDisplayName ?? ""
        );
    }

    public static ImapSettings LoadImapSettings()
    {
        var (useOAuth2, clientId, tenant) = LoadOAuthSettings();
        var host = AppSettingsStore.Get("ImapHost") ?? "";
        var port = int.TryParse(AppSettingsStore.Get("ImapPort"), out var p) ? p : 993;
        var useSsl = bool.TryParse(AppSettingsStore.Get("ImapUseSsl"), out var s) && s;
        var user = AppSettingsStore.Get("ImapUser") ?? "";
        var password = AppSettingsStore.Get("ImapPassword") ?? "";

        return new ImapSettings(host, port, useSsl, useOAuth2, clientId, tenant, user, password);
    }

    /// <summary>
    /// 检测账户是否改变，如果改变则清除 OAuth2 token 缓存
    /// 在应用启动或切换账户时调用此方法
    /// </summary>
    public static void ValidateAndClearCacheIfAccountChanged()
    {
        var smtp = LoadSmtpSettings();
        var imap = LoadImapSettings();

        bool userChanged = false;

        // 检测 SMTP 用户是否改变
        if (_lastSmtpUser != smtp.User)
        {
            if (_lastSmtpUser != null)
            {
                userChanged = true;
            }
            _lastSmtpUser = smtp.User;
        }

        // 检测 IMAP 用户是否改变
        if (_lastImapUser != imap.User)
        {
            if (_lastImapUser != null)
            {
                userChanged = true;
            }
            _lastImapUser = imap.User;
        }

        // 如果账户改变，清除 OAuth2 token 缓存
        if (userChanged)
        {
            ClearOAuth2Cache();
        }
    }

    /// <summary>
    /// 重置账户跟踪状态。切换账号后调用，避免沿用旧账号记忆。
    /// </summary>
    public static void ResetAccountTracking()
    {
        _lastSmtpUser = null;
        _lastImapUser = null;
    }

    /// <summary>
    /// 清除 OAuth2 token 缓存目录（用于账户切换）
    /// </summary>
    private static void ClearOAuth2Cache()
    {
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
            // 忽略清除缓存的错误
        }
    }

    public static int LoadInboxMaxCount()
        => int.TryParse(AppSettingsStore.Get("InboxMaxCount"), out var n) ? n : 20;

    public static async Task SendEmailAsync(string toAddress, string subject, string bodyText)
    {
        var smtp = LoadSmtpSettings();
        await SendEmailAsync(smtp, toAddress, subject, bodyText);
    }

    public static async Task SendEmailAsync(string toAddress, string subject, string bodyText, IReadOnlyList<string>? attachmentFilePaths)
    {
        var smtp = LoadSmtpSettings();
        await SendEmailAsync(smtp, toAddress, subject, bodyText, attachmentFilePaths);
    }

    public static async Task SendEmailAsync(SmtpSettings smtp, string toAddress, string subject, string bodyText)
    {
        await SendEmailAsync(smtp, toAddress, subject, bodyText, null);
    }

    public static async Task SendEmailAsync(SmtpSettings smtp, string toAddress, string subject, string bodyText, IReadOnlyList<string>? attachmentFilePaths)
    {
        ValidateSmtpSettings(smtp);

        if (smtp.UseOAuth2)
        {
            await SendEmailViaGraphAsync(smtp, toAddress, subject, bodyText, attachmentFilePaths);
            return;
        }

        var message = new MimeMessage();

        if (string.IsNullOrWhiteSpace(smtp.FromAddress))
        {
            throw new InvalidOperationException("FromAddress/SmtpUser 未配置。");
        }

        message.From.Add(new MailboxAddress(smtp.FromDisplayName ?? "", smtp.FromAddress));
        message.To.Add(MailboxAddress.Parse(toAddress));
        message.Subject = subject;

        var builder = new BodyBuilder
        {
            TextBody = bodyText
        };

        if (attachmentFilePaths is not null)
        {
            foreach (var path in attachmentFilePaths)
            {
                if (string.IsNullOrWhiteSpace(path))
                {
                    continue;
                }

                builder.Attachments.Add(path);
            }
        }
        message.Body = builder.ToMessageBody();

        using var client = new SmtpClient();
        client.CheckCertificateRevocation = true;

        var socketOptions = GetSmtpSocketOptions(smtp.Port, smtp.UseSsl);

        try
        {
            await client.ConnectAsync(smtp.Host, smtp.Port, socketOptions);
        }
        catch (SocketException ex)
        {
            throw new InvalidOperationException(
                $"SMTP 连接失败：{smtp.Host}:{smtp.Port} (SSL={smtp.UseSsl}, Mode={socketOptions})。\r\n" +
                $"网络/DNS 错误：{ex.Message}\r\n" +
                "请检查设置页的 SmtpHost/SmtpPort/SmtpUseSsl 是否正确，且网络可访问该服务器。",
                ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                $"SMTP 连接失败：{smtp.Host}:{smtp.Port} (SSL={smtp.UseSsl}, Mode={socketOptions})。\r\n" +
                ex.Message,
                ex);
        }

        await AuthenticateSmtpAsync(client, smtp);

        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }

    public static async Task<IReadOnlyList<EmailMessageModel>> FetchRecentInboxAsync(int? maxCount = null)
    {
        var imap = LoadImapSettings();
        return await FetchRecentInboxAsync(imap, maxCount ?? LoadInboxMaxCount());
    }

    public static async Task<IReadOnlyList<EmailMessageModel>> FetchRecentInboxAsync(ImapSettings imap, int maxCount)
    {
        ValidateImapSettings(imap);

        if (imap.UseOAuth2)
        {
            return await FetchRecentInboxViaGraphAsync(imap, maxCount);
        }

        using var client = new ImapClient();
        client.CheckCertificateRevocation = true;

        var socketOptions = GetImapSocketOptions(imap.Port, imap.UseSsl);

        try
        {
            await client.ConnectAsync(imap.Host, imap.Port, socketOptions);
        }
        catch (SocketException ex)
        {
            throw new InvalidOperationException(
                $"IMAP 连接失败：{imap.Host}:{imap.Port} (SSL={imap.UseSsl}, Mode={socketOptions})。\r\n" +
                $"网络/DNS 错误：{ex.Message}\r\n" +
                "请检查设置页的 ImapHost/ImapPort/ImapUseSsl 是否正确，且网络可访问该服务器。",
                ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                $"IMAP 连接失败：{imap.Host}:{imap.Port} (SSL={imap.UseSsl}, Mode={socketOptions})。\r\n" +
                ex.Message,
                ex);
        }

        await AuthenticateImapAsync(client, imap);

        var inbox = client.Inbox ?? throw new InvalidOperationException("IMAP Inbox 不可用。");
        await inbox.OpenAsync(FolderAccess.ReadOnly);

        var uids = await inbox.SearchAsync(SearchQuery.All);
        var take = Math.Min(maxCount, uids.Count);
        var results = new List<EmailMessageModel>(take);

        foreach (var uid in uids.OrderByDescending(x => x.Id).Take(take))
        {
            var msg = await inbox.GetMessageAsync(uid);
            if (msg is null)
            {
                continue;
            }
            results.Add(new EmailMessageModel
            {
                ImapUid = uid.Id,
                From = msg.From?.ToString() ?? "",
                To = msg.To?.ToString() ?? "",
                Subject = msg.Subject ?? "",
                Date = msg.Date,
                BodyText = msg.TextBody ?? msg.HtmlBody ?? "",
            });
        }

        await client.DisconnectAsync(true);
        return results;
    }

    private static void ValidateSmtpSettings(SmtpSettings smtp)
    {
        if (smtp.UseOAuth2)
        {
            if (string.IsNullOrWhiteSpace(smtp.User))
            {
                throw new InvalidOperationException("SMTP 账号未配置（SmtpUser 为空）。");
            }

            if (string.IsNullOrWhiteSpace(smtp.OAuthClientId))
            {
                throw new InvalidOperationException("已启用 OAuth2，但 OAuth ClientId 为空。请在设置页填写并保存。");
            }

            // In Graph mode, Host/Port/SSL are not used.
            return;
        }

        if (string.IsNullOrWhiteSpace(smtp.Host))
        {
            throw new InvalidOperationException("SMTP Host 未配置（SmtpHost 为空）。请先在设置页填写并保存。");
        }

        if (IsPlaceholderHost(smtp.Host))
        {
            throw new InvalidOperationException("SMTP Host 仍是示例占位（smtp.example.com）。请替换为真实 SMTP 服务器地址后再发送。");
        }

        if (smtp.Port is < 1 or > 65535)
        {
            throw new InvalidOperationException("SMTP Port 不合法，应为 1-65535。");
        }

        if (string.IsNullOrWhiteSpace(smtp.User))
        {
            throw new InvalidOperationException("SMTP 账号未配置（SmtpUser 为空）。");
        }

        if (string.IsNullOrWhiteSpace(smtp.Password))
        {
            throw new InvalidOperationException("SMTP 密码未配置（SmtpPassword 为空）。如果你的邮箱禁用了基本认证，请启用 OAuth2。");
        }
    }

    private static void ValidateImapSettings(ImapSettings imap)
    {
        if (imap.UseOAuth2)
        {
            if (string.IsNullOrWhiteSpace(imap.User))
            {
                throw new InvalidOperationException("IMAP 账号未配置（ImapUser 为空）。");
            }

            if (string.IsNullOrWhiteSpace(imap.OAuthClientId))
            {
                throw new InvalidOperationException("已启用 OAuth2，但 OAuth ClientId 为空。请在设置页填写并保存。");
            }

            // In Graph mode, Host/Port/SSL are not used.
            return;
        }

        if (string.IsNullOrWhiteSpace(imap.Host))
        {
            throw new InvalidOperationException("IMAP Host 未配置（ImapHost 为空）。请先在设置页填写并保存。");
        }

        if (IsPlaceholderHost(imap.Host))
        {
            throw new InvalidOperationException("IMAP Host 仍是示例占位（imap.example.com）。请替换为真实 IMAP 服务器地址后再收取。");
        }

        if (imap.Port is < 1 or > 65535)
        {
            throw new InvalidOperationException("IMAP Port 不合法，应为 1-65535。");
        }

        if (string.IsNullOrWhiteSpace(imap.User))
        {
            throw new InvalidOperationException("IMAP 账号未配置（ImapUser 为空）。");
        }

        if (string.IsNullOrWhiteSpace(imap.Password))
        {
            throw new InvalidOperationException("IMAP 密码未配置（ImapPassword 为空）。如果你的邮箱禁用了基本认证，请启用 OAuth2。");
        }
    }

    private static bool IsPlaceholderHost(string host)
    {
        var h = host.Trim().ToLowerInvariant();
        return h is "smtp.example.com" or "imap.example.com" || h.EndsWith(".example.com", StringComparison.Ordinal);
    }

    private static (bool UseOAuth2, string ClientId, string Tenant) LoadOAuthSettings()
    {
        var useOAuth2 = bool.TryParse(AppSettingsStore.Get("UseOAuth2"), out var s) && s;
        var clientId = AppSettingsStore.Get("OAuthClientId") ?? "";
        var tenant = AppSettingsStore.Get("OAuthTenant") ?? "consumers";
        return (useOAuth2, clientId, tenant);
    }

    private static async Task AuthenticateSmtpAsync(SmtpClient client, SmtpSettings smtp)
    {
        try
        {
            if (smtp.UseOAuth2)
            {
                // OAuth2 is handled via Microsoft Graph in this app.
                throw new InvalidOperationException("OAuth2 模式下不使用 SMTP AUTH（已切换为 Microsoft Graph）。");
            }

            await client.AuthenticateAsync(smtp.User, smtp.Password);
        }
        catch (Exception ex)
        {
            var mode = smtp.UseOAuth2 ? "OAuth2" : "Password";
            throw new InvalidOperationException(
                $"SMTP 认证失败（{mode}）。\r\n" + ex.Message,
                ex);
        }
    }

    private static async Task AuthenticateImapAsync(ImapClient client, ImapSettings imap)
    {
        try
        {
            if (imap.UseOAuth2)
            {
                // OAuth2 is handled via Microsoft Graph in this app.
                throw new InvalidOperationException("OAuth2 模式下不使用 IMAP AUTH（已切换为 Microsoft Graph）。");
            }

            await client.AuthenticateAsync(imap.User, imap.Password);
        }
        catch (Exception ex)
        {
            var mode = imap.UseOAuth2 ? "OAuth2" : "Password";
            throw new InvalidOperationException(
                $"IMAP 认证失败（{mode}）。\r\n" + ex.Message,
                ex);
        }
    }

    private static SecureSocketOptions GetSmtpSocketOptions(int port, bool useSsl)
    {
        if (!useSsl)
        {
            // Keep backward-compatible behavior: still try STARTTLS when available.
            return SecureSocketOptions.StartTlsWhenAvailable;
        }

        // Common SMTP port conventions:
        // 465: implicit TLS (SSL-on-connect)
        // 587: submission with STARTTLS
        // 25: relay with optional STARTTLS (policy dependent)
        return port switch
        {
            465 => SecureSocketOptions.SslOnConnect,
            587 => SecureSocketOptions.StartTls,
            25 => SecureSocketOptions.StartTlsWhenAvailable,
            _ => SecureSocketOptions.StartTlsWhenAvailable
        };
    }

    private static SecureSocketOptions GetImapSocketOptions(int port, bool useSsl)
    {
        if (!useSsl)
        {
            return SecureSocketOptions.StartTlsWhenAvailable;
        }

        // Common IMAP port conventions:
        // 993: implicit TLS (SSL-on-connect)
        // 143: STARTTLS
        return port switch
        {
            993 => SecureSocketOptions.SslOnConnect,
            143 => SecureSocketOptions.StartTls,
            _ => SecureSocketOptions.StartTlsWhenAvailable
        };
    }

    private static async Task SendEmailViaGraphAsync(
        SmtpSettings smtp,
        string toAddress,
        string subject,
        string bodyText,
        IReadOnlyList<string>? attachmentFilePaths)
    {
        // Request token using Graph scopes (interactive login).
        var token = await OAuthHelper.AcquireAccessTokenInteractiveAsync(
            smtp.OAuthClientId,
            smtp.OAuthTenant,
            smtp.User,
            OAuthHelper.GraphMailSendScopes);

        using var http = new HttpClient();
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var attachments = new List<object>();
        if (attachmentFilePaths is not null)
        {
            foreach (var path in attachmentFilePaths)
            {
                if (string.IsNullOrWhiteSpace(path))
                {
                    continue;
                }

                var fi = new FileInfo(path);
                if (!fi.Exists)
                {
                    throw new InvalidOperationException($"附件文件不存在：{path}");
                }

                // Graph simple attachments are limited; keep this MVP-friendly.
                if (fi.Length > 3 * 1024 * 1024)
                {
                    throw new InvalidOperationException($"附件过大（>{3}MB）：{fi.Name}。请缩小文件或后续改用上传会话。\r\n当前大小：{fi.Length} bytes");
                }

                var bytes = await File.ReadAllBytesAsync(path);
                attachments.Add(new
                {
                    // @odata.type is required by Graph
                    odataType = "#microsoft.graph.fileAttachment",
                    name = fi.Name,
                    contentType = "application/octet-stream",
                    contentBytes = Convert.ToBase64String(bytes)
                });
            }
        }

        var payload = new
        {
            message = new
            {
                subject,
                body = new { contentType = "Text", content = bodyText },
                toRecipients = new[] { new { emailAddress = new { address = toAddress } } },
                attachments = attachments.Count == 0 ? null : attachments
            },
            saveToSentItems = true
        };

        var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions { DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull });
        using var content = new StringContent(json, Encoding.UTF8, "application/json");

        var resp = await http.PostAsync("https://graph.microsoft.com/v1.0/me/sendMail", content);
        if (!resp.IsSuccessStatusCode)
        {
            var body = await resp.Content.ReadAsStringAsync();
            throw new InvalidOperationException($"Graph 发送失败：{(int)resp.StatusCode} {resp.ReasonPhrase}\r\n{body}");
        }
    }

    private static async Task<IReadOnlyList<EmailMessageModel>> FetchRecentInboxViaGraphAsync(ImapSettings imap, int maxCount)
    {
        var token = await OAuthHelper.AcquireAccessTokenInteractiveAsync(
            imap.OAuthClientId,
            imap.OAuthTenant,
            imap.User,
            OAuthHelper.GraphMailReadScopes);

        using var http = new HttpClient();
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        http.DefaultRequestHeaders.TryAddWithoutValidation("Prefer", "outlook.body-content-type=\"text\"");

        var url = "https://graph.microsoft.com/v1.0/me/messages" +
                  $"?$top={Math.Clamp(maxCount, 1, 200)}" +
                  "&$orderby=receivedDateTime%20desc" +
                  "&$select=from,toRecipients,subject,receivedDateTime,body";

        var resp = await http.GetAsync(url);
        if (!resp.IsSuccessStatusCode)
        {
            var body = await resp.Content.ReadAsStringAsync();
            throw new InvalidOperationException($"Graph 收取失败：{(int)resp.StatusCode} {resp.ReasonPhrase}\r\n{body}");
        }

        var json = await resp.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        if (!doc.RootElement.TryGetProperty("value", out var arr) || arr.ValueKind != JsonValueKind.Array)
        {
            return Array.Empty<EmailMessageModel>();
        }

        var results = new List<EmailMessageModel>();
        foreach (var item in arr.EnumerateArray())
        {
            var from = item.TryGetProperty("from", out var fromObj) && fromObj.ValueKind == JsonValueKind.Object
                ? GetEmailAddressString(fromObj)
                : "";

            var to = item.TryGetProperty("toRecipients", out var toArr) && toArr.ValueKind == JsonValueKind.Array
                ? string.Join(", ", toArr.EnumerateArray().Select(GetEmailAddressString).Where(s => !string.IsNullOrWhiteSpace(s)))
                : "";

            var subject = item.TryGetProperty("subject", out var subj) ? subj.GetString() ?? "" : "";

            var received = item.TryGetProperty("receivedDateTime", out var dt) ? dt.GetString() : null;
            var date = DateTimeOffset.TryParse(received, out var dto) ? dto : DateTimeOffset.Now;

            var bodyText = "";
            if (item.TryGetProperty("body", out var bodyObj) && bodyObj.ValueKind == JsonValueKind.Object)
            {
                if (bodyObj.TryGetProperty("content", out var c))
                {
                    bodyText = c.GetString() ?? "";
                }
            }

            results.Add(new EmailMessageModel
            {
                From = from,
                To = to,
                Subject = subject,
                Date = date,
                BodyText = bodyText
            });
        }

        return results;
    }

    private static string GetEmailAddressString(JsonElement element)
    {
        // element can be { emailAddress: { address, name } }
        if (element.ValueKind != JsonValueKind.Object)
        {
            return "";
        }

        if (element.TryGetProperty("emailAddress", out var ea) && ea.ValueKind == JsonValueKind.Object)
        {
            var addr = ea.TryGetProperty("address", out var a) ? a.GetString() : null;
            var name = ea.TryGetProperty("name", out var n) ? n.GetString() : null;
            if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(addr))
            {
                return $"{name} <{addr}>";
            }
            return addr ?? "";
        }

        return "";
    }
}
