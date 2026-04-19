using Avalonia;
using Avalonia.Controls;
using Avalonia.Xaml.Interactivity;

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
        if (e.CloseReason == WindowCloseReason.ApplicationShutdown)
            return;

        e.Cancel = true;
        AssociatedObject?.Hide();
    }

    private void OnPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == Window.WindowStateProperty && e.NewValue is WindowState state)
        {
            if (state == WindowState.Minimized)
            {
                AssociatedObject?.Hide();
            }
        }
    }
}
