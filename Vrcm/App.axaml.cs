using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Vrcm.ViewModels;
using Vrcm.WindowServices;
using MainWindow = Vrcm.View.MainWindow;

namespace Vrcm;
public class App : Application
{
    private readonly WindowService _windowService = new();
    
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            DataContext = new AppViewModel(_windowService);
            
            MainWindow mainWindow = new();
            MainWindowViewModel mainWindowViewModel = new(_windowService);
            mainWindow.DataContext = mainWindowViewModel;
            desktop.MainWindow = mainWindow;
        }

        base.OnFrameworkInitializationCompleted();
    }
}