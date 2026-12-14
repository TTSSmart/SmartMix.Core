using System;
using System.Windows;
using System.Windows.Input;
using Microsoft.Xaml.Behaviors;

namespace GalaSoft.MvvmLight.Command;

/// <summary>
/// Совместимый EventToCommand из MvvmLight, реализованный поверх Microsoft.Xaml.Behaviors.
/// </summary>
public class EventToCommand : TriggerAction<DependencyObject>
{
    public static readonly DependencyProperty CommandProperty = DependencyProperty.Register(
        nameof(Command),
        typeof(ICommand),
        typeof(EventToCommand),
        new PropertyMetadata(null, OnCommandChanged));

    public static readonly DependencyProperty CommandParameterProperty = DependencyProperty.Register(
        nameof(CommandParameter),
        typeof(object),
        typeof(EventToCommand),
        new PropertyMetadata(null));

    public static readonly DependencyProperty PassEventArgsToCommandProperty = DependencyProperty.Register(
        nameof(PassEventArgsToCommand),
        typeof(bool),
        typeof(EventToCommand),
        new PropertyMetadata(false));

    public static readonly DependencyProperty MustToggleIsEnabledProperty = DependencyProperty.Register(
        nameof(MustToggleIsEnabled),
        typeof(bool),
        typeof(EventToCommand),
        new PropertyMetadata(false));

    public ICommand Command
    {
        get => (ICommand)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    public object CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    public bool PassEventArgsToCommand
    {
        get => (bool)GetValue(PassEventArgsToCommandProperty);
        set => SetValue(PassEventArgsToCommandProperty, value);
    }

    public bool MustToggleIsEnabled
    {
        get => (bool)GetValue(MustToggleIsEnabledProperty);
        set => SetValue(MustToggleIsEnabledProperty, value);
    }

    protected override void OnAttached()
    {
        base.OnAttached();

        if (Command != null)
        {
            Command.CanExecuteChanged += OnCanExecuteChanged;
        }

        UpdateEnabledState();
    }

    protected override void OnDetaching()
    {
        if (Command != null)
        {
            Command.CanExecuteChanged -= OnCanExecuteChanged;
        }

        base.OnDetaching();
    }

    protected override void Invoke(object parameter)
    {
        var command = Command;
        if (command == null)
        {
            return;
        }

        var commandParameter = CommandParameter;
        if (commandParameter == null && PassEventArgsToCommand)
        {
            commandParameter = parameter;
        }

        if (command.CanExecute(commandParameter))
        {
            command.Execute(commandParameter);
        }
    }

    private static void OnCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var eventToCommand = (EventToCommand)d;

        if (e.OldValue is ICommand oldCommand)
        {
            oldCommand.CanExecuteChanged -= eventToCommand.OnCanExecuteChanged;
        }

        if (e.NewValue is ICommand newCommand)
        {
            newCommand.CanExecuteChanged += eventToCommand.OnCanExecuteChanged;
        }

        eventToCommand.UpdateEnabledState();
    }

    private void OnCanExecuteChanged(object sender, EventArgs e) => UpdateEnabledState();

    private void UpdateEnabledState()
    {
        if (!MustToggleIsEnabled || AssociatedObject is not UIElement element)
        {
            return;
        }

        var command = Command;
        element.IsEnabled = command != null && command.CanExecute(CommandParameter);
    }
}
