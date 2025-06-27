using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;

namespace Vrcm.Services.WindowServices;

public class WindowService : IWindowService
{
    public void CloseActiveWindow()
    {
        IClassicDesktopStyleApplicationLifetime lifetime =
            Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime ??
            throw new NullReferenceException("Application Lifetime is null");
        lifetime.MainWindow?.Close();
    }

    public void ShowDialog(Window dialog)
    {
        IClassicDesktopStyleApplicationLifetime lifetime =
            Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime ??
            throw new NullReferenceException("Application Lifetime is null");
        dialog.ShowDialog(lifetime.MainWindow ?? throw new NullReferenceException("Window dialog is null"));
    }
}