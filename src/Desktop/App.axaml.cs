using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using ConstructionManager.Desktop.Services;
using ConstructionManager.Desktop.ViewModels;
using ConstructionManager.Desktop.Views;

namespace ConstructionManager.Desktop;

public partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var api = new ApiClient();
            var loginVm = new LoginViewModel(api);
            var loginWindow = new LoginWindow { DataContext = loginVm };

            desktop.MainWindow = loginWindow;
            desktop.ShutdownMode = ShutdownMode.OnLastWindowClose;

            loginVm.LoginSuccessful += () =>
            {
                var mainVm = new MainViewModel(api);
                var mainWindow = new MainWindow { DataContext = mainVm };
                mainVm.LogoutRequested += () =>
                {
                    var newLogin = new LoginViewModel(api);
                    var newLoginWin = new LoginWindow { DataContext = newLogin };
                    newLogin.LoginSuccessful += () =>
                    {
                        var mv = new MainViewModel(api);
                        var mw = new MainWindow { DataContext = mv };
                        mv.LogoutRequested += () => { };
                        desktop.MainWindow = mw;
                        mw.Show();
                        newLoginWin.Close();
                    };
                    desktop.MainWindow = newLoginWin;
                    newLoginWin.Show();
                    mainWindow.Close();
                };
                desktop.MainWindow = mainWindow;
                mainWindow.Show();
                loginWindow.Close();
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
