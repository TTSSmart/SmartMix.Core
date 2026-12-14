using System;
using System.Collections.Generic;

namespace GalaSoft.MvvmLight.Ioc;

/// <summary>
/// Минимальный совместимый IoC-контейнер MvvmLight.
/// Используется только legacy-кодом ServerConfigurator; новый код — Microsoft.Extensions.DependencyInjection.
/// </summary>
public sealed class SimpleIoc
{
    private static readonly Lazy<SimpleIoc> LazyInstance = new(() => new SimpleIoc());

    private readonly Dictionary<Type, object> _instances = new();
    private readonly Dictionary<Type, Func<object>> _factories = new();
    private readonly object _sync = new();

    public static SimpleIoc Default => LazyInstance.Value;

    public void Register<T>() where T : class, new() => Register(() => new T());

    public void Register<T>(Func<T> factory) where T : class
    {
        if (factory == null)
        {
            throw new ArgumentNullException(nameof(factory));
        }

        lock (_sync)
        {
            _factories[typeof(T)] = () => factory();
        }
    }

    public void Register<T>(T instance) where T : class
    {
        if (instance == null)
        {
            throw new ArgumentNullException(nameof(instance));
        }

        lock (_sync)
        {
            _instances[typeof(T)] = instance;
        }
    }

    public T GetInstance<T>() where T : class
    {
        lock (_sync)
        {
            if (_instances.TryGetValue(typeof(T), out var instance))
            {
                return (T)instance;
            }

            if (_factories.TryGetValue(typeof(T), out var factory))
            {
                var created = (T)factory();
                _instances[typeof(T)] = created;
                return created;
            }
        }

        throw new InvalidOperationException($"Тип {typeof(T).FullName} не зарегистрирован в SimpleIoc.");
    }

    public bool IsRegistered<T>() where T : class
    {
        lock (_sync)
        {
            return _instances.ContainsKey(typeof(T)) || _factories.ContainsKey(typeof(T));
        }
    }

    public bool ContainsCreatedInstance<T>() where T : class
    {
        lock (_sync)
        {
            return _instances.ContainsKey(typeof(T));
        }
    }

    public void Reset()
    {
        lock (_sync)
        {
            _instances.Clear();
            _factories.Clear();
        }
    }
}
