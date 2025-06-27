using System;
using System.Collections.Generic;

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
    public List<Guid> DollySets { get; set; } = [];
}