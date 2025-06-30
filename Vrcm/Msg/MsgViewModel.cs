using System;
using System.Reactive;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Styling;
using ReactiveUI;
using Vrcm.Msg.Enum;
using Vrcm.Services;
using Vrcm.Services.Base;
using Vrcm.ViewModels.Base;

namespace Vrcm.Msg;

public class MsgViewModel : ReactiveObject, IDialogViewModel<MsgButtonResultEnum?>
{
    private readonly ConfigService _configService = null!;
    private readonly MsgButtonEnum _msgButton = MsgButtonEnum.Ok;
    private string _buttonCenterText = null!;
    private bool _buttonCenterVisible;
    private string _buttonLeftText = null!;

    private bool _buttonLeftVisible;
    private string _buttonRightText = null!;
    private bool _buttonRightVisible;
    private ThemeVariant _theme = null!;

    public MsgViewModel()
    {
        ContentTitle = "Test";
        ContentMessage = "Test Message Test Message Test Message Test Message";

        ButtonLeftVisible = true;
        ButtonLeftText = "Yes";
        ButtonCenterVisible = true;
        ButtonCenterText = "No";
        ButtonRightVisible = true;
        ButtonRightText = "Cancel";

        HasIcon = true;
        Icon = (Bitmap?)Application.Current!.FindResource("MsgSuccess");
    }

    public MsgViewModel(MsgParams msgParams)
    {
        _configService = VrcmServiceLocator.Get<ConfigService>();
        Theme = (ThemeVariant)(PlatformThemeVariant)(_configService.Config.Main.Theme is 0 or 1 ? _configService.Config.Main.Theme : 0);
        ContentTitle = msgParams.Title;
        ContentMessage = msgParams.Message;
        _msgButton = msgParams.Buttons;
        StartupLocation = msgParams.StartupLocation;

        switch (_msgButton)
        {
            case MsgButtonEnum.Ok:
                ButtonLeftVisible = true;
                ButtonLeftText = "Ok";
                ButtonLeftClick = ReactiveCommand.Create(ButtonLeft);
                ButtonCenterVisible = false;
                ButtonRightVisible = false;
                break;
            case MsgButtonEnum.YesNo:
                ButtonLeftVisible = true;
                ButtonLeftText = "Yes";
                ButtonLeftClick = ReactiveCommand.Create(ButtonLeft);
                ButtonCenterVisible = true;
                ButtonCenterText = "No";
                ButtonCenterClick = ReactiveCommand.Create(ButtonCenter);
                ButtonRightVisible = false;
                break;
            case MsgButtonEnum.OkCancel:
                ButtonLeftVisible = true;
                ButtonLeftText = "Ok";
                ButtonLeftClick = ReactiveCommand.Create(ButtonLeft);
                ButtonCenterVisible = false;
                ButtonRightVisible = true;
                ButtonRightText = "Cancel";
                ButtonRightClick = ReactiveCommand.Create(ButtonRight);
                break;
            case MsgButtonEnum.OkAbort:
                ButtonLeftVisible = true;
                ButtonLeftText = "Ok";
                ButtonLeftClick = ReactiveCommand.Create(ButtonLeft);
                ButtonCenterVisible = false;
                ButtonRightVisible = true;
                ButtonRightText = "Abort";
                ButtonRightClick = ReactiveCommand.Create(ButtonRight);
                break;
            case MsgButtonEnum.YesNoCancel:
                ButtonLeftVisible = true;
                ButtonLeftText = "Yes";
                ButtonLeftClick = ReactiveCommand.Create(ButtonLeft);
                ButtonCenterVisible = true;
                ButtonCenterText = "No";
                ButtonCenterClick = ReactiveCommand.Create(ButtonCenter);
                ButtonRightVisible = true;
                ButtonRightText = "Cancel";
                ButtonRightClick = ReactiveCommand.Create(ButtonRight);
                break;
            case MsgButtonEnum.YesNoAbort:
                ButtonLeftVisible = true;
                ButtonLeftText = "Yes";
                ButtonLeftClick = ReactiveCommand.Create(ButtonLeft);
                ButtonCenterVisible = true;
                ButtonCenterText = "No";
                ButtonCenterClick = ReactiveCommand.Create(ButtonCenter);
                ButtonRightVisible = true;
                ButtonRightText = "Abort";
                ButtonRightClick = ReactiveCommand.Create(ButtonRight);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(_msgButton), _msgButton, null);
        }

        HasIcon = msgParams.Icon != MsgIconEnum.None;
        switch (msgParams.Icon)
        {
            case MsgIconEnum.Error:
                Icon = (Bitmap?)Application.Current!.FindResource("MsgError");
                break;
            case MsgIconEnum.Info:
                Icon = (Bitmap?)Application.Current!.FindResource("MsgInfo");
                break;
            case MsgIconEnum.Question:
                Icon = (Bitmap?)Application.Current!.FindResource("MsgQuestion");
                break;
            case MsgIconEnum.Success:
                Icon = (Bitmap?)Application.Current!.FindResource("MsgSuccess");
                break;
            case MsgIconEnum.Warning:
                Icon = (Bitmap?)Application.Current!.FindResource("MsgWarning");
                break;
        }
    }

    public ThemeVariant Theme
    {
        get => _theme;
        set => this.RaiseAndSetIfChanged(ref _theme, value);
    }

    public string ContentTitle { get; }
    public string ContentMessage { get; }

    public bool HasIcon { get; }
    public Bitmap? Icon { get; }

    public double? MinWidth { get; }
    public double? MaxWidth { get; }
    public double Width { get; } = 420;
    public double MessageWidth => Width - (HasIcon ? 64 + 12 : 0) - (24 + 24);

    public WindowStartupLocation StartupLocation { get; }

    public bool ButtonLeftVisible
    {
        get => _buttonLeftVisible;
        set => this.RaiseAndSetIfChanged(ref _buttonLeftVisible, value);
    }

    public bool ButtonCenterVisible
    {
        get => _buttonCenterVisible;
        set => this.RaiseAndSetIfChanged(ref _buttonCenterVisible, value);
    }

    public bool ButtonRightVisible
    {
        get => _buttonRightVisible;
        set => this.RaiseAndSetIfChanged(ref _buttonRightVisible, value);
    }

    public string ButtonLeftText
    {
        get => _buttonLeftText;
        set => this.RaiseAndSetIfChanged(ref _buttonLeftText, value);
    }

    public string ButtonCenterText
    {
        get => _buttonCenterText;
        set => this.RaiseAndSetIfChanged(ref _buttonCenterText, value);
    }

    public string ButtonRightText
    {
        get => _buttonRightText;
        set => this.RaiseAndSetIfChanged(ref _buttonRightText, value);
    }

    public ReactiveCommand<Unit, Unit> ButtonLeftClick { get; } = null!;
    public ReactiveCommand<Unit, Unit> ButtonCenterClick { get; } = null!;
    public ReactiveCommand<Unit, Unit> ButtonRightClick { get; } = null!;

    public event Action<MsgButtonResultEnum?>? RequestClose;

    private void ButtonLeft()
    {
        switch (_msgButton)
        {
            case MsgButtonEnum.Ok:
            case MsgButtonEnum.OkCancel:
            case MsgButtonEnum.OkAbort:
                RequestClose?.Invoke(MsgButtonResultEnum.Ok);
                break;
            case MsgButtonEnum.YesNo:
            case MsgButtonEnum.YesNoCancel:
            case MsgButtonEnum.YesNoAbort:
                RequestClose?.Invoke(MsgButtonResultEnum.Yes);
                break;
        }
    }

    private void ButtonCenter()
    {
        switch (_msgButton)
        {
            case MsgButtonEnum.YesNo:
            case MsgButtonEnum.YesNoCancel:
            case MsgButtonEnum.YesNoAbort:
                RequestClose?.Invoke(MsgButtonResultEnum.No);
                break;
        }
    }

    private void ButtonRight()
    {
        switch (_msgButton)
        {
            case MsgButtonEnum.OkCancel:
            case MsgButtonEnum.YesNoCancel:
                RequestClose?.Invoke(MsgButtonResultEnum.Cancel);
                break;
            case MsgButtonEnum.OkAbort:
            case MsgButtonEnum.YesNoAbort:
                RequestClose?.Invoke(MsgButtonResultEnum.Abort);
                break;
        }
    }
}