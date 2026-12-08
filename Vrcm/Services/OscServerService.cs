using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reactive.Disposables;
using System.Threading.Tasks;
using MeaMod.DNS.Multicast;
using OscQueryLibrary;
using OscQueryLibrary.Models;
using OscQueryLibrary.VR;
using Vizcon.OSC;
using Vrcm.Services.Base;
using Vrcm.Utility;

namespace Vrcm.Services;

[VrcmService("osc_server")]
public class OscServerService : VrcmServiceBase
{
    private readonly object _gate = new();
    private readonly Dictionary<string, Action<OscReceivedMessage>> _receivers = new(StringComparer.Ordinal);
    private MulticastService? _multicast;
    private OscQueryHost? _host;
    private OscQueryDiscovery? _discovery;
    private UdpClient? _receiver;
    private long _listenerGeneration;
    private string? _error;

    // Consumers register their receive addresses before starting OSCQuery advertisement.
    public override void Init()
    {
    }

    internal IDisposable ReceiveAddress(string address, Action<OscReceivedMessage> receiver)
    {
        lock (_gate)
        {
            _receivers.Add(address, receiver);
            UpdateAdvertisedAddresses();
        }

        return Disposable.Create(() =>
        {
            lock (_gate)
            {
                _receivers.Remove(address);
                UpdateAdvertisedAddresses();
            }
        });
    }

    internal OscServerStatus GetStatus()
    {
        lock (_gate)
            return new OscServerStatus(GetLocalPeer(), _host?.OscPort, _error);
    }

    internal void Start()
    {
        lock (_gate)
        {
            if (_host is not null)
                return;

            _error = null;
            try
            {
                _receiver = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
                int port = ((IPEndPoint)_receiver.Client.LocalEndPoint!).Port;
                _multicast = OscQueryDiscovery.CreateMulticastService();
                _discovery = new OscQueryDiscovery(new OscQueryDiscoveryOptions
                {
                    InstanceFilter = name => name.StartsWith(VrOscQueryServer.VrcClientInstancePrefix,
                        StringComparison.OrdinalIgnoreCase),
                    HealthCheckInterval = TimeSpan.FromSeconds(5)
                }, _multicast);
                _host = new OscQueryHost(new OscQueryHostOptions
                {
                    ServiceName = "VRCM",
                    Address = IPAddress.Loopback,
                    HttpBind = IPAddress.Loopback.ToString(),
                    OscPort = (ushort)port,
                    Root = BuildAddressTree()
                }, _multicast);

                _listenerGeneration++;
                _multicast.Start();
                _host.Start();
                _discovery.Start();
                _ = ReceiveAsync(_receiver);
            }
            catch (Exception exception)
            {
                Exit();
                _error = exception.Message;
                LogManager.ErrorLog(exception, "OscServer");
            }
        }
    }

    public override void Restart()
    {
        lock (_gate)
        {
            Exit();
            Start();
        }
    }

    public override void Exit()
    {
        lock (_gate)
        {
            UdpClient? receiver = _receiver;
            _receiver = null;
            _discovery?.Dispose();
            _host?.Dispose();
            _multicast?.Dispose();
            _discovery = null;
            _host = null;
            _multicast = null;
            _error = null;
            receiver?.Dispose();
        }
    }

    public override void Dispose() => Exit();

    private async Task ReceiveAsync(UdpClient receiver)
    {
        while (true)
        {
            UdpReceiveResult result;
            try
            {
                result = await receiver.ReceiveAsync().ConfigureAwait(false);
            }
            catch (Exception exception) when (exception is SocketException or ObjectDisposedException)
            {
                lock (_gate)
                {
                    if (ReferenceEquals(_receiver, receiver))
                    {
                        _error = exception.Message;
                        LogManager.ErrorLog(exception, "OscServer");
                    }
                }

                return;
            }

            if (!IPAddress.IsLoopback(result.RemoteEndPoint.Address))
                continue;

            OscMessage? message;
            try
            {
                message = OscPacket.GetPacket(result.Buffer) as OscMessage;
            }
            catch (Exception)
            {
                continue;
            }

            if (message is null)
                continue;

            OscPeer peer;
            Action<OscReceivedMessage> handler;
            lock (_gate)
            {
                if (!ReferenceEquals(_receiver, receiver))
                    return;

                if (GetLocalPeer() is not { } current || !_receivers.TryGetValue(message.Address, out var registered))
                    continue;

                peer = current;
                handler = registered;
            }

            try
            {
                handler(new OscReceivedMessage(peer, DateTimeOffset.Now, message));
            }
            catch (Exception exception)
            {
                LogManager.ErrorLog(exception, "OscServer");
            }
        }
    }

    private OscPeer? GetLocalPeer()
    {
        var client = _discovery?.Services.Where(candidate => candidate.IsLocal).MaxBy(candidate => candidate.DiscoveredAt);
        return client is null ? null : new OscPeer(client, _listenerGeneration);
    }

    private void UpdateAdvertisedAddresses()
    {
        if (_host is not null)
            _host.Root = BuildAddressTree();
    }

    private OscQueryNode BuildAddressTree()
    {
        OscQueryNode root = new() { FullPath = "/", Access = AccessValues.NoValue };
        foreach (string address in _receivers.Keys)
        {
            OscQueryNode current = root;
            string path = "";
            foreach (string segment in address.Split('/', StringSplitOptions.RemoveEmptyEntries))
            {
                path += "/" + segment;
                current.Contents ??= new Dictionary<string, OscQueryNode>(StringComparer.Ordinal);
                if (!current.Contents.TryGetValue(segment, out OscQueryNode? child))
                {
                    child = new OscQueryNode { FullPath = path, Access = AccessValues.NoValue };
                    current.Contents.Add(segment, child);
                }

                current = child;
            }

            current.Access = AccessValues.Write;
        }

        return root;
    }
}

internal sealed record OscPeer(OscQueryServiceInfo Client, long ListenerGeneration)
{
    public IPEndPoint EndPoint => Client.OscEndPoint;
}

internal sealed record OscServerStatus(OscPeer? Peer, int? ListeningPort, string? Error);

internal sealed record OscReceivedMessage(OscPeer Peer, DateTimeOffset ReceivedAt, OscMessage Message);
