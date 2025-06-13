using System;

namespace Vrcm.Utility;

[Serializable]
public class Settings : IJsonConfiguration<Settings>
{
    public MainSettings Main { get; set; } = new();
    public SerialSettings Serial { get; set; } = new();
    public Settings() { }
}

[Serializable]
public class MainSettings
{
    public string UpdateJsonUrl { get; set; } = "";
    public int Theme { get; set; } = 1;
    
    public MainSettings() { }
}

[Serializable]
public class SerialSettings
{
    public string Port { get; set; } = "";
    public int BaudRate { get; set; } = 9600;
    public SerialSettings() { }
}

[Serializable]
public class OscIntegrationSettings
{
    public string Url { get; set; } = "";
    
    public OscIntegrationSettings() { }
}