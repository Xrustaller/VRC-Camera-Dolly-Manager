using System;
using System.Net;
using System.Net.Sockets;
using System.Reactive.Disposables;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using OscQueryLibrary;
using OscQueryLibrary.Models;
using Vizcon.OSC;
using Vrcm.Models;
using Vrcm.Services.Base;

namespace Vrcm.Services;

[VrcmService("osc_camera_dolly")]
public class OscCameraDollyService : VrcmServiceBase
{
    private const string PlayAddress = "/dolly/Play";
    private const string ImportAddress = "/dolly/Import";
    private const string ExportAddress = "/dolly/Export";
    private static readonly TimeSpan ExportTimeout = TimeSpan.FromSeconds(8);

    private OscServerService _oscServer = null!;
    private readonly object _gate = new();
    private readonly OscQueryHttpClient _oscQuery = new();
    private IDisposable? _subscriptions;
    private PlaybackEvent? _lastPlayback;
    private (OscPeer Peer, DateTimeOffset ReceivedAt, string Address)? _lastMessage;
    private ExportRequest? _pendingExport;

    public override void Init()
    {
        _oscServer = VrcmServiceLocator.Get<OscServerService>();
        _subscriptions = new CompositeDisposable(
            _oscServer.ReceiveAddress(PlayAddress, OnPlaybackChanged),
            _oscServer.ReceiveAddress(ExportAddress, OnDollyExported));
        _oscServer.Start();
    }

    public override void Exit()
    {
        _subscriptions?.Dispose();
        _subscriptions = null;
        lock (_gate)
        {
            _lastPlayback = null;
            _lastMessage = null;
            _pendingExport?.Completion.TrySetCanceled();
        }
    }

    public override void Dispose() => Exit();

    internal void Reconnect()
    {
        lock (_gate)
        {
            _pendingExport?.Completion.TrySetException(new InvalidOperationException("The VRChat OSC connection changed."));
            _oscServer.Restart();
        }
    }

    internal DollyConnectionStatus GetStatus()
    {
        OscServerStatus status = _oscServer.GetStatus();
        lock (_gate)
        {
            PlaybackEvent? playback = _lastPlayback?.Peer == status.Peer ? _lastPlayback : null;
            var message = _lastMessage?.Peer == status.Peer ? _lastMessage : null;
            return new DollyConnectionStatus(status.Peer, status.ListeningPort, message?.ReceivedAt, message?.Address,
                playback?.ReceivedAt, playback?.IsPlaying, status.Error);
        }
    }

    internal PlaybackSession OpenPlaybackSession() => new(this, RequireConnection(GetStatus()));

    internal async Task<(OscPeer Peer, bool? IsPlaying)> CheckPlaybackAsync(CancellationToken cancellationToken)
    {
        OscPeer peer = RequireConnection(GetStatus());
        OscQueryNode node = await _oscQuery.GetNodeAsync(peer.Client.HttpEndPoint, PlayAddress, cancellationToken)
            .ConfigureAwait(false);
        if (RequireConnection(GetStatus()) != peer)
            throw new InvalidOperationException("The VRChat OSC connection changed.");

        bool? isPlaying = node.Value is [JsonElement value] &&
                          value.ValueKind is JsonValueKind.True or JsonValueKind.False
            ? value.GetBoolean() : null;
        return (peer, isPlaying);
    }

    internal async Task SaveCurrentAsync(string destinationPath, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        OscPeer peer = RequireConnection(GetStatus());
        using PlaybackSession session = new(this, peer);
        ExportRequest? request = null;
        try
        {
            lock (_gate)
            {
                if (_pendingExport is not null)
                    throw new InvalidOperationException("A Dolly export is already in progress.");

                cancellationToken.ThrowIfCancellationRequested();
                request = new ExportRequest(peer, session.Export(),
                    new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously));
                _pendingExport = request;
            }

            string exportedPath;
            try
            {
                exportedPath = await request.Completion.Task.WaitAsync(ExportTimeout, cancellationToken).ConfigureAwait(false);
            }
            catch (TimeoutException)
            {
                session.GetStatus();
                throw new TimeoutException("VRChat did not return an exported Dolly file.");
            }

            await DollyPathFile.SaveExportCopyAsync(exportedPath, destinationPath, cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested &&
                                                  request is { Completion.Task.IsCompleted: false })
        {
            // VRChat can still reply to a canceled save. Keep its reply separate from the next request.
            _ = DrainCanceledExportAsync(request);
            request = null;
            throw;
        }
        finally
        {
            if (request is not null)
                ClearExportRequest(request);
        }
    }

    private async Task DrainCanceledExportAsync(ExportRequest request)
    {
        try
        {
            await request.Completion.Task.WaitAsync(ExportTimeout).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is TimeoutException or OperationCanceledException or InvalidOperationException)
        {
        }
        finally
        {
            ClearExportRequest(request);
        }
    }

    private void ClearExportRequest(ExportRequest request)
    {
        lock (_gate)
        {
            if (ReferenceEquals(_pendingExport, request))
                _pendingExport = null;
        }
    }

    private void OnPlaybackChanged(OscReceivedMessage received)
    {
        if (received.Message.Arguments is not [bool isPlaying])
            return;

        lock (_gate)
        {
            if (received.Peer == _oscServer.GetStatus().Peer)
            {
                _lastPlayback = new PlaybackEvent(received.Peer, received.ReceivedAt, isPlaying);
                _lastMessage = (received.Peer, received.ReceivedAt, PlayAddress);
            }
        }
    }

    private void OnDollyExported(OscReceivedMessage received)
    {
        if (received.Message.Arguments is not [string path] || string.IsNullOrWhiteSpace(path))
            return;

        lock (_gate)
        {
            if (received.Peer != _oscServer.GetStatus().Peer)
                return;

            _lastMessage = (received.Peer, received.ReceivedAt, ExportAddress);
            if (_pendingExport is { } request && request.Peer == received.Peer &&
                received.ReceivedAt >= request.SentAt)
                request.Completion.TrySetResult(path);
        }
    }

    private static OscPeer RequireConnection(DollyConnectionStatus status) =>
        status is { Peer: { } peer, Error: null }
            ? peer : throw new InvalidOperationException("Enable OSC in VRChat and wait for it to be discovered.");

    internal sealed class PlaybackSession(OscCameraDollyService service, OscPeer peer) : IDisposable
    {
        private readonly UdpClient _sender = new(peer.EndPoint.AddressFamily);

        public DateTimeOffset Stop() => Send(PlayAddress, false);

        public DateTimeOffset Import(string path) => Send(ImportAddress, path);

        public DateTimeOffset Play() => Send(PlayAddress, true);

        public DateTimeOffset Export() => Send(ExportAddress);

        public DollyConnectionStatus GetStatus()
        {
            DollyConnectionStatus status = service.GetStatus();
            if (RequireConnection(status) != peer)
                throw new InvalidOperationException("The VRChat OSC connection changed.");

            return status;
        }

        public void Dispose() => _sender.Dispose();

        private DateTimeOffset Send(string address, params object[] arguments)
        {
            GetStatus();
            DateTimeOffset sentAt = DateTimeOffset.Now;
            byte[] packet = new OscMessage(address, arguments).GetBytes();
            _sender.Send(packet, packet.Length, peer.EndPoint);
            return sentAt;
        }
    }

    private sealed record PlaybackEvent(OscPeer Peer, DateTimeOffset ReceivedAt, bool IsPlaying);
    private sealed record ExportRequest(OscPeer Peer, DateTimeOffset SentAt, TaskCompletionSource<string> Completion);
}

internal sealed record DollyConnectionStatus(
    OscPeer? Peer,
    int? ListeningPort,
    DateTimeOffset? LastReceivedAt,
    string? LastMessageAddress,
    DateTimeOffset? LastPlaybackAt,
    bool? IsDollyPlaying,
    string? Error)
{
    public IPEndPoint? ClientEndpoint => Peer?.EndPoint;
}
