using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using Avalonia;
using Avalonia.ReactiveUI;
using Vrcm.Services.Base;
using Vrcm.Utility;

namespace Vrcm;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        Thread.CurrentThread.Name = "Main";
        
        AppBuilder app = BuildAvaloniaApp();
        try
        {
            VrcmServiceLocator.InitAllFromAssembly(Assembly.GetExecutingAssembly());
            app.StartWithClassicDesktopLifetime(args);
        }
        catch (Exception e)
        {
            LogManager.ErrorLog(e);
        }
        finally
        {
            VrcmServiceLocator.ExitAll();
            App.Exit();
        }
    }

    private static AppBuilder BuildAvaloniaApp()
    {
        return AppBuilder.Configure<App>().UseReactiveUI().UsePlatformDetect().LogToTrace();
    }
}