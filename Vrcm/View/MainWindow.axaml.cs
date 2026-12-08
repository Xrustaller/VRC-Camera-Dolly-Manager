using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Vrcm.ViewModels;

namespace Vrcm.View;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        AvaloniaXamlLoader.Load(this);
        Opened += (_, _) => (DataContext as MainWindowViewModel)?.VrChatConnection?.StartMonitoring();
        Closed += (_, _) => (DataContext as MainWindowViewModel)?.VrChatConnection?.StopMonitoring();
    }
}
