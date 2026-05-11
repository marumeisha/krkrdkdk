using SecureEmailApp.Models;
using SecureEmailApp.Utils;

namespace SecureEmailApp.Forms;

public partial class InboxForm : Form
{
    private IReadOnlyList<EmailMessageModel> _messages = Array.Empty<EmailMessageModel>();
    private IReadOnlyList<CryptoHelper.DecryptedAttachment> _lastDecryptedAttachments = Array.Empty<CryptoHelper.DecryptedAttachment>();

    public InboxForm()
    {
        InitializeComponent();
        // 检测账户是否改变，如果改变则清除 OAuth2 token 缓存
        EmailHelper.ValidateAndClearCacheIfAccountChanged();
        Load += async (_, _) => await RefreshAsync();
    }

    private async Task RefreshAsync()
    {
        try
        {
            refreshButton.Enabled = false;
            decryptButton.Enabled = false;
            Cursor = Cursors.WaitCursor;

            _messages = await EmailHelper.FetchRecentInboxAsync();

            messagesListView.BeginUpdate();
            messagesListView.Items.Clear();

            foreach (var m in _messages.OrderByDescending(x => x.Date))
            {
                var item = new ListViewItem(m.Date.LocalDateTime.ToString("yyyy-MM-dd HH:mm"));
                item.SubItems.Add(m.From);
                item.SubItems.Add(m.Subject);
                item.Tag = m;
                messagesListView.Items.Add(item);
            }

            messagesListView.EndUpdate();
            statusLabel.Text = $"已加载 {_messages.Count} 封邮件";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                this,
                ex.Message + "\r\n\r\n请检查：设置页里的 ImapHost/ImapPort/ImapUseSsl/ImapUser/ImapPassword 是否正确，并已点击保存。",
                "收取失败",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
            refreshButton.Enabled = true;
        }
    }

    private void messagesListView_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (messagesListView.SelectedItems.Count == 0)
        {
            rawBodyTextBox.Text = "";
            decryptedTextBox.Text = "";
            decryptButton.Enabled = false;
            saveAttachmentsButton.Enabled = false;
            _lastDecryptedAttachments = Array.Empty<CryptoHelper.DecryptedAttachment>();
            return;
        }

        var msg = (EmailMessageModel)messagesListView.SelectedItems[0].Tag!;
        rawBodyTextBox.Text = msg.BodyText;
        decryptedTextBox.Text = "";

        decryptButton.Enabled = CryptoHelper.LooksLikeSecureEmail(msg.BodyText);
        sigStatusLabel.Text = "";

        saveAttachmentsButton.Enabled = false;
        _lastDecryptedAttachments = Array.Empty<CryptoHelper.DecryptedAttachment>();
    }

    private async void refreshButton_Click(object sender, EventArgs e)
    {
        await RefreshAsync();
    }

    private void decryptButton_Click(object sender, EventArgs e)
    {
        try
        {
            if (messagesListView.SelectedItems.Count == 0)
            {
                return;
            }

            var msg = (EmailMessageModel)messagesListView.SelectedItems[0].Tag!;
            if (!CryptoHelper.LooksLikeSecureEmail(msg.BodyText))
            {
                MessageBox.Show(this, "该邮件正文不包含安全邮件信封标记。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            KeyManager.EnsureMyKeyPair();
            using var myPrivate = KeyManager.LoadMyPrivateKey();

            var result = CryptoHelper.TryDecryptAndVerify(msg.BodyText, myPrivate);
            if (!result.Success)
            {
                MessageBox.Show(this, result.Error, "解密失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decryptedTextBox.Text = result.Plaintext;
            sigStatusLabel.Text = result.SignatureValid ? "签名：通过" : "签名：未通过/缺少公钥";

            _lastDecryptedAttachments = result.Attachments ?? Array.Empty<CryptoHelper.DecryptedAttachment>();
            saveAttachmentsButton.Enabled = _lastDecryptedAttachments.Count > 0;
            if (_lastDecryptedAttachments.Count > 0)
            {
                statusLabel.Text = $"已解密，包含 {_lastDecryptedAttachments.Count} 个附件";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "解密失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void saveAttachmentsButton_Click(object sender, EventArgs e)
    {
        try
        {
            if (_lastDecryptedAttachments.Count == 0)
            {
                return;
            }

            using var fbd = new FolderBrowserDialog
            {
                Description = "选择保存附件的目录",
                UseDescriptionForTitle = true,
                ShowNewFolderButton = true
            };

            if (fbd.ShowDialog(this) != DialogResult.OK || string.IsNullOrWhiteSpace(fbd.SelectedPath))
            {
                return;
            }

            Directory.CreateDirectory(fbd.SelectedPath);

            foreach (var a in _lastDecryptedAttachments)
            {
                var safeName = string.IsNullOrWhiteSpace(a.FileName) ? "attachment.bin" : a.FileName;
                var target = Path.Combine(fbd.SelectedPath, safeName);
                target = EnsureUniquePath(target);
                File.WriteAllBytes(target, a.Content);
            }

            MessageBox.Show(this, "附件已保存。", "完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "保存失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static string EnsureUniquePath(string path)
    {
        if (!File.Exists(path))
        {
            return path;
        }

        var dir = Path.GetDirectoryName(path) ?? "";
        var name = Path.GetFileNameWithoutExtension(path);
        var ext = Path.GetExtension(path);

        for (var i = 1; i < 1000; i++)
        {
            var candidate = Path.Combine(dir, $"{name} ({i}){ext}");
            if (!File.Exists(candidate))
            {
                return candidate;
            }
        }

        return path;
    }
}
