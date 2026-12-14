namespace SmartMix.Copilot.Abstractions;

/// <summary>
/// Read-only access to SmartMix data. Implementations may call SmartMix API or read-only DB views.
/// </summary>
public interface ISmartMixReadClient
{
    Task<object> GetQueueAsync(CancellationToken cancellationToken);
    Task<object> GetActiveAlarmsAsync(CancellationToken cancellationToken);
    Task<object> GetApplicationStatusAsync(int applicationId, CancellationToken cancellationToken);
    Task<object> GetBunkerStateAsync(int bunkerNumber, CancellationToken cancellationToken);
    Task<object> GetRecentEventsAsync(int take, CancellationToken cancellationToken);
}
