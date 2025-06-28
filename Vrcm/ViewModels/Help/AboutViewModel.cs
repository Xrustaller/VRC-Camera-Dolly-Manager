using System.Reactive;
using Avalonia.Controls;
using Avalonia.Platform;
using Avalonia.Styling;
using ReactiveUI;
using Vrcm.Services;
using Vrcm.Services.Base;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels.Help;

public class AboutViewModel : ViewModelBase
{
    public AboutViewModel()
    {
        if (Design.IsDesignMode)
            return;

        _configService = VrcmServiceLocator.Get<ConfigService>();

        CreateButtonClick = ReactiveCommand.Create(Create);

        Theme = (ThemeVariant)(PlatformThemeVariant)(_configService.Config.Main.Theme is 0 or 1
            ? _configService.Config.Main.Theme
            : 0);

        Changelog = "123";
    }

    public ReactiveCommand<Unit, Unit> CreateButtonClick { get; } = null!;

    public ThemeVariant Theme
    {
        get => _theme;
        set => this.RaiseAndSetIfChanged(ref _theme, value);
    }

    public string Changelog
    {
        get => _changelog;
        set => this.RaiseAndSetIfChanged(ref _changelog, value);
    }

    private void Create()
    {
    }

    #region Private

    private readonly ConfigService _configService = null!;
    private ThemeVariant _theme = ThemeVariant.Default;
    private string _changelog = string.Empty;

    #endregion
}