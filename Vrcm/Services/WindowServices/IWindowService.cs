using Avalonia.Controls;

namespace Vrcm.Services.WindowServices;

public interface IWindowService
{
    void CloseActiveWindow();
    void ShowDialog(Window dialog);
}