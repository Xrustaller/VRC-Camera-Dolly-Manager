using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Platform;
using Avalonia.Styling;
using Vrcm.Services.Base;
using Vrcm.Utility;
using Vrcm.ViewModels;
using MainWindow = Vrcm.View.MainWindow;

namespace Vrcm;
public class App : Application
{
    public static MainWindow MainWindow { get; private set; }
    public static MainWindowViewModel MainWindowViewModel { get; private set; }
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            MainWindow = new MainWindow();
            MainWindowViewModel = new MainWindowViewModel(MainWindow);
            MainWindow.DataContext = MainWindowViewModel;

            desktop.MainWindow = MainWindow;
            
            
            MainWindow.Title = $"VRCM v{Assembly.GetEntryAssembly()?.GetName().Version?.ToString() ?? "unknown"}";
            MainWindowViewModel.InitTheme();
        }

        base.OnFrameworkInitializationCompleted();
    }

    public static void Exit()
    {

    }
}