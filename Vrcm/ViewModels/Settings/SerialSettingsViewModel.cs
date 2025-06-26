using System.Collections.ObjectModel;
using System.IO.Ports;
using System.Windows.Input;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Styling;
using ReactiveUI;
using Vrcm.Services;
using Vrcm.Services.Base;
using Vrcm.Utility;
using Vrcm.View;
using Vrcm.View.Pages;
using Vrcm.ViewModels.Base;
using Vrcm.WindowServices;

namespace Vrcm.ViewModels.Settings;

public class SerialSettingsViewModel : ViewModelBase
{
    #region Private

    private readonly int[] _serialBaudRateListDefault = [1200, 4800, 9600, 19200, 38400, 57600, 115200];

    private readonly ConfigService _configService;
    
    private ThemeVariant _theme = ThemeVariant.Default;
    private string _serialSelectedItem = string.Empty;
    private int _serialBaudRateSelectedItem = 0;

    #endregion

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

    public ICommand RefreshButton { get; }
    
    public SerialSettingsViewModel()
    {
        _configService = null!;
        RefreshButton = null!;
    }
    
    public SerialSettingsViewModel(IWindowService windowService)
    {
        RefreshButton = new DelegateCommand(Refresh);
        
        _configService = VrcmServiceLocator.Get<ConfigService>();
        Theme = (ThemeVariant)(PlatformThemeVariant)(_configService.Config.Main.Theme is 0 or 1 ? _configService.Config.Main.Theme : 0);

        Init();
    }

    private void Init()
    {
        foreach (int baudRate in _serialBaudRateListDefault)
        {
            SerialBaudRateList.Add(baudRate);
        }
        if (!SerialBaudRateList.Contains(_configService.Config.Serial.BaudRate))
        {
            SerialBaudRateList.Add(_configService.Config.Serial.BaudRate);
        }
        SerialBaudRateSelectedItem = _configService.Config.Serial.BaudRate;
        Refresh();
    }

    private void Refresh(object obj = null!)
    {
        SerialList.Clear();

        foreach (string item in SerialPort.GetPortNames())
        {
            SerialList.Add(item);
        }

        if (!string.IsNullOrWhiteSpace(_configService.Config.Serial.Port) && !SerialList.Contains(_configService.Config.Serial.Port))
        {
            SerialList.Add(_configService.Config.Serial.Port);
        }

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
            SerialSelectedItem = _configService.Config.Serial.Port;
        }
    }
    
    private void SaveSettings()
    {
        bool needSave = false;
        
        if (_configService.Config.Serial.BaudRate != SerialBaudRateSelectedItem && !string.IsNullOrWhiteSpace(SerialSelectedItem) && SerialSelectedItem != "Not found serial port")
        { 
            _configService.Config.Serial.BaudRate = SerialBaudRateSelectedItem;
            needSave =  true;
        }

        if (_configService.Config.Serial.Port != SerialSelectedItem)
        {
            _configService.Config.Serial.Port = SerialSelectedItem;
            needSave =  true;
        }

        if (needSave)
        {
            _configService.Save();
        }
    }
}