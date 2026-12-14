using Microsoft.Extensions.Logging;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Domain.Entities;

namespace SmartMix.Core.Infrastructure.Services;

/// <summary>
/// Сервис отчётности: расход материалов, партии, бункеры, моточасы.
/// Перенос из legacy SmartMixReporter.
/// </summary>
public class ReportingService
{
    private readonly ILogger<ReportingService> _logger;
    private readonly IReportRepository _reportRepository;
    private readonly IConsumptionLogRepository _consumptionLogRepository;
    private readonly IMotoHourRepository _motoHourRepository;
    private readonly IApplicationRepository _applicationRepository;

    public ReportingService(
        ILogger<ReportingService> logger,
        IReportRepository reportRepository,
        IConsumptionLogRepository consumptionLogRepository,
        IMotoHourRepository motoHourRepository,
        IApplicationRepository applicationRepository)
    {
        _logger = logger;
        _reportRepository = reportRepository;
        _consumptionLogRepository = consumptionLogRepository;
        _motoHourRepository = motoHourRepository;
        _applicationRepository = applicationRepository;
    }

    /// <summary>
    /// Отчёт по расходу материалов за период.
    /// </summary>
    public async Task<ConsumptionReport> GetConsumptionReportAsync(DateTime from, DateTime to, int? lineNumber = null, CancellationToken ct = default)
    {
        _logger.LogInformation("Формирование отчёта по расходу за период {From} - {To}", from, to);
        return await _reportRepository.GetConsumptionReportAsync(from, to, lineNumber, ct);
    }

    /// <summary>
    /// Отчёт по заявке.
    /// </summary>
    public async Task<ApplicationReport> GetApplicationReportAsync(int applicationId, CancellationToken ct = default)
    {
        _logger.LogInformation("Формирование отчёта по заявке {ApplicationId}", applicationId);
        return await _reportRepository.GetApplicationReportAsync(applicationId, ct);
    }

    /// <summary>
    /// Отчёт по расходу бункера.
    /// </summary>
    public async Task<BunkerConsumptionReport> GetBunkerConsumptionReportAsync(int bunkerNumber, DateTime from, DateTime to, CancellationToken ct = default)
    {
        _logger.LogInformation("Формирование отчёта по бункеру {BunkerNumber} за период {From} - {To}", bunkerNumber, from, to);
        return await _reportRepository.GetBunkerConsumptionReportAsync(bunkerNumber, from, to, ct);
    }

    /// <summary>
    /// Отчёт по моточасам.
    /// </summary>
    public async Task<IReadOnlyList<MotoHourRecord>> GetMotoHoursReportAsync(int? mechanismType = null, DateTime? from = null, DateTime? to = null, CancellationToken ct = default)
    {
        _logger.LogInformation("Формирование отчёта по моточасам");
        if (mechanismType.HasValue)
            return await _motoHourRepository.GetByTypeAsync(mechanismType.Value, from, to, ct);
        return await _motoHourRepository.GetAllAsync(from, to, ct);
    }
}