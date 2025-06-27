using System.Windows.Input;
using Avalonia.Platform;
using Avalonia.Styling;
using ReactiveUI;
using Vrcm.Services;
using Vrcm.Services.Base;
using Vrcm.Services.WindowServices;
using Vrcm.Utility;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels.Settings;

public class MainSettingsViewModel : ViewModelBase
{
    public MainSettingsViewModel()
    {
    }

    public MainSettingsViewModel(IWindowService windowService)
    {
        CloseClick = new DelegateCommand(Close);

        _configService = VrcmServiceLocator.Get<ConfigService>();
        Theme = (ThemeVariant)(PlatformThemeVariant)(_configService.Config.Main.Theme is 0 or 1
            ? _configService.Config.Main.Theme
            : 0);
    }

    public InfoViewModel Info
    {
        get => _info;
        set => this.RaiseAndSetIfChanged(ref _info, value);
    }

    public ThemeVariant Theme
    {
        get => _theme;
        set => this.RaiseAndSetIfChanged(ref _theme, value);
    }

    public ICommand SaveClick { get; }
    public ICommand CloseClick { get; }

    private void Close(object obj)
    {
    }

    #region Private

    private readonly ConfigService _configService;

    private InfoViewModel _info;
    private ThemeVariant _theme = ThemeVariant.Default;

    #endregion
}