using Microsoft.Extensions.Logging;
using SmartMix.Core.Application.Interfaces;

namespace SmartMix.Core.Infrastructure.Services;

/// <summary>
/// Сервис моточасов: запись и отчётность.
/// </summary>
public class MotoHourService : IMotoHourService
{
    private readonly ILogger<MotoHourService> _logger;
    private readonly IMotoHourRepository _motoHourRepository;

    public MotoHourService(ILogger<MotoHourService> logger, IMotoHourRepository motoHourRepository)
    {
        _logger = logger;
        _motoHourRepository = motoHourRepository;
    }

    public async Task RecordMotoHoursAsync(int mechanismType, int mechanismNumber, TimeSpan duration, CancellationToken ct = default)
    {
        var hours = (decimal)duration.TotalHours;
        await _motoHourRepository.RecordAsync(mechanismType, mechanismNumber, hours, ct);
        _logger.LogDebug("Записаны моточасы: механизм {Type}/{Number}: {Hours} ч", mechanismType, mechanismNumber, hours);
    }

    public async Task<MotoHoursReport> GetMotoHoursReportAsync(int? mechanismType = null, DateTime? from = null, DateTime? to = null, CancellationToken ct = default)
    {
        IReadOnlyList<MotoHourRecord> records;
        if (mechanismType.HasValue)
            records = await _motoHourRepository.GetByTypeAsync(mechanismType.Value, from, to, ct);
        else
            records = await _motoHourRepository.GetAllAsync(from, to, ct);

        var dict = new Dictionary<int, Dictionary<int, TimeSpan>>();
        foreach (var r in records)
        {
            if (!dict.ContainsKey(r.MechanismType))
                dict[r.MechanismType] = new Dictionary<int, TimeSpan>();
            if (!dict[r.MechanismType].ContainsKey(r.MechanismNumber))
                dict[r.MechanismType][r.MechanismNumber] = TimeSpan.Zero;
            dict[r.MechanismType][r.MechanismNumber] += TimeSpan.FromHours((double)r.Hours);
        }

        return new MotoHoursReport(dict);
    }
}