using System;
using System.IO;
using System.Linq;
using Vrcm.Services.Base;

namespace Vrcm.Services;

[VrcmService("directory")]
public class DirectoryAndFilesService : VrcmServiceBase
{
    private const string AppName = "VRCM";
    public string MyDocumentPath { get; private set; } = null!;
    public string LogFolderPath { get; private set; } = null!;
    public string PresetsFolderPath { get; private set; } = null!;
    public string CameraPathsFolderPath { get; private set; } = null!;

    public string[] Presets => Directory.GetFiles(PresetsFolderPath, "*.json");

    public override void Init()
    {
        string documents = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        if (string.IsNullOrEmpty(documents))
            documents = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Documents");

        string vrchatFolder = Path.Combine(documents, "VRChat");
        CameraPathsFolderPath = Path.Combine(vrchatFolder, "CameraPaths");
        MyDocumentPath = Path.Combine(vrchatFolder, AppName);
        LogFolderPath = Path.Join(MyDocumentPath, "Logs");
        PresetsFolderPath = Path.Join(MyDocumentPath, "Presets");

        Directory.CreateDirectory(LogFolderPath);
        Directory.CreateDirectory(PresetsFolderPath);

        string legacyBase = OperatingSystem.IsLinux()
            ? Path.GetFullPath("Documents")
            : Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments);
        if (!string.IsNullOrEmpty(legacyBase))
            ImportLegacyStorage(Path.Combine(legacyBase, AppName), MyDocumentPath);
    }

    public string GetPresetFolderPath(Guid guid)
    {
        string path = Path.Join(PresetsFolderPath, guid.ToString());
        Directory.CreateDirectory(path);
        return path;
    }

    public string ResolveDollyPath(Guid presetId, string path)
    {
        string folder = Path.GetFullPath(Path.Combine(PresetsFolderPath, presetId.ToString()));
        return Path.GetFullPath(path, folder);
    }

    public string[] GetCameraPaths()
    {
        if (!Directory.Exists(CameraPathsFolderPath))
            return [];

        return Directory.EnumerateFiles(CameraPathsFolderPath, "*.json", new EnumerationOptions
        {
            RecurseSubdirectories = true,
            AttributesToSkip = FileAttributes.ReparsePoint,
            IgnoreInaccessible = true,
            MatchCasing = MatchCasing.CaseInsensitive
        }).OrderBy(path => Path.GetRelativePath(CameraPathsFolderPath, path), StringComparer.CurrentCultureIgnoreCase)
            .ToArray();
    }

    internal static void ImportLegacyStorage(string source, string destination)
    {
        string marker = Path.Combine(destination, ".legacy-storage-imported");
        if (File.Exists(marker) || !Directory.Exists(source) ||
            string.Equals(Path.GetFullPath(source), Path.GetFullPath(destination),
                OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))
            return;

        foreach (string file in Directory.EnumerateFiles(source, "*", new EnumerationOptions
                 {
                     RecurseSubdirectories = true,
                     AttributesToSkip = FileAttributes.ReparsePoint,
                     IgnoreInaccessible = false
                 }))
        {
            string target = Path.Combine(destination, Path.GetRelativePath(source, file));
            if (File.Exists(target))
                continue;

            string folder = Path.GetDirectoryName(target)!;
            Directory.CreateDirectory(folder);
            string temporary = Path.Combine(folder, $".{Guid.NewGuid():N}.tmp");
            try
            {
                File.Copy(file, temporary);
                File.Move(temporary, target);
            }
            catch (IOException) when (File.Exists(target))
            {
            }
            finally
            {
                if (File.Exists(temporary))
                    File.Delete(temporary);
            }
        }

        File.WriteAllText(marker, "Legacy VRCM files were copied here.");
    }
}
