using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Vrcm.Models;
using Vrcm.Services.Base;
using Vrcm.Utility;

namespace Vrcm.Services;

[VrcmService("dolly_playback")]
public class DollyPlaybackService : VrcmServiceBase
{
    private static readonly TimeSpan ImportDelay = TimeSpan.FromMilliseconds(250);
    private static readonly TimeSpan PlaybackTimeout = TimeSpan.FromSeconds(3);

    private readonly object _gate = new();
    private KeyBindingService _keys = null!;
    private OscCameraDollyService _oscDolly = null!;
    private OscControlService _oscControl = null!;
    private DirectoryAndFilesService _files = null!;
    private CameraPresetObject? _activePreset;
    private HashSet<DollySetObject> _enabledDollies = [];
    private Dictionary<string, DollySetObject> _oscBindings = new(StringComparer.Ordinal);
    private CancellationTokenSource? _operation;
    private DollySetObject? _operationDolly;
    private long _bindingVersion;

    public event Action<string>? StatusChanged;

    public override void Init()
    {
        _keys = VrcmServiceLocator.Get<KeyBindingService>();
        _oscDolly = VrcmServiceLocator.Get<OscCameraDollyService>();
        _files = VrcmServiceLocator.Get<DirectoryAndFilesService>();
        _oscControl = VrcmServiceLocator.Get<OscControlService>();
        _oscControl.CommandReceived += OnOscCommand;
    }

    public void ActivatePreset(CameraPresetObject? preset)
    {
        lock (_gate)
        {
            if (!ReferenceEquals(preset, _activePreset))
                CancelOperation();

            _activePreset = preset;
            UpdatePresetBindings();
        }
    }

    public void RefreshPresetBindings(CameraPresetObject preset)
    {
        lock (_gate)
        {
            if (ReferenceEquals(preset, _activePreset))
                UpdatePresetBindings();
        }
    }

    private void UpdatePresetBindings()
    {
        long version = ++_bindingVersion;
        _enabledDollies = _activePreset?.DollySets.Where(dolly => dolly.Enabled).ToHashSet() ?? [];
        if (_operationDolly is { } running && !_enabledDollies.Contains(running))
            CancelOperation();

        var shortcuts = new List<(KeyBindingService.Hotkey Key, DollySetObject Dolly)>();
        foreach (DollySetObject dolly in _enabledDollies)
            if (dolly.KeyboardEnabled && KeyBindingService.TryParse(dolly.Key, out var key))
                shortcuts.Add((key, dolly));

        // Older preset files may already contain duplicate shortcuts.
        _keys.ReplacePresetBindings(shortcuts.GroupBy(shortcut => shortcut.Key)
            .Where(group => group.Count() == 1)
            .Select(group => (group.Key, (Action)(() => _ = PlayAsync(group.Single().Dolly, version)))));

        _oscBindings = _enabledDollies.Where(dolly => dolly.OscEnabled &&
                OscControlService.IsCommandAddress(dolly.OscCommand) && dolly.OscCommand != OscControlService.StopAddress)
            .GroupBy(dolly => dolly.OscCommand, StringComparer.Ordinal)
            .Where(group => group.Count() == 1)
            .ToDictionary(group => group.Key, group => group.Single(), StringComparer.Ordinal);
    }

    private void OnOscCommand(string address)
    {
        if (address == OscControlService.StopAddress)
        {
            Stop();
            return;
        }

        DollySetObject? dolly;
        long version;
        lock (_gate)
        {
            _oscBindings.TryGetValue(address, out dolly);
            version = _bindingVersion;
        }

        if (dolly is not null)
            _ = PlayAsync(dolly, version);
    }

    private void CancelOperation()
    {
        _operation?.Cancel();
        _operation = null;
        _operationDolly = null;
    }

    public Task PlayAsync(DollySetObject dolly) => PlayAsync(dolly, null);

    private async Task PlayAsync(DollySetObject dolly, long? bindingVersion)
    {
        CameraPresetObject preset;
        CancellationTokenSource operation;
        lock (_gate)
        {
            if (_activePreset is null || !_enabledDollies.Contains(dolly) || _operation is not null ||
                (bindingVersion is { } version && version != _bindingVersion))
                return;

            preset = _activePreset;
            operation = new CancellationTokenSource();
            _operation = operation;
            _operationDolly = dolly;
        }

        string? temporaryPath = null;
        try
        {
            Report(operation, $"Loading {dolly.Name}...");
            string path = _files.ResolveDollyPath(preset.Id, dolly.Path);
            await using (FileStream file = File.OpenRead(path))
            {
                await DollyPathFile.ValidateAsync(file, operation.Token).ConfigureAwait(false);

                if (!IsAsciiPath(path))
                {
                    // OSC over UDP may replace non-ASCII characters in the import path.
                    temporaryPath = GetTemporaryImportPath();
                    file.Position = 0;
                    await using FileStream copy = new(temporaryPath, FileMode.CreateNew, FileAccess.Write);
                    await file.CopyToAsync(copy, operation.Token).ConfigureAwait(false);
                }
            }

            using OscCameraDollyService.PlaybackSession session = _oscDolly.OpenPlaybackSession();
            bool? isPlaying = session.GetStatus().IsDollyPlaying;

            if (isPlaying != false)
            {
                DateTimeOffset stopSentAt = Send(operation, session.Stop);
                if (isPlaying == true)
                    await WaitForPlaybackAsync(operation.Token, session, stopSentAt, playing: false).ConfigureAwait(false);
                else
                    await Task.Delay(ImportDelay, operation.Token).ConfigureAwait(false);
            }

            Send(operation, () => session.Import(temporaryPath ?? path));
            // The import command has no acknowledgement; allow VRChat time to load the file.
            await Task.Delay(ImportDelay, operation.Token).ConfigureAwait(false);
            DateTimeOffset playSentAt = Send(operation, session.Play);
            await WaitForPlaybackAsync(operation.Token, session, playSentAt, playing: true).ConfigureAwait(false);
            Report(operation, "VRChat reported that Dolly playback started. The imported path is unconfirmed.");
        }
        catch (OperationCanceledException) when (operation.IsCancellationRequested)
        {
        }
        catch (Exception exception) when (exception is IOException or InvalidDataException or UnauthorizedAccessException or
                                          ArgumentException or JsonException or SocketException or InvalidOperationException or TimeoutException)
        {
            Report(operation, $"Could not start Dolly: {exception.Message}");
            LogManager.ErrorLog(exception, "DollyPlayback");
        }
        finally
        {
            lock (_gate)
            {
                if (ReferenceEquals(_operation, operation))
                {
                    _operation = null;
                    _operationDolly = null;
                }
            }

            operation.Dispose();
            if (temporaryPath is not null)
            {
                try
                {
                    File.Delete(temporaryPath);
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    LogManager.ErrorLog(exception, "DollyPlayback");
                }
            }
        }
    }

    private string GetTemporaryImportPath()
    {
        string directory = Path.GetTempPath();
        if (!IsAsciiPath(directory))
            directory = _files.MyDocumentPath;
        if (!IsAsciiPath(directory))
            throw new InvalidOperationException("No local folder with an ASCII path is available for OSC import.");

        return Path.Combine(directory, $"vrcm-dolly-{Guid.NewGuid():N}.json");
    }

    private static bool IsAsciiPath(string path) => path.All(char.IsAscii);

    public void Stop()
    {
        lock (_gate)
        {
            CancelOperation();
            try
            {
                using OscCameraDollyService.PlaybackSession session = _oscDolly.OpenPlaybackSession();
                session.Stop();
                StatusChanged?.Invoke("Stop command sent to VRChat.");
            }
            catch (Exception exception) when (exception is InvalidOperationException or SocketException)
            {
                StatusChanged?.Invoke($"Could not stop Dolly: {exception.Message}");
                LogManager.ErrorLog(exception, "DollyPlayback");
            }
        }
    }

    public override void Exit()
    {
        _oscControl.CommandReceived -= OnOscCommand;
        ActivatePreset(null);
    }

    private void Report(CancellationTokenSource operation, string message)
    {
        lock (_gate)
        {
            if (ReferenceEquals(_operation, operation))
                StatusChanged?.Invoke(message);
        }
    }

    private DateTimeOffset Send(CancellationTokenSource operation, Func<DateTimeOffset> send)
    {
        lock (_gate)
        {
            operation.Token.ThrowIfCancellationRequested();
            return send();
        }
    }

    private static async Task WaitForPlaybackAsync(CancellationToken cancellation, OscCameraDollyService.PlaybackSession session,
        DateTimeOffset sentAt, bool playing)
    {
        long start = Stopwatch.GetTimestamp();
        while (Stopwatch.GetElapsedTime(start) < PlaybackTimeout)
        {
            cancellation.ThrowIfCancellationRequested();
            DollyConnectionStatus status = session.GetStatus();
            if (status.LastPlaybackAt >= sentAt && status.IsDollyPlaying == playing)
                return;

            await Task.Delay(25, cancellation).ConfigureAwait(false);
        }

        throw new TimeoutException(playing ? "VRChat did not confirm playback." : "VRChat did not confirm that playback stopped.");
    }
}
