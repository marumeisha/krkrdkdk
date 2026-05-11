namespace SecureEmailApp.Models;

public sealed record UserModel
{
    public string EmailAddress { get; init; } = "";
    public string DisplayName { get; init; } = "";

    public string? MyPublicKeyPemPath { get; init; }
    public string? MyPrivateKeyProtectedPath { get; init; }
}
