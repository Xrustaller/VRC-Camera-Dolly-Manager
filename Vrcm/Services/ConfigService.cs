using System.IO;
using Vrcm.Models;
using Vrcm.Services.Base;
using Vrcm.Utility;

namespace Vrcm.Services;

[VrcmService("config")]
public class ConfigService : VrcmServiceBase
{
    private JsonConfigurationProvider<SettingsJsonObject> _settings = null!;

    public SettingsJsonObject Config
    {
        get
        {
            lock (_settings)
            {
                return _settings.Configuration;
            }
        }
        set
        {
            lock (_settings)
            {
                _settings.Configuration = value;
            }
        }
    }

    public override void Init()
    {
        DirectoryAndFilesService directoryAndFilesService = VrcmServiceLocator.Get<DirectoryAndFilesService>();
        _settings = new JsonConfigurationProvider<SettingsJsonObject>(Path.Join(directoryAndFilesService.MyDocumentPath,
            "config.json"));
    }

    public void Save()
    {
        lock (_settings)
        {
            _settings.SaveConfig();
        }
    }
}