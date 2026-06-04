namespace DialogBug;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UsePrism(prism =>
            {
                prism.RegisterTypes(container =>
                    {
                        container.RegisterForNavigation<MainPage, MainPageViewModel>();
                        container.RegisterDialog<DialogBugDialog, DialogBugDialogViewModel>();
                    })
                    .CreateWindow(async navigationService =>
                        await navigationService.NavigateAsync("NavigationPage/MainPage"));
            });

        return builder.Build();
    }
}
