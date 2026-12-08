using System.IO;

namespace Vrcm.Utility;

public interface IJsonConfiguration<out T> where T : new()
{
}

public class JsonConfigurationProvider<T> where T : IJsonConfiguration<T>, new()
{
    private readonly string _name;
    private bool _preserveOriginalConfig;

    public JsonConfigurationProvider(string name)
    {
        _name = name;
        if (File.Exists(_name))
        {
            T? config = JsonProvider.ReadJson<T>(_name, out bool recovered);
            _preserveOriginalConfig = recovered || config is null;
            Configuration = config ?? new T();
            return;
        }

        SaveConfig();
    }

    public T Configuration { get; set; } = new();

    public void SaveConfig()
    {
        SaveConfig(Configuration);
    }

    public void SaveConfig(T config)
    {
        if (_preserveOriginalConfig)
        {
            File.Copy(_name, $"{_name}.{System.Guid.NewGuid():N}.bak");
            _preserveOriginalConfig = false;
        }

        JsonProvider.WriteJson(_name, config);
    }
}
