using SmartMix.Copilot.Abstractions;

namespace SmartMix.Copilot.Tools;

public sealed class GetQueueTool : ICopilotTool
{
    private readonly ISmartMixReadClient _client;
    public GetQueueTool(ISmartMixReadClient client) => _client = client;
    public string Name => "get_queue";
    public string Description => "Возвращает текущую очередь заявок по миксерам.";
    public Task<object> ExecuteAsync(IReadOnlyDictionary<string, string> args, CancellationToken cancellationToken)
        => _client.GetQueueAsync(cancellationToken);
}

public sealed class GetActiveAlarmsTool : ICopilotTool
{
    private readonly ISmartMixReadClient _client;
    public GetActiveAlarmsTool(ISmartMixReadClient client) => _client = client;
    public string Name => "get_active_alarms";
    public string Description => "Возвращает активные аварии.";
    public Task<object> ExecuteAsync(IReadOnlyDictionary<string, string> args, CancellationToken cancellationToken)
        => _client.GetActiveAlarmsAsync(cancellationToken);
}

public sealed class GetApplicationStatusTool : ICopilotTool
{
    private readonly ISmartMixReadClient _client;
    public GetApplicationStatusTool(ISmartMixReadClient client) => _client = client;
    public string Name => "get_application_status";
    public string Description => "Возвращает статус заявки. Аргумент: applicationId.";
    public async Task<object> ExecuteAsync(IReadOnlyDictionary<string, string> args, CancellationToken cancellationToken)
    {
        if (!args.TryGetValue("applicationId", out var value) || !int.TryParse(value, out var id))
            return new { Error = "applicationId (int) is required" };
        return await _client.GetApplicationStatusAsync(id, cancellationToken);
    }
}

public sealed class GetBunkerStateTool : ICopilotTool
{
    private readonly ISmartMixReadClient _client;
    public GetBunkerStateTool(ISmartMixReadClient client) => _client = client;
    public string Name => "get_bunker_state";
    public string Description => "Возвращает состояние бункера. Аргумент: bunkerNumber.";
    public async Task<object> ExecuteAsync(IReadOnlyDictionary<string, string> args, CancellationToken cancellationToken)
    {
        if (!args.TryGetValue("bunkerNumber", out var value) || !int.TryParse(value, out var id))
            return new { Error = "bunkerNumber (int) is required" };
        return await _client.GetBunkerStateAsync(id, cancellationToken);
    }
}

public sealed class GetRecentEventsTool : ICopilotTool
{
    private readonly ISmartMixReadClient _client;
    public GetRecentEventsTool(ISmartMixReadClient client) => _client = client;
    public string Name => "get_recent_events";
    public string Description => "Возвращает последние события. Аргумент: take (int, по умолчанию 20).";
    public async Task<object> ExecuteAsync(IReadOnlyDictionary<string, string> args, CancellationToken cancellationToken)
    {
        var take = 20;
        if (args.TryGetValue("take", out var value) && int.TryParse(value, out var parsed))
            take = Math.Clamp(parsed, 1, 100);
        return await _client.GetRecentEventsAsync(take, cancellationToken);
    }
}
