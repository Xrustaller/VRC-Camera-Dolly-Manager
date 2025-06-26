using System.Windows.Input;
using Avalonia.Controls;
using Vrcm.Services;
using Vrcm.Services.Base;
using Vrcm.Utility;
using Vrcm.ViewModels.Base;
using Vrcm.WindowServices;

namespace Vrcm.ViewModels;

public class AppViewModel : ViewModelBase
{
    
    #region Private

    private readonly IWindowService _windowService;
    
    private readonly ConfigService _configService;

    #endregion
    
    public ICommand TrayClick { get; }
    public ICommand CloseButton { get; }

    public AppViewModel(){}
    public AppViewModel(WindowService windowService)
    {
        _windowService = windowService;
        _configService = VrcmServiceLocator.Get<ConfigService>();
        TrayClick = new DelegateCommand(OpenMainWindow);
        CloseButton = new DelegateCommand(Close);
    }

    private void OpenMainWindow(object obj)
    {
        
    }

    private void Close(object obj)
    {
        _windowService.CloseActiveWindow();
    }
}