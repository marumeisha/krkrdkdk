using System.Configuration;
using SecureEmailApp.Models;
using SecureEmailApp.Utils;

namespace SecureEmailApp.Services;

public sealed class SettingsService
{
    public MailSettingsViewModel LoadMailSettings()
    {
        AppSettingsStore.EnsureConfigDirectoryExists();

        var smtp = EmailHelper.LoadSmtpSettings();
        var imap = EmailHelper.LoadImapSettings();

        return new MailSettingsViewModel
        {
            ActiveConfigPath = AppSettingsStore.ActiveConfigPath,
            UseOAuth2 = smtp.UseOAuth2,
            OAuthClientId = smtp.OAuthClientId,
            OAuthTenant = smtp.OAuthTenant,
            SmtpHost = smtp.Host,
            SmtpPort = smtp.Port,
            SmtpUseSsl = smtp.UseSsl,
            SmtpUser = smtp.User,
            SmtpPassword = smtp.Password,
            FromDisplayName = smtp.FromDisplayName,
            FromAddress = smtp.FromAddress,
            ImapHost = imap.Host,
            ImapPort = imap.Port,
            ImapUseSsl = imap.UseSsl,
            ImapUser = imap.User,
            ImapPassword = imap.Password,
            InboxMaxCount = EmailHelper.LoadInboxMaxCount()
        };
    }

    public string ActiveConfigPath => AppSettingsStore.ActiveConfigPath;

    public string UserConfigPath => AppSettingsStore.UserConfigPath;

    public string ConfigFilesDirectory => AppSettingsStore.ConfigFilesDirectory;

    public void SaveMailSettings(MailSettingsViewModel mail, KeySettingsViewModel keySettings)
    {
        var config = AppSettingsStore.OpenWritableConfiguration();
        var settings = config.AppSettings.Settings;

        SetOrAdd(settings, "UseOAuth2", mail.UseOAuth2.ToString().ToLowerInvariant());
        SetOrAdd(settings, "OAuthClientId", mail.OAuthClientId.Trim());
        if (settings["OAuthTenant"] is null)
        {
            SetOrAdd(settings, "OAuthTenant", "consumers");
        }

        SetOrAdd(settings, "SmtpHost", mail.SmtpHost.Trim());
        SetOrAdd(settings, "SmtpPort", mail.SmtpPort.ToString());
        SetOrAdd(settings, "SmtpUseSsl", mail.SmtpUseSsl.ToString().ToLowerInvariant());
        SetOrAdd(settings, "SmtpUser", mail.SmtpUser.Trim());
        SetOrAdd(settings, "SmtpPassword", mail.SmtpPassword);
        SetOrAdd(settings, "FromDisplayName", mail.FromDisplayName.Trim());
        SetOrAdd(settings, "FromAddress", mail.FromAddress.Trim());

        SetOrAdd(settings, "ImapHost", mail.ImapHost.Trim());
        SetOrAdd(settings, "ImapPort", mail.ImapPort.ToString());
        SetOrAdd(settings, "ImapUseSsl", mail.ImapUseSsl.ToString().ToLowerInvariant());
        SetOrAdd(settings, "ImapUser", mail.ImapUser.Trim());
        SetOrAdd(settings, "ImapPassword", mail.ImapPassword);

        SetOrAdd(settings, "InboxMaxCount", mail.InboxMaxCount.ToString());

        SaveKeysSettingsToConfig(settings, keySettings);

        config.Save(ConfigurationSaveMode.Modified);
    }

    public void SaveKeySettings(KeySettingsViewModel keySettings)
    {
        var config = AppSettingsStore.OpenWritableConfiguration();
        var settings = config.AppSettings.Settings;

        SaveKeysSettingsToConfig(settings, keySettings);

        config.Save(ConfigurationSaveMode.Modified);
    }

    public void SetActiveConfigPath(string path)
        => AppSettingsStore.SetActiveConfigPath(path);

    public void ExportActiveConfigTo(string targetPath, bool overwrite)
        => AppSettingsStore.ExportActiveConfigTo(targetPath, overwrite);

    public string GetConfigDialogDirectory()
    {
        AppSettingsStore.EnsureConfigDirectoryExists();
        var currentDir = Path.GetDirectoryName(AppSettingsStore.ActiveConfigPath);
        if (!string.IsNullOrWhiteSpace(currentDir) && Directory.Exists(currentDir))
        {
            return currentDir;
        }

        return AppSettingsStore.ConfigFilesDirectory;
    }

    private static void SaveKeysSettingsToConfig(KeyValueConfigurationCollection settings, KeySettingsViewModel keySettings)
    {
        var dir = keySettings.KeysDirectory.Trim();

        if (string.IsNullOrWhiteSpace(dir))
        {
            if (settings["KeysDirectory"] is not null)
            {
                settings.Remove("KeysDirectory");
            }

            return;
        }

        ValidatePath(dir);
        SetOrAdd(settings, "KeysDirectory", dir);

        SaveKeyPath(settings, "MyPublicKeyPath", keySettings.MyPublicKeyPath.Trim());
        SaveKeyPath(settings, "MyPrivateKeyPath", keySettings.MyPrivateKeyPath.Trim());
    }

    private static void SaveKeyPath(KeyValueConfigurationCollection settings, string key, string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            if (settings[key] is not null)
            {
                settings.Remove(key);
            }

            return;
        }

        ValidatePath(value);
        SetOrAdd(settings, key, value);
    }

    private static void ValidatePath(string path)
    {
        _ = Path.GetFullPath(Environment.ExpandEnvironmentVariables(path));
    }

    private static void SetOrAdd(KeyValueConfigurationCollection settings, string key, string value)
    {
        if (settings[key] is null)
        {
            settings.Add(key, value);
        }
        else
        {
            settings[key]!.Value = value;
        }
    }
}
