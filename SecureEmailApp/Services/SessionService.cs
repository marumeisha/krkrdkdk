using SecureEmailApp.Models;
using SecureEmailApp.Utils;

namespace SecureEmailApp.Services;

public sealed class SessionService
{
    public async Task<string?> GetCachedSignedInUsernameAsync(MailSettingsViewModel settings)
    {
        if (!settings.UseOAuth2 || string.IsNullOrWhiteSpace(settings.OAuthClientId))
        {
            return null;
        }

        return await OAuthHelper.GetCachedSignedInUsernameAsync(
            settings.OAuthClientId,
            settings.OAuthTenant,
            settings.SmtpUser);
    }

    public void ClearMailCaches()
    {
        OAuthHelper.ClearAllTokenCaches();
        EmailHelper.ResetAccountTracking();
    }
}
