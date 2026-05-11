namespace SecureEmailApp.Forms;

partial class InboxForm
{
    private System.ComponentModel.IContainer components = null;

    private Label rawLabel;
    private Label decLabel;

    private ListView messagesListView;
    private ColumnHeader dateColumn;
    private ColumnHeader fromColumn;
    private ColumnHeader subjectColumn;

    private TextBox rawBodyTextBox;
    private TextBox decryptedTextBox;

    private Button refreshButton;
    private Button decryptButton;
    private Button saveAttachmentsButton;

    private StatusStrip statusStrip;
    private ToolStripStatusLabel statusLabel;
    private ToolStripStatusLabel statusSpacerLabel;
    private ToolStripStatusLabel sigStatusLabel;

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
        this.rawLabel = new Label();
        this.decLabel = new Label();
        this.messagesListView = new ListView();
        this.dateColumn = new ColumnHeader();
        this.fromColumn = new ColumnHeader();
        this.subjectColumn = new ColumnHeader();
        this.rawBodyTextBox = new TextBox();
        this.decryptedTextBox = new TextBox();
        this.refreshButton = new Button();
        this.decryptButton = new Button();
        this.saveAttachmentsButton = new Button();
        this.statusStrip = new StatusStrip();
        this.statusLabel = new ToolStripStatusLabel();
        this.statusSpacerLabel = new ToolStripStatusLabel();
        this.sigStatusLabel = new ToolStripStatusLabel();

        this.SuspendLayout();
        this.statusStrip.SuspendLayout();

        // InboxForm
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(1100, 720);
        this.Name = "InboxForm";
        this.Text = "收件箱";
        this.StartPosition = FormStartPosition.CenterParent;

        // refreshButton
        this.refreshButton.Location = new Point(12, 12);
        this.refreshButton.Name = "refreshButton";
        this.refreshButton.Size = new Size(100, 34);
        this.refreshButton.TabIndex = 0;
        this.refreshButton.Text = "刷新";
        this.refreshButton.UseVisualStyleBackColor = true;
        this.refreshButton.Click += refreshButton_Click;

        // decryptButton
        this.decryptButton.Enabled = false;
        this.decryptButton.Location = new Point(124, 12);
        this.decryptButton.Name = "decryptButton";
        this.decryptButton.Size = new Size(120, 34);
        this.decryptButton.TabIndex = 1;
        this.decryptButton.Text = "解密/验签";
        this.decryptButton.UseVisualStyleBackColor = true;
        this.decryptButton.Click += decryptButton_Click;

        // saveAttachmentsButton
        this.saveAttachmentsButton.Enabled = false;
        this.saveAttachmentsButton.Location = new Point(256, 12);
        this.saveAttachmentsButton.Name = "saveAttachmentsButton";
        this.saveAttachmentsButton.Size = new Size(120, 34);
        this.saveAttachmentsButton.TabIndex = 2;
        this.saveAttachmentsButton.Text = "保存附件";
        this.saveAttachmentsButton.UseVisualStyleBackColor = true;
        this.saveAttachmentsButton.Click += saveAttachmentsButton_Click;

        // messagesListView
        this.messagesListView.Columns.AddRange(new ColumnHeader[] { this.dateColumn, this.fromColumn, this.subjectColumn });
        this.messagesListView.FullRowSelect = true;
        this.messagesListView.Location = new Point(12, 56);
        this.messagesListView.Name = "messagesListView";
        this.messagesListView.Size = new Size(520, 610);
        this.messagesListView.TabIndex = 3;
        this.messagesListView.UseCompatibleStateImageBehavior = false;
        this.messagesListView.View = View.Details;
        this.messagesListView.SelectedIndexChanged += messagesListView_SelectedIndexChanged;

        // columns
        this.dateColumn.Text = "时间";
        this.dateColumn.Width = 130;
        this.fromColumn.Text = "发件人";
        this.fromColumn.Width = 220;
        this.subjectColumn.Text = "主题";
        this.subjectColumn.Width = 160;

        // rawLabel
        this.rawLabel.AutoSize = true;
        this.rawLabel.Location = new Point(550, 60);
        this.rawLabel.Name = "rawLabel";
        this.rawLabel.Size = new Size(68, 17);
        this.rawLabel.TabIndex = 4;
        this.rawLabel.Text = "原始正文";

        // rawBodyTextBox
        this.rawBodyTextBox.Location = new Point(550, 86);
        this.rawBodyTextBox.Multiline = true;
        this.rawBodyTextBox.Name = "rawBodyTextBox";
        this.rawBodyTextBox.ScrollBars = ScrollBars.Vertical;
        this.rawBodyTextBox.Size = new Size(520, 250);
        this.rawBodyTextBox.TabIndex = 5;

        // decLabel
        this.decLabel.AutoSize = true;
        this.decLabel.Location = new Point(550, 350);
        this.decLabel.Name = "decLabel";
        this.decLabel.Size = new Size(80, 17);
        this.decLabel.TabIndex = 6;
        this.decLabel.Text = "解密后正文";

        // decryptedTextBox
        this.decryptedTextBox.Location = new Point(550, 376);
        this.decryptedTextBox.Multiline = true;
        this.decryptedTextBox.Name = "decryptedTextBox";
        this.decryptedTextBox.ScrollBars = ScrollBars.Vertical;
        this.decryptedTextBox.Size = new Size(520, 290);
        this.decryptedTextBox.TabIndex = 7;

        // statusStrip
        this.statusStrip.Dock = DockStyle.Bottom;
        this.statusStrip.Items.AddRange(new ToolStripItem[] { this.statusLabel, this.statusSpacerLabel, this.sigStatusLabel });
        this.statusStrip.Location = new Point(0, 698);
        this.statusStrip.Name = "statusStrip";
        this.statusStrip.Size = new Size(1100, 22);
        this.statusStrip.TabIndex = 8;
        this.statusStrip.Text = "statusStrip";

        // status labels
        this.statusLabel.Name = "statusLabel";
        this.statusLabel.Size = new Size(32, 17);
        this.statusLabel.Text = "就绪";

        this.statusSpacerLabel.Name = "statusSpacerLabel";
        this.statusSpacerLabel.Size = new Size(0, 17);
        this.statusSpacerLabel.Spring = true;

        this.sigStatusLabel.Name = "sigStatusLabel";
        this.sigStatusLabel.Size = new Size(0, 17);
        this.sigStatusLabel.Text = "";

        // add controls
        this.Controls.Add(this.refreshButton);
        this.Controls.Add(this.decryptButton);
        this.Controls.Add(this.saveAttachmentsButton);
        this.Controls.Add(this.messagesListView);
        this.Controls.Add(this.rawLabel);
        this.Controls.Add(this.rawBodyTextBox);
        this.Controls.Add(this.decLabel);
        this.Controls.Add(this.decryptedTextBox);
        this.Controls.Add(this.statusStrip);

        this.statusStrip.ResumeLayout(false);
        this.statusStrip.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
