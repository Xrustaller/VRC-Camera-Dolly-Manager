using System;
using System.Net.Http;
using System.Reactive;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using ReactiveUI;
using Vrcm.Services;
using Vrcm.Services.Base;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels.Settings;

public class OscSettingsViewModel : ViewModelBase
{
    private readonly OscCameraDollyService _oscDolly = null!;
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(250) };
    private DollyConnectionStatus? _status;
    private bool? _queriedPlayback;
    private string? _checkResult;

    public OscSettingsViewModel()
    {
        if (Design.IsDesignMode)
            return;

        _oscDolly = VrcmServiceLocator.Get<OscCameraDollyService>();

        CheckConnectionCommand = ReactiveCommand.CreateFromTask(CheckConnectionAsync,
            this.WhenAnyValue(viewModel => viewModel.CanCheckConnection));
        ReconnectCommand = ReactiveCommand.Create(Reconnect);
        _timer.Tick += (_, _) => Refresh();
        Refresh();
    }

    public InfoViewModel Info { get; } = new();
    public ReactiveCommand<Unit, Unit> CheckConnectionCommand { get; } = null!;
    public ReactiveCommand<Unit, Unit> ReconnectCommand { get; } = null!;

    public string ClientEndpoint => _status?.ClientEndpoint?.ToString() ?? "—";
    public string ListeningPort => _status?.ListeningPort?.ToString() ?? "—";
    public string LastReceived => _status is { LastReceivedAt: { } receivedAt }
        ? $"{receivedAt:HH:mm:ss} · {_status.LastMessageAddress}" : "—";
    public string DollyPlayback => (_status?.IsDollyPlaying ?? _queriedPlayback) switch
    {
        true => "Playing",
        false => "Stopped",
        null => "Unknown"
    };

    public bool CanCheckConnection => _status is { ClientEndpoint: not null, Error: null };
    public string ConnectionSummary => _status switch
    {
        { Error: not null } => "VRChat: OSC error",
        { ClientEndpoint: not null } => "VRChat: connected",
        _ => "VRChat: searching"
    };

    public string StatusDetails => $"{Info.Text}\nVRChat endpoint: {ClientEndpoint}\nLocal UDP port: {ListeningPort}\n" +
                                   $"Last OSC message: {LastReceived}\nDolly playback: {DollyPlayback}";

    public string? CheckResult
    {
        get => _checkResult;
        private set => this.RaiseAndSetIfChanged(ref _checkResult, value);
    }

    public void StartMonitoring()
    {
        Refresh();
        _timer.Start();
    }

    public void StopMonitoring() => _timer.Stop();

    private void Refresh()
    {
        DollyConnectionStatus status = _oscDolly.GetStatus();
        if (status == _status)
            return;

        if (status.Peer != _status?.Peer)
        {
            _queriedPlayback = null;
            CheckResult = null;
        }

        _status = status;
        (Info.Text, Info.Color) = status switch
        {
            { Error: { } error } => ($"OSC unavailable: {error}", Brushes.IndianRed),
            { ClientEndpoint: null } => ("Looking for VRChat. Enable OSC in VRChat.", Brushes.Gray),
            { LastReceivedAt: null } => ("VRChat connected via OSCQuery", Brushes.SeaGreen),
            _ => ("VRChat connected · Incoming OSC received", Brushes.SeaGreen)
        };

        this.RaisePropertyChanged(nameof(ClientEndpoint));
        this.RaisePropertyChanged(nameof(ListeningPort));
        this.RaisePropertyChanged(nameof(LastReceived));
        this.RaisePropertyChanged(nameof(DollyPlayback));
        this.RaisePropertyChanged(nameof(CanCheckConnection));
        this.RaisePropertyChanged(nameof(ConnectionSummary));
        this.RaisePropertyChanged(nameof(StatusDetails));
    }

    private async Task CheckConnectionAsync(CancellationToken cancellationToken)
    {
        CheckResult = "Checking VRChat OSCQuery...";
        try
        {
            var (peer, isPlaying) = await _oscDolly.CheckPlaybackAsync(cancellationToken);
            Refresh();
            if (peer != _status?.Peer)
                return;

            _queriedPlayback = isPlaying;
            this.RaisePropertyChanged(nameof(DollyPlayback));
            this.RaisePropertyChanged(nameof(StatusDetails));
            CheckResult = _status.LastReceivedAt is not null
                ? "VRChat responded over OSCQuery. Incoming OSC has also been received."
                : "VRChat responded over OSCQuery. Start or stop a Dolly in VRChat to verify incoming OSC.";
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (OperationCanceledException)
        {
            CheckResult = "VRChat did not respond to the OSCQuery check in time.";
        }
        catch (Exception exception) when (exception is HttpRequestException or JsonException or InvalidOperationException)
        {
            CheckResult = $"OSCQuery check failed: {exception.Message}";
        }
    }

    private void Reconnect()
    {
        CheckResult = null;
        _oscDolly.Reconnect();
        Refresh();
    }
}
