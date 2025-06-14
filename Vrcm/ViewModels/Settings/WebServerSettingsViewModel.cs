using Avalonia.Controls;
using ReactiveUI;
using Vrcm.View;
using Vrcm.View.Pages;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels.Settings;

public class WebServerSettingsViewModel : ViewModelBase
{
    #region Private

    public readonly MainWindow MainWindow;

    #endregion

    public WebServerSettingsViewModel()
    {
        
    }
    
    public WebServerSettingsViewModel(MainWindow mainWindow)
    {
        MainWindow = mainWindow;
        
    }
    
}