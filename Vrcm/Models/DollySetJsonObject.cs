using System;
using System.ComponentModel.DataAnnotations.Schema;
using Avalonia.Media;
using Vrcm.ViewModels;

namespace Vrcm.Models;

[Serializable]
public class DollySetJsonObject
{
    public Guid Id { get; set; } = Guid.Empty;
    public bool Enabled { get; set; } = false;
    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;

    public bool KeyboardEnabled { get; set; } = false;
    public KeyBindJsonObject Key { get; set; } = KeyBindJsonObject.Empty;

    public bool SerialEnabled { get; set; } = false;
    public string SerialCommand { get; set; } = string.Empty;
    
    public bool OscEnabled { get; set; } = false;
    public string OscCommand { get; set; } = string.Empty;

    [NotMapped] public IBrush EnabledColor => Enabled ? Brushes.DarkGreen : Brushes.DarkRed;
    [NotMapped] public string KeyBind => KeyboardEnabled ? Key.ToString() : string.Empty;
}
