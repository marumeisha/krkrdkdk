namespace SecureEmailApp.Panels;

public partial class ActionsPanel : UserControl
{
    public Button composeButton;
    public Button inboxButton;
    public Label hintLabel;

    public ActionsPanel()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.composeButton = new Button();
        this.inboxButton = new Button();
        this.hintLabel = new Label();

        this.SuspendLayout();

        this.AutoScaleMode = AutoScaleMode.Font;
        this.Dock = DockStyle.Fill;

        this.composeButton.Location = new Point(40, 40);
        this.composeButton.Name = "composeButton";
        this.composeButton.Size = new Size(240, 100);
        this.composeButton.TabIndex = 0;
        this.composeButton.Text = "写邮件";
        this.composeButton.Font = new Font("Microsoft YaHei", 16, FontStyle.Bold);
        this.composeButton.FlatStyle = FlatStyle.Flat;
        this.composeButton.BackColor = Color.FromArgb(0, 120, 212);
        this.composeButton.ForeColor = Color.White;
        this.composeButton.UseVisualStyleBackColor = false;

        this.inboxButton.Location = new Point(320, 40);
        this.inboxButton.Name = "inboxButton";
        this.inboxButton.Size = new Size(240, 100);
        this.inboxButton.TabIndex = 1;
        this.inboxButton.Text = "收件箱";
        this.inboxButton.Font = new Font("Microsoft YaHei", 16, FontStyle.Bold);
        this.inboxButton.FlatStyle = FlatStyle.Flat;
        this.inboxButton.BackColor = Color.FromArgb(0, 150, 100);
        this.inboxButton.ForeColor = Color.White;
        this.inboxButton.UseVisualStyleBackColor = false;

        this.hintLabel.AutoSize = true;
        this.hintLabel.Location = new Point(40, 170);
        this.hintLabel.Name = "hintLabel";
        this.hintLabel.Size = new Size(600, 34);
        this.hintLabel.TabIndex = 2;
        this.hintLabel.Text = "提示：发送加密邮件时，需要选择收件人公钥(PEM)。\r\n解密收件箱邮件时使用本机私钥。";

        this.Controls.Add(this.composeButton);
        this.Controls.Add(this.inboxButton);
        this.Controls.Add(this.hintLabel);

        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
