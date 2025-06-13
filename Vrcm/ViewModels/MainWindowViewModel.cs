using System.Windows.Input;
using Avalonia.Controls;
using Avalonia.Platform;
using Avalonia.Styling;
using ReactiveUI;
using Vrcm.Utility;
using Vrcm.View.Pages;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    #region Private

    public readonly Window MainWindow;
    private UserControl _mainContentControl;

    #endregion
    
    
    public UserControl PresetContentControl
    {
        get => _mainContentControl;
        set => this.RaiseAndSetIfChanged(ref _mainContentControl, value);
    }
    
    public ICommand PresetSave { get; }
    public ICommand PresetDelete { get; }
    public ICommand PresetAdd { get; }
    
    
    
    public ICommand ChangeThemeButton { get; }
    public MainWindowViewModel()
    {
        
    }

    public MainWindowViewModel(Window mainWindow)
    {
        MainWindow = mainWindow;
        
        LoadPresetButton(this);
        
        ChangeThemeButton = new DelegateCommand(ChangeTheme);
    }

    public void InitTheme()
    {
        if (App.Settings.Configuration.Main.Theme is not 1 and not 0)
        {
            App.Settings.Configuration.Main.Theme = 0;
            App.Settings.SaveConfig();
        }

        MainWindow.RequestedThemeVariant = (ThemeVariant)(PlatformThemeVariant)App.Settings.Configuration.Main.Theme;
    }
    
    private void LoadPresetButton(object preset)
    {
        PresetContentControl = new PresetUserControl()
        {
            DataContext = new PresetViewModel(this)
        };
    }

    public void ChangeTheme(object obj)
    {
        MainWindow.RequestedThemeVariant = MainWindow.RequestedThemeVariant == ThemeVariant.Dark ? ThemeVariant.Light : ThemeVariant.Dark;
        ThemeVariant themeVar = MainWindow.RequestedThemeVariant ?? ThemeVariant.Dark;
        App.Settings.Configuration.Main.Theme = (int)(PlatformThemeVariant)themeVar!;
        App.Settings.SaveConfig();
    }
}