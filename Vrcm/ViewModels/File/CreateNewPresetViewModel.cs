using System;
using System.ComponentModel;
using System.Reactive;
using Avalonia.Controls;
using Avalonia.Platform;
using Avalonia.Styling;
using ReactiveUI;
using Vrcm.Services;
using Vrcm.Services.Base;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels.File;

public class CreateNewPresetViewModel : ViewModelBase, IDialogViewModel<string>, IDataErrorInfo
{
    public CreateNewPresetViewModel()
    {
        if (Design.IsDesignMode)
            return;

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

    public event Action<string?>? RequestClose;

    private void Create()
    {
        if (IsValid)
        {
            RequestClose?.Invoke(PresetName);
        }
    }
    
    public string Error => null!;
    public string this[string columnName]
    {
        get
        {
            return columnName switch
            {
                nameof(PresetName) when string.IsNullOrWhiteSpace(PresetName) || PresetName.Length < 3 => "Name must be at least 3 characters",
                _ => null
            } ?? string.Empty;
        }
    }

    private bool IsValid => !string.IsNullOrWhiteSpace(PresetName) && PresetName.Length >= 3;

    #region Private

    private readonly ConfigService _configService = null!;
    private ThemeVariant _theme = ThemeVariant.Default;
    private string _presetName = null!;

    #endregion
}