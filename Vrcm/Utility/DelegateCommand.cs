using System;
using System.Windows.Input;

namespace Vrcm.Utility;

public class DelegateCommand(Action<object> action) : ICommand
{
    public bool CanExecute(object? parameter)
    {
        return true;
    }

    public void Execute(object? parameter)
    {
        parameter ??= new object();
        action?.Invoke(parameter);
    }

    public event EventHandler? CanExecuteChanged;
}