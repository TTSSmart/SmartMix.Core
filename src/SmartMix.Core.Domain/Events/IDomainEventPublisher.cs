using System.Collections.Concurrent;

namespace SmartMix.Core.Domain.Events;

/// <summary>
/// Интерфейс публикатора доменных событий
/// </summary>
public interface IDomainEventPublisher
{
    void Publish<T>(T domainEvent) where T : IDomainEvent;
    Task PublishAsync<T>(T domainEvent, CancellationToken cancellationToken = default) where T : IDomainEvent;
    void Subscribe<T>(Func<T, Task> handler) where T : IDomainEvent;
    void Subscribe<T>(Action<T> handler) where T : IDomainEvent;
}

/// <summary>
/// In-memory реализация для разработки/тестов
/// В продакшене заменить на MediatR, MassTransit, Kafka и т.д.
/// </summary>
public class InMemoryDomainEventPublisher : IDomainEventPublisher
{
    private readonly ConcurrentDictionary<Type, List<Delegate>> _handlers = new();
    private readonly ILogger? _logger;

    public InMemoryDomainEventPublisher(ILogger? logger = null)
    {
        _logger = logger;
    }

    public void Publish<T>(T domainEvent) where T : IDomainEvent
    {
        if (_handlers.TryGetValue(typeof(T), out var handlers))
        {
            foreach (var handler in handlers)
            {
                try
                {
                    if (handler is Action<T> action)
                        action(domainEvent);
                    else if (handler is Func<T, Task> func)
                        _ = func(domainEvent); // Fire and forget
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Error publishing event {EventType}", typeof(T).Name);
                }
            }
        }
    }

    public async Task PublishAsync<T>(T domainEvent, CancellationToken cancellationToken = default) where T : IDomainEvent
    {
        if (_handlers.TryGetValue(typeof(T), out var handlers))
        {
            var tasks = handlers
                .OfType<Func<T, Task>>()
                .Select(h => h(domainEvent));

            await Task.WhenAll(tasks);
        }

        // Синхронные хендлеры тоже вызываем
        Publish(domainEvent);
    }

    public void Subscribe<T>(Func<T, Task> handler) where T : IDomainEvent
    {
        _handlers.AddOrUpdate(
            typeof(T),
            _ => new List<Delegate> { handler },
            (_, list) => { list.Add(handler); return list; });
    }

    public void Subscribe<T>(Action<T> handler) where T : IDomainEvent
    {
        _handlers.AddOrUpdate(
            typeof(T),
            _ => new List<Delegate> { handler },
            (_, list) => { list.Add(handler); return list; });
    }
}

/// <summary>
/// Простой логгер для InMemory publisher
/// </summary>
public interface ILogger
{
    void LogError(Exception ex, string message, params object[] args);
    void LogInformation(string message, params object[] args);
    void LogWarning(string message, params object[] args);
}