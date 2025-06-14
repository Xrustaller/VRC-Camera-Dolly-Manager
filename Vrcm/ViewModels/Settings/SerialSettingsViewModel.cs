using Avalonia.Controls;
using ReactiveUI;
using Vrcm.View;
using Vrcm.View.Pages;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels.Settings;

public class SerialSettingsViewModel : ViewModelBase
{
    #region Private

    public readonly MainWindow MainWindow;

    #endregion

    public SerialSettingsViewModel()
    {
        
    }
    
    public SerialSettingsViewModel(MainWindow mainWindow)
    {
        MainWindow = mainWindow;
        
    }
    
}