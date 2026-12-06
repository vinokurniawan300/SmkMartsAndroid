using SmkMart.Mobile.Pages;
using SmkMart.Services;

namespace SmkMart.Mobile;

public class App : Application
{
    private readonly DataStore _store;

    public App()
    {
        UserAppTheme = AppTheme.Light;
        _store = new DataStore(Path.Combine(FileSystem.AppDataDirectory, "SmkMart"));
    }

    protected override Window CreateWindow(IActivationState? activationState) =>
        new Window(new LoginPage(_store));
}
