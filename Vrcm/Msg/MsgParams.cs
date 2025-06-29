using Avalonia.Controls;
using Vrcm.Msg.Enum;

namespace Vrcm.Msg;

public class MsgParams(string title, string message, MsgButtonEnum buttons, MsgIconEnum icon, WindowStartupLocation windowStartupLocation)
{
    public string Title { get; set; } = title;
    public string Message { get; set; } = message;
    public MsgButtonEnum Buttons { get; set; } = buttons;
    public MsgIconEnum Icon { get; set; } = icon;
    public WindowStartupLocation WindowStartupLocation { get; set; } = windowStartupLocation;
}