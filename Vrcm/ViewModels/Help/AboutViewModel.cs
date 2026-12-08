using Avalonia.Controls;
using Avalonia.Platform;
using Avalonia.Styling;
using Vrcm.Services;
using Vrcm.Services.Base;
using Vrcm.Utility;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels.Help;

public class AboutViewModel : ViewModelBase
{
    public AboutViewModel()
    {
        if (Design.IsDesignMode)
            return;

        int theme = VrcmServiceLocator.Get<ConfigService>().Config.Main.Theme;
        Theme = (ThemeVariant)(PlatformThemeVariant)(theme is 0 or 1 ? theme : 0);
    }

    public ThemeVariant Theme { get; } = ThemeVariant.Default;
    public string Version => WindowManager.AppVersion;
}
