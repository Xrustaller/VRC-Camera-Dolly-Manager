using System.Reactive;
using Avalonia.Controls;
using ReactiveUI;
using Vrcm.Services;
using Vrcm.Services.Base;
using Vrcm.Utility;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels;

public class AppViewModel : ViewModelBase
{
    #region Private

    private readonly ConfigService _configService = null!;

    #endregion

    public AppViewModel()
    {
        if (Design.IsDesignMode)
            return;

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
        WindowManager.CloseActiveWindow();
    }
}