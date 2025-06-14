using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Vrcm.View.Settings;

public partial class OscServerSettingsWindow : Window
{
    public OscServerSettingsWindow()
    {
        AvaloniaXamlLoader.Load(this);
    }
}