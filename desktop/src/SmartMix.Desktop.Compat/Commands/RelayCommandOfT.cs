using System;
using System.Windows.Input;

namespace GalaSoft.MvvmLight.Command;

/// <summary>
/// Совместимая реализация типизированного RelayCommand из MvvmLight.
/// </summary>
public class RelayCommand<T> : ICommand
{
    private readonly Action<T> _execute;
    private readonly Predicate<T> _canExecute;

    public RelayCommand(Action<T> execute)
        : this(execute, null)
    {
    }

    public RelayCommand(Action<T> execute, Predicate<T> canExecute)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }

    public event EventHandler CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public bool CanExecute(object parameter)
    {
        if (_canExecute == null)
        {
            return true;
        }

        if (parameter == null && typeof(T).IsValueType)
        {
            return _canExecute(default);
        }

        return _canExecute((T)parameter);
    }

    public void Execute(object parameter)
    {
        if (parameter == null && typeof(T).IsValueType)
        {
            _execute(default);
        }
        else
        {
            _execute((T)parameter);
        }
    }

    public void RaiseCanExecuteChanged() => CommandManager.InvalidateRequerySuggested();
}
