using SecureEmailApp.Models;
using SecureEmailApp.Services;
using SecureEmailApp.Utils;

namespace SecureEmailApp;

public partial class MainForm : Form
{
    private readonly SettingsService _settingsService = new();
    private readonly KeyManagementService _keyManagementService = new();
    private readonly SessionService _sessionService = new();
    private readonly ChildFormManager _childFormManager = new();

    private const string PasswordLabelText = "Password";
    private const string PasswordDisabledLabelText = "Password (OAuth2 disabled)";

    public MainForm()
    {
        InitializeComponent();
        oauth2CheckBox.CheckedChanged += oauth2CheckBox_CheckedChanged;
        OAuthHelper.SignedInAccountChanged += OnOAuthSignedInAccountChanged;
        FormClosed += (_, _) => OAuthHelper.SignedInAccountChanged -= OnOAuthSignedInAccountChanged;
        Load += (_, _) =>
        {
            try
            {
                _keyManagementService.EnsureMyKeyPair();
            }
            catch
            {
                // ignore; UI will show status when user clicks
            }

            RefreshUiFromConfig();
            RefreshKeyUi();
        };
    }

    private void RefreshUiFromConfig()
    {
        var settings = _settingsService.LoadMailSettings();

        BindMailSettingsToUi(settings);
        RefreshKeyUi();

        SetStatus($"已从配置加载设置：{_settingsService.ActiveConfigPath}");
        _ = RefreshOAuthAccountStatusAsync(settings);
    }

    private void BindMailSettingsToUi(MailSettingsViewModel settings)
    {
        activeConfigPathTextBox.Text = settings.ActiveConfigPath;

        smtpHostTextBox.Text = settings.SmtpHost;
        smtpPortNumeric.Value = ClampToRange(settings.SmtpPort, (int)smtpPortNumeric.Minimum, (int)smtpPortNumeric.Maximum);
        smtpSslCheckBox.Checked = settings.SmtpUseSsl;
        smtpUserTextBox.Text = settings.SmtpUser;
        smtpPasswordTextBox.Text = settings.SmtpPassword;
        fromNameTextBox.Text = settings.FromDisplayName;
        fromAddressTextBox.Text = settings.FromAddress;

        oauth2CheckBox.Checked = settings.UseOAuth2;
        oauthClientIdTextBox.Text = settings.OAuthClientId;

        imapHostTextBox.Text = settings.ImapHost;
        imapPortNumeric.Value = ClampToRange(settings.ImapPort, (int)imapPortNumeric.Minimum, (int)imapPortNumeric.Maximum);
        imapSslCheckBox.Checked = settings.ImapUseSsl;
        imapUserTextBox.Text = settings.ImapUser;
        imapPasswordTextBox.Text = settings.ImapPassword;

        inboxMaxCountNumeric.Value = ClampToRange(settings.InboxMaxCount, (int)inboxMaxCountNumeric.Minimum, (int)inboxMaxCountNumeric.Maximum);

        ApplyOAuth2UiState(showStatus: false);
    }

    private MailSettingsViewModel CollectMailSettingsFromUi()
    {
        return new MailSettingsViewModel
        {
            UseOAuth2 = oauth2CheckBox.Checked,
            OAuthClientId = oauthClientIdTextBox.Text.Trim(),
            SmtpHost = smtpHostTextBox.Text.Trim(),
            SmtpPort = (int)smtpPortNumeric.Value,
            SmtpUseSsl = smtpSslCheckBox.Checked,
            SmtpUser = smtpUserTextBox.Text.Trim(),
            SmtpPassword = smtpPasswordTextBox.Text,
            FromDisplayName = fromNameTextBox.Text.Trim(),
            FromAddress = fromAddressTextBox.Text.Trim(),
            ImapHost = imapHostTextBox.Text.Trim(),
            ImapPort = (int)imapPortNumeric.Value,
            ImapUseSsl = imapSslCheckBox.Checked,
            ImapUser = imapUserTextBox.Text.Trim(),
            ImapPassword = imapPasswordTextBox.Text,
            InboxMaxCount = (int)inboxMaxCountNumeric.Value
        };
    }

    private KeySettingsViewModel CollectKeySettingsFromUi()
    {
        return new KeySettingsViewModel
        {
            KeysDirectory = myKeysDirTextBox.Text.Trim(),
            MyPublicKeyPath = myPublicKeyPathTextBox.Text.Trim(),
            MyPrivateKeyPath = myPrivateKeyPathTextBox.Text.Trim()
        };
    }

    private async Task RefreshOAuthAccountStatusAsync(MailSettingsViewModel settings)
    {
        if (!settings.UseOAuth2 || string.IsNullOrWhiteSpace(settings.OAuthClientId))
        {
            return;
        }

        try
        {
            var current = await _sessionService.GetCachedSignedInUsernameAsync(settings);
            if (!string.IsNullOrWhiteSpace(current))
            {
                SetStatus($"当前 OAuth 登录账号：{current}");
            }
            else
            {
                SetStatus("当前 OAuth 登录账号：未登录");
            }
        }
        catch
        {
            // Ignore status refresh errors to avoid blocking UI.
        }
    }

    private void OnOAuthSignedInAccountChanged(string? username)
    {
        if (IsDisposed)
        {
            return;
        }

        if (InvokeRequired)
        {
            BeginInvoke(() => OnOAuthSignedInAccountChanged(username));
            return;
        }

        SetStatus(string.IsNullOrWhiteSpace(username)
            ? "当前 OAuth 登录账号：未登录"
            : $"当前 OAuth 登录账号：{username}");
    }

    private static int ClampToRange(int value, int min, int max)
        => Math.Min(max, Math.Max(min, value));

    private void SaveUiToConfig()
    {
        _settingsService.SaveMailSettings(CollectMailSettingsFromUi(), CollectKeySettingsFromUi());
        SetStatus($"已保存到当前用户配置：{_settingsService.UserConfigPath}");
    }

    private void ApplyKeysDirectoryFromUi()
    {
        _settingsService.SaveKeySettings(CollectKeySettingsFromUi());
    }

    private void RefreshKeyUi()
    {
        var keySettings = _keyManagementService.LoadKeySettings();

        myKeysDirTextBox.Text = keySettings.KeysDirectory;
        myPublicKeyPathTextBox.Text = keySettings.MyPublicKeyPath;
        myPrivateKeyPathTextBox.Text = keySettings.MyPrivateKeyPath;
        keysStatusLabel.Text = keySettings.HasKeyPair ? "已存在" : "未生成";
    }

    private void SetStatus(string text)
    {
        statusLabel.Text = text;
    }

    private void ApplyOAuth2UiState(bool showStatus)
    {
        var useOAuth2 = oauth2CheckBox.Checked;
        smtpPasswordTextBox.Enabled = !useOAuth2;
        imapPasswordTextBox.Enabled = !useOAuth2;
        smtpPassLabel.Text = useOAuth2 ? PasswordDisabledLabelText : PasswordLabelText;
        imapPassLabel.Text = useOAuth2 ? PasswordDisabledLabelText : PasswordLabelText;

        if (showStatus)
        {
            SetStatus(useOAuth2
                ? "OAuth2 已启用：SMTP/IMAP 密码不会被使用。"
                : "密码模式已启用：请填写 SMTP/IMAP 密码。"
            );
        }
    }

    private void oauth2CheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        ApplyOAuth2UiState(showStatus: true);
    }

    private void saveSettingsButton_Click(object sender, EventArgs e)
    {
        try
        {
            SaveUiToConfig();
            SetStatus($"已保存配置：{_settingsService.ActiveConfigPath}");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "保存失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void reloadSettingsButton_Click(object sender, EventArgs e)
    {
        try
        {
            using var ofd = new OpenFileDialog
            {
                Title = "加载/切换配置文件",
                Filter = "配置文件 (*.config)|*.config|XML 文件 (*.xml)|*.xml|所有文件 (*.*)|*.*",
                CheckFileExists = false,
                AddExtension = true,
                DefaultExt = "config",
                FileName = Path.GetFileName(_settingsService.ActiveConfigPath),
                InitialDirectory = _settingsService.GetConfigDialogDirectory()
            };

            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
                _settingsService.SetActiveConfigPath(ofd.FileName);
            }

            RefreshUiFromConfig();
            RefreshKeyUi();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "加载失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void exportConfigButton_Click(object sender, EventArgs e)
    {
        try
        {
            SaveUiToConfig();

            using var sfd = new SaveFileDialog
            {
                Title = "导出配置文件",
                Filter = "配置文件 (*.config)|*.config|XML 文件 (*.xml)|*.xml|所有文件 (*.*)|*.*",
                AddExtension = true,
                DefaultExt = "config",
                FileName = Path.GetFileName(_settingsService.ActiveConfigPath),
                InitialDirectory = _settingsService.GetConfigDialogDirectory(),
                OverwritePrompt = true
            };

            if (sfd.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            _settingsService.ExportActiveConfigTo(sfd.FileName, overwrite: true);
            SetStatus($"已导出配置：{sfd.FileName}");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "导出失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void openConfigFolderButton_Click(object sender, EventArgs e)
    {
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = _settingsService.ConfigFilesDirectory,
                UseShellExecute = true
            });
            SetStatus($"配置目录：{_settingsService.ConfigFilesDirectory}");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "打开失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void switchAccountButton_Click(object sender, EventArgs e)
    {
        try
        {
            SaveUiToConfig();
            ClearMailCaches(closeOpenedForms: true);

            RefreshUiFromConfig();
            RefreshKeyUi();

            var mode = oauth2CheckBox.Checked ? "OAuth2" : "密码模式";
            SetStatus($"已切换账号（{mode}）。任何已打开的窗体已自动关闭。请重新打开收件箱或写邮件。");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "切换账号失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void clearMailCacheButton_Click(object sender, EventArgs e)
    {
        try
        {
            ClearMailCaches(closeOpenedForms: true);
            SetStatus("已清除邮件缓存（OAuth Token + 账号跟踪）。请重新打开收件箱或写邮件。");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "清除缓存失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearMailCaches(bool closeOpenedForms)
    {
        if (closeOpenedForms)
        {
            _childFormManager.CloseAll();
        }

        _sessionService.ClearMailCaches();
    }

    private void generateKeysButton_Click(object sender, EventArgs e)
    {
        try
        {
            ApplyKeysDirectoryFromUi();
            _keyManagementService.GenerateAndSaveMyKeyPair();
            RefreshKeyUi();
            SetStatus("已生成新的 RSA 密钥对（私钥使用 DPAPI 保护）。");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "生成失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void exportPublicKeyButton_Click(object sender, EventArgs e)
    {
        try
        {
            ApplyKeysDirectoryFromUi();
            _keyManagementService.EnsureMyKeyPair();

            using var sfd = new SaveFileDialog
            {
                Title = "导出我的公钥 (PEM)",
                Filter = "PEM 公钥 (*.pem)|*.pem|所有文件 (*.*)|*.*",
                FileName = "my-public.pem",
                OverwritePrompt = true
            };

            if (sfd.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            _keyManagementService.ExportPublicKey(sfd.FileName);
            SetStatus("公钥已导出。");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "导出失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void openKeysFolderButton_Click(object sender, EventArgs e)
    {
        try
        {
            ApplyKeysDirectoryFromUi();
            var keysDirectory = _keyManagementService.EnsureKeysDirectory();
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = keysDirectory,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "打开失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void composeButton_Click(object sender, EventArgs e)
    {
        _childFormManager.ShowCompose(this);
    }

    private void inboxButton_Click(object sender, EventArgs e)
    {
        _childFormManager.ShowInbox(this);
    }
}
