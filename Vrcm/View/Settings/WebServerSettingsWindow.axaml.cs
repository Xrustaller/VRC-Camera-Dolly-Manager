using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace Vrcm.View.Settings;

public partial class WebServerSettingsWindow : Window
{
    public WebServerSettingsWindow()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void CloseClick(object? sender, RoutedEventArgs e) => Close();
}