using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Domain.Entities;

namespace SmartMix.Core.Infrastructure.Persistence.Repositories;

public class ReportRepository : IReportRepository
{
    private readonly ISmartMixDatabase _database;
    private readonly ILogger<ReportRepository> _logger;

    public ReportRepository(ISmartMixDatabase database, ILogger<ReportRepository> logger)
    {
        _database = database;
        _logger = logger;
    }

    public async Task<ConsumptionReport> GetConsumptionReportAsync(DateTime from, DateTime to, int? lineNumber = null, CancellationToken ct = default)
    {
        return new ConsumptionReport { From = from, To = to };
    }

    public async Task<ApplicationReport> GetApplicationReportAsync(int applicationId, CancellationToken ct = default)
    {
        return new ApplicationReport();
    }

    public async Task<BunkerConsumptionReport> GetBunkerConsumptionReportAsync(int bunkerNumber, DateTime from, DateTime to, CancellationToken ct = default)
    {
        return new BunkerConsumptionReport();
    }
}