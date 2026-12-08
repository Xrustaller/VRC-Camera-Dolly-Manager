using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace Vrcm.View.Settings;

public partial class VrChatConnectionWindow : Window
{
    public VrChatConnectionWindow()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void CloseClick(object? sender, RoutedEventArgs e) => Close();
}
