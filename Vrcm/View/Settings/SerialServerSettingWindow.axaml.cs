using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace Vrcm.View.Settings;

public partial class SerialServerSettingWindow : Window
{
    public SerialServerSettingWindow()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void CloseClick(object? sender, RoutedEventArgs e) => Close();
}