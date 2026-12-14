using System.ComponentModel;
using System.Windows;

namespace GalaSoft.MvvmLight;

/// <summary>
/// Совместимая реализация ViewModelBase из MvvmLight для старого WPF-кода.
/// </summary>
public abstract class ViewModelBase : ObservableObject, ICleanup
{
    private static bool? _isInDesignMode;

    public static bool IsInDesignModeStatic
    {
        get
        {
            _isInDesignMode ??= DesignerProperties.GetIsInDesignMode(new DependencyObject());
            return _isInDesignMode.Value;
        }
    }

    public bool IsInDesignMode => IsInDesignModeStatic;

    public virtual string DisplayName { get; protected set; }

    public virtual void Cleanup()
    {
    }
}
