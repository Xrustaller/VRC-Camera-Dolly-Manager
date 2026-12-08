using System;
using System.Reflection;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Vrcm.Msg;
using Vrcm.Msg.Enum;

namespace Vrcm.Utility;

public static class WindowManager
{
    public static string AppName => $"VRCM v{Assembly.GetEntryAssembly()?.GetName().Version?.ToString() ?? "unknown"}";

    public static string AppVersion { get; } =
        typeof(WindowManager).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion.Split('+', 2)[0] ??
        typeof(WindowManager).Assembly.GetName().Version?.ToString() ?? "Unknown";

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

    public static async Task ShowPopupDialogError(string title, string text, Exception exception)
    {
        await ShowPopupDialogError(title, text + "\n\n" + exception);
    }

    public static async Task<MsgButtonResultEnum> ShowPopupDialogError(string title, string text)
    {
        return await MsgManager.GetMsgStandard(title, text, MsgButtonEnum.Ok, MsgIconEnum.Error);
    }

    public static async Task<MsgButtonResultEnum> ShowPopupDialogQuestions(string title, string text)
    {
        return await MsgManager.GetMsgStandard(title, text, MsgButtonEnum.YesNo, MsgIconEnum.Question);
    }
}
