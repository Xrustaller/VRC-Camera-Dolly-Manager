using System;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Vrcm.Utility;

internal sealed class JsonRecoveryReader(string text)
{
    private const int MaxDepth = 64;

    private int _position;
    private char Current => _position < text.Length ? text[_position] : '\0';

    public JsonNode? Read()
    {
        SkipWhitespace();
        if (Current is not ('{' or '['))
            throw new JsonException();

        JsonNode? value = ReadValue(0);
        SkipWhitespace();
        if (_position != text.Length)
            throw new JsonException();

        return value;
    }

    private JsonNode? ReadValue(int depth)
    {
        if (depth > MaxDepth)
            throw new JsonException();

        return Current switch
        {
            '{' => ReadObject(depth),
            '[' => ReadArray(depth),
            _ => ReadScalar()
        };
    }

    private JsonObject ReadObject(int depth)
    {
        JsonObject result = new();
        _position++;
        SkipWhitespace();

        while (!Consume('}'))
        {
            string key = TryReadString(isKey: true, out string quotedKey) ? quotedKey : ReadBareKey();
            if (!Consume(':'))
                throw new JsonException();

            if (ReadValue(depth + 1) is { } value)
                result[key] = value;
            else
                result.Remove(key);

            if (Consume('}'))
                break;
            if (!Consume(','))
                throw new JsonException();
        }

        return result;
    }

    private JsonArray ReadArray(int depth)
    {
        JsonArray result = new();
        _position++;
        SkipWhitespace();

        while (!Consume(']'))
        {
            if (ReadValue(depth + 1) is { } value)
                result.Add(value);

            if (Consume(']'))
                break;
            if (!Consume(','))
                throw new JsonException();
        }

        return result;
    }

    private string ReadBareKey()
    {
        if (Current == '"')
            _position++;

        int start = _position;
        while (char.IsLetterOrDigit(Current) || Current is '_' or '-' or '$')
            _position++;

        if (_position == start)
            throw new JsonException();

        string key = text[start.._position];
        if (Current == '"')
            _position++;
        SkipWhitespace();
        return key;
    }

    private JsonNode? ReadScalar()
    {
        if (TryReadString(isKey: false, out string quotedValue))
            return JsonValue.Create(quotedValue);

        int start = _position;
        while (_position < text.Length && Current is not (',' or '}' or ']' or '\r' or '\n'))
            _position++;

        string token = text[start.._position].Trim();
        SkipWhitespace();
        if (token.Length == 0)
            return null;

        if (token[0] == '"' || token[^1] == '"')
        {
            // Restore the missing edge quote and let JSON decode the existing escapes.
            if (token == "\"")
                return null;
            string repaired = token[0] == '"' ? token + '"' : '"' + token;
            return JsonValue.Create(JsonSerializer.Deserialize<string>(repaired));
        }

        if (token.AsSpan().IndexOfAny('"', '{', '[') >= 0)
            throw new JsonException();

        if (token is "null" or "true" or "false" || token[0] is '-' or >= '0' and <= '9')
        {
            try
            {
                return JsonNode.Parse(token);
            }
            catch (JsonException)
            {
                // A GUID, address or name can also begin with a digit.
            }
        }

        return JsonValue.Create(token);
    }

    private bool TryReadString(bool isKey, out string value)
    {
        value = string.Empty;
        if (Current != '"')
            return false;

        for (int end = _position + 1; end < text.Length; end++)
        {
            if (text[end] is '\r' or '\n')
                return false;
            if (text[end] == '\\')
            {
                end++;
                continue;
            }
            if (text[end] != '"')
                continue;

            int next = end + 1;
            while (next < text.Length && char.IsWhiteSpace(text[next]))
                next++;

            if (next == text.Length || (isKey ? text[next] != ':' : text[next] is not (',' or '}' or ']')))
                return false;

            value = JsonSerializer.Deserialize<string>(text[_position..(end + 1)])!;
            _position = next;
            return true;
        }

        return false;
    }

    private bool Consume(char character)
    {
        if (Current != character)
            return false;

        _position++;
        SkipWhitespace();
        return true;
    }

    private void SkipWhitespace()
    {
        while (char.IsWhiteSpace(Current))
            _position++;
    }
}
