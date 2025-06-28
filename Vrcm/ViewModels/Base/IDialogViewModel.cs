using System;

namespace Vrcm.ViewModels.Base;

public interface IDialogViewModel<out T>
{
    public event Action<T?>? RequestClose;
}