using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Vrcm.View.Help;

public partial class AboutWindow : Window
{
    public AboutWindow()
    {
        AvaloniaXamlLoader.Load(this);
    }
}