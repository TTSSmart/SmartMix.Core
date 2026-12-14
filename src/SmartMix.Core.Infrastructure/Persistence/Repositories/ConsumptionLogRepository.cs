using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;
using SmartMix.Core.Application.Interfaces;

namespace SmartMix.Core.Infrastructure.Persistence.Repositories;

public class ConsumptionLogRepository : IConsumptionLogRepository
{
    private readonly ISmartMixDatabase _database;
    private readonly ILogger<ConsumptionLogRepository> _logger;

    public ConsumptionLogRepository(ISmartMixDatabase database, ILogger<ConsumptionLogRepository> logger)
    {
        _database = database;
        _logger = logger;
    }

    public async Task LogAsync(int bunkerNumber, int materialId, decimal weightKg, int? applicationId = null, int? batchNumber = null, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO consumption_log (bunker_number, material_id, weight_kg, application_id, batch_number, recorded_at)
            VALUES (@BunkerNumber, @MaterialId, @WeightKg, @ApplicationId, @BatchNumber, NOW());";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { BunkerNumber = bunkerNumber, MaterialId = materialId, WeightKg = weightKg, ApplicationId = applicationId, BatchNumber = batchNumber });
    }

    public async Task<IReadOnlyList<ConsumptionLogRecord>> GetByBunkerAsync(int bunkerNumber, DateTime? from = null, DateTime? to = null, CancellationToken ct = default)
    {
        const string sql = @"
            SELECT id, bunker_number, material_id, weight_kg, application_id, batch_number, recorded_at
            FROM consumption_log
            WHERE bunker_number = @BunkerNumber
              AND (@From IS NULL OR recorded_at >= @From)
              AND (@To IS NULL OR recorded_at <= @To)
            ORDER BY recorded_at DESC;";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<ConsumptionLogRecord>(sql, new { BunkerNumber = bunkerNumber, From = from, To = to })).ToList();
    }

    public async Task<IReadOnlyList<ConsumptionLogRecord>> GetByApplicationAsync(int applicationId, CancellationToken ct = default)
    {
        const string sql = @"
            SELECT id, bunker_number, material_id, weight_kg, application_id, batch_number, recorded_at
            FROM consumption_log
            WHERE application_id = @ApplicationId
            ORDER BY recorded_at DESC;";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<ConsumptionLogRecord>(sql, new { ApplicationId = applicationId })).ToList();
    }

    public async Task<IReadOnlyList<ConsumptionLogRecord>> SearchAsync(int? materialId = null, CancellationToken ct = default)
    {
        const string sql = @"
            SELECT * FROM consumption_log
            WHERE (@MaterialId IS NULL OR material_id = @MaterialId)
            ORDER BY recorded_at DESC;";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<ConsumptionLogRecord>(sql, new { MaterialId = materialId })).ToList();
    }

    public async Task DeleteAsync(long id, CancellationToken ct = default)
    {
        const string sql = "DELETE FROM consumption_log WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = id });
    }
}