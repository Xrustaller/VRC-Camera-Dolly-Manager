using System.Windows.Input;
using Vrcm.Services;
using Vrcm.Services.Base;
using Vrcm.Services.WindowServices;
using Vrcm.Utility;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels;

public class AppViewModel : ViewModelBase
{
    public AppViewModel()
    {
    }

    public AppViewModel(WindowService windowService)
    {
        _windowService = windowService;
        _configService = VrcmServiceLocator.Get<ConfigService>();
        TrayClick = new DelegateCommand(OpenMainWindow);
        CloseButton = new DelegateCommand(Close);
    }

    public ICommand TrayClick { get; }
    public ICommand CloseButton { get; }

    private void OpenMainWindow(object obj)
    {
    }

    private void Close(object obj)
    {
        _windowService.CloseActiveWindow();
    }

    #region Private

    private readonly IWindowService _windowService;

    private readonly ConfigService _configService;

    #endregion
}