using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;
using System.Windows.Input;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Styling;
using Avalonia.Threading;
using ReactiveUI;
using Vrcm.Models;
using Vrcm.Services;
using Vrcm.Services.Base;
using Vrcm.Services.WindowServices;
using Vrcm.Utility;
using Vrcm.View.Pages;
using Vrcm.View.Settings;
using Vrcm.ViewModels.Base;
using Vrcm.ViewModels.Settings;

namespace Vrcm.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    public static string AppName => $"VRCM v{Assembly.GetEntryAssembly()?.GetName().Version?.ToString() ?? "unknown"}";
    public MainWindowViewModel()
    {
    }

    public MainWindowViewModel(IWindowService windowService)
    {
        _windowService = windowService;
        _configService = VrcmServiceLocator.Get<ConfigService>();

        MainSettingsButton = new DelegateCommand(MainSettings);
        ChangeThemeSettingsButton = new DelegateCommand(ToggleTheme);
        WebSettingsButton = new DelegateCommand(WebSettings);
        SerialSettingsButton = new DelegateCommand(SerialSettings);
        OscSettingsButton = new DelegateCommand(OscSettings);

        NewPresetButton = new DelegateCommand(NewPreset);
        EditNamePresetButton = new DelegateCommand(EditNamePreset);
        DeletePresetButton = new DelegateCommand(DeletePreset);
        OpenFolderPresetInExplorerButton = new DelegateCommand(OpenFolderPresetInExplorer);
        DirectoryService directoryService = VrcmServiceLocator.Get<DirectoryService>();
        PresetOpenFolderInExplorerToolTip = "Open preset folder in Explorer" + directoryService;
        
        QuitButton = new DelegateCommand(Quit);

        Theme = (ThemeVariant)(PlatformThemeVariant)(_configService.Config.Main.Theme is 0 or 1
            ? _configService.Config.Main.Theme
            : 0);
        Title = "Select Preset - " + AppName;


        PresetList.Add(new CameraPresetJsonObject("Пресет 1"));
        PresetList.Add(new CameraPresetJsonObject("Пресет 2"));
        PresetList.Add(new CameraPresetJsonObject("Пресет 3"));

        int count = 0;
        KeyBindingService _keyService = VrcmServiceLocator.Get<KeyBindingService>();
        _keyService.Register("Ctrl+Alt+X", () =>
        {
            count++;
            Title = $"Ctrl+Alt+X Preset {count}";
        });

        _keyService.Register("Ctrl+Alt+S", () => { Dispatcher.UIThread.Post(() =>
        {
            
        }); });
    }

    private void OpenFolderPresetInExplorer(object obj)
    {
        
    }

    public string Title
    {
        get => _title;
        set => this.RaiseAndSetIfChanged(ref _title, value);
    }

    public ThemeVariant Theme
    {
        get => _theme;
        set => this.RaiseAndSetIfChanged(ref _theme, value);
    }

    public ObservableCollection<CameraPresetJsonObject> PresetList { get; set; } = [];

    public CameraPresetJsonObject? SelectedPreset
    {
        get => _selectedPreset;
        set
        {
            SelectedPresetChanged(value, _selectedPreset);
            this.RaiseAndSetIfChanged(ref _selectedPreset, value);
        }
    }

    public ICommand MainSettingsButton { get; } = null!;
    public ICommand ChangeThemeSettingsButton { get; } = null!;
    public ICommand WebSettingsButton { get; } = null!;
    public ICommand SerialSettingsButton { get; } = null!;
    public ICommand OscSettingsButton { get; } = null!;

    public ICommand NewPresetButton { get; } = null!;
    public ICommand EditNamePresetButton { get; } = null!;
    public ICommand DeletePresetButton { get; } = null!;
    public ICommand OpenFolderPresetInExplorerButton { get; } = null!;
    
    public ICommand QuitButton { get; } = null!;

    public UserControl PresetContentControl
    {
        get => _mainContentControl;
        set => this.RaiseAndSetIfChanged(ref _mainContentControl, value);
    }
    
    public string PresetOpenFolderInExplorerToolTip
    {
        get => _presetOpenFolderInExplorerInExplorerToolTip;
        set => this.RaiseAndSetIfChanged(ref _presetOpenFolderInExplorerInExplorerToolTip, value);
    }


    private void SelectedPresetChanged(CameraPresetJsonObject? selectedPresetNew,
        CameraPresetJsonObject? selectedPresetOld)
    {
        //TODO Здесь нужно сохранить старый и проверить

        if (selectedPresetNew == null) return;

        Title = selectedPresetNew.Name + " - " + AppName;
        
        PresetContentControl = new PresetUserControl
        {
            DataContext = new PresetViewModel(selectedPresetNew)
        };
    }

    private async void EditNamePreset(object obj)
    {
    }

    private async void NewPreset(object obj)
    {
    }

    private async void DeletePreset(object obj)
    {
    }
    
    private void Quit(object obj)
    {
        _windowService.CloseActiveWindow();
    }

    #region Private

    private readonly IWindowService _windowService = null!;
    private readonly ConfigService _configService = null!;

    private string _title = "";
    private ThemeVariant _theme = ThemeVariant.Default;
    private CameraPresetJsonObject? _selectedPreset;

    private UserControl _mainContentControl = null!;
    
    private string _presetOpenFolderInExplorerInExplorerToolTip = "Open preset folder in Explorer";

    #endregion

    #region Settings

    private async void MainSettings(object obj)
    {
        Window window = new MainSettingsWindow();
        MainSettingsViewModel viewModel = new(_windowService);
        window.DataContext = viewModel;
        _windowService.ShowDialog(window);
    }

    private async void WebSettings(object obj)
    {
        Window window = new WebServerSettingsWindow();
        WebServerSettingsViewModel viewModel = new(_windowService);
        window.DataContext = viewModel;
        _windowService.ShowDialog(window);
    }

    private async void SerialSettings(object obj)
    {
        Window window = new SerialServerSettingWindow();
        SerialSettingsViewModel viewModel = new(_windowService);
        window.DataContext = viewModel;
        _windowService.ShowDialog(window);
    }

    private async void OscSettings(object obj)
    {
        Window window = new OscServerSettingsWindow();
        OscSettingsViewModel viewModel = new(_windowService);
        window.DataContext = viewModel;
        _windowService.ShowDialog(window);
    }

    private void ToggleTheme(object obj)
    {
        Theme = Theme == ThemeVariant.Dark ? ThemeVariant.Light : ThemeVariant.Dark;
        PlatformThemeVariant platformTheme = (PlatformThemeVariant)Theme!;
        _configService.Config.Main.Theme = (int)platformTheme;
        _configService.Save();
    }

    #endregion Settings
}



