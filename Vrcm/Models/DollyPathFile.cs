using System;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Vrcm.Models;

internal static class DollyPathFile
{
    private static readonly string[] OptionalNumbers =
    [
        "FocalDistance", "Aperture", "Hue", "Saturation", "Lightness",
        "LookAtMeXOffset", "LookAtMeYOffset", "Zoom", "Exposure", "Speed", "Duration"
    ];

    public static async Task SaveExportCopyAsync(string exportedPath, string destinationPath, CancellationToken cancellationToken)
    {
        string source = ResolveExportPath(exportedPath);
        string destination = Path.GetFullPath(destinationPath);
        await using FileStream input = File.OpenRead(source);
        await ValidateAsync(input, cancellationToken).ConfigureAwait(false);
        if (string.Equals(source, destination, OperatingSystem.IsWindows()
                ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))
            return;

        string temporary = Path.Combine(Path.GetDirectoryName(destination)!, $".{Guid.NewGuid():N}.tmp");
        try
        {
            input.Position = 0;
            await using (FileStream output = new(temporary, FileMode.CreateNew, FileAccess.Write))
                await input.CopyToAsync(output, cancellationToken).ConfigureAwait(false);

            cancellationToken.ThrowIfCancellationRequested();
            File.Move(temporary, destination, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporary))
                File.Delete(temporary);
        }
    }

    public static async Task<PresetCopy> PreparePresetCopyAsync(string sourcePath, string destinationPath,
        CancellationToken cancellationToken)
    {
        await using FileStream input = File.OpenRead(sourcePath);
        await ValidateAsync(input, cancellationToken).ConfigureAwait(false);

        string temporary = Path.Combine(Path.GetDirectoryName(destinationPath)!, $".{Guid.NewGuid():N}.tmp");
        try
        {
            input.Position = 0;
            await using (FileStream output = new(temporary, FileMode.CreateNew, FileAccess.Write))
                await input.CopyToAsync(output, cancellationToken).ConfigureAwait(false);

            return new PresetCopy(temporary, destinationPath);
        }
        catch
        {
            File.Delete(temporary);
            throw;
        }
    }

    internal sealed class PresetCopy(string temporary, string destination) : IDisposable
    {
        public void Commit(Action savePreset)
        {
            string backup = temporary + ".bak";
            bool hadPrevious = File.Exists(destination);
            try
            {
                if (hadPrevious)
                    File.Copy(destination, backup);
                File.Move(temporary, destination, overwrite: hadPrevious);
            }
            catch
            {
                File.Delete(backup);
                throw;
            }

            try
            {
                savePreset();
            }
            catch
            {
                if (hadPrevious)
                    File.Move(backup, destination, overwrite: true);
                else
                    File.Delete(destination);
                throw;
            }

            File.Delete(backup);
        }

        public void Dispose() => File.Delete(temporary);
    }

    private static string ResolveExportPath(string exportedPath)
    {
        string path = exportedPath;
        if (exportedPath.StartsWith("file:", StringComparison.OrdinalIgnoreCase) &&
            Uri.TryCreate(exportedPath, UriKind.Absolute, out Uri? uri) && uri.IsFile)
            path = uri.LocalPath;

        if (!Path.IsPathFullyQualified(path) ||
            !string.Equals(Path.GetExtension(path), ".json", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("VRChat did not return a local Dolly JSON path.");

        return Path.GetFullPath(path);
    }

    public static async Task ValidateAsync(Stream stream, CancellationToken cancellationToken)
    {
        using JsonDocument document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken)
            .ConfigureAwait(false);
        JsonElement frames = document.RootElement;
        if (frames.ValueKind != JsonValueKind.Array || frames.GetArrayLength() == 0)
            throw new InvalidDataException("A VRChat Dolly file must contain a non-empty array of camera keyframes.");

        int frameNumber = 0;
        foreach (JsonElement frame in frames.EnumerateArray())
        {
            frameNumber++;
            if (frame.ValueKind != JsonValueKind.Object ||
                !frame.TryGetProperty("Index", out JsonElement index) || !IsNonnegativeInteger(index) ||
                (frame.TryGetProperty("PathIndex", out JsonElement pathIndex) && !IsNonnegativeInteger(pathIndex)) ||
                !HasVector(frame, "Position") || !HasVector(frame, "Rotation") ||
                (frame.TryGetProperty("IsLocal", out JsonElement isLocal) &&
                 isLocal.ValueKind is not (JsonValueKind.True or JsonValueKind.False)))
                throw new InvalidDataException($"Camera keyframe {frameNumber} has an invalid index, position or rotation.");

            foreach (string field in OptionalNumbers)
                if (frame.TryGetProperty(field, out JsonElement value) && !IsFiniteNumber(value))
                    throw new InvalidDataException($"Camera keyframe {frameNumber} has an invalid {field} value.");
        }
    }

    private static bool HasVector(JsonElement frame, string name) =>
        frame.TryGetProperty(name, out JsonElement vector) && vector.ValueKind == JsonValueKind.Object &&
        vector.TryGetProperty("X", out JsonElement x) && IsFiniteNumber(x) &&
        vector.TryGetProperty("Y", out JsonElement y) && IsFiniteNumber(y) &&
        vector.TryGetProperty("Z", out JsonElement z) && IsFiniteNumber(z);

    private static bool IsNonnegativeInteger(JsonElement value) =>
        value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out int number) && number >= 0;

    private static bool IsFiniteNumber(JsonElement value) =>
        value.ValueKind == JsonValueKind.Number && value.TryGetDouble(out double number) && double.IsFinite(number);
}
