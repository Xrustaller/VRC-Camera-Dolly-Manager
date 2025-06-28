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

public class EditNamePresetViewModel : ViewModelBase
{
    public EditNamePresetViewModel()
    {
    }

    public EditNamePresetViewModel(MainWindowViewModel mainWindowViewModel)
    {
        _mainWindowViewModel = mainWindowViewModel;
        _configService = VrcmServiceLocator.Get<ConfigService>();
        
        SaveButtonClick = ReactiveCommand.Create(Save);
        
        Theme = (ThemeVariant)(PlatformThemeVariant)(_configService.Config.Main.Theme is 0 or 1
            ? _configService.Config.Main.Theme
            : 0);
    }

    public ReactiveCommand<Unit, Unit> SaveButtonClick { get; } = null!;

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

    private void Save()
    {
        
    }

    #region Private

    private readonly MainWindowViewModel _mainWindowViewModel = null!;
    private readonly ConfigService _configService = null!;
    private ThemeVariant _theme = ThemeVariant.Default;
    private string _presetName = null!;

    #endregion
}