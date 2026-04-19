using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using Vrcm.View;
using Vrcm.ViewModels;

namespace Vrcm;

public class App : Application
{
    private static readonly TimeSpan TrayDoubleClickThreshold = TimeSpan.FromMilliseconds(500);

    private TrayIcon? _tray;
    private DateTime _lastTrayClickUtc;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            MainWindow mainWindow = new();
            MainWindowViewModel mainWindowViewModel = new();
            mainWindow.DataContext = mainWindowViewModel;
            desktop.MainWindow = mainWindow;
            desktop.Exit += OnDesktopExit;

            _tray = new TrayIcon
            {
                Icon = new WindowIcon(((Bitmap?)Current!.FindResource("VrcmIcon"))!),
                ToolTipText = "VRCM Open Window",
                Menu =
                [
                    new NativeMenuItem("Open") { Command = ((MainWindowViewModel)desktop.MainWindow.DataContext!).ShowCommand },
                    new NativeMenuItemSeparator(),
                    new NativeMenuItem("Exit") { Command = ((MainWindowViewModel)desktop.MainWindow.DataContext!).ExitCommand }
                ],
                IsVisible = true
            };
            _tray.Clicked += OnTrayClicked;
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void OnTrayClicked(object? sender, EventArgs e)
    {
        DateTime now = DateTime.UtcNow;
        if (now - _lastTrayClickUtc <= TrayDoubleClickThreshold)
        {
            if (Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime { MainWindow.DataContext: MainWindowViewModel viewModel })
                viewModel.ShowCommand.Execute().Subscribe();

            _lastTrayClickUtc = DateTime.MinValue;
            return;
        }

        _lastTrayClickUtc = now;
    }

    private void OnDesktopExit(object? sender, ControlledApplicationLifetimeExitEventArgs e)
    {
        if (_tray == null)
            return;

        _tray.Clicked -= OnTrayClicked;
        _tray.IsVisible = false;
        _tray.Dispose();
        _tray = null;
    }
}
