using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Vrcm.ViewModels.Base;

namespace Vrcm.View.File;

public partial class EditNamePresetWindow : Window
{
    public EditNamePresetWindow()
    {
        AvaloniaXamlLoader.Load(this);

        DataContextChanged += (_, _) =>
        {
            if (DataContext is IDialogViewModel<string> dialogViewModel) dialogViewModel.RequestClose += Close;
        };
    }
}