using Avalonia;
using Avalonia.Controls;
using Avalonia.Xaml.Interactivity;
using Vrcm.Services;
using Vrcm.Services.Base;

namespace Vrcm.Behaviors;

public sealed class CollapseCloseToTrayBehavior : Behavior<Window>
{
    protected override void OnAttached()
    {
        if (AssociatedObject != null)
        {
            AssociatedObject.Closing += OnClosing;
            AssociatedObject.PropertyChanged += OnPropertyChanged;
        }
    }

    protected override void OnDetaching()
    {
        if (AssociatedObject != null)
        {
            AssociatedObject.Closing -= OnClosing;
            AssociatedObject.PropertyChanged -= OnPropertyChanged;
        }
    }
    
    private void OnClosing(object? s, WindowClosingEventArgs e)
    {
        if (e.CloseReason != WindowCloseReason.WindowClosing || !App.TrayAvailable ||
            !VrcmServiceLocator.Get<ConfigService>().Config.Main.CloseToTray)
            return;

        e.Cancel = true;
        AssociatedObject?.Hide();
    }

    private void OnPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == Window.WindowStateProperty && e.NewValue is WindowState.Minimized && App.TrayAvailable &&
            VrcmServiceLocator.Get<ConfigService>().Config.Main.MinimizeToTray)
            AssociatedObject?.Hide();
    }
}
