using Avalonia.Controls;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels;

public class PresetViewModel : ViewModelBase
{
    #region Private

    public readonly MainWindowViewModel MainWindowViewModel;

    #endregion

    public PresetViewModel()
    {
        
    }
    
    public PresetViewModel(MainWindowViewModel mainWindowViewModel)
    {
        MainWindowViewModel = mainWindowViewModel;
    }
}