using System;
using System.IO;
using System.Reactive;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Styling;
using ReactiveUI;
using Vrcm.Services;
using Vrcm.Services.Base;
using Vrcm.Utility;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels.Settings;

public class MainSettingsViewModel : ViewModelBase
{
    private readonly ConfigService _configService = null!;
    private bool _closeToTray;
    private bool _startInTray;
    private bool _minimizeToTray;

    public MainSettingsViewModel()
    {
        if (Design.IsDesignMode)
            return;

        _configService = VrcmServiceLocator.Get<ConfigService>();
        var main = _configService.Config.Main;
        Theme = (ThemeVariant)(PlatformThemeVariant)(main.Theme is 0 or 1 ? main.Theme : 0);
        _closeToTray = main.CloseToTray;
        _startInTray = main.StartInTray;
        _minimizeToTray = main.MinimizeToTray;
        SaveClick = ReactiveCommand.Create(Save);
    }

    public InfoViewModel Info { get; } = new();
    public ThemeVariant Theme { get; } = ThemeVariant.Default;
    public ReactiveCommand<Unit, Unit> SaveClick { get; } = null!;

    public bool CloseToTray
    {
        get => _closeToTray;
        set => this.RaiseAndSetIfChanged(ref _closeToTray, value);
    }

    public bool StartInTray
    {
        get => _startInTray;
        set => this.RaiseAndSetIfChanged(ref _startInTray, value);
    }

    public bool MinimizeToTray
    {
        get => _minimizeToTray;
        set => this.RaiseAndSetIfChanged(ref _minimizeToTray, value);
    }

    private void Save()
    {
        var main = _configService.Config.Main;
        var previous = (main.CloseToTray, main.StartInTray, main.MinimizeToTray);
        (main.CloseToTray, main.StartInTray, main.MinimizeToTray) = (CloseToTray, StartInTray, MinimizeToTray);
        try
        {
            _configService.Save();
            Info.Text = "Settings saved.";
            Info.Color = Brushes.SeaGreen;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            (main.CloseToTray, main.StartInTray, main.MinimizeToTray) = previous;
            Info.Text = "Could not save settings.";
            Info.Color = Brushes.IndianRed;
            LogManager.ErrorLog(exception, "MainSettings");
        }
    }
}
