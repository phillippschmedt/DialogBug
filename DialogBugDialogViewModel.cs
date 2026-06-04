namespace DialogBug;

public class DialogBugDialogViewModel : BindableBase, IDialogAware
{
    public DialogCloseListener RequestClose { get; set; }

    public bool CanCloseDialog() => true;

    public void OnDialogClosed() { }

    public void OnDialogOpened(IDialogParameters parameters) { }
}
