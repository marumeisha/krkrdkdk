using System.Security.Cryptography;
using System.Text;

namespace SecureEmailApp.Utils;

public static class KeyManager
{
    private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("SecureEmailApp-KeyManager-v1");

    public static string GetKeysDirectory()
    {
        var configured = AppSettingsStore.Get("KeysDirectory");
        if (!string.IsNullOrWhiteSpace(configured))
        {
            var expanded = Environment.ExpandEnvironmentVariables(configured.Trim());
            try
            {
                return Path.GetFullPath(expanded);
            }
            catch
            {
                // Fall back to default if configured path is invalid.
            }
        }

        var baseDir = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        return Path.Combine(baseDir, "SecureEmailApp", "Keys");
    }

    public static string GetMyPublicKeyPemPath()
    {
        var configured = AppSettingsStore.Get("MyPublicKeyPath");
        if (!string.IsNullOrWhiteSpace(configured))
        {
            var expanded = Environment.ExpandEnvironmentVariables(configured.Trim());
            try
            {
                return Path.GetFullPath(expanded);
            }
            catch
            {
                // Fall back to default if configured path is invalid.
            }
        }

        return Path.Combine(GetKeysDirectory(), "my-public.pem");
    }

    public static string GetMyPrivateKeyProtectedPath()
    {
        var configured = AppSettingsStore.Get("MyPrivateKeyPath");
        if (!string.IsNullOrWhiteSpace(configured))
        {
            var expanded = Environment.ExpandEnvironmentVariables(configured.Trim());
            try
            {
                return Path.GetFullPath(expanded);
            }
            catch
            {
                // Fall back to default if configured path is invalid.
            }
        }

        return Path.Combine(GetKeysDirectory(), "my-private.pkcs8.dpapi");
    }

    public static void EnsureMyKeyPair(int keySizeBits = 3072)
    {
        Directory.CreateDirectory(GetKeysDirectory());

        if (File.Exists(GetMyPublicKeyPemPath()) && File.Exists(GetMyPrivateKeyProtectedPath()))
        {
            return;
        }

        GenerateAndSaveMyKeyPair(keySizeBits);
    }

    public static void GenerateAndSaveMyKeyPair(int keySizeBits = 3072)
    {
        Directory.CreateDirectory(GetKeysDirectory());

        using var rsa = RSA.Create(keySizeBits);

        var privatePkcs8 = rsa.ExportPkcs8PrivateKey();
        var protectedPrivate = ProtectedData.Protect(privatePkcs8, Entropy, DataProtectionScope.CurrentUser);
        File.WriteAllBytes(GetMyPrivateKeyProtectedPath(), protectedPrivate);

        var publicPem = ExportPublicKeyPem(rsa);
        File.WriteAllText(GetMyPublicKeyPemPath(), publicPem, Encoding.UTF8);
    }

    public static RSA LoadMyPrivateKey()
    {
        var protectedBytes = File.ReadAllBytes(GetMyPrivateKeyProtectedPath());
        var pkcs8 = ProtectedData.Unprotect(protectedBytes, Entropy, DataProtectionScope.CurrentUser);

        var rsa = RSA.Create();
        rsa.ImportPkcs8PrivateKey(pkcs8, out _);
        return rsa;
    }

    public static string LoadMyPublicKeyPem() => File.ReadAllText(GetMyPublicKeyPemPath(), Encoding.UTF8);

    public static RSA LoadPublicKeyFromPem(string pem)
    {
        var rsa = RSA.Create();
        rsa.ImportFromPem(pem);
        return rsa;
    }

    public static RSA LoadPublicKeyFromPemFile(string pemFilePath)
    {
        var pem = File.ReadAllText(pemFilePath, Encoding.UTF8);
        return LoadPublicKeyFromPem(pem);
    }

    public static string ExportPublicKeyPem(RSA rsa)
    {
        return rsa.ExportSubjectPublicKeyInfoPem();
    }
}
