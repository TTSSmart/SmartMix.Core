using System;

namespace GalaSoft.MvvmLight.CommandWpf;

/// <summary>
/// WPF-вариант RelayCommand (GalaSoft.MvvmLight.CommandWpf).
/// </summary>
public class RelayCommand : Command.RelayCommand
{
    public RelayCommand(Action execute)
        : base(execute)
    {
    }

    public RelayCommand(Action execute, Func<bool> canExecute)
        : base(execute, canExecute)
    {
    }
}
