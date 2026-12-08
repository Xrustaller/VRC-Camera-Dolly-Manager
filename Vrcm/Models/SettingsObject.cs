using System;
using Vrcm.Utility;

namespace Vrcm.Models;

[Serializable]
public class SettingsObject : IJsonConfiguration<SettingsObject>
{
    public MainSettingsJsonObject Main { get; set; } = new();
    public VrcOscSettingsJsonObject VrcOsc { get; set; } = new();
    public SerialServerSettingsJsonObject SerialServer { get; set; } = new();
    public OscServerSettingsJsonObject OscServer { get; set; } = new();
    public WebServerSettingsJsonObject WebServer { get; set; } = new();
}

[Serializable]
public class MainSettingsJsonObject
{
    public string UpdateJsonUrl { get; set; } = "";
    public int Theme { get; set; } = 1;
    public bool CloseToTray { get; set; }
    public bool StartInTray { get; set; }
    public bool MinimizeToTray { get; set; } = true;
}

[Serializable]
public class VrcOscSettingsJsonObject
{
    public string Ip { get; set; } = "localhost";
    public int Port { get; set; } = 9000;
}

[Serializable]
public class SerialServerSettingsJsonObject
{
    public bool Enabled { get; set; } = false;
    public string Port { get; set; } = "";
    public int BaudRate { get; set; } = 9600;
}

[Serializable]
public class OscServerSettingsJsonObject
{
    public bool Enabled { get; set; } = false;
    public string Url { get; set; } = "";
    public string Port { get; set; } = "";
}

[Serializable]
public class WebServerSettingsJsonObject
{
    public bool Enabled { get; set; } = false;
}
