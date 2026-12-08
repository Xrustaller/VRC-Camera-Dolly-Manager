using System;
using System.IO;
using System.Net.Sockets;
using System.Reactive;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Styling;
using ReactiveUI;
using Vrcm.Models;
using Vrcm.Services;
using Vrcm.Services.Base;
using Vrcm.Utility;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels.Settings;

public class OscServerSettingsViewModel : ViewModelBase
{
    private readonly OscControlService _server;
    private bool _enabled;
    private string _listenAddress;
    private string _port;

    public OscServerSettingsViewModel()
    {
        SettingsObject config = VrcmServiceLocator.Get<ConfigService>().Config;
        _server = VrcmServiceLocator.Get<OscControlService>();
        Theme = (ThemeVariant)(PlatformThemeVariant)(config.Main.Theme is 0 or 1 ? config.Main.Theme : 0);

        _enabled = config.OscServer.Enabled;
        _listenAddress = string.IsNullOrWhiteSpace(config.OscServer.Url)
            ? OscControlService.DefaultAddress : config.OscServer.Url;
        _port = string.IsNullOrWhiteSpace(config.OscServer.Port)
            ? OscControlService.DefaultPort.ToString() : config.OscServer.Port;
        SaveCommand = ReactiveCommand.Create(Save);
        RefreshStatus();
    }

    public ThemeVariant Theme { get; }
    public InfoViewModel Info { get; } = new();
    public ReactiveCommand<Unit, Unit> SaveCommand { get; }

    public bool Enabled
    {
        get => _enabled;
        set => this.RaiseAndSetIfChanged(ref _enabled, value);
    }

    public string ListenAddress
    {
        get => _listenAddress;
        set => this.RaiseAndSetIfChanged(ref _listenAddress, value);
    }

    public string Port
    {
        get => _port;
        set => this.RaiseAndSetIfChanged(ref _port, value);
    }

    private void Save()
    {
        var settings = new OscServerSettingsJsonObject
        {
            Enabled = Enabled,
            Url = ListenAddress.Trim(),
            Port = Port.Trim()
        };

        try
        {
            _server.ApplySettings(settings);
            RefreshStatus();
        }
        catch (ArgumentException exception)
        {
            Info.Text = exception.Message;
            Info.Color = Brushes.IndianRed;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or SocketException)
        {
            Info.Text = $"Could not apply OSC server settings: {exception.Message}";
            Info.Color = Brushes.IndianRed;
            LogManager.ErrorLog(exception, "OscControl");
        }
    }

    private void RefreshStatus()
    {
        var (endpoint, error) = _server.GetStatus();
        (Info.Text, Info.Color) = error is not null
            ? ($"OSC server unavailable: {error}", (IBrush)Brushes.IndianRed)
            : endpoint is not null ? ($"Listening on {endpoint} (UDP)", Brushes.SeaGreen)
            : ("OSC server is off.", Brushes.Gray);
    }
}
