namespace SecureEmailApp;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    private Label smtpHostLabel;
    private Label smtpPortLabel;
    private Label smtpUserLabel;
    private Label smtpPassLabel;
    private Label fromNameLabel;
    private Label fromAddrLabel;

    private Label imapHostLabel;
    private Label imapPortLabel;
    private Label imapUserLabel;
    private Label imapPassLabel;

    private GroupBox keysInfoGroup;
    private Label keysDirLabel;
    private Label pubLabel;
    private Label priLabel;
    private Label statusTextLabel;

    private Label actionsHintLabel;

    private TabControl tabControl;
    private TabPage settingsTab;
    private TabPage keysTab;
    private TabPage actionsTab;

    private GroupBox smtpGroup;
    private TextBox smtpHostTextBox;
    private NumericUpDown smtpPortNumeric;
    private CheckBox smtpSslCheckBox;
    private TextBox smtpUserTextBox;
    private TextBox smtpPasswordTextBox;
    private CheckBox oauth2CheckBox;
    private Label oauthClientIdLabel;
    private TextBox oauthClientIdTextBox;
    private TextBox fromNameTextBox;
    private TextBox fromAddressTextBox;

    private GroupBox imapGroup;
    private TextBox imapHostTextBox;
    private NumericUpDown imapPortNumeric;
    private CheckBox imapSslCheckBox;
    private TextBox imapUserTextBox;
    private TextBox imapPasswordTextBox;

    private Label inboxMaxCountLabel;
    private NumericUpDown inboxMaxCountNumeric;

    private Button saveSettingsButton;
    private Button exportConfigButton;
    private Button reloadSettingsButton;
    private Button switchAccountButton;
    private Button clearMailCacheButton;
    private Button openConfigFolderButton;
    private Label activeConfigPathLabel;
    private TextBox activeConfigPathTextBox;

    private TextBox myKeysDirTextBox;
    private TextBox myPublicKeyPathTextBox;
    private TextBox myPrivateKeyPathTextBox;
    private Label keysStatusLabel;
    private Button generateKeysButton;
    private Button exportPublicKeyButton;
    private Button openKeysFolderButton;

    private Button composeButton;
    private Button inboxButton;

    private StatusStrip statusStrip;
    private ToolStripStatusLabel statusLabel;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.tabControl = new TabControl();
        this.settingsTab = new TabPage();
        this.keysTab = new TabPage();
        this.actionsTab = new TabPage();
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
        this.keysInfoGroup = new GroupBox();
        this.keysDirLabel = new Label();
        this.pubLabel = new Label();
        this.priLabel = new Label();
        this.statusTextLabel = new Label();
        this.myKeysDirTextBox = new TextBox();
        this.myPublicKeyPathTextBox = new TextBox();
        this.myPrivateKeyPathTextBox = new TextBox();
        this.keysStatusLabel = new Label();
        this.generateKeysButton = new Button();
        this.exportPublicKeyButton = new Button();
        this.openKeysFolderButton = new Button();
        this.composeButton = new Button();
        this.inboxButton = new Button();
        this.actionsHintLabel = new Label();
        this.statusStrip = new StatusStrip();
        this.statusLabel = new ToolStripStatusLabel();

        ((System.ComponentModel.ISupportInitialize)(this.smtpPortNumeric)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.imapPortNumeric)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.inboxMaxCountNumeric)).BeginInit();
        this.statusStrip.SuspendLayout();
        this.tabControl.SuspendLayout();
        this.settingsTab.SuspendLayout();
        this.keysTab.SuspendLayout();
        this.actionsTab.SuspendLayout();
        this.smtpGroup.SuspendLayout();
        this.imapGroup.SuspendLayout();
        this.keysInfoGroup.SuspendLayout();
        this.SuspendLayout();

        // MainForm
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(980, 720);
        this.Name = "MainForm";
        this.Text = "krkrdkdk";

        // statusStrip
        this.statusStrip.Dock = DockStyle.Bottom;
        this.statusStrip.Items.AddRange(new ToolStripItem[] { this.statusLabel });
        this.statusStrip.Location = new Point(0, 698);
        this.statusStrip.Name = "statusStrip";
        this.statusStrip.Size = new Size(980, 22);
        this.statusStrip.TabIndex = 1;
        this.statusStrip.Text = "statusStrip";
        this.statusLabel.Name = "statusLabel";
        this.statusLabel.Size = new Size(32, 17);
        this.statusLabel.Text = "灏辩华";

        // tabControl
        this.tabControl.Controls.Add(this.settingsTab);
        this.tabControl.Controls.Add(this.keysTab);
        this.tabControl.Controls.Add(this.actionsTab);
        this.tabControl.Dock = DockStyle.Fill;
        this.tabControl.Location = new Point(0, 0);
        this.tabControl.Name = "tabControl";
        this.tabControl.SelectedIndex = 0;
        this.tabControl.Size = new Size(980, 698);
        this.tabControl.TabIndex = 0;

        // settingsTab
        this.settingsTab.Name = "settingsTab";
        this.settingsTab.Padding = new Padding(3);
        this.settingsTab.Size = new Size(972, 672);
        this.settingsTab.TabIndex = 0;
        this.settingsTab.Text = "设置";
        this.settingsTab.UseVisualStyleBackColor = true;

        // keysTab
        this.keysTab.Name = "keysTab";
        this.keysTab.Padding = new Padding(3);
        this.keysTab.Size = new Size(972, 672);
        this.keysTab.TabIndex = 1;
        this.keysTab.Text = "密钥";
        this.keysTab.UseVisualStyleBackColor = true;

        // actionsTab
        this.actionsTab.Name = "actionsTab";
        this.actionsTab.Padding = new Padding(3);
        this.actionsTab.Size = new Size(972, 672);
        this.actionsTab.TabIndex = 2;
        this.actionsTab.Text = "操作";
        this.actionsTab.UseVisualStyleBackColor = true;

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
        this.smtpGroup.Size = new Size(930, 210);
        this.smtpGroup.TabIndex = 0;
        this.smtpGroup.TabStop = false;
        this.smtpGroup.Text = "SMTP";

        // smtp labels & fields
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

        // oauth2CheckBox
        this.oauth2CheckBox.Location = new Point(110, 146);
        this.oauth2CheckBox.Name = "oauth2CheckBox";
        this.oauth2CheckBox.Size = new Size(320, 24);
        this.oauth2CheckBox.TabIndex = 9;
        this.oauth2CheckBox.Text = "使用 OAuth2（Outlook/微软账号）";
        this.oauth2CheckBox.UseVisualStyleBackColor = true;

        // oauthClientIdLabel
        this.oauthClientIdLabel.AutoSize = true;
        this.oauthClientIdLabel.Location = new Point(460, 150);
        this.oauthClientIdLabel.Name = "oauthClientIdLabel";
        this.oauthClientIdLabel.Size = new Size(50, 17);
        this.oauthClientIdLabel.TabIndex = 10;
        this.oauthClientIdLabel.Text = "ClientId";

        // oauthClientIdTextBox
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
        this.imapGroup.Size = new Size(930, 190);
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
        this.reloadSettingsButton.Click += reloadSettingsButton_Click;

        this.saveSettingsButton.Location = new Point(190, 440);
        this.saveSettingsButton.Name = "saveSettingsButton";
        this.saveSettingsButton.Size = new Size(120, 36);
        this.saveSettingsButton.TabIndex = 3;
        this.saveSettingsButton.Text = "保存配置";
        this.saveSettingsButton.UseVisualStyleBackColor = true;
        this.saveSettingsButton.Click += saveSettingsButton_Click;

        this.exportConfigButton.Location = new Point(328, 440);
        this.exportConfigButton.Name = "exportConfigButton";
        this.exportConfigButton.Size = new Size(140, 36);
        this.exportConfigButton.TabIndex = 4;
        this.exportConfigButton.Text = "导出配置文件";
        this.exportConfigButton.UseVisualStyleBackColor = true;
        this.exportConfigButton.Click += exportConfigButton_Click;

        this.switchAccountButton.Location = new Point(486, 440);
        this.switchAccountButton.Name = "switchAccountButton";
        this.switchAccountButton.Size = new Size(120, 36);
        this.switchAccountButton.TabIndex = 5;
        this.switchAccountButton.Text = "切换账号";
        this.switchAccountButton.UseVisualStyleBackColor = true;
        this.switchAccountButton.Click += switchAccountButton_Click;

        this.clearMailCacheButton.Location = new Point(624, 440);
        this.clearMailCacheButton.Name = "clearMailCacheButton";
        this.clearMailCacheButton.Size = new Size(140, 36);
        this.clearMailCacheButton.TabIndex = 6;
        this.clearMailCacheButton.Text = "清除邮件缓存";
        this.clearMailCacheButton.UseVisualStyleBackColor = true;
        this.clearMailCacheButton.Click += clearMailCacheButton_Click;

        this.openConfigFolderButton.Location = new Point(782, 440);
        this.openConfigFolderButton.Name = "openConfigFolderButton";
        this.openConfigFolderButton.Size = new Size(160, 36);
        this.openConfigFolderButton.TabIndex = 7;
        this.openConfigFolderButton.Text = "打开配置目录";
        this.openConfigFolderButton.UseVisualStyleBackColor = true;
        this.openConfigFolderButton.Click += openConfigFolderButton_Click;

        this.activeConfigPathLabel.AutoSize = true;
        this.activeConfigPathLabel.Location = new Point(12, 500);
        this.activeConfigPathLabel.Name = "activeConfigPathLabel";
        this.activeConfigPathLabel.Size = new Size(92, 17);
        this.activeConfigPathLabel.TabIndex = 6;
        this.activeConfigPathLabel.Text = "当前配置文件";

        this.activeConfigPathTextBox.Location = new Point(112, 496);
        this.activeConfigPathTextBox.Name = "activeConfigPathTextBox";
        this.activeConfigPathTextBox.ReadOnly = true;
        this.activeConfigPathTextBox.Size = new Size(830, 23);
        this.activeConfigPathTextBox.TabIndex = 7;

        this.settingsTab.Controls.Add(this.smtpGroup);
        this.settingsTab.Controls.Add(this.imapGroup);
        this.settingsTab.Controls.Add(this.reloadSettingsButton);
        this.settingsTab.Controls.Add(this.saveSettingsButton);
        this.settingsTab.Controls.Add(this.exportConfigButton);
        this.settingsTab.Controls.Add(this.switchAccountButton);
        this.settingsTab.Controls.Add(this.clearMailCacheButton);
        this.settingsTab.Controls.Add(this.openConfigFolderButton);
        this.settingsTab.Controls.Add(this.activeConfigPathLabel);
        this.settingsTab.Controls.Add(this.activeConfigPathTextBox);

        // keysInfoGroup
        this.keysInfoGroup.Controls.Add(this.keysDirLabel);
        this.keysInfoGroup.Controls.Add(this.myKeysDirTextBox);
        this.keysInfoGroup.Controls.Add(this.pubLabel);
        this.keysInfoGroup.Controls.Add(this.myPublicKeyPathTextBox);
        this.keysInfoGroup.Controls.Add(this.priLabel);
        this.keysInfoGroup.Controls.Add(this.myPrivateKeyPathTextBox);
        this.keysInfoGroup.Controls.Add(this.statusTextLabel);
        this.keysInfoGroup.Controls.Add(this.keysStatusLabel);
        this.keysInfoGroup.Location = new Point(12, 12);
        this.keysInfoGroup.Name = "keysInfoGroup";
        this.keysInfoGroup.Size = new Size(930, 230);
        this.keysInfoGroup.TabIndex = 0;
        this.keysInfoGroup.TabStop = false;
        this.keysInfoGroup.Text = "我的密钥";

        this.keysDirLabel.AutoSize = true;
        this.keysDirLabel.Location = new Point(16, 34);
        this.keysDirLabel.Name = "keysDirLabel";
        this.keysDirLabel.Size = new Size(49, 17);
        this.keysDirLabel.TabIndex = 0;
        this.keysDirLabel.Text = "KeysDir";

        this.myKeysDirTextBox.Location = new Point(110, 30);
        this.myKeysDirTextBox.Name = "myKeysDirTextBox";
        this.myKeysDirTextBox.ReadOnly = false;
        this.myKeysDirTextBox.Size = new Size(760, 23);
        this.myKeysDirTextBox.TabIndex = 1;

        this.pubLabel.AutoSize = true;
        this.pubLabel.Location = new Point(16, 74);
        this.pubLabel.Name = "pubLabel";
        this.pubLabel.Size = new Size(41, 17);
        this.pubLabel.TabIndex = 2;
        this.pubLabel.Text = "Public";

        this.myPublicKeyPathTextBox.Location = new Point(110, 70);
        this.myPublicKeyPathTextBox.Name = "myPublicKeyPathTextBox";
        this.myPublicKeyPathTextBox.ReadOnly = false;
        this.myPublicKeyPathTextBox.Size = new Size(760, 23);
        this.myPublicKeyPathTextBox.TabIndex = 3;

        this.priLabel.AutoSize = true;
        this.priLabel.Location = new Point(16, 114);
        this.priLabel.Name = "priLabel";
        this.priLabel.Size = new Size(43, 17);
        this.priLabel.TabIndex = 4;
        this.priLabel.Text = "Private";

        this.myPrivateKeyPathTextBox.Location = new Point(110, 110);
        this.myPrivateKeyPathTextBox.Name = "myPrivateKeyPathTextBox";
        this.myPrivateKeyPathTextBox.ReadOnly = false;
        this.myPrivateKeyPathTextBox.Size = new Size(760, 23);
        this.myPrivateKeyPathTextBox.TabIndex = 5;

        this.statusTextLabel.AutoSize = true;
        this.statusTextLabel.Location = new Point(16, 154);
        this.statusTextLabel.Name = "statusTextLabel";
        this.statusTextLabel.Size = new Size(32, 17);
        this.statusTextLabel.TabIndex = 6;
        this.statusTextLabel.Text = "状态";

        this.keysStatusLabel.Location = new Point(110, 154);
        this.keysStatusLabel.Name = "keysStatusLabel";
        this.keysStatusLabel.Size = new Size(200, 17);
        this.keysStatusLabel.TabIndex = 7;
        this.keysStatusLabel.Text = "未知";

        // keys buttons
        this.generateKeysButton.Location = new Point(12, 260);
        this.generateKeysButton.Name = "generateKeysButton";
        this.generateKeysButton.Size = new Size(160, 40);
        this.generateKeysButton.TabIndex = 1;
        this.generateKeysButton.Text = "生成/覆盖密钥";
        this.generateKeysButton.UseVisualStyleBackColor = true;
        this.generateKeysButton.Click += generateKeysButton_Click;

        this.exportPublicKeyButton.Location = new Point(190, 260);
        this.exportPublicKeyButton.Name = "exportPublicKeyButton";
        this.exportPublicKeyButton.Size = new Size(120, 40);
        this.exportPublicKeyButton.TabIndex = 2;
        this.exportPublicKeyButton.Text = "导出公钥";
        this.exportPublicKeyButton.UseVisualStyleBackColor = true;
        this.exportPublicKeyButton.Click += exportPublicKeyButton_Click;

        this.openKeysFolderButton.Location = new Point(330, 260);
        this.openKeysFolderButton.Name = "openKeysFolderButton";
        this.openKeysFolderButton.Size = new Size(140, 40);
        this.openKeysFolderButton.TabIndex = 3;
        this.openKeysFolderButton.Text = "打开密钥目录";
        this.openKeysFolderButton.UseVisualStyleBackColor = true;
        this.openKeysFolderButton.Click += openKeysFolderButton_Click;

        this.keysTab.Controls.Add(this.keysInfoGroup);
        this.keysTab.Controls.Add(this.generateKeysButton);
        this.keysTab.Controls.Add(this.exportPublicKeyButton);
        this.keysTab.Controls.Add(this.openKeysFolderButton);

        // actions
        this.composeButton.Location = new Point(12, 20);
        this.composeButton.Name = "composeButton";
        this.composeButton.Size = new Size(160, 44);
        this.composeButton.TabIndex = 0;
        this.composeButton.Text = "写邮件";
        this.composeButton.UseVisualStyleBackColor = true;
        this.composeButton.Click += composeButton_Click;

        this.inboxButton.Location = new Point(12, 80);
        this.inboxButton.Name = "inboxButton";
        this.inboxButton.Size = new Size(160, 44);
        this.inboxButton.TabIndex = 1;
        this.inboxButton.Text = "收件箱";
        this.inboxButton.UseVisualStyleBackColor = true;
        this.inboxButton.Click += inboxButton_Click;

        this.actionsHintLabel.AutoSize = true;
        this.actionsHintLabel.Location = new Point(200, 28);
        this.actionsHintLabel.Name = "actionsHintLabel";
        this.actionsHintLabel.Size = new Size(512, 34);
        this.actionsHintLabel.TabIndex = 2;
        this.actionsHintLabel.Text = "提示：发送加密邮件时，需要选择收件人公钥(PEM)。\r\n解密收件箱邮件时使用本机私钥。";

        this.actionsTab.Controls.Add(this.composeButton);
        this.actionsTab.Controls.Add(this.inboxButton);
        this.actionsTab.Controls.Add(this.actionsHintLabel);

        // add form controls
        this.Controls.Add(this.tabControl);
        this.Controls.Add(this.statusStrip);

        ((System.ComponentModel.ISupportInitialize)(this.smtpPortNumeric)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.imapPortNumeric)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.inboxMaxCountNumeric)).EndInit();
        this.statusStrip.ResumeLayout(false);
        this.statusStrip.PerformLayout();
        this.tabControl.ResumeLayout(false);
        this.settingsTab.ResumeLayout(false);
        this.keysTab.ResumeLayout(false);
        this.actionsTab.ResumeLayout(false);
        this.actionsTab.PerformLayout();
        this.smtpGroup.ResumeLayout(false);
        this.smtpGroup.PerformLayout();
        this.imapGroup.ResumeLayout(false);
        this.imapGroup.PerformLayout();
        this.keysInfoGroup.ResumeLayout(false);
        this.keysInfoGroup.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}

