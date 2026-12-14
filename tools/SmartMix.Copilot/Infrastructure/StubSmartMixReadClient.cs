using SmartMix.Copilot.Abstractions;

namespace SmartMix.Copilot.Infrastructure;

/// <summary>
/// Deterministic stub for first test without real SmartMix API/DB.
/// Replace with HTTP client to SmartMix.Core.API later.
/// </summary>
public sealed class StubSmartMixReadClient : ISmartMixReadClient
{
    public Task<object> GetQueueAsync(CancellationToken cancellationToken) => Task.FromResult<object>(new
    {
        Mixer1 = new[] { new { ApplicationId = 124, Status = "Waiting", Order = 1 }, new { ApplicationId = 125, Status = "Queued", Order = 2 } },
        Mixer2 = Array.Empty<object>()
    });

    public Task<object> GetActiveAlarmsAsync(CancellationToken cancellationToken) => Task.FromResult<object>(new[]
    {
        new { Code = "Doser2Timeout", Text = "Дозатор 2: превышено время дозирования", SinceUtc = DateTimeOffset.UtcNow.AddMinutes(-7), ApplicationId = 124 }
    });

    public Task<object> GetApplicationStatusAsync(int applicationId, CancellationToken cancellationToken) => Task.FromResult<object>(new
    {
        ApplicationId = applicationId,
        Status = applicationId == 124 ? "Waiting" : "Unknown",
        BatchNumber = 3,
        MixerNumber = 1,
        BlockedBy = applicationId == 124 ? "Alarm:Doser2Timeout" : null
    });

    public Task<object> GetBunkerStateAsync(int bunkerNumber, CancellationToken cancellationToken) => Task.FromResult<object>(new
    {
        BunkerNumber = bunkerNumber,
        Material = "Цемент",
        LevelPercent = 18,
        WeightKg = 3600
    });

    public Task<object> GetRecentEventsAsync(int take, CancellationToken cancellationToken) => Task.FromResult<object>(new[]
    {
        new { TimeUtc = DateTimeOffset.UtcNow.AddMinutes(-8), Level = "Alarm", Text = "Doser2Timeout", ApplicationId = 124 }
    });
}
