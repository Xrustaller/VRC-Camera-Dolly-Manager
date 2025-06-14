using Avalonia.Controls;
using ReactiveUI;
using Vrcm.View;
using Vrcm.View.Pages;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels.Settings;

public class MainSettingsViewModel : ViewModelBase
{
    #region Private

    public readonly MainWindow MainWindow;

    #endregion

    public MainSettingsViewModel()
    {
        
    }
    
    public MainSettingsViewModel(MainWindow mainWindow)
    {
        MainWindow = mainWindow;
    }
    
}