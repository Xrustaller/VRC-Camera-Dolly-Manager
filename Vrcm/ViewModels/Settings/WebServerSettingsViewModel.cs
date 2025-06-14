using System.Windows.Input;
using Avalonia.Controls;
using ReactiveUI;
using Vrcm.Utility;
using Vrcm.View;
using Vrcm.View.Pages;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels.Settings;

public class WebServerSettingsViewModel : ViewModelBase
{
    #region Private
    
    private readonly Window _thisWindow;
    public readonly MainWindowViewModel _mainWindowViewModel;
    
    private InfoViewModel _info;

    #endregion
    
    public InfoViewModel Info
    {
        get => _info;
        set => this.RaiseAndSetIfChanged(ref _info, value);
    }
    
    public ICommand SaveClick { get; }
    public ICommand CloseClick { get; }
    
    public WebServerSettingsViewModel()
    {
        
    }
    
    public WebServerSettingsViewModel(Window thisWindow, MainWindowViewModel mainWindowViewModel)
    {
        _thisWindow = thisWindow;
        _mainWindowViewModel = mainWindowViewModel;
        
        CloseClick = new DelegateCommand(Close);
    }
    
    private void Close(object obj)
    {
        _thisWindow.Close();
    }
}