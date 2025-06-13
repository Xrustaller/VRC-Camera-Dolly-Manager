using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using Avalonia;
using Avalonia.ReactiveUI;
using Vrcm.Utility;

namespace Vrcm;

internal static class Program
{
    public static readonly string AppName = "VRCM";
    public static string MyDocumentPath = "";
    public static string LogFolderPath = "";
    
    [STAThread]
    public static void Main(string[] args)
    {
        Thread.CurrentThread.Name = "Main";
        
        MyDocumentPath = Path.Join(RuntimeInformation.IsOSPlatform(OSPlatform.Linux) ? "Documents" : Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments), AppName);
        LogFolderPath = Path.Join(MyDocumentPath, "Logs");

        if (!Directory.Exists(MyDocumentPath))
        {
            Directory.CreateDirectory(MyDocumentPath);
        }

        if (!Directory.Exists(LogFolderPath))
        {
            Directory.CreateDirectory(LogFolderPath);
        }

        AppBuilder app = BuildAvaloniaApp();

        try
        {
            app.StartWithClassicDesktopLifetime(args);
        }
        catch (Exception e)
        {
            LogManager.ErrorLog(e);
        }
        finally
        {
            App.Exit();
        }
    }

    public static AppBuilder BuildAvaloniaApp()
    {
        return AppBuilder.Configure<App>().UseReactiveUI().UsePlatformDetect().LogToTrace();
    }
}