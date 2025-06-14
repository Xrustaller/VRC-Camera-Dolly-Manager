using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Vrcm.View.Settings;

public partial class MainSettingsWindow : Window
{
    public MainSettingsWindow()
    {
        AvaloniaXamlLoader.Load(this);
    }
}