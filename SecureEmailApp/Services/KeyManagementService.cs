using SecureEmailApp.Models;
using SecureEmailApp.Utils;

namespace SecureEmailApp.Services;

public sealed class KeyManagementService
{
    public void EnsureMyKeyPair()
        => KeyManager.EnsureMyKeyPair();

    public void GenerateAndSaveMyKeyPair()
        => KeyManager.GenerateAndSaveMyKeyPair();

    public KeySettingsViewModel LoadKeySettings()
    {
        var publicPath = KeyManager.GetMyPublicKeyPemPath();
        var privatePath = KeyManager.GetMyPrivateKeyProtectedPath();

        return new KeySettingsViewModel
        {
            KeysDirectory = KeyManager.GetKeysDirectory(),
            MyPublicKeyPath = publicPath,
            MyPrivateKeyPath = privatePath,
            HasKeyPair = File.Exists(publicPath) && File.Exists(privatePath)
        };
    }

    public void ExportPublicKey(string targetPath)
        => File.Copy(KeyManager.GetMyPublicKeyPemPath(), targetPath, overwrite: true);

    public string EnsureKeysDirectory()
    {
        var dir = KeyManager.GetKeysDirectory();
        Directory.CreateDirectory(dir);
        return dir;
    }
}
