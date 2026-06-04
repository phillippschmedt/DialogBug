using Prism.Dialogs;

namespace DialogBug;

public class MainPageViewModel : BindableBase
{
    private readonly IDialogService _dialogService;

    public DelegateCommand OpenDialogCommand { get; }

    public MainPageViewModel(IDialogService dialogService)
    {
        _dialogService = dialogService;
        OpenDialogCommand = new DelegateCommand(async () => await _dialogService.ShowDialogAsync("DialogBugDialog"));
    }
}
