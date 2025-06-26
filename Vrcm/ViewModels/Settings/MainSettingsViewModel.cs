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
using Vrcm.ViewModels.Base;
using Vrcm.WindowServices;

namespace Vrcm.ViewModels.Settings;

public class MainSettingsViewModel : ViewModelBase
{
    #region Private
    
    private readonly ConfigService _configService;

    private InfoViewModel _info;
    private ThemeVariant _theme = ThemeVariant.Default;
    
    #endregion
    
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
    
    public ICommand SaveClick { get; }
    public ICommand CloseClick { get; }

    public MainSettingsViewModel()
    {
        
    }

    public MainSettingsViewModel(IWindowService windowService)
    {
        CloseClick = new DelegateCommand(Close);
        
        _configService = VrcmServiceLocator.Get<ConfigService>();
        Theme = (ThemeVariant)(PlatformThemeVariant)(_configService.Config.Main.Theme is 0 or 1 ? _configService.Config.Main.Theme : 0);
    }
    
    private void Close(object obj)
    {
        
    }
}