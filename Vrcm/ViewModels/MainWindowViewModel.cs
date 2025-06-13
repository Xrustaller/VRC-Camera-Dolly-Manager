using System.Windows.Input;
using Avalonia.Controls;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    
    public ICommand Save { get; }
    public MainWindowViewModel()
    {
        
    }

    public MainWindowViewModel(Window mainWindow)
    {

    }
}