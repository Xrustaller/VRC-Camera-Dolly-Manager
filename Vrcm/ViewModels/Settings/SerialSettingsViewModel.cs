using System.Collections.ObjectModel;
using System.IO.Ports;
using System.Reactive;
using System.Windows.Input;
using Avalonia.Platform;
using Avalonia.Styling;
using ReactiveUI;
using Vrcm.Services;
using Vrcm.Services.Base;
using Vrcm.Services.WindowServices;
using Vrcm.Utility;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels.Settings;

public class SerialSettingsViewModel : ViewModelBase
{
    public SerialSettingsViewModel()
    {
    }

    public SerialSettingsViewModel(IWindowService windowService)
    {
        RefreshButton = ReactiveCommand.Create(Refresh);

        _configService = VrcmServiceLocator.Get<ConfigService>();
        Theme = (ThemeVariant)(PlatformThemeVariant)(_configService.Config.Main.Theme is 0 or 1
            ? _configService.Config.Main.Theme
            : 0);
        Init();
    }

    public ObservableCollection<string> SerialList { get; set; } = [];
    public ObservableCollection<int> SerialBaudRateList { get; set; } = [];

    public ThemeVariant Theme
    {
        get => _theme;
        set => this.RaiseAndSetIfChanged(ref _theme, value);
    }

    public string SerialSelectedItem
    {
        get => _serialSelectedItem;
        set
        {
            this.RaiseAndSetIfChanged(ref _serialSelectedItem, value);
            SaveSettings();
        }
    }

    public int SerialBaudRateSelectedItem
    {
        get => _serialBaudRateSelectedItem;
        set
        {
            this.RaiseAndSetIfChanged(ref _serialBaudRateSelectedItem, value);
            SaveSettings();
        }
    }

    public ReactiveCommand<Unit, Unit> RefreshButton { get; } = null!;

    private void Init()
    {
        foreach (int baudRate in _serialBaudRateListDefault) SerialBaudRateList.Add(baudRate);
        if (!SerialBaudRateList.Contains(_configService.Config.SerialServer.BaudRate))
            SerialBaudRateList.Add(_configService.Config.SerialServer.BaudRate);
        SerialBaudRateSelectedItem = _configService.Config.SerialServer.BaudRate;
        Refresh();
    }

    private void Refresh()
    {
        SerialList.Clear();

        foreach (string item in SerialPort.GetPortNames()) SerialList.Add(item);

        if (!string.IsNullOrWhiteSpace(_configService.Config.SerialServer.Port) &&
            !SerialList.Contains(_configService.Config.SerialServer.Port))
            SerialList.Add(_configService.Config.SerialServer.Port);

        if (SerialList.Count < 1)
        {
            SerialList.Add("Not found serial port");
            SerialSelectedItem = "Not found serial port";
        }
        else if (SerialList.Contains("Not found serial port"))
        {
            SerialSelectedItem = "Not found serial port";
        }
        else
        {
            SerialSelectedItem = _configService.Config.SerialServer.Port;
        }
    }

    private void SaveSettings()
    {
        bool needSave = false;

        if (_configService.Config.SerialServer.BaudRate != SerialBaudRateSelectedItem &&
            !string.IsNullOrWhiteSpace(SerialSelectedItem) && SerialSelectedItem != "Not found serial port")
        {
            _configService.Config.SerialServer.BaudRate = SerialBaudRateSelectedItem;
            needSave = true;
        }

        if (_configService.Config.SerialServer.Port != SerialSelectedItem)
        {
            _configService.Config.SerialServer.Port = SerialSelectedItem;
            needSave = true;
        }

        if (needSave) _configService.Save();
    }

    #region Private

    private readonly int[] _serialBaudRateListDefault = [1200, 4800, 9600, 19200, 38400, 57600, 115200];

    private readonly ConfigService _configService = null!;

    private ThemeVariant _theme = ThemeVariant.Default;
    private string _serialSelectedItem = string.Empty;
    private int _serialBaudRateSelectedItem;

    #endregion
}