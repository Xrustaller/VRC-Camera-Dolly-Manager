using Avalonia.Controls;
using ReactiveUI;
using Vrcm.View;
using Vrcm.View.Pages;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels.Settings;

public class OscSettingsViewModel : ViewModelBase
{
    #region Private

    public readonly MainWindow MainWindow;

    #endregion

    public OscSettingsViewModel()
    {
        
    }
    
    public OscSettingsViewModel(MainWindow mainWindow)
    {
        MainWindow = mainWindow;
        
    }
    
}