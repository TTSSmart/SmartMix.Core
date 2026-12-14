namespace SmartMix.Copilot.Abstractions;

/// <summary>
/// Read-only tool. Tools must never write to PLC, database, or queue.
/// </summary>
public interface ICopilotTool
{
    string Name { get; }
    string Description { get; }
    Task<object> ExecuteAsync(IReadOnlyDictionary<string, string> args, CancellationToken cancellationToken);
}
