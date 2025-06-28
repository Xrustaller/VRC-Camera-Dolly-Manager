using System.Reactive;
using System.Windows.Input;
using ReactiveUI;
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
        TrayClick = ReactiveCommand.Create(OpenMainWindow);
        QuitButton = ReactiveCommand.Create(Quit);
    }

    public ReactiveCommand<Unit, Unit> TrayClick { get; } = null!;
    public ReactiveCommand<Unit, Unit> QuitButton { get; } = null!;

    private void OpenMainWindow()
    {
    }

    private void Quit()
    {
        _windowService.CloseActiveWindow();
    }

    #region Private

    private readonly IWindowService _windowService = null!;
    private readonly ConfigService _configService = null!;

    #endregion
}