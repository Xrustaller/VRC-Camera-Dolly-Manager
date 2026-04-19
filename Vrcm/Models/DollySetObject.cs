using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Avalonia.Media;
using Vrcm.ViewModels.Pages;

namespace Vrcm.Models;

[Serializable]
public class DollySetObject
{
    public Guid Id { get; set; }
    public bool Enabled { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;

    public bool KeyboardEnabled { get; set; }
    public string Key { get; set; } = string.Empty;

    public bool SerialEnabled { get; set; }
    public string SerialCommand { get; set; } = string.Empty;

    public bool OscEnabled { get; set; }
    public string OscCommand { get; set; } = string.Empty;

    public DollySetObject(){}

    public DollySetObject(DollySetViewModel dollySetViewModel)
    {
        Id = dollySetViewModel.Id;
        Enabled = dollySetViewModel.Enabled;
        Name = dollySetViewModel.Name;
        Path = dollySetViewModel.FilePath;
        KeyboardEnabled = dollySetViewModel.KeyboardEnabled;
        Key = dollySetViewModel.Key;
        SerialEnabled = dollySetViewModel.SerialEnabled;
        SerialCommand = dollySetViewModel.SerialCommand;
        OscEnabled = dollySetViewModel.OscEnabled;
        OscCommand = dollySetViewModel.OscCommand;
    }
    
    public DollySetViewModel Model => new(this);
}