namespace SmartMix.Core.Application.AutoStart;

/// <summary>
/// Сигнал автостарта, считанный с линии.
/// </summary>
public record AutoStartSignalInfo(int SensorNumber, bool IsActive);

public interface IAutoStartSignalReader
{
    bool GetSignalState(int sensorNumber);

    Task<IReadOnlyList<AutoStartSignalInfo>> ReadSignalsAsync(int lineNumber, CancellationToken ct = default);
}
