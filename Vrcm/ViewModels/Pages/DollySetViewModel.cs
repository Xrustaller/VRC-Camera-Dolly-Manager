using Avalonia.Controls;
using Vrcm.Services;
using Vrcm.Services.Base;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels.Pages;

public class DollySetViewModel : ViewModelBase
{
    #region Private

    private readonly ConfigService _configService = null!;

    #endregion

    public DollySetViewModel()
    {
        if (Design.IsDesignMode)
            return;

        _configService = VrcmServiceLocator.Get<ConfigService>();
    }

    public bool SerialIsEnabled => _configService.Config.SerialServer.Enabled;
    public bool OscIsEnabled => _configService.Config.OscServer.Enabled;
}