using System;
using System.Reflection;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;

namespace Vrcm.Utility;

public static class WindowManager
{
    public static string AppName => $"VRCM v{Assembly.GetEntryAssembly()?.GetName().Version?.ToString() ?? "unknown"}";

    public static void CloseActiveWindow()
    {
        IClassicDesktopStyleApplicationLifetime lifetime =
            Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime ??
            throw new NullReferenceException("Application Lifetime is null");
        lifetime.MainWindow?.Close();
    }

    public static void ShowDialog(Window dialog)
    {
        IClassicDesktopStyleApplicationLifetime lifetime =
            Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime ??
            throw new NullReferenceException("Application Lifetime is null");
        dialog.ShowDialog(lifetime.MainWindow ?? throw new NullReferenceException("Window dialog is null"));
    }

    public static async Task<TResult> ShowDialog<TResult>(Window dialog)
    {
        IClassicDesktopStyleApplicationLifetime lifetime =
            Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime ??
            throw new NullReferenceException("Application Lifetime is null");
        return await dialog.ShowDialog<TResult>(lifetime.MainWindow ?? throw new NullReferenceException("Window dialog is null"));
    }
}