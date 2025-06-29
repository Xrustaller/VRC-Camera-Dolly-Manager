using System;
using System.Collections.ObjectModel;
using System.IO;
using Vrcm.Utility;

namespace Vrcm.Models;

[Serializable]
public class CameraPresetObject
{
    public CameraPresetObject()
    {
    }

    public CameraPresetObject(string name)
    {
        Id = Guid.NewGuid();
        Name = name;
        DollySets = [];
    }

    public Guid Id { get; set; } = Guid.Empty;
    public string Name { get; set; } = string.Empty;
    public ObservableCollection<DollySetObject> DollySets { get; set; } = [];

    public string FileName => Id + ".json";

    public static CameraPresetObject CreateAndSave(string directory, string name)
    {
        CameraPresetObject preset = new(name);
        preset.Save(directory);
        return preset;
    }

    public static CameraPresetObject? Load(string filename)
    {
        return JsonProvider.ReadJson<CameraPresetObject>(filename);
    }

    public void Save(string directory)
    {
        JsonProvider.WriteJson(Path.Join(directory, FileName), this);
    }

    public void Delete(string directory)
    {
        string filePath = Path.Join(directory, FileName);
        if (File.Exists(filePath)) File.Delete(filePath);
    }
}