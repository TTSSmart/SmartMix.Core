namespace SmartMix.Core.Application.AutoStart;

public interface IApplicationStarter
{
    Task StartAsync(int[] applicationIds, int userId);

    Task ProcessSignalAsync(AutoStartSignalInfo signal, CancellationToken ct = default);
}
