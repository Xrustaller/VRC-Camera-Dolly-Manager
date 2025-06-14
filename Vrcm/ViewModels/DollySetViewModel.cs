using Avalonia.Controls;
using ReactiveUI;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels;

public class DollySetViewModel : ViewModelBase
{
    #region Private

    public readonly MainWindowViewModel MainWindowViewModel;
    public readonly PresetViewModel PresetViewModel;

    #endregion
    
    public DollySetViewModel()
    {
        
    }
    
    public DollySetViewModel(MainWindowViewModel mainWindowViewModel, PresetViewModel presetViewModel)
    {
        MainWindowViewModel = mainWindowViewModel;
        PresetViewModel = presetViewModel;
    }
}