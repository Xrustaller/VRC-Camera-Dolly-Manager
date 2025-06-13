using System;
using System.IO;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Platform;
using Avalonia.Styling;
using Vrcm.Utility;
using Vrcm.ViewModels;
using MainWindow = Vrcm.View.MainWindow;

namespace Vrcm;
public class App : Application
{
    public static readonly JsonConfigurationProvider<Settings> Settings = new(Path.Join(Program.MyDocumentPath, "config.json"));
    public static MainWindow MainWindow { get; private set; }
    public static MainWindowViewModel MainWindowViewModel { get; private set; }
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            //TODO INIT
            
            MainWindow = new MainWindow();
            MainWindowViewModel = new MainWindowViewModel(MainWindow);
            MainWindow.DataContext = MainWindowViewModel;

            desktop.MainWindow = MainWindow;
            
            MainWindowViewModel.InitTheme();
        }

        base.OnFrameworkInitializationCompleted();
    }

    public static void Exit()
    {

    }
}