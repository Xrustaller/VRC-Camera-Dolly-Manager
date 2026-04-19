using System;
using System.Reactive;
using Avalonia.Controls;
using Avalonia.Media;
using ReactiveUI;
using Vrcm.Models;
using Vrcm.Services;
using Vrcm.Services.Base;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels.Pages;

public class DollySetViewModel : ViewModelBase
{
    public DollySetViewModel()
    {
        if (Design.IsDesignMode)
            return;
    }

    public DollySetViewModel(DollySetObject dollySetObject)
    {
        _configService = VrcmServiceLocator.Get<ConfigService>();

        OpenFileDialogButton = ReactiveCommand.Create(OpenFileDialogCameraPath);
        
        Id = dollySetObject.Id;
        Enabled = dollySetObject.Enabled;
        Name = dollySetObject.Name;
        FilePath = dollySetObject.Path;
        KeyboardEnabled = dollySetObject.KeyboardEnabled;
        Key = dollySetObject.Key;
        SerialEnabled = dollySetObject.SerialEnabled;
        SerialCommand = dollySetObject.SerialCommand;
        OscEnabled = dollySetObject.OscEnabled;
        OscCommand = dollySetObject.OscCommand;
    }

    public ReactiveCommand<Unit, Unit> OpenFileDialogButton { get; } = null!;

    public bool Enabled
    {
        get => _enabled;
        set => this.RaiseAndSetIfChanged(ref _enabled, value);
    }

    public string Name
    {
        get => _name;
        set => this.RaiseAndSetIfChanged(ref _name, value);
    }

    public string FilePath
    {
        get => _filePath;
        set => this.RaiseAndSetIfChanged(ref _filePath, value);
    }

    public bool KeyboardEnabled
    {
        get => _keyboardEnabled;
        set => this.RaiseAndSetIfChanged(ref _keyboardEnabled, value);
    }

    public string Key
    {
        get => _key;
        set => this.RaiseAndSetIfChanged(ref _key, value);
    }

    public bool SerialEnabled
    {
        get => _serialEnabled;
        set => this.RaiseAndSetIfChanged(ref _serialEnabled, value);
    }
    public string SerialCommand
    {
        get => _serialCommand;
        set => this.RaiseAndSetIfChanged(ref _serialCommand, value);
    }

    public bool OscEnabled
    {
        get => _oscEnabled;
        set => this.RaiseAndSetIfChanged(ref _oscEnabled, value);
    }

    public string OscCommand
    {
        get => _oscCommand;
        set => this.RaiseAndSetIfChanged(ref _oscCommand, value);
    }

    public IBrush EnabledColor => Enabled ? Brushes.DarkGreen : Brushes.DarkRed;
    public string KeyBind => KeyboardEnabled ? Key : string.Empty;

    public bool SerialIsEnabled => _configService.Config.SerialServer.Enabled;
    public bool OscIsEnabled => _configService.Config.OscServer.Enabled;

    public DollySetObject Json => new(this);

    private void OpenFileDialogCameraPath()
    {
        
    }

    #region Private

    private readonly ConfigService _configService = null!;
    
    public readonly Guid Id = Guid.Empty;
    private bool _enabled;
    private string _name = string.Empty;
    private string _filePath = string.Empty;
    private bool _keyboardEnabled;
    private string _key = string.Empty;
    private bool _serialEnabled;
    private string _serialCommand = string.Empty;
    private bool _oscEnabled;
    private string _oscCommand = string.Empty;

    #endregion
}