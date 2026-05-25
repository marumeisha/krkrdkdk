namespace SecureEmailApp;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    private SplitContainer splitContainer;
    private Panel navPanel;
    private Panel contentPanel;
    private Button navSettingsButton;
    private Button navKeysButton;
    private Button navActionsButton;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel statusLabel;

    private Panels.SettingsPanel _settingsPanel;
    private Panels.KeysPanel _keysPanel;
    private Panels.ActionsPanel _actionsPanel;
    private Button? _activeNavButton;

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
        this.splitContainer = new SplitContainer();
        this.navPanel = new Panel();
        this.contentPanel = new Panel();
        this.navSettingsButton = new Button();
        this.navKeysButton = new Button();
        this.navActionsButton = new Button();
        this.statusStrip = new StatusStrip();
        this.statusLabel = new ToolStripStatusLabel();

        this._settingsPanel = new Panels.SettingsPanel();
        this._keysPanel = new Panels.KeysPanel();
        this._actionsPanel = new Panels.ActionsPanel();

        this.statusStrip.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
        this.splitContainer.Panel1.SuspendLayout();
        this.splitContainer.Panel2.SuspendLayout();
        this.splitContainer.SuspendLayout();
        this.SuspendLayout();

        // MainForm
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(1100, 740);
        this.Name = "MainForm";
        this.Text = "krkrdkdk";

        // statusStrip
        this.statusStrip.Dock = DockStyle.Bottom;
        this.statusStrip.Items.AddRange(new ToolStripItem[] { this.statusLabel });
        this.statusStrip.Location = new Point(0, 718);
        this.statusStrip.Name = "statusStrip";
        this.statusStrip.Size = new Size(1100, 22);
        this.statusStrip.TabIndex = 1;
        this.statusStrip.Text = "statusStrip";

        this.statusLabel.Name = "statusLabel";
        this.statusLabel.Size = new Size(32, 17);
        this.statusLabel.Text = "就绪";

        // splitContainer
        this.splitContainer.Dock = DockStyle.Fill;
        this.splitContainer.Location = new Point(0, 0);
        this.splitContainer.Name = "splitContainer";
        this.splitContainer.Orientation = Orientation.Vertical;
        this.splitContainer.Size = new Size(1100, 718);
        this.splitContainer.SplitterDistance = 160;
        this.splitContainer.FixedPanel = FixedPanel.Panel1;
        this.splitContainer.IsSplitterFixed = true;
        this.splitContainer.TabIndex = 0;

        // navPanel
        this.navPanel.Dock = DockStyle.Fill;
        this.navPanel.BackColor = Color.FromArgb(245, 245, 245);
        this.navPanel.Controls.Add(this.navSettingsButton);
        this.navPanel.Controls.Add(this.navKeysButton);
        this.navPanel.Controls.Add(this.navActionsButton);
        this.navPanel.Name = "navPanel";

        // navSettingsButton
        this.navSettingsButton.Name = "navSettingsButton";
        this.navSettingsButton.Size = new Size(140, 44);
        this.navSettingsButton.Location = new Point(10, 20);
        this.navSettingsButton.FlatStyle = FlatStyle.Flat;
        this.navSettingsButton.FlatAppearance.BorderSize = 0;
        this.navSettingsButton.TextAlign = ContentAlignment.MiddleLeft;
        this.navSettingsButton.Font = new Font("Microsoft YaHei", 11);
        this.navSettingsButton.BackColor = navPanel.BackColor;
        this.navSettingsButton.Text = "  设置";
        this.navSettingsButton.Click += NavButton_Click;

        // navKeysButton
        this.navKeysButton.Name = "navKeysButton";
        this.navKeysButton.Size = new Size(140, 44);
        this.navKeysButton.Location = new Point(10, 74);
        this.navKeysButton.FlatStyle = FlatStyle.Flat;
        this.navKeysButton.FlatAppearance.BorderSize = 0;
        this.navKeysButton.TextAlign = ContentAlignment.MiddleLeft;
        this.navKeysButton.Font = new Font("Microsoft YaHei", 11);
        this.navKeysButton.BackColor = navPanel.BackColor;
        this.navKeysButton.Text = "  密钥";
        this.navKeysButton.Click += NavButton_Click;

        // navActionsButton
        this.navActionsButton.Name = "navActionsButton";
        this.navActionsButton.Size = new Size(140, 44);
        this.navActionsButton.Location = new Point(10, 128);
        this.navActionsButton.FlatStyle = FlatStyle.Flat;
        this.navActionsButton.FlatAppearance.BorderSize = 0;
        this.navActionsButton.TextAlign = ContentAlignment.MiddleLeft;
        this.navActionsButton.Font = new Font("Microsoft YaHei", 11);
        this.navActionsButton.BackColor = navPanel.BackColor;
        this.navActionsButton.Text = "  操作";
        this.navActionsButton.Click += NavButton_Click;

        // contentPanel
        this.contentPanel.Dock = DockStyle.Fill;
        this.contentPanel.BackColor = SystemColors.Window;
        this.contentPanel.Name = "contentPanel";

        // assemble split container
        this.splitContainer.Panel1.Controls.Add(this.navPanel);
        this.splitContainer.Panel2.Controls.Add(this.contentPanel);

        // default view: settings
        this._settingsPanel.Dock = DockStyle.Fill;
        this.contentPanel.Controls.Add(this._settingsPanel);
        this.SetActiveNavButton(this.navSettingsButton);

        // add to form
        this.Controls.Add(this.splitContainer);
        this.Controls.Add(this.statusStrip);

        this.splitContainer.Panel1.ResumeLayout(false);
        this.splitContainer.Panel2.ResumeLayout(false);
        this.splitContainer.ResumeLayout(false);
        this.statusStrip.ResumeLayout(false);
        this.statusStrip.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
