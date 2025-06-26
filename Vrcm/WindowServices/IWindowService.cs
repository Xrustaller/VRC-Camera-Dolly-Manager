namespace Vrcm.WindowServices;

public interface IWindowService
{
    void CloseActiveWindow();
    void ShowDialog(Avalonia.Controls.Window dialog);
}