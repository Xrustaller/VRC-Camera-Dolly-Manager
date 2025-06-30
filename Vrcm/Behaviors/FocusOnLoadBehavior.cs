using Avalonia.Controls;
using Avalonia.Xaml.Interactivity;

namespace Vrcm.Behaviors;

public class FocusOnLoadBehavior : Behavior<TextBox>
{
    protected override void OnAttached()
    {
        if (AssociatedObject != null) AssociatedObject.AttachedToVisualTree += (_, _) => AssociatedObject.Focus();
    }
}