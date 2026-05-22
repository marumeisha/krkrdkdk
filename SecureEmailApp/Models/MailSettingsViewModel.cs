namespace SecureEmailApp.Models;

public sealed class MailSettingsViewModel
{
    public string ActiveConfigPath { get; set; } = "";

    public bool UseOAuth2 { get; set; }
    public string OAuthClientId { get; set; } = "";
    public string OAuthTenant { get; set; } = "consumers";

    public string SmtpHost { get; set; } = "";
    public int SmtpPort { get; set; }
    public bool SmtpUseSsl { get; set; }
    public string SmtpUser { get; set; } = "";
    public string SmtpPassword { get; set; } = "";
    public string FromDisplayName { get; set; } = "";
    public string FromAddress { get; set; } = "";

    public string ImapHost { get; set; } = "";
    public int ImapPort { get; set; }
    public bool ImapUseSsl { get; set; }
    public string ImapUser { get; set; } = "";
    public string ImapPassword { get; set; } = "";

    public int InboxMaxCount { get; set; }
}
