using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels;

public class DollySetViewModel : ViewModelBase
{
    public DollySetViewModel()
    {
    }

    public DollySetViewModel(MainWindowViewModel mainWindowViewModel, PresetViewModel presetViewModel)
    {
        MainWindowViewModel = mainWindowViewModel;
        PresetViewModel = presetViewModel;
    }

    #region Private

    public readonly MainWindowViewModel MainWindowViewModel;
    public readonly PresetViewModel PresetViewModel;

    #endregion
}