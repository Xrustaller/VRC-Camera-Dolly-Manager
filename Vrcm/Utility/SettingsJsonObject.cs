using System;

namespace Vrcm.Utility;

[Serializable]
public class SettingsJsonObject : IJsonConfiguration<SettingsJsonObject>
{
    public MainSettingsJsonObject Main { get; set; } = new();
    public VrcOscSettingsJsonObject VrcOsc { get; set; } = new();
    public SerialSettingsJsonObject Serial { get; set; } = new();
}

[Serializable]
public class MainSettingsJsonObject
{
    public string UpdateJsonUrl { get; set; } = "";
    public int Theme { get; set; } = 1;
}

[Serializable]
public class VrcOscSettingsJsonObject
{
    public string Ip { get; set; } = "localhost";
    public int Port { get; set; } = 9000;
}

[Serializable]
public class SerialSettingsJsonObject
{
    public string Port { get; set; } = "";
    public int BaudRate { get; set; } = 9600;
}

[Serializable]
public class OscIntegrationSettingsJsonObject
{
    public string Url { get; set; } = "";
}