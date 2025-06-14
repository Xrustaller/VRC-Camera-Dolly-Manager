using System.Windows.Input;
using Avalonia.Controls;
using Avalonia.Platform;
using Avalonia.Styling;
using ReactiveUI;
using Vrcm.Services;
using Vrcm.Services.Base;
using Vrcm.Utility;
using Vrcm.View;
using Vrcm.View.Pages;
using Vrcm.View.Settings;
using Vrcm.ViewModels.Base;
using Vrcm.ViewModels.Settings;

namespace Vrcm.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    #region Private

    private readonly Window _mainWindow;
    private UserControl _mainContentControl;

    #endregion
    
    public ICommand MainSettingsButton { get; }
    public ICommand ChangeThemeSettingsButton { get; }
    public ICommand WebSettingsButton { get; }
    public ICommand SerialSettingsButton { get; }
    public ICommand OscSettingsButton { get; }
    
    
    public ICommand PresetSave { get; }
    public ICommand PresetDelete { get; }
    public ICommand PresetAdd { get; }
    
    public UserControl PresetContentControl
    {
        get => _mainContentControl;
        set => this.RaiseAndSetIfChanged(ref _mainContentControl, value);
    }
    
    public MainWindowViewModel()
    {
        
    }

    public MainWindowViewModel(Window mainWindow)
    {
        _mainWindow = mainWindow;
        
        LoadPresetButton(this);
        
        MainSettingsButton = new DelegateCommand(MainSettings);
        ChangeThemeSettingsButton = new DelegateCommand(ChangeThemeSettings);
        WebSettingsButton = new DelegateCommand(WebSettings);
        SerialSettingsButton = new DelegateCommand(SerialSettings);
        OscSettingsButton = new DelegateCommand(OscSettings);
    }

    public void InitTheme()
    {
        ConfigService? configService = VrcmServiceLocator.Get<ConfigService>();
        
        if (configService.Config.Main.Theme is not 1 and not 0)
        {
            configService.Config.Main.Theme = 0;
            configService.Save();
        }

        _mainWindow.RequestedThemeVariant = (ThemeVariant)(PlatformThemeVariant)configService.Config.Main.Theme;
    }
    
    #region Settings
    
    private void LoadPresetButton(object preset)
    {
        PresetContentControl = new PresetUserControl()
        {
            DataContext = new PresetViewModel(this)
        };
    }
    private async void MainSettings(object obj)
    {
        Window window = new MainSettingsWindow();
        MainSettingsViewModel viewModel = new MainSettingsViewModel();
        window.DataContext = viewModel;
        await window.ShowDialog(_mainWindow);
    }
    private async void WebSettings(object obj)
    {
        Window window = new WebServerSettingsWindow();
        WebServerSettingsViewModel viewModel = new WebServerSettingsViewModel();
        window.DataContext = viewModel;
        await window.ShowDialog(_mainWindow);
    }
    private async void SerialSettings(object obj)
    {
        Window window = new SerialServerSettingWindow();
        SerialSettingsViewModel viewModel = new SerialSettingsViewModel();
        window.DataContext = viewModel;
        await window.ShowDialog(_mainWindow);
    }
    private async void OscSettings(object obj)
    {
        Window window = new OscServerSettingsWindow();
        OscSettingsViewModel viewModel = new OscSettingsViewModel();
        window.DataContext = viewModel;
        await window.ShowDialog(_mainWindow);
    }
    private void ChangeThemeSettings(object obj)
    {
        _mainWindow.RequestedThemeVariant = _mainWindow.RequestedThemeVariant == ThemeVariant.Dark ? ThemeVariant.Light : ThemeVariant.Dark;
        ThemeVariant themeVar = _mainWindow.RequestedThemeVariant ?? ThemeVariant.Dark;
        ConfigService? configService = VrcmServiceLocator.Get<ConfigService>();
        configService.Config.Main.Theme = (int)(PlatformThemeVariant)themeVar!;
        configService.Save();
    }
    
    #endregion Settings
}