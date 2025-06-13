using System.Reflection;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Vrcm.View;
public partial class MainWindow : Window
{
    
    
    public MainWindow()
    {
        AvaloniaXamlLoader.Load(this);
        Title = $"VRCM v{Assembly.GetEntryAssembly()?.GetName().Version?.ToString() ?? "unknown"}";
    }
}