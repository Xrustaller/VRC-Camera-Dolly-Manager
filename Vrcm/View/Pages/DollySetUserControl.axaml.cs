using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Vrcm.ViewModels.Pages;

namespace Vrcm.View.Pages;

public partial class DollySetUserControl : UserControl
{
    private Window? _window;

    public DollySetUserControl()
    {
        AvaloniaXamlLoader.Load(this);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _window = TopLevel.GetTopLevel(this) as Window;
        if (_window is not null)
            _window.Deactivated += OnWindowDeactivated;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_window is not null)
            _window.Deactivated -= OnWindowDeactivated;
        _window = null;
        CancelRecording();
        base.OnDetachedFromVisualTree(e);
    }

    private void OnRecordShortcutLostFocus(object? sender, RoutedEventArgs e) => CancelRecording();

    private void OnCameraPathsOpened(object? sender, EventArgs e)
    {
        if (DataContext is DollySetViewModel editor)
            editor.RefreshCameraPaths();
    }

    private async void OnCameraPathSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (sender is not ComboBox { SelectedItem: CameraPathChoice choice } combo ||
            DataContext is not DollySetViewModel editor ||
            ReferenceEquals(choice, editor.SelectedCameraPath))
            return;

        if (choice.Path is null)
            combo.IsDropDownOpen = false;

        await editor.SelectCameraPathAsync(choice);
        if (ReferenceEquals(editor, DataContext) && !ReferenceEquals(combo.SelectedItem, editor.SelectedCameraPath))
            combo.SetCurrentValue(ComboBox.SelectedItemProperty, editor.SelectedCameraPath);
    }

    private void OnRecordShortcutClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button)
            button.Focus();
        (DataContext as DollySetViewModel)?.ToggleShortcutRecording();
    }

    private void OnWindowDeactivated(object? sender, EventArgs e) => CancelRecording();

    private void CancelRecording() => (DataContext as DollySetViewModel)?.CancelShortcutRecording();
}
