using System.IO;

namespace Vrcm.Utility;

public interface IJsonConfiguration<out T> where T : new()
{
}

public class JsonConfigurationProvider<T> where T : IJsonConfiguration<T>, new()
{
    private readonly string _name;

    public JsonConfigurationProvider(string name)
    {
        _name = name;
        if (File.Exists(_name))
        {
            T? conf = OpenConfig();
            if (conf == null)
            {
                File.Delete(_name);
                conf = new T();
                SaveConfig();
            }

            Configuration = conf;
            return;
        }

        SaveConfig();
    }

    public T Configuration { get; set; } = new();

    private T? OpenConfig()
    {
        return JsonProvider.ReadJson<T>(_name);
    }

    public void SaveConfig()
    {
        SaveConfig(Configuration);
    }

    public void SaveConfig(T config)
    {
        JsonProvider.WriteJson(_name, config);
    }
}