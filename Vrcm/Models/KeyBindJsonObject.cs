using System;
using System.Collections.Generic;

namespace Vrcm.Models;

[Serializable]
public class KeyBindJsonObject(string key, List<string> modifiers)
{
    public static KeyBindJsonObject Empty = new();

    public KeyBindJsonObject() : this(string.Empty, [])
    {
    }

    public KeyBindJsonObject(string key) : this(key, [])
    {
    }

    public List<string> Modifiers { get; set; } = modifiers;
    public string Key { get; set; } = key;

    public override string ToString()
    {
        return Modifiers.Count > 0 ? $"{string.Join("+", Modifiers)}+{Key}" : Key;
    }
}