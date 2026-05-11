using SecureEmailApp.Utils;

namespace SecureEmailApp.Forms;

public partial class ComposeForm : Form
{
    private readonly List<string> _attachmentPaths = new();

    public ComposeForm()
    {
        InitializeComponent();
        
        // 检测账户是否改变，如果改变则清除 OAuth2 token 缓存
        EmailHelper.ValidateAndClearCacheIfAccountChanged();

        Load += (_, _) =>
        {
            try
            {
                KeyManager.EnsureMyKeyPair();
                myPublicKeyPathTextBox.Text = KeyManager.GetMyPublicKeyPemPath();
            }
            catch
            {
                // ignore
            }

            secureCheckBox.Checked = true;
            RefreshAttachmentsUi();
        };
    }

    private void RefreshAttachmentsUi()
    {
        attachmentsTextBox.Text = _attachmentPaths.Count == 0
            ? ""
            : string.Join("; ", _attachmentPaths.Select(Path.GetFileName));
    }

    private void addAttachmentsButton_Click(object sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog
        {
            Title = "选择要发送的文件",
            Filter = "所有文件 (*.*)|*.*",
            Multiselect = true
        };

        if (ofd.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        foreach (var f in ofd.FileNames)
        {
            if (!string.IsNullOrWhiteSpace(f) && File.Exists(f) && !_attachmentPaths.Contains(f, StringComparer.OrdinalIgnoreCase))
            {
                _attachmentPaths.Add(f);
            }
        }

        RefreshAttachmentsUi();
    }

    private void clearAttachmentsButton_Click(object sender, EventArgs e)
    {
        _attachmentPaths.Clear();
        RefreshAttachmentsUi();
    }

    private void browseRecipientKeyButton_Click(object sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog
        {
            Title = "选择收件人公钥 (PEM)",
            Filter = "PEM 公钥 (*.pem)|*.pem|所有文件 (*.*)|*.*",
            Multiselect = false
        };

        if (ofd.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        recipientPublicKeyPathTextBox.Text = ofd.FileName;
    }

    private async void sendButton_Click(object sender, EventArgs e)
    {
        try
        {
            var to = toTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(to))
            {
                MessageBox.Show(this, "请输入收件人邮箱地址。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var subject = subjectTextBox.Text;
            var body = bodyTextBox.Text;

            var bodyToSend = body;

            IReadOnlyList<string>? attachmentFilePathsToSend = _attachmentPaths.Count == 0 ? null : _attachmentPaths.ToArray();

            if (attachmentFilePathsToSend is not null)
            {
                foreach (var p in attachmentFilePathsToSend)
                {
                    if (!File.Exists(p))
                    {
                        MessageBox.Show(this, $"附件文件不存在：{p}", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
            }

            if (secureCheckBox.Checked)
            {
                var recipientKeyPath = recipientPublicKeyPathTextBox.Text.Trim();
                if (string.IsNullOrWhiteSpace(recipientKeyPath) || !File.Exists(recipientKeyPath))
                {
                    MessageBox.Show(this, "请选择收件人公钥 PEM 文件。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using var recipientRsa = KeyManager.LoadPublicKeyFromPemFile(recipientKeyPath);
                using var senderPrivate = KeyManager.LoadMyPrivateKey();
                var senderPublicPem = KeyManager.LoadMyPublicKeyPem();

                if (attachmentFilePathsToSend is not null && attachmentFilePathsToSend.Count > 0)
                {
                    var attachments = new List<CryptoHelper.AttachmentPlain>(attachmentFilePathsToSend.Count);
                    foreach (var p in attachmentFilePathsToSend)
                    {
                        var name = Path.GetFileName(p);
                        var bytes = await File.ReadAllBytesAsync(p);
                        attachments.Add(new CryptoHelper.AttachmentPlain(name, "application/octet-stream", bytes));
                    }

                    bodyToSend = CryptoHelper.CreateEncryptedSignedBody(body, recipientRsa, senderPrivate, senderPublicPem, attachments);
                }
                else
                {
                    bodyToSend = CryptoHelper.CreateEncryptedSignedBody(body, recipientRsa, senderPrivate, senderPublicPem);
                }

                // In secure mode, attachments are embedded in envelope body.
                attachmentFilePathsToSend = null;
            }

            sendButton.Enabled = false;
            Cursor = Cursors.WaitCursor;

            await EmailHelper.SendEmailAsync(to, subject, bodyToSend, attachmentFilePathsToSend);

            MessageBox.Show(this, "发送成功。", "完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "发送失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
            sendButton.Enabled = true;
        }
    }
}
