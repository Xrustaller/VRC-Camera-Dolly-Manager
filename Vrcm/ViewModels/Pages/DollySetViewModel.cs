using Avalonia.Controls;
using Vrcm.Services;
using Vrcm.Services.Base;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels.Pages;

public class DollySetViewModel : ViewModelBase
{
    public DollySetViewModel()
    {
        if (Design.IsDesignMode)
            return;
        
        _configService = VrcmServiceLocator.Get<ConfigService>();
    }

    public bool SerialIsEnabled => _configService.Config.SerialServer.Enabled;
    public bool OscIsEnabled => _configService.Config.OscServer.Enabled;

    #region Private

    private readonly ConfigService _configService = null!;

    #endregion
}