using System;
using System.IO;
using System.Runtime.InteropServices;
using Vrcm.Services.Base;

namespace Vrcm.Services;

[VrcmService("directory")]
public class DirectoryAndFilesService : VrcmServiceBase
{
    private const string AppName = "VRCM";
    public string MyDocumentPath { get; private set; } = null!;
    public string LogFolderPath { get; private set; } = null!;
    public string PresetsFolderPath { get; private set; } = null!;

    public string[] Presets => Directory.GetFiles(PresetsFolderPath, "*.json");

    public override void Init()
    {
        MyDocumentPath = Path.Join(RuntimeInformation.IsOSPlatform(OSPlatform.Linux)
            ? "Documents"
            : Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments), AppName);
        LogFolderPath = Path.Join(MyDocumentPath, "Logs");
        PresetsFolderPath = Path.Join(MyDocumentPath, "Presets");

        if (!Directory.Exists(MyDocumentPath)) Directory.CreateDirectory(MyDocumentPath);
        if (!Directory.Exists(LogFolderPath)) Directory.CreateDirectory(LogFolderPath);
        if (!Directory.Exists(PresetsFolderPath)) Directory.CreateDirectory(PresetsFolderPath);
    }

    public string GetPresetFolderPath(Guid guid)
    {
        string path = Path.Join(PresetsFolderPath, guid.ToString());
        if (!Directory.Exists(path)) Directory.CreateDirectory(path);
        return Path.Join(PresetsFolderPath, guid.ToString());
    }
}