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
    public static readonly string FolderName = "VRCM";
    public static readonly string MyDocumentPath = GetDocumentPath();
    public static readonly string LogFolderPath = Path.Join(GetDocumentPath(), "Logs");
    public static string GetDocumentPath() => Path.Join(RuntimeInformation.IsOSPlatform(OSPlatform.Linux) ? "Documents" : Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments), FolderName);


    [STAThread]
    public static void Main(string[] args)
    {
        Thread.CurrentThread.Name = "Main";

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