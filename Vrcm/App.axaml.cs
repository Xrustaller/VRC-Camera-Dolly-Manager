using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using Vrcm.Services;
using Vrcm.Services.Base;
using Vrcm.View;
using Vrcm.ViewModels;

namespace Vrcm;

public class App : Application
{
    internal static bool TrayAvailable =>
        Current is { } app &&
        TrayIcon.GetIcons(app)?.Any(icon => icon is { IsVisible: true, NativeMenuExporter: not null }) == true;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            MainWindowViewModel viewModel = new();
            MainWindow mainWindow = new() { DataContext = viewModel };
            desktop.ShutdownMode = ShutdownMode.OnMainWindowClose;

            TrayIcon.SetIcons(this, [new TrayIcon
            {
                Icon = mainWindow.Icon,
                ToolTipText = "VRCM",
                Command = viewModel.ShowCommand,
                Menu =
                [
                    new NativeMenuItem("Open") { Command = viewModel.ShowCommand },
                    new NativeMenuItemSeparator(),
                    new NativeMenuItem("Exit") { Command = viewModel.ExitCommand }
                ]
            }]);

            if (TrayAvailable && VrcmServiceLocator.Get<ConfigService>().Config.Main.StartInTray)
            {
                // Avalonia shows MainWindow synchronously after Startup. Assign it once the dispatcher starts.
                desktop.Startup += (_, _) => Dispatcher.UIThread.Post(
                    () => desktop.MainWindow = mainWindow, DispatcherPriority.Send);
            }
            else
            {
                desktop.MainWindow = mainWindow;
            }
        }

        base.OnFrameworkInitializationCompleted();
    }
}
