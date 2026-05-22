namespace SecureEmailApp.Panels;

public partial class KeysPanel : UserControl
{
    public GroupBox keysInfoGroup;
    public Label keysDirLabel;
    public Label pubLabel;
    public Label priLabel;
    public Label statusTextLabel;
    public TextBox myKeysDirTextBox;
    public TextBox myPublicKeyPathTextBox;
    public TextBox myPrivateKeyPathTextBox;
    public Label keysStatusLabel;
    public Button generateKeysButton;
    public Button exportPublicKeyButton;
    public Button openKeysFolderButton;

    public KeysPanel()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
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

        this.keysInfoGroup.SuspendLayout();
        this.SuspendLayout();

        this.AutoScaleMode = AutoScaleMode.Font;
        this.Dock = DockStyle.Fill;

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
        this.keysInfoGroup.Size = new Size(900, 230);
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

        this.generateKeysButton.Location = new Point(12, 260);
        this.generateKeysButton.Name = "generateKeysButton";
        this.generateKeysButton.Size = new Size(160, 40);
        this.generateKeysButton.TabIndex = 1;
        this.generateKeysButton.Text = "生成/覆盖密钥";
        this.generateKeysButton.UseVisualStyleBackColor = true;

        this.exportPublicKeyButton.Location = new Point(190, 260);
        this.exportPublicKeyButton.Name = "exportPublicKeyButton";
        this.exportPublicKeyButton.Size = new Size(120, 40);
        this.exportPublicKeyButton.TabIndex = 2;
        this.exportPublicKeyButton.Text = "导出公钥";
        this.exportPublicKeyButton.UseVisualStyleBackColor = true;

        this.openKeysFolderButton.Location = new Point(330, 260);
        this.openKeysFolderButton.Name = "openKeysFolderButton";
        this.openKeysFolderButton.Size = new Size(140, 40);
        this.openKeysFolderButton.TabIndex = 3;
        this.openKeysFolderButton.Text = "打开密钥目录";
        this.openKeysFolderButton.UseVisualStyleBackColor = true;

        this.Controls.Add(this.keysInfoGroup);
        this.Controls.Add(this.generateKeysButton);
        this.Controls.Add(this.exportPublicKeyButton);
        this.Controls.Add(this.openKeysFolderButton);

        this.keysInfoGroup.ResumeLayout(false);
        this.keysInfoGroup.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
