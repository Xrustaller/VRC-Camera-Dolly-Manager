using System;
using System.IO;
using System.Runtime.InteropServices;
using Vrcm.Models;
using Vrcm.Services.Base;
using Vrcm.Utility;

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

    public Guid CreatePreset(string name)
    {
        CameraPresetJsonObject preset = new(name);
        string path = Path.Join(PresetsFolderPath, preset.Id.ToString());
        if (!Directory.Exists(path)) Directory.CreateDirectory(path);
        SavePreset(preset);
        return preset.Id;
    }

    public void SavePreset(CameraPresetJsonObject preset)
    {
        string filePath = Path.Join(PresetsFolderPath, preset.Id + ".json");
        JsonProvider.WriteJson(filePath, preset);
    }

    public void DeletePreset(Guid id)
    {
        string filePath = Path.Join(PresetsFolderPath, id + ".json");
        if (File.Exists(filePath)) File.Delete(filePath);
    }
}