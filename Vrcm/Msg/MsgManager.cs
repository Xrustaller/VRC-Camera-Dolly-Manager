using System.Threading.Tasks;
using Avalonia.Controls;
using Vrcm.Msg.Enum;
using Vrcm.Utility;

namespace Vrcm.Msg;

public static class MsgManager
{
    public static async Task<MsgButtonResultEnum> GetMsgStandard(
        string title,
        string message,
        MsgButtonEnum buttons = MsgButtonEnum.Ok,
        MsgIconEnum icon = MsgIconEnum.Info,
        WindowStartupLocation windowStartupLocation = WindowStartupLocation.CenterOwner)
    {
        return await GetMsgStandard(new MsgParams(title, message, buttons, icon, windowStartupLocation));
    }

    public static async Task<MsgButtonResultEnum> GetMsgStandard(MsgParams msgParams)
    {
        MsgViewModel viewModel = new(msgParams);
        MsgWindow view = new()
        {
            DataContext = viewModel
        };
        return await WindowManager.ShowDialog<MsgButtonResultEnum>(view);
    }
}