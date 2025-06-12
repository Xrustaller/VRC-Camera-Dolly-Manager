using System;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Xml;

namespace Vrcm.Utility;
public static class JsonProvider
{
    public static T? ReadJson<T>(string path)
    {
        byte[] bt = File.ReadAllBytes(path);
        string str = Encoding.Default.GetString(bt);
        return JsonSerializer.Deserialize<T>(str);
    }

    public static void WriteJson<T>(string path, T source)
    {
        byte[] bt = JsonSerializer.SerializeToUtf8Bytes(source, JsonOptions);
        File.WriteAllBytes(path, bt);
    }

    public static JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
#if DEBUG
        WriteIndented = true
#endif
    };
}