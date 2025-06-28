using Avalonia.Controls;
using Avalonia.Media;
using ReactiveUI;
using Vrcm.ViewModels.Base;

namespace Vrcm.ViewModels;

public class InfoViewModel : ViewModelBase
{
    private IBrush _color = new SolidColorBrush(Colors.Transparent);
    private string _text = "";

    public InfoViewModel()
    {
        if (Design.IsDesignMode)
            return;
    }

    public InfoViewModel(string text, IBrush color)
    {
        Text = text;
        Color = color;
    }

    public InfoViewModel(string text, string color)
    {
        Text = text;
        Color = Brush.Parse(color);
    }

    public string Text
    {
        get => _text;
        set => this.RaiseAndSetIfChanged(ref _text, value);
    }

    public IBrush Color
    {
        get => _color;
        set => this.RaiseAndSetIfChanged(ref _color, value);
    }
}