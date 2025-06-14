using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Vrcm.View.Settings;

public partial class SerialServerSettingWindow : Window
{
    public SerialServerSettingWindow()
    {
        AvaloniaXamlLoader.Load(this);
    }
}