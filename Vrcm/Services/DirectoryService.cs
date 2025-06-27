using System;
using System.IO;
using System.Runtime.InteropServices;
using Vrcm.Services.Base;

namespace Vrcm.Services;

[VrcmService("directory")]
public class DirectoryService : VrcmServiceBase
{
    public readonly string AppName = "VRCM";
    public string MyDocumentPath { get; private set; }
    public string LogFolderPath { get; private set; }

    public override void Init()
    {
        MyDocumentPath =
            Path.Join(
                RuntimeInformation.IsOSPlatform(OSPlatform.Linux)
                    ? "Documents"
                    : Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments), AppName);
        LogFolderPath = Path.Join(MyDocumentPath, "Logs");

        if (!Directory.Exists(MyDocumentPath)) Directory.CreateDirectory(MyDocumentPath);

        if (!Directory.Exists(LogFolderPath)) Directory.CreateDirectory(LogFolderPath);
    }
}