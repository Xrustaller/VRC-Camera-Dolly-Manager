using System;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using Vizcon.OSC;
using Vrcm.Models;
using Vrcm.Services.Base;
using Vrcm.Utility;

namespace Vrcm.Services;

[VrcmService("osc_control")]
public class OscControlService : VrcmServiceBase
{
    internal const string DefaultAddress = "127.0.0.1";
    internal const int DefaultPort = 9100;
    internal const string StopAddress = "/vrcm/stop";

    private readonly object _gate = new();
    private ConfigService _config = null!;
    private UdpClient? _listener;
    private string? _error;

    internal event Action<string>? CommandReceived;

    public override void Init()
    {
        _config = VrcmServiceLocator.Get<ConfigService>();
        Restart();
    }

    public override void Restart()
    {
        lock (_gate)
        {
            Exit();
            try
            {
                if (_config.Config.OscServer.Enabled)
                    InstallListener(Bind(ParseEndpoint(_config.Config.OscServer)));
            }
            catch (Exception exception) when (exception is ArgumentException or SocketException)
            {
                _error = exception.Message;
                LogManager.ErrorLog(exception, "OscControl");
            }
        }
    }

    internal (IPEndPoint? Endpoint, string? Error) GetStatus()
    {
        lock (_gate)
            return ((IPEndPoint?)_listener?.Client.LocalEndPoint, _error);
    }

    internal void ApplySettings(OscServerSettingsJsonObject settings)
    {
        IPEndPoint? endpoint = settings.Enabled ? ParseEndpoint(settings) : null;
        lock (_gate)
        {
            OscServerSettingsJsonObject previous = _config.Config.OscServer;
            IPEndPoint? current = (IPEndPoint?)_listener?.Client.LocalEndPoint;
            bool reuse = endpoint is not null && endpoint.Equals(current) && _error is null;
            UdpClient? replacement = null;
            bool released = false;
            try
            {
                if (endpoint is not null && !reuse)
                {
                    if (current?.Port == endpoint.Port)
                    {
                        InstallListener(null);
                        released = true;
                    }

                    replacement = Bind(endpoint);
                }

                _config.Config.OscServer = settings;
                _config.Save();

                if (!reuse)
                    InstallListener(replacement);
            }
            catch
            {
                replacement?.Dispose();
                _config.Config.OscServer = previous;
                if (released)
                {
                    try
                    {
                        InstallListener(Bind(current!));
                    }
                    catch (SocketException exception)
                    {
                        _error = exception.Message;
                        LogManager.ErrorLog(exception, "OscControl");
                    }
                }

                throw;
            }
        }
    }

    public override void Exit()
    {
        lock (_gate)
            InstallListener(null);
    }

    public override void Dispose() => Exit();

    internal static bool IsCommandAddress(string address) =>
        address.Length > 1 && address[0] == '/' && address[^1] != '/' &&
        !address.Contains("//", StringComparison.Ordinal) &&
        address.AsSpan().IndexOfAny(" *?[]{},#") < 0 &&
        !address.Any(character => char.IsControl(character) || char.IsWhiteSpace(character));

    private static IPEndPoint ParseEndpoint(OscServerSettingsJsonObject settings)
    {
        string address = string.IsNullOrWhiteSpace(settings.Url) ? DefaultAddress : settings.Url.Trim();
        if (!IPAddress.TryParse(address, out IPAddress? ip))
            throw new ArgumentException("Enter a local IP address, for example 127.0.0.1.");

        string port = string.IsNullOrWhiteSpace(settings.Port) ? DefaultPort.ToString() : settings.Port;
        if (!int.TryParse(port, out int number) || number is < 1 or > IPEndPoint.MaxPort)
            throw new ArgumentException("Enter a UDP port from 1 to 65535.");

        return new IPEndPoint(ip, number);
    }

    private static UdpClient Bind(IPEndPoint endpoint)
    {
        UdpClient listener = new(endpoint.AddressFamily);
        try
        {
            if (OperatingSystem.IsWindows())
                listener.ExclusiveAddressUse = true;

            listener.Client.Bind(endpoint);
            return listener;
        }
        catch
        {
            listener.Dispose();
            throw;
        }
    }

    private void InstallListener(UdpClient? listener)
    {
        UdpClient? old = _listener;
        _listener = listener;
        _error = null;
        old?.Dispose();
        if (listener is not null)
            _ = ReceiveAsync(listener);
    }

    private async Task ReceiveAsync(UdpClient listener)
    {
        while (true)
        {
            UdpReceiveResult packet;
            try
            {
                packet = await listener.ReceiveAsync().ConfigureAwait(false);
            }
            catch (Exception exception) when (exception is SocketException or ObjectDisposedException)
            {
                lock (_gate)
                {
                    if (ReferenceEquals(_listener, listener))
                    {
                        _error = exception.Message;
                        LogManager.ErrorLog(exception, "OscControl");
                    }
                }
                return;
            }

            OscPacket parsed;
            try
            {
                parsed = OscPacket.GetPacket(packet.Buffer);
            }
            catch (Exception)
            {
                continue;
            }

            if (parsed is OscMessage message)
                Dispatch(listener, message);
            else if (parsed is OscBundle bundle)
                foreach (OscMessage entry in bundle.Messages)
                    Dispatch(listener, entry);
        }
    }

    private void Dispatch(UdpClient listener, OscMessage message)
    {
        if (message.Arguments is not ([] or [true] or [1] or [1f] or [1d] or [1L]))
            return;

        lock (_gate)
        {
            if (!ReferenceEquals(_listener, listener))
                return;
        }

        try
        {
            CommandReceived?.Invoke(message.Address);
        }
        catch (Exception exception)
        {
            LogManager.ErrorLog(exception, "OscControl");
        }
    }
}
