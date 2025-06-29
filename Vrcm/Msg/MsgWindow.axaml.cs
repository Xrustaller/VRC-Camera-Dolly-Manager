using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Vrcm.Msg.Enum;
using Vrcm.ViewModels.Base;

namespace Vrcm.Msg;

public partial class MsgWindow : Window
{
    public MsgWindow()
    {
        AvaloniaXamlLoader.Load(this);
        
        DataContextChanged += (_, _) =>
        {
            if (DataContext is IDialogViewModel<MsgButtonResultEnum?> dialogViewModel) dialogViewModel.RequestClose += @enum => Close(@enum);
        };
    }
}