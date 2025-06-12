using System;
using System.IO;

namespace Vrcm.Utility;

public interface IJsonConfiguration<out T> where T : new()
{
}

public class JsonConfigurationProvider<T> where T : IJsonConfiguration<T>, new()
{
    private readonly string _name;
    public T Configuration { get; set; } = new();

    public JsonConfigurationProvider(string name = "config.json")
    {
        _name = name;
        if (File.Exists(_name))
        {
            InitConfigurationProvider();
            return;
        }
        SaveConfig();
    }

    public JsonConfigurationProvider(T configuration, string name = "config.json")
    {
        _name = name;
        Configuration = configuration;
        if (File.Exists(_name))
        {
            InitConfigurationProvider();
            return;
        }
        SaveConfig();
    }

    public void InitConfigurationProvider()
    {
        T? conf = OpenConfig();
        if (conf != null)
        {
            return;
        }

        File.Delete(_name);
        Configuration = new T();
        SaveConfig();
    }

    private T? OpenConfig() => JsonProvider.ReadJson<T>(_name);
    public void SaveConfig() => SaveConfig(Configuration);
    public void SaveConfig(T config) => JsonProvider.WriteJson(_name, config);
}