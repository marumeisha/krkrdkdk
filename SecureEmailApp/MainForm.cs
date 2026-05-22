using System.Configuration;
using SecureEmailApp.Utils;

namespace SecureEmailApp;

public partial class MainForm : Form
{
    private Forms.ComposeForm? _composeForm;
    private Forms.InboxForm? _inboxForm;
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
                KeyManager.EnsureMyKeyPair();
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
        AppSettingsStore.EnsureConfigDirectoryExists();
        activeConfigPathTextBox.Text = AppSettingsStore.ActiveConfigPath;

        var smtp = EmailHelper.LoadSmtpSettings();
        var imap = EmailHelper.LoadImapSettings();

        smtpHostTextBox.Text = smtp.Host;
        smtpPortNumeric.Value = ClampToRange(smtp.Port, (int)smtpPortNumeric.Minimum, (int)smtpPortNumeric.Maximum);
        smtpSslCheckBox.Checked = smtp.UseSsl;
        smtpUserTextBox.Text = smtp.User;
        smtpPasswordTextBox.Text = smtp.Password;
        fromNameTextBox.Text = smtp.FromDisplayName;
        fromAddressTextBox.Text = smtp.FromAddress;

        oauth2CheckBox.Checked = smtp.UseOAuth2;
        oauthClientIdTextBox.Text = smtp.OAuthClientId;

        imapHostTextBox.Text = imap.Host;
        imapPortNumeric.Value = ClampToRange(imap.Port, (int)imapPortNumeric.Minimum, (int)imapPortNumeric.Maximum);
        imapSslCheckBox.Checked = imap.UseSsl;
        imapUserTextBox.Text = imap.User;
        imapPasswordTextBox.Text = imap.Password;

        inboxMaxCountNumeric.Value = ClampToRange(EmailHelper.LoadInboxMaxCount(), (int)inboxMaxCountNumeric.Minimum, (int)inboxMaxCountNumeric.Maximum);
        ApplyOAuth2UiState(showStatus: false);

        RefreshKeyUi();

        SetStatus($"已从配置加载设置：{AppSettingsStore.ActiveConfigPath}");
        _ = RefreshOAuthAccountStatusAsync(smtp);
    }

    private async Task RefreshOAuthAccountStatusAsync(EmailHelper.SmtpSettings smtp)
    {
        if (!smtp.UseOAuth2 || string.IsNullOrWhiteSpace(smtp.OAuthClientId))
        {
            return;
        }

        try
        {
            var current = await OAuthHelper.GetCachedSignedInUsernameAsync(smtp.OAuthClientId, smtp.OAuthTenant, smtp.User);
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
        var config = AppSettingsStore.OpenWritableConfiguration();
        var settings = config.AppSettings.Settings;

        SetOrAdd(settings, "UseOAuth2", oauth2CheckBox.Checked.ToString().ToLowerInvariant());
        SetOrAdd(settings, "OAuthClientId", oauthClientIdTextBox.Text.Trim());
        if (settings["OAuthTenant"] is null)
        {
            // Personal Outlook account default
            SetOrAdd(settings, "OAuthTenant", "consumers");
        }

        SetOrAdd(settings, "SmtpHost", smtpHostTextBox.Text.Trim());
        SetOrAdd(settings, "SmtpPort", ((int)smtpPortNumeric.Value).ToString());
        SetOrAdd(settings, "SmtpUseSsl", smtpSslCheckBox.Checked.ToString().ToLowerInvariant());
        SetOrAdd(settings, "SmtpUser", smtpUserTextBox.Text.Trim());
        SetOrAdd(settings, "SmtpPassword", smtpPasswordTextBox.Text);
        SetOrAdd(settings, "FromDisplayName", fromNameTextBox.Text.Trim());
        SetOrAdd(settings, "FromAddress", fromAddressTextBox.Text.Trim());

        SetOrAdd(settings, "ImapHost", imapHostTextBox.Text.Trim());
        SetOrAdd(settings, "ImapPort", ((int)imapPortNumeric.Value).ToString());
        SetOrAdd(settings, "ImapUseSsl", imapSslCheckBox.Checked.ToString().ToLowerInvariant());
        SetOrAdd(settings, "ImapUser", imapUserTextBox.Text.Trim());
        SetOrAdd(settings, "ImapPassword", imapPasswordTextBox.Text);

        SetOrAdd(settings, "InboxMaxCount", ((int)inboxMaxCountNumeric.Value).ToString());

        SaveKeysSettingsToConfig(settings);

        config.Save(ConfigurationSaveMode.Modified);

        SetStatus($"已保存到当前用户配置：{AppSettingsStore.UserConfigPath}");
    }

    private void SaveKeysSettingsToConfig(KeyValueConfigurationCollection settings)
    {
        var dir = myKeysDirTextBox.Text.Trim();

        // Empty means use default (LocalAppData\SecureEmailApp\Keys)
        if (string.IsNullOrWhiteSpace(dir))
        {
            if (settings["KeysDirectory"] is not null)
            {
                settings.Remove("KeysDirectory");
            }
            return;
        }

        // Validate path format early
        _ = Path.GetFullPath(Environment.ExpandEnvironmentVariables(dir));
        SetOrAdd(settings, "KeysDirectory", dir);

        SaveKeyPath(settings, "MyPublicKeyPath", myPublicKeyPathTextBox.Text.Trim());
        SaveKeyPath(settings, "MyPrivateKeyPath", myPrivateKeyPathTextBox.Text.Trim());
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

        _ = Path.GetFullPath(Environment.ExpandEnvironmentVariables(value));
        SetOrAdd(settings, key, value);
    }

    private void ApplyKeysDirectoryFromUi()
    {
        var config = AppSettingsStore.OpenWritableConfiguration();
        var settings = config.AppSettings.Settings;

        SaveKeysSettingsToConfig(settings);

        config.Save(ConfigurationSaveMode.Modified);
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

    private void RefreshKeyUi()
    {
        myKeysDirTextBox.Text = KeyManager.GetKeysDirectory();
        myPublicKeyPathTextBox.Text = KeyManager.GetMyPublicKeyPemPath();
        myPrivateKeyPathTextBox.Text = KeyManager.GetMyPrivateKeyProtectedPath();

        var haveKeys = File.Exists(KeyManager.GetMyPublicKeyPemPath()) && File.Exists(KeyManager.GetMyPrivateKeyProtectedPath());
        keysStatusLabel.Text = haveKeys ? "已存在" : "未生成";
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

    private static string GetConfigDialogDirectory()
    {
        AppSettingsStore.EnsureConfigDirectoryExists();
        var currentDir = Path.GetDirectoryName(AppSettingsStore.ActiveConfigPath);
        if (!string.IsNullOrWhiteSpace(currentDir) && Directory.Exists(currentDir))
        {
            return currentDir;
        }

        return AppSettingsStore.ConfigFilesDirectory;
    }

    private void saveSettingsButton_Click(object sender, EventArgs e)
    {
        try
        {
            SaveUiToConfig();
            SetStatus($"已保存配置：{AppSettingsStore.ActiveConfigPath}");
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
                FileName = Path.GetFileName(AppSettingsStore.ActiveConfigPath),
                InitialDirectory = GetConfigDialogDirectory()
            };

            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
                AppSettingsStore.SetActiveConfigPath(ofd.FileName);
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
                FileName = Path.GetFileName(AppSettingsStore.ActiveConfigPath),
                InitialDirectory = GetConfigDialogDirectory(),
                OverwritePrompt = true
            };

            if (sfd.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            AppSettingsStore.ExportActiveConfigTo(sfd.FileName, overwrite: true);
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
            AppSettingsStore.EnsureConfigDirectoryExists();
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = AppSettingsStore.ConfigFilesDirectory,
                UseShellExecute = true
            });
            SetStatus($"配置目录：{AppSettingsStore.ConfigFilesDirectory}");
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
            // 1. 保存新配置
            SaveUiToConfig();

            // 2. 清除邮件缓存
            ClearMailCaches(closeOpenedForms: true);
            
            // 3. 刷新 UI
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
            _composeForm?.Close();
            _inboxForm?.Close();
            _composeForm = null;
            _inboxForm = null;
        }

        OAuthHelper.ClearAllTokenCaches();
        EmailHelper.ResetAccountTracking();
    }

    private void generateKeysButton_Click(object sender, EventArgs e)
    {
        try
        {
            ApplyKeysDirectoryFromUi();
            KeyManager.GenerateAndSaveMyKeyPair();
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
            KeyManager.EnsureMyKeyPair();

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

            File.Copy(KeyManager.GetMyPublicKeyPemPath(), sfd.FileName, overwrite: true);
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
            Directory.CreateDirectory(KeyManager.GetKeysDirectory());
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = KeyManager.GetKeysDirectory(),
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
        if (_composeForm is not null && !_composeForm.IsDisposed)
        {
            _composeForm.Activate();
            _composeForm.BringToFront();
            return;
        }

        _composeForm = new Forms.ComposeForm();
        _composeForm.FormClosed += (_, _) => _composeForm = null;
        _composeForm.Show(this);
    }

    private void inboxButton_Click(object sender, EventArgs e)
    {
        if (_inboxForm is not null && !_inboxForm.IsDisposed)
        {
            _inboxForm.Activate();
            _inboxForm.BringToFront();
            return;
        }

        _inboxForm = new Forms.InboxForm();
        _inboxForm.FormClosed += (_, _) => _inboxForm = null;
        _inboxForm.Show(this);
    }
}
