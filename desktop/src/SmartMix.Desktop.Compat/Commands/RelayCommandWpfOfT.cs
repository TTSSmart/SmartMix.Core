using System;

namespace GalaSoft.MvvmLight.CommandWpf;

/// <summary>
/// WPF-вариант типизированного RelayCommand (GalaSoft.MvvmLight.CommandWpf).
/// </summary>
public class RelayCommand<T> : Command.RelayCommand<T>
{
    public RelayCommand(Action<T> execute)
        : base(execute)
    {
    }

    public RelayCommand(Action<T> execute, Func<T, bool> canExecute)
        : base(execute, canExecute == null ? null : new Predicate<T>(parameter => canExecute(parameter)))
    {
    }
}
