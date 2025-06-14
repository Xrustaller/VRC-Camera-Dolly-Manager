using System.IO;
using Vrcm.Services.Base;
using Vrcm.Utility;

namespace Vrcm.Services;

[VrcmService("config")]
public class ConfigService : VrcmServiceBase
{
    private JsonConfigurationProvider<SettingsJsonObject> _settings = null!;
    
    public SettingsJsonObject Config
    {
        get => _settings.Configuration;
        set => _settings.Configuration = value;
    }

    public override void Init()
    {
        DirectoryService directoryService = VrcmServiceLocator.Get<DirectoryService>();
        _settings = new JsonConfigurationProvider<SettingsJsonObject>(Path.Join(directoryService.MyDocumentPath, "config.json"));
    }

    public void Save() => _settings.SaveConfig();
}