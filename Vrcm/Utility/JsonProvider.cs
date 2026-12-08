using System.IO;
using System.Text.Json;
using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Vrcm.Utility;

public static class JsonProvider
{
    public static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    private static readonly JsonSerializerOptions ReadOptions = new(JsonOptions)
    {
        Converters = { new ReadStringConverter() }
    };

    public static T? ReadJson<T>(string path) => ReadJson<T>(path, out _);

    public static T? ReadJson<T>(string path, out bool recovered)
    {
        recovered = false;
        string text = File.ReadAllText(path);
        try
        {
            JsonNode? data;
            try
            {
                using JsonDocument document = JsonDocument.Parse(text);
                data = RemoveMissingValues(document.RootElement, ref recovered);
            }
            catch (JsonException)
            {
                recovered = true;
                data = new JsonRecoveryReader(text).Read();
            }

            return data is null ? default : data.Deserialize<T>(ReadOptions);
        }
        catch (JsonException)
        {
            return default;
        }
    }

    public static void WriteJson<T>(string path, T source)
    {
        string destination = Path.GetFullPath(path);
        string temporary = Path.Combine(Path.GetDirectoryName(destination)!, $".{Guid.NewGuid():N}.tmp");
        try
        {
            using (FileStream stream = new(temporary, FileMode.CreateNew, FileAccess.Write))
                JsonSerializer.Serialize(stream, source, JsonOptions);

            File.Move(temporary, destination, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporary))
                File.Delete(temporary);
        }
    }

    private static JsonNode? RemoveMissingValues(JsonElement element, ref bool recovered)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Null:
                recovered = true;
                return null;
            case JsonValueKind.Object:
                JsonObject result = new();
                foreach (JsonProperty property in element.EnumerateObject())
                {
                    if (RemoveMissingValues(property.Value, ref recovered) is { } value)
                        result[property.Name] = value;
                    else
                        result.Remove(property.Name);
                }

                return result;
            case JsonValueKind.Array:
                JsonArray items = new();
                foreach (JsonElement item in element.EnumerateArray())
                    if (RemoveMissingValues(item, ref recovered) is { } value)
                        items.Add(value);

                return items;
            default:
                return JsonValue.Create(element.Clone());
        }
    }

    private sealed class ReadStringConverter : JsonConverter<string>
    {
        public override string? Read(ref Utf8JsonReader reader, System.Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
                return reader.GetString();

            if (reader.TokenType is JsonTokenType.Number or JsonTokenType.True or JsonTokenType.False)
            {
                using JsonDocument document = JsonDocument.ParseValue(ref reader);
                return document.RootElement.GetRawText();
            }

            throw new JsonException();
        }

        public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value);
        }
    }
}
