using Avalonia.Controls;
using ReactiveUI;
using Vrcm.View.Pages;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels;

public class PresetViewModel : ViewModelBase
{
    #region Private

    public readonly MainWindowViewModel MainWindowViewModel;
    private UserControl _dollyContentControl;

    #endregion

    public UserControl DollyContentControl
    {
        get => _dollyContentControl;
        set => this.RaiseAndSetIfChanged(ref _dollyContentControl, value);
    }
    
    public PresetViewModel()
    {
        
    }
    
    public PresetViewModel(MainWindowViewModel mainWindowViewModel)
    {
        MainWindowViewModel = mainWindowViewModel;
        
        LoadPresetButton(this);
    }
    
    private void LoadPresetButton(object preset)
    {
        DollyContentControl = new DollySetUserControl()
        {
            DataContext = new DollySetViewModel(MainWindowViewModel, this)
        };
    }
}