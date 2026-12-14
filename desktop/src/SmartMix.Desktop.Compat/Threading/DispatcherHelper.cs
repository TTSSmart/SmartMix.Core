using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace GalaSoft.MvvmLight.Threading;

/// <summary>
/// Совместимый DispatcherHelper из MvvmLight.
/// </summary>
public static class DispatcherHelper
{
    private static Dispatcher _uiDispatcher;

    public static Dispatcher UIDispatcher
    {
        get
        {
            if (_uiDispatcher != null)
            {
                return _uiDispatcher;
            }

            _uiDispatcher = Application.Current?.Dispatcher ?? Dispatcher.CurrentDispatcher;
            return _uiDispatcher;
        }
    }

    public static void Initialize()
    {
        _uiDispatcher = Application.Current?.Dispatcher ?? Dispatcher.CurrentDispatcher;
    }

    public static void Reset() => _uiDispatcher = null;

    public static void CheckBeginInvokeOnUI(Action action)
    {
        if (action == null)
        {
            return;
        }

        var dispatcher = UIDispatcher;
        if (dispatcher.CheckAccess())
        {
            action();
        }
        else
        {
            dispatcher.BeginInvoke(action);
        }
    }

    public static Task RunAsync(Action action)
    {
        var dispatcher = UIDispatcher;
        if (dispatcher.CheckAccess())
        {
            action();
            return Task.CompletedTask;
        }

        return dispatcher.InvokeAsync(action).Task;
    }
}
