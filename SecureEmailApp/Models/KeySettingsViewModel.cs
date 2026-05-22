namespace SecureEmailApp.Models;

public sealed class KeySettingsViewModel
{
    public string KeysDirectory { get; set; } = "";
    public string MyPublicKeyPath { get; set; } = "";
    public string MyPrivateKeyPath { get; set; } = "";
    public bool HasKeyPair { get; set; }
}
