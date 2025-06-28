using System.Reactive;
using System.Windows.Input;
using Avalonia.Platform;
using Avalonia.Styling;
using ReactiveUI;
using Vrcm.Services;
using Vrcm.Services.Base;
using Vrcm.Utility;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels.File;

public class CreateNewPresetViewModel : ViewModelBase
{
    public CreateNewPresetViewModel()
    {
    }

    public CreateNewPresetViewModel(MainWindowViewModel mainWindowViewModel)
    {
        _mainWindowViewModel = mainWindowViewModel;
        _configService = VrcmServiceLocator.Get<ConfigService>();

        CreateButtonClick = ReactiveCommand.Create(Create);

        Theme = (ThemeVariant)(PlatformThemeVariant)(_configService.Config.Main.Theme is 0 or 1
            ? _configService.Config.Main.Theme
            : 0);
    }

    public ReactiveCommand<Unit, Unit> CreateButtonClick { get; } = null!;

    public ThemeVariant Theme
    {
        get => _theme;
        set => this.RaiseAndSetIfChanged(ref _theme, value);
    }

    public string PresetName
    {
        get => _presetName;
        set => this.RaiseAndSetIfChanged(ref _presetName, value);
    }

    private void Create()
    {
        
    }
    
    #region Private

    private readonly MainWindowViewModel _mainWindowViewModel = null!;
    private readonly ConfigService _configService = null!;
    private ThemeVariant _theme = ThemeVariant.Default;
    private string _presetName = null!;

    #endregion
}