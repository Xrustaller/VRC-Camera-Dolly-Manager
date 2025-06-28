using System.Reactive;
using Avalonia.Controls;
using Avalonia.Platform;
using Avalonia.Styling;
using ReactiveUI;
using Vrcm.Services;
using Vrcm.Services.Base;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels.Settings;

public class MainSettingsViewModel : ViewModelBase
{
    public MainSettingsViewModel()
    {
        if (Design.IsDesignMode)
            return;

        CloseClick = ReactiveCommand.Create(Close);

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

    public ReactiveCommand<Unit, Unit> SaveClick { get; } = null!;
    public ReactiveCommand<Unit, Unit> CloseClick { get; } = null!;

    private void Close()
    {
    }

    #region Private

    private readonly ConfigService _configService = null!;

    private InfoViewModel _info = null!;
    private ThemeVariant _theme = ThemeVariant.Default;

    #endregion
}