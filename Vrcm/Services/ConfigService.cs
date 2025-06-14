using System.IO;
using Vrcm.Services.Base;
using Vrcm.Utility;

namespace Vrcm.Services;

[VrcmService("config")]
public class ConfigService : IVrcmService
{
    private JsonConfigurationProvider<SettingsJsonObject> _settings = null!;
    
    public SettingsJsonObject Config
    {
        get => _settings.Configuration;
        set => _settings.Configuration = value;
    }

    public void Init() => _settings = new JsonConfigurationProvider<SettingsJsonObject>(Path.Join(Program.MyDocumentPath, "config.json"));

    public void Restart()
    {
        
    }

    public void Exit()
    {
        
    }
    
    public void Save() => _settings.SaveConfig();
}