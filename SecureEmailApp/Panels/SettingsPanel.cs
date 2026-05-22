namespace SecureEmailApp.Panels;

public partial class SettingsPanel : UserControl
{
    public GroupBox smtpGroup;
    public Label smtpHostLabel;
    public Label smtpPortLabel;
    public Label smtpUserLabel;
    public Label smtpPassLabel;
    public Label fromNameLabel;
    public Label fromAddrLabel;
    public TextBox smtpHostTextBox;
    public NumericUpDown smtpPortNumeric;
    public CheckBox smtpSslCheckBox;
    public TextBox smtpUserTextBox;
    public TextBox smtpPasswordTextBox;
    public CheckBox oauth2CheckBox;
    public Label oauthClientIdLabel;
    public TextBox oauthClientIdTextBox;
    public TextBox fromNameTextBox;
    public TextBox fromAddressTextBox;

    public GroupBox imapGroup;
    public Label imapHostLabel;
    public Label imapPortLabel;
    public Label imapUserLabel;
    public Label imapPassLabel;
    public TextBox imapHostTextBox;
    public NumericUpDown imapPortNumeric;
    public CheckBox imapSslCheckBox;
    public TextBox imapUserTextBox;
    public TextBox imapPasswordTextBox;
    public Label inboxMaxCountLabel;
    public NumericUpDown inboxMaxCountNumeric;

    public Button saveSettingsButton;
    public Button exportConfigButton;
    public Button reloadSettingsButton;
    public Button switchAccountButton;
    public Button clearMailCacheButton;
    public Button openConfigFolderButton;
    public Label activeConfigPathLabel;
    public TextBox activeConfigPathTextBox;

    public SettingsPanel()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.smtpGroup = new GroupBox();
        this.smtpHostLabel = new Label();
        this.smtpPortLabel = new Label();
        this.smtpUserLabel = new Label();
        this.smtpPassLabel = new Label();
        this.fromNameLabel = new Label();
        this.fromAddrLabel = new Label();
        this.smtpHostTextBox = new TextBox();
        this.smtpPortNumeric = new NumericUpDown();
        this.smtpSslCheckBox = new CheckBox();
        this.smtpUserTextBox = new TextBox();
        this.smtpPasswordTextBox = new TextBox();
        this.oauth2CheckBox = new CheckBox();
        this.oauthClientIdLabel = new Label();
        this.oauthClientIdTextBox = new TextBox();
        this.fromNameTextBox = new TextBox();
        this.fromAddressTextBox = new TextBox();

        this.imapGroup = new GroupBox();
        this.imapHostLabel = new Label();
        this.imapPortLabel = new Label();
        this.imapUserLabel = new Label();
        this.imapPassLabel = new Label();
        this.imapHostTextBox = new TextBox();
        this.imapPortNumeric = new NumericUpDown();
        this.imapSslCheckBox = new CheckBox();
        this.imapUserTextBox = new TextBox();
        this.imapPasswordTextBox = new TextBox();
        this.inboxMaxCountLabel = new Label();
        this.inboxMaxCountNumeric = new NumericUpDown();

        this.saveSettingsButton = new Button();
        this.exportConfigButton = new Button();
        this.reloadSettingsButton = new Button();
        this.switchAccountButton = new Button();
        this.clearMailCacheButton = new Button();
        this.openConfigFolderButton = new Button();
        this.activeConfigPathLabel = new Label();
        this.activeConfigPathTextBox = new TextBox();

        ((System.ComponentModel.ISupportInitialize)(this.smtpPortNumeric)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.imapPortNumeric)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.inboxMaxCountNumeric)).BeginInit();
        this.smtpGroup.SuspendLayout();
        this.imapGroup.SuspendLayout();
        this.SuspendLayout();

        this.AutoScaleMode = AutoScaleMode.Font;
        this.Dock = DockStyle.Fill;

        // smtpGroup
        this.smtpGroup.Controls.Add(this.smtpHostLabel);
        this.smtpGroup.Controls.Add(this.smtpHostTextBox);
        this.smtpGroup.Controls.Add(this.smtpPortLabel);
        this.smtpGroup.Controls.Add(this.smtpPortNumeric);
        this.smtpGroup.Controls.Add(this.smtpSslCheckBox);
        this.smtpGroup.Controls.Add(this.smtpUserLabel);
        this.smtpGroup.Controls.Add(this.smtpUserTextBox);
        this.smtpGroup.Controls.Add(this.smtpPassLabel);
        this.smtpGroup.Controls.Add(this.smtpPasswordTextBox);
        this.smtpGroup.Controls.Add(this.oauth2CheckBox);
        this.smtpGroup.Controls.Add(this.oauthClientIdLabel);
        this.smtpGroup.Controls.Add(this.oauthClientIdTextBox);
        this.smtpGroup.Controls.Add(this.fromNameLabel);
        this.smtpGroup.Controls.Add(this.fromNameTextBox);
        this.smtpGroup.Controls.Add(this.fromAddrLabel);
        this.smtpGroup.Controls.Add(this.fromAddressTextBox);
        this.smtpGroup.Location = new Point(12, 12);
        this.smtpGroup.Name = "smtpGroup";
        this.smtpGroup.Size = new Size(900, 210);
        this.smtpGroup.TabIndex = 0;
        this.smtpGroup.TabStop = false;
        this.smtpGroup.Text = "SMTP";

        this.smtpHostLabel.AutoSize = true;
        this.smtpHostLabel.Location = new Point(16, 32);
        this.smtpHostLabel.Name = "smtpHostLabel";
        this.smtpHostLabel.Size = new Size(33, 17);
        this.smtpHostLabel.TabIndex = 0;
        this.smtpHostLabel.Text = "Host";

        this.smtpHostTextBox.Location = new Point(110, 28);
        this.smtpHostTextBox.Name = "smtpHostTextBox";
        this.smtpHostTextBox.Size = new Size(320, 23);
        this.smtpHostTextBox.TabIndex = 1;

        this.smtpPortLabel.AutoSize = true;
        this.smtpPortLabel.Location = new Point(460, 32);
        this.smtpPortLabel.Name = "smtpPortLabel";
        this.smtpPortLabel.Size = new Size(31, 17);
        this.smtpPortLabel.TabIndex = 2;
        this.smtpPortLabel.Text = "Port";

        this.smtpPortNumeric.Location = new Point(520, 28);
        this.smtpPortNumeric.Maximum = 65535;
        this.smtpPortNumeric.Minimum = 1;
        this.smtpPortNumeric.Name = "smtpPortNumeric";
        this.smtpPortNumeric.Size = new Size(90, 23);
        this.smtpPortNumeric.TabIndex = 3;
        this.smtpPortNumeric.Value = 465;

        this.smtpSslCheckBox.Location = new Point(640, 28);
        this.smtpSslCheckBox.Name = "smtpSslCheckBox";
        this.smtpSslCheckBox.Size = new Size(120, 24);
        this.smtpSslCheckBox.TabIndex = 4;
        this.smtpSslCheckBox.Text = "Use SSL";
        this.smtpSslCheckBox.UseVisualStyleBackColor = true;

        this.smtpUserLabel.AutoSize = true;
        this.smtpUserLabel.Location = new Point(16, 72);
        this.smtpUserLabel.Name = "smtpUserLabel";
        this.smtpUserLabel.Size = new Size(32, 17);
        this.smtpUserLabel.TabIndex = 5;
        this.smtpUserLabel.Text = "User";

        this.smtpUserTextBox.Location = new Point(110, 68);
        this.smtpUserTextBox.Name = "smtpUserTextBox";
        this.smtpUserTextBox.Size = new Size(320, 23);
        this.smtpUserTextBox.TabIndex = 6;

        this.smtpPassLabel.AutoSize = true;
        this.smtpPassLabel.Location = new Point(460, 72);
        this.smtpPassLabel.Name = "smtpPassLabel";
        this.smtpPassLabel.Size = new Size(62, 17);
        this.smtpPassLabel.TabIndex = 7;
        this.smtpPassLabel.Text = "Password";

        this.smtpPasswordTextBox.Location = new Point(520, 68);
        this.smtpPasswordTextBox.Name = "smtpPasswordTextBox";
        this.smtpPasswordTextBox.Size = new Size(240, 23);
        this.smtpPasswordTextBox.TabIndex = 8;
        this.smtpPasswordTextBox.UseSystemPasswordChar = true;

        this.oauth2CheckBox.Location = new Point(110, 146);
        this.oauth2CheckBox.Name = "oauth2CheckBox";
        this.oauth2CheckBox.Size = new Size(320, 24);
        this.oauth2CheckBox.TabIndex = 9;
        this.oauth2CheckBox.Text = "使用 OAuth2（Outlook/微软账号）";
        this.oauth2CheckBox.UseVisualStyleBackColor = true;

        this.oauthClientIdLabel.AutoSize = true;
        this.oauthClientIdLabel.Location = new Point(460, 150);
        this.oauthClientIdLabel.Name = "oauthClientIdLabel";
        this.oauthClientIdLabel.Size = new Size(50, 17);
        this.oauthClientIdLabel.TabIndex = 10;
        this.oauthClientIdLabel.Text = "ClientId";

        this.oauthClientIdTextBox.Location = new Point(520, 146);
        this.oauthClientIdTextBox.Name = "oauthClientIdTextBox";
        this.oauthClientIdTextBox.Size = new Size(340, 23);
        this.oauthClientIdTextBox.TabIndex = 11;

        this.fromNameLabel.AutoSize = true;
        this.fromNameLabel.Location = new Point(16, 112);
        this.fromNameLabel.Name = "fromNameLabel";
        this.fromNameLabel.Size = new Size(65, 17);
        this.fromNameLabel.TabIndex = 12;
        this.fromNameLabel.Text = "FromName";

        this.fromNameTextBox.Location = new Point(110, 108);
        this.fromNameTextBox.Name = "fromNameTextBox";
        this.fromNameTextBox.Size = new Size(320, 23);
        this.fromNameTextBox.TabIndex = 13;

        this.fromAddrLabel.AutoSize = true;
        this.fromAddrLabel.Location = new Point(460, 112);
        this.fromAddrLabel.Name = "fromAddrLabel";
        this.fromAddrLabel.Size = new Size(78, 17);
        this.fromAddrLabel.TabIndex = 14;
        this.fromAddrLabel.Text = "FromAddress";

        this.fromAddressTextBox.Location = new Point(560, 108);
        this.fromAddressTextBox.Name = "fromAddressTextBox";
        this.fromAddressTextBox.Size = new Size(300, 23);
        this.fromAddressTextBox.TabIndex = 15;

        // imapGroup
        this.imapGroup.Controls.Add(this.imapHostLabel);
        this.imapGroup.Controls.Add(this.imapHostTextBox);
        this.imapGroup.Controls.Add(this.imapPortLabel);
        this.imapGroup.Controls.Add(this.imapPortNumeric);
        this.imapGroup.Controls.Add(this.imapSslCheckBox);
        this.imapGroup.Controls.Add(this.imapUserLabel);
        this.imapGroup.Controls.Add(this.imapUserTextBox);
        this.imapGroup.Controls.Add(this.imapPassLabel);
        this.imapGroup.Controls.Add(this.imapPasswordTextBox);
        this.imapGroup.Controls.Add(this.inboxMaxCountLabel);
        this.imapGroup.Controls.Add(this.inboxMaxCountNumeric);
        this.imapGroup.Location = new Point(12, 232);
        this.imapGroup.Name = "imapGroup";
        this.imapGroup.Size = new Size(900, 190);
        this.imapGroup.TabIndex = 1;
        this.imapGroup.TabStop = false;
        this.imapGroup.Text = "IMAP";

        this.imapHostLabel.AutoSize = true;
        this.imapHostLabel.Location = new Point(16, 32);
        this.imapHostLabel.Name = "imapHostLabel";
        this.imapHostLabel.Size = new Size(33, 17);
        this.imapHostLabel.TabIndex = 0;
        this.imapHostLabel.Text = "Host";

        this.imapHostTextBox.Location = new Point(110, 28);
        this.imapHostTextBox.Name = "imapHostTextBox";
        this.imapHostTextBox.Size = new Size(320, 23);
        this.imapHostTextBox.TabIndex = 1;

        this.imapPortLabel.AutoSize = true;
        this.imapPortLabel.Location = new Point(460, 32);
        this.imapPortLabel.Name = "imapPortLabel";
        this.imapPortLabel.Size = new Size(31, 17);
        this.imapPortLabel.TabIndex = 2;
        this.imapPortLabel.Text = "Port";

        this.imapPortNumeric.Location = new Point(520, 28);
        this.imapPortNumeric.Maximum = 65535;
        this.imapPortNumeric.Minimum = 1;
        this.imapPortNumeric.Name = "imapPortNumeric";
        this.imapPortNumeric.Size = new Size(90, 23);
        this.imapPortNumeric.TabIndex = 3;
        this.imapPortNumeric.Value = 993;

        this.imapSslCheckBox.Location = new Point(640, 28);
        this.imapSslCheckBox.Name = "imapSslCheckBox";
        this.imapSslCheckBox.Size = new Size(120, 24);
        this.imapSslCheckBox.TabIndex = 4;
        this.imapSslCheckBox.Text = "Use SSL";
        this.imapSslCheckBox.UseVisualStyleBackColor = true;

        this.imapUserLabel.AutoSize = true;
        this.imapUserLabel.Location = new Point(16, 72);
        this.imapUserLabel.Name = "imapUserLabel";
        this.imapUserLabel.Size = new Size(32, 17);
        this.imapUserLabel.TabIndex = 5;
        this.imapUserLabel.Text = "User";

        this.imapUserTextBox.Location = new Point(110, 68);
        this.imapUserTextBox.Name = "imapUserTextBox";
        this.imapUserTextBox.Size = new Size(320, 23);
        this.imapUserTextBox.TabIndex = 6;

        this.imapPassLabel.AutoSize = true;
        this.imapPassLabel.Location = new Point(460, 72);
        this.imapPassLabel.Name = "imapPassLabel";
        this.imapPassLabel.Size = new Size(62, 17);
        this.imapPassLabel.TabIndex = 7;
        this.imapPassLabel.Text = "Password";

        this.imapPasswordTextBox.Location = new Point(520, 68);
        this.imapPasswordTextBox.Name = "imapPasswordTextBox";
        this.imapPasswordTextBox.Size = new Size(240, 23);
        this.imapPasswordTextBox.TabIndex = 8;
        this.imapPasswordTextBox.UseSystemPasswordChar = true;

        this.inboxMaxCountLabel.AutoSize = true;
        this.inboxMaxCountLabel.Location = new Point(16, 118);
        this.inboxMaxCountLabel.Name = "inboxMaxCountLabel";
        this.inboxMaxCountLabel.Size = new Size(95, 17);
        this.inboxMaxCountLabel.TabIndex = 9;
        this.inboxMaxCountLabel.Text = "InboxMaxCount";

        this.inboxMaxCountNumeric.Location = new Point(140, 114);
        this.inboxMaxCountNumeric.Maximum = 200;
        this.inboxMaxCountNumeric.Minimum = 1;
        this.inboxMaxCountNumeric.Name = "inboxMaxCountNumeric";
        this.inboxMaxCountNumeric.Size = new Size(90, 23);
        this.inboxMaxCountNumeric.TabIndex = 10;
        this.inboxMaxCountNumeric.Value = 20;

        // settings buttons
        this.reloadSettingsButton.Location = new Point(12, 440);
        this.reloadSettingsButton.Name = "reloadSettingsButton";
        this.reloadSettingsButton.Size = new Size(160, 36);
        this.reloadSettingsButton.TabIndex = 2;
        this.reloadSettingsButton.Text = "加载/切换配置文件";
        this.reloadSettingsButton.UseVisualStyleBackColor = true;

        this.saveSettingsButton.Location = new Point(190, 440);
        this.saveSettingsButton.Name = "saveSettingsButton";
        this.saveSettingsButton.Size = new Size(120, 36);
        this.saveSettingsButton.TabIndex = 3;
        this.saveSettingsButton.Text = "保存配置";
        this.saveSettingsButton.UseVisualStyleBackColor = true;

        this.exportConfigButton.Location = new Point(328, 440);
        this.exportConfigButton.Name = "exportConfigButton";
        this.exportConfigButton.Size = new Size(140, 36);
        this.exportConfigButton.TabIndex = 4;
        this.exportConfigButton.Text = "导出配置文件";
        this.exportConfigButton.UseVisualStyleBackColor = true;

        this.switchAccountButton.Location = new Point(486, 440);
        this.switchAccountButton.Name = "switchAccountButton";
        this.switchAccountButton.Size = new Size(120, 36);
        this.switchAccountButton.TabIndex = 5;
        this.switchAccountButton.Text = "切换账号";
        this.switchAccountButton.UseVisualStyleBackColor = true;

        this.clearMailCacheButton.Location = new Point(624, 440);
        this.clearMailCacheButton.Name = "clearMailCacheButton";
        this.clearMailCacheButton.Size = new Size(140, 36);
        this.clearMailCacheButton.TabIndex = 6;
        this.clearMailCacheButton.Text = "清除邮件缓存";
        this.clearMailCacheButton.UseVisualStyleBackColor = true;

        this.openConfigFolderButton.Location = new Point(782, 440);
        this.openConfigFolderButton.Name = "openConfigFolderButton";
        this.openConfigFolderButton.Size = new Size(130, 36);
        this.openConfigFolderButton.TabIndex = 7;
        this.openConfigFolderButton.Text = "打开配置目录";
        this.openConfigFolderButton.UseVisualStyleBackColor = true;

        this.activeConfigPathLabel.AutoSize = true;
        this.activeConfigPathLabel.Location = new Point(12, 500);
        this.activeConfigPathLabel.Name = "activeConfigPathLabel";
        this.activeConfigPathLabel.Size = new Size(92, 17);
        this.activeConfigPathLabel.TabIndex = 6;
        this.activeConfigPathLabel.Text = "当前配置文件";

        this.activeConfigPathTextBox.Location = new Point(112, 496);
        this.activeConfigPathTextBox.Name = "activeConfigPathTextBox";
        this.activeConfigPathTextBox.ReadOnly = true;
        this.activeConfigPathTextBox.Size = new Size(800, 23);
        this.activeConfigPathTextBox.TabIndex = 7;

        this.Controls.Add(this.smtpGroup);
        this.Controls.Add(this.imapGroup);
        this.Controls.Add(this.reloadSettingsButton);
        this.Controls.Add(this.saveSettingsButton);
        this.Controls.Add(this.exportConfigButton);
        this.Controls.Add(this.switchAccountButton);
        this.Controls.Add(this.clearMailCacheButton);
        this.Controls.Add(this.openConfigFolderButton);
        this.Controls.Add(this.activeConfigPathLabel);
        this.Controls.Add(this.activeConfigPathTextBox);

        ((System.ComponentModel.ISupportInitialize)(this.smtpPortNumeric)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.imapPortNumeric)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.inboxMaxCountNumeric)).EndInit();
        this.smtpGroup.ResumeLayout(false);
        this.smtpGroup.PerformLayout();
        this.imapGroup.ResumeLayout(false);
        this.imapGroup.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
