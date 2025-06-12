using System.Reflection;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Vrcm.ViewModels;
public partial class MainWindow : Window
{
    public MainWindow()
    {
        AvaloniaXamlLoader.Load(this);
        Title = $"VRC Dolly Camera Manager v{Assembly.GetEntryAssembly()?.GetName().Version?.ToString() ?? "unknown"}";
    }
}