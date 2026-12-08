using System;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Reactive;
using Avalonia.Controls;
using Avalonia.Platform;
using Avalonia.Styling;
using ReactiveUI;
using Vrcm.Services;
using Vrcm.Services.Base;
using Vrcm.Utility;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels.Settings;

public class SerialSettingsViewModel : ViewModelBase
{
    private readonly ConfigService _configService = null!;
    private string[] _serialList = [];
    private string? _serialSelectedItem;
    private int _serialBaudRateSelectedItem;
    private string _status = "";
    private bool _refreshing;

    public SerialSettingsViewModel()
    {
        if (Design.IsDesignMode)
            return;

        _configService = VrcmServiceLocator.Get<ConfigService>();
        var config = _configService.Config;
        Theme = (ThemeVariant)(PlatformThemeVariant)(config.Main.Theme is 0 or 1 ? config.Main.Theme : 0);
        _serialBaudRateSelectedItem = config.SerialServer.BaudRate;

        int[] commonBaudRates = [1200, 4800, 9600, 19200, 38400, 57600, 115200];
        SerialBaudRateList = commonBaudRates.Append(_serialBaudRateSelectedItem).Distinct().Order().ToArray();
        RefreshButton = ReactiveCommand.Create(Refresh);
        Refresh();
    }

    public ThemeVariant Theme { get; } = ThemeVariant.Default;
    public string[] SerialList => _serialList;
    public int[] SerialBaudRateList { get; } = [];
    public string Status => _status;
    public ReactiveCommand<Unit, Unit> RefreshButton { get; } = null!;

    public string? SerialSelectedItem
    {
        get => _serialSelectedItem;
        set
        {
            if (_refreshing || value is null || _serialSelectedItem == value)
                return;

            this.RaiseAndSetIfChanged(ref _serialSelectedItem, value);
            SaveSettings();
        }
    }

    public int SerialBaudRateSelectedItem
    {
        get => _serialBaudRateSelectedItem;
        set
        {
            if (_serialBaudRateSelectedItem == value)
                return;

            this.RaiseAndSetIfChanged(ref _serialBaudRateSelectedItem, value);
            SaveSettings();
        }
    }

    private void Refresh()
    {
        string? configuredPort = _configService.Config.SerialServer.Port;
        if (string.IsNullOrWhiteSpace(configuredPort) || configuredPort == "Not found serial port")
            configuredPort = null;

        string[] ports;
        string status;
        try
        {
            ports = SerialPort.GetPortNames();
            status = configuredPort is not null && !ports.Contains(configuredPort, StringComparer.OrdinalIgnoreCase)
                ? $"Saved port {configuredPort} is unavailable. Reconnect it or select another port."
                : ports.Length == 0 ? "No COM ports detected. Connect a device and select Refresh."
                : "Port and baud rate are saved when you change them.";
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            ports = [];
            status = "Could not list COM ports. Select Refresh to try again.";
            LogManager.ErrorLog(exception, "SerialSettings");
        }

        _refreshing = true;
        try
        {
            _serialList = (configuredPort is null ? ports : ports.Append(configuredPort))
                .Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.OrdinalIgnoreCase).ToArray();
            _serialSelectedItem = _serialList.FirstOrDefault(port =>
                string.Equals(port, configuredPort, StringComparison.OrdinalIgnoreCase));
            this.RaisePropertyChanged(nameof(SerialList));
            this.RaisePropertyChanged(nameof(SerialSelectedItem));
        }
        finally
        {
            _refreshing = false;
        }
        SetStatus(status);
    }

    private void SaveSettings()
    {
        var serial = _configService.Config.SerialServer;
        var previous = (serial.Port, serial.BaudRate);
        if (_serialSelectedItem is not null)
            serial.Port = _serialSelectedItem;
        serial.BaudRate = _serialBaudRateSelectedItem;
        try
        {
            _configService.Save();
            SetStatus("Serial settings saved.");
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            (serial.Port, serial.BaudRate) = previous;
            this.RaiseAndSetIfChanged(ref _serialBaudRateSelectedItem, previous.BaudRate, nameof(SerialBaudRateSelectedItem));
            Refresh();
            SetStatus("Could not save serial settings.");
            LogManager.ErrorLog(exception, "SerialSettings");
        }
    }

    private void SetStatus(string status) => this.RaiseAndSetIfChanged(ref _status, status, nameof(Status));
}
