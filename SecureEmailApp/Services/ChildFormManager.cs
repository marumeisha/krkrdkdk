using SecureEmailApp.Forms;

namespace SecureEmailApp.Services;

public sealed class ChildFormManager
{
    private ComposeForm? _composeForm;
    private InboxForm? _inboxForm;

    public void ShowCompose(Form owner)
    {
        if (TryActivate(_composeForm))
        {
            return;
        }

        _composeForm = new ComposeForm();
        _composeForm.FormClosed += (_, _) => _composeForm = null;
        _composeForm.Show(owner);
    }

    public void ShowInbox(Form owner)
    {
        if (TryActivate(_inboxForm))
        {
            return;
        }

        _inboxForm = new InboxForm();
        _inboxForm.FormClosed += (_, _) => _inboxForm = null;
        _inboxForm.Show(owner);
    }

    public void CloseAll()
    {
        _composeForm?.Close();
        _inboxForm?.Close();
        _composeForm = null;
        _inboxForm = null;
    }

    private static bool TryActivate(Form? form)
    {
        if (form is null || form.IsDisposed)
        {
            return false;
        }

        form.Activate();
        form.BringToFront();
        return true;
    }
}
