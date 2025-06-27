using Avalonia.Platform;
using Avalonia.Styling;
using ReactiveUI;
using Vrcm.Services;
using Vrcm.Services.Base;
using Vrcm.Services.WindowServices;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels.Settings;

public class WebServerSettingsViewModel : ViewModelBase
{
    public WebServerSettingsViewModel()
    {
        _windowService = null!;
        _configService =  null!;
        _info = null!;
    }

    public WebServerSettingsViewModel(IWindowService windowService)
    {
        _windowService = windowService;
        _configService = VrcmServiceLocator.Get<ConfigService>();
        Theme = (ThemeVariant)(PlatformThemeVariant)(_configService.Config.Main.Theme is 0 or 1
            ? _configService.Config.Main.Theme
            : 0);
        _info = new InfoViewModel();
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

    #region Private

    private readonly IWindowService _windowService;
    private readonly ConfigService _configService;

    private InfoViewModel _info;
    private ThemeVariant _theme = ThemeVariant.Default;

    #endregion
}