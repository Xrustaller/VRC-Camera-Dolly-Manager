using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Vrcm.View.Settings;

public partial class WebServerSettingsWindow : Window
{
    public WebServerSettingsWindow()
    {
        AvaloniaXamlLoader.Load(this);
    }
}