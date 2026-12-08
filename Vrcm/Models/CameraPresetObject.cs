using System;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;
using System.Text.Json.Serialization;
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
    [JsonIgnore] public string FileName => Id + ".json";
    public ObservableCollection<DollySetObject> DollySets { get; set; } = [];
    
    public static CameraPresetObject CreateAndSave(string directory, string name)
    {
        CameraPresetObject preset = new(name);
        preset.Save(directory);
        return preset;
    }

    public static CameraPresetObject? Load(string filename)
    {
        CameraPresetObject? preset = JsonProvider.ReadJson<CameraPresetObject>(filename);
        if (preset is null || preset.Id != Guid.Empty)
            return preset;

        if (!Guid.TryParse(Path.GetFileNameWithoutExtension(filename), out Guid id) || id == Guid.Empty)
            return null;

        preset.Id = id;
        return preset;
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
