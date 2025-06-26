using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Windows.Input;
using Avalonia.Controls;
using Avalonia.Platform;
using Avalonia.Styling;
using Avalonia.Threading;
using ReactiveUI;
using Vrcm.Services;
using Vrcm.Services.Base;
using Vrcm.Utility;
using Vrcm.View.Pages;
using Vrcm.View.Settings;
using Vrcm.ViewModels.Base;
using Vrcm.ViewModels.Settings;
using Vrcm.WindowServices;

namespace Vrcm.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    #region Private

    private readonly IWindowService _windowService = null!;
    private readonly ConfigService _configService = null!;
    
    private string _title = "";
    private ThemeVariant _theme = ThemeVariant.Default;
    private UserControl _mainContentControl = null!;

    #endregion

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
    
    public ObservableCollection<string> SerialList { get; set; } = [];
    
    public ICommand MainSettingsButton { get; } = null!;
    public ICommand ChangeThemeSettingsButton { get; } = null!;
    public ICommand WebSettingsButton { get; } = null!;
    public ICommand SerialSettingsButton { get; } = null!;
    public ICommand OscSettingsButton { get; } = null!;
    
    
    public ICommand SavePresetButton { get; } = null!;
    public ICommand NewPresetButton { get; } = null!;
    public ICommand DeletePresetButton { get; } = null!;

    public UserControl PresetContentControl
    {
        get => _mainContentControl;
        set => this.RaiseAndSetIfChanged(ref _mainContentControl, value);
    }

    public MainWindowViewModel() { }
    public MainWindowViewModel(IWindowService windowService)
    {
        _windowService = windowService;
        _configService = VrcmServiceLocator.Get<ConfigService>();
        
        MainSettingsButton = new DelegateCommand(MainSettings);
        ChangeThemeSettingsButton = new DelegateCommand(ToggleTheme);
        WebSettingsButton = new DelegateCommand(WebSettings);
        SerialSettingsButton = new DelegateCommand(SerialSettings);
        OscSettingsButton = new DelegateCommand(OscSettings);
        
        SavePresetButton = new DelegateCommand(SavePreset);
        NewPresetButton = new DelegateCommand(NewPreset);
        DeletePresetButton = new DelegateCommand(DeletePreset);
        
        Theme = (ThemeVariant)(PlatformThemeVariant)(_configService.Config.Main.Theme is 0 or 1 ? _configService.Config.Main.Theme : 0);
        Title = $"VRCM v{Assembly.GetEntryAssembly()?.GetName().Version?.ToString() ?? "unknown"}";

        int count = 0;
        var _keyService = VrcmServiceLocator.Get<KeyBindingService>();
        _keyService.Register("Ctrl+Alt+X", () =>
        {
            count++;
            Title = $"Ctrl+Alt+X Preset {count}";
        });
        
        _keyService.Register("Ctrl+Alt+S", () =>
        {
            Dispatcher.UIThread.Post(() => {
                LoadPresetButton(this);
            });
        });
    }
    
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
    
    private void LoadPresetButton(object preset)
    {
        PresetContentControl = new PresetUserControl()
        {
            DataContext = new PresetViewModel(this)
        };
    }
    
    private async void SavePreset(object obj)
    {
        
    }
    
    private async void NewPreset(object obj)
    {
        
    }
    
    private async void DeletePreset(object obj)
    {
        
    }
}

[Serializable]
public class CameraPresetJsonObject : IJsonConfiguration<CameraPresetJsonObject>
{
    public Guid Id { get; set; } = Guid.Empty;
    public string Name { get; set; } = string.Empty;
    public List<Guid> DollySets { get; set; } = [];

    public CameraPresetJsonObject() {}
    public CameraPresetJsonObject(string name)
    {
        Id = Guid.NewGuid();
        Name = name;
        DollySets = [];
    }
}

[Serializable]
public class DollySetJsonObject : IJsonConfiguration<DollySetJsonObject>
{
    public Guid Id { get; set; } = Guid.Empty;
    public bool Enabled { get; set; } = false;
    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;

    public bool KeyboardEnabled { get; set; } = false;
    public KeyBindJsonObject Key { get; set; } = KeyBindJsonObject.Empty;

    public bool SerialEnabled { get; set; } = false;
    public string SerialCommand { get; set; } = string.Empty;
    
    public DollySetJsonObject() {}
}

[Serializable]
public class KeyBindJsonObject(string key, List<string> modifiers)
{
    public List<string> Modifiers { get; set; } = modifiers;
    public string Key { get; set; } = key;

    public static KeyBindJsonObject Empty = new();

    public KeyBindJsonObject() : this(string.Empty, [])
    {
    }
    
    public KeyBindJsonObject(string key) : this(key, [])
    {
    }
}