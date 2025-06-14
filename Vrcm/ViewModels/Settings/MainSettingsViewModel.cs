using System.Windows.Input;
using Avalonia.Controls;
using ReactiveUI;
using Vrcm.Utility;
using Vrcm.View;
using Vrcm.View.Pages;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels.Settings;

public class MainSettingsViewModel : ViewModelBase
{
    #region Private

    private readonly Window _thisWindow;
    public readonly MainWindowViewModel MainWindowViewModel;

    private InfoViewModel _info;
    
    #endregion
    
    public InfoViewModel Info
    {
        get => _info;
        set => this.RaiseAndSetIfChanged(ref _info, value);
    }
    
    public ICommand SaveClick { get; }
    public ICommand CloseClick { get; }

    public MainSettingsViewModel()
    {
        
    }
    
    public MainSettingsViewModel(Window thisWindow, MainWindowViewModel mainWindowViewModel)
    {
        _thisWindow = thisWindow;
        MainWindowViewModel = mainWindowViewModel;
        
        CloseClick = new DelegateCommand(Close);
    }
    
    private void Close(object obj)
    {
        _thisWindow.Close();
    }
}