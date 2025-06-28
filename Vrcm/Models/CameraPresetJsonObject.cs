using System;
using System.Collections.Generic;
using Vrcm.Utility;

namespace Vrcm.Models;

[Serializable]
public class CameraPresetJsonObject
{
    public CameraPresetJsonObject()
    {
    }

    public CameraPresetJsonObject(string name)
    {
        Id = Guid.NewGuid();
        Name = name;
        DollySets = [];
    }

    public Guid Id { get; set; } = Guid.Empty;
    public string Name { get; set; } = string.Empty;
    public List<DollySetJsonObject> DollySets { get; set; } = [];

    public static CameraPresetJsonObject? Load(string filename)
    {
        return JsonProvider.ReadJson<CameraPresetJsonObject>(filename);
    }
}