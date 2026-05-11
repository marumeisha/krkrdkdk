namespace SecureEmailApp.Forms;

partial class ComposeForm
{
    private System.ComponentModel.IContainer components = null;

    private Label toLabel;
    private Label subjectLabel;
    private Label recipientKeyLabel;
    private Label myKeyLabel;
    private Label attachmentsLabel;
    private Label bodyLabel;

    private TextBox toTextBox;
    private TextBox subjectTextBox;
    private TextBox bodyTextBox;

    private CheckBox secureCheckBox;

    private TextBox recipientPublicKeyPathTextBox;
    private Button browseRecipientKeyButton;

    private TextBox myPublicKeyPathTextBox;

    private TextBox attachmentsTextBox;
    private Button addAttachmentsButton;
    private Button clearAttachmentsButton;

    private Button sendButton;
    private Button cancelButton;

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
        this.toLabel = new Label();
        this.subjectLabel = new Label();
        this.recipientKeyLabel = new Label();
        this.myKeyLabel = new Label();
        this.attachmentsLabel = new Label();
        this.bodyLabel = new Label();
        this.toTextBox = new TextBox();
        this.subjectTextBox = new TextBox();
        this.bodyTextBox = new TextBox();
        this.secureCheckBox = new CheckBox();
        this.recipientPublicKeyPathTextBox = new TextBox();
        this.browseRecipientKeyButton = new Button();
        this.myPublicKeyPathTextBox = new TextBox();
        this.attachmentsTextBox = new TextBox();
        this.addAttachmentsButton = new Button();
        this.clearAttachmentsButton = new Button();
        this.sendButton = new Button();
        this.cancelButton = new Button();

        this.SuspendLayout();

        // ComposeForm
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(860, 650);
        this.Name = "ComposeForm";
        this.Text = "写邮件";
        this.StartPosition = FormStartPosition.CenterParent;

        // toLabel
        this.toLabel.AutoSize = true;
        this.toLabel.Location = new Point(16, 18);
        this.toLabel.Name = "toLabel";
        this.toLabel.Size = new Size(20, 17);
        this.toLabel.TabIndex = 0;
        this.toLabel.Text = "To";

        // toTextBox
        this.toTextBox.Location = new Point(80, 14);
        this.toTextBox.Name = "toTextBox";
        this.toTextBox.Size = new Size(760, 23);
        this.toTextBox.TabIndex = 1;

        // subjectLabel
        this.subjectLabel.AutoSize = true;
        this.subjectLabel.Location = new Point(16, 56);
        this.subjectLabel.Name = "subjectLabel";
        this.subjectLabel.Size = new Size(50, 17);
        this.subjectLabel.TabIndex = 2;
        this.subjectLabel.Text = "Subject";

        // subjectTextBox
        this.subjectTextBox.Location = new Point(80, 52);
        this.subjectTextBox.Name = "subjectTextBox";
        this.subjectTextBox.Size = new Size(760, 23);
        this.subjectTextBox.TabIndex = 3;

        // secureCheckBox
        this.secureCheckBox.Location = new Point(80, 90);
        this.secureCheckBox.Name = "secureCheckBox";
        this.secureCheckBox.Size = new Size(360, 24);
        this.secureCheckBox.TabIndex = 4;
        this.secureCheckBox.Text = "加密 + 签名 (RSA + AES + SHA-256)";
        this.secureCheckBox.UseVisualStyleBackColor = true;

        // recipientKeyLabel
        this.recipientKeyLabel.AutoSize = true;
        this.recipientKeyLabel.Location = new Point(16, 126);
        this.recipientKeyLabel.Name = "recipientKeyLabel";
        this.recipientKeyLabel.Size = new Size(68, 17);
        this.recipientKeyLabel.TabIndex = 5;
        this.recipientKeyLabel.Text = "收件人公钥";

        // recipientPublicKeyPathTextBox
        this.recipientPublicKeyPathTextBox.Location = new Point(110, 122);
        this.recipientPublicKeyPathTextBox.Name = "recipientPublicKeyPathTextBox";
        this.recipientPublicKeyPathTextBox.ReadOnly = true;
        this.recipientPublicKeyPathTextBox.Size = new Size(610, 23);
        this.recipientPublicKeyPathTextBox.TabIndex = 6;

        // browseRecipientKeyButton
        this.browseRecipientKeyButton.Location = new Point(730, 120);
        this.browseRecipientKeyButton.Name = "browseRecipientKeyButton";
        this.browseRecipientKeyButton.Size = new Size(110, 30);
        this.browseRecipientKeyButton.TabIndex = 7;
        this.browseRecipientKeyButton.Text = "选择...";
        this.browseRecipientKeyButton.UseVisualStyleBackColor = true;
        this.browseRecipientKeyButton.Click += browseRecipientKeyButton_Click;

        // myKeyLabel
        this.myKeyLabel.AutoSize = true;
        this.myKeyLabel.Location = new Point(16, 166);
        this.myKeyLabel.Name = "myKeyLabel";
        this.myKeyLabel.Size = new Size(56, 17);
        this.myKeyLabel.TabIndex = 8;
        this.myKeyLabel.Text = "我的公钥";

        // myPublicKeyPathTextBox
        this.myPublicKeyPathTextBox.Location = new Point(110, 162);
        this.myPublicKeyPathTextBox.Name = "myPublicKeyPathTextBox";
        this.myPublicKeyPathTextBox.ReadOnly = true;
        this.myPublicKeyPathTextBox.Size = new Size(730, 23);
        this.myPublicKeyPathTextBox.TabIndex = 9;

        // attachmentsLabel
        this.attachmentsLabel.AutoSize = true;
        this.attachmentsLabel.Location = new Point(16, 206);
        this.attachmentsLabel.Name = "attachmentsLabel";
        this.attachmentsLabel.Size = new Size(32, 17);
        this.attachmentsLabel.TabIndex = 10;
        this.attachmentsLabel.Text = "附件";

        // attachmentsTextBox
        this.attachmentsTextBox.Location = new Point(80, 202);
        this.attachmentsTextBox.Name = "attachmentsTextBox";
        this.attachmentsTextBox.ReadOnly = true;
        this.attachmentsTextBox.Size = new Size(640, 23);
        this.attachmentsTextBox.TabIndex = 11;

        // addAttachmentsButton
        this.addAttachmentsButton.Location = new Point(730, 200);
        this.addAttachmentsButton.Name = "addAttachmentsButton";
        this.addAttachmentsButton.Size = new Size(110, 30);
        this.addAttachmentsButton.TabIndex = 12;
        this.addAttachmentsButton.Text = "添加...";
        this.addAttachmentsButton.UseVisualStyleBackColor = true;
        this.addAttachmentsButton.Click += addAttachmentsButton_Click;

        // clearAttachmentsButton
        this.clearAttachmentsButton.Location = new Point(730, 234);
        this.clearAttachmentsButton.Name = "clearAttachmentsButton";
        this.clearAttachmentsButton.Size = new Size(110, 30);
        this.clearAttachmentsButton.TabIndex = 13;
        this.clearAttachmentsButton.Text = "清除";
        this.clearAttachmentsButton.UseVisualStyleBackColor = true;
        this.clearAttachmentsButton.Click += clearAttachmentsButton_Click;

        // bodyLabel
        this.bodyLabel.AutoSize = true;
        this.bodyLabel.Location = new Point(16, 276);
        this.bodyLabel.Name = "bodyLabel";
        this.bodyLabel.Size = new Size(34, 17);
        this.bodyLabel.TabIndex = 14;
        this.bodyLabel.Text = "Body";

        // bodyTextBox
        this.bodyTextBox.Location = new Point(80, 272);
        this.bodyTextBox.Multiline = true;
        this.bodyTextBox.Name = "bodyTextBox";
        this.bodyTextBox.ScrollBars = ScrollBars.Vertical;
        this.bodyTextBox.Size = new Size(760, 290);
        this.bodyTextBox.TabIndex = 15;

        // sendButton
        this.sendButton.Location = new Point(650, 590);
        this.sendButton.Name = "sendButton";
        this.sendButton.Size = new Size(90, 36);
        this.sendButton.TabIndex = 16;
        this.sendButton.Text = "发送";
        this.sendButton.UseVisualStyleBackColor = true;
        this.sendButton.Click += sendButton_Click;

        // cancelButton
        this.cancelButton.DialogResult = DialogResult.Cancel;
        this.cancelButton.Location = new Point(750, 590);
        this.cancelButton.Name = "cancelButton";
        this.cancelButton.Size = new Size(90, 36);
        this.cancelButton.TabIndex = 17;
        this.cancelButton.Text = "取消";
        this.cancelButton.UseVisualStyleBackColor = true;

        // add controls
        this.Controls.Add(this.toLabel);
        this.Controls.Add(this.toTextBox);
        this.Controls.Add(this.subjectLabel);
        this.Controls.Add(this.subjectTextBox);
        this.Controls.Add(this.secureCheckBox);
        this.Controls.Add(this.recipientKeyLabel);
        this.Controls.Add(this.recipientPublicKeyPathTextBox);
        this.Controls.Add(this.browseRecipientKeyButton);
        this.Controls.Add(this.myKeyLabel);
        this.Controls.Add(this.myPublicKeyPathTextBox);
        this.Controls.Add(this.attachmentsLabel);
        this.Controls.Add(this.attachmentsTextBox);
        this.Controls.Add(this.addAttachmentsButton);
        this.Controls.Add(this.clearAttachmentsButton);
        this.Controls.Add(this.bodyLabel);
        this.Controls.Add(this.bodyTextBox);
        this.Controls.Add(this.sendButton);
        this.Controls.Add(this.cancelButton);

        this.AcceptButton = this.sendButton;
        this.CancelButton = this.cancelButton;

        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
