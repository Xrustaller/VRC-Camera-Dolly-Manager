using System;
using System.IO;
using Vrcm.Services;
using Vrcm.Services.Base;

namespace Vrcm.Utility;

public static class LogManager
{
    public static void ErrorLog(string log, string name = "ErrorLog")
    {
        DirectoryAndFilesService directoryAndFilesService = VrcmServiceLocator.Get<DirectoryAndFilesService>();
        StreamWriter sw = new(Path.Combine(directoryAndFilesService.LogFolderPath,
            $"{name}-{DateTime.Now:hh.mm.ss_dd-MM-yyyy}.txt"));
        sw.WriteLine(log);
        sw.Close();
    }

    public static void ErrorLog(Exception exception, string name = "ErrorLog")
    {
        DirectoryAndFilesService directoryAndFilesService = VrcmServiceLocator.Get<DirectoryAndFilesService>();
        StreamWriter sw = new(Path.Combine(directoryAndFilesService.LogFolderPath,
            $"{name}-{DateTime.Now:hh.mm.ss_dd-MM-yyyy}.txt"));
        sw.WriteLine(exception);
        sw.Close();
    }
}