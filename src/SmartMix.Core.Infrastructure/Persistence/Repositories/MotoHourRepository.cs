using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;
using SmartMix.Core.Application.Interfaces;

namespace SmartMix.Core.Infrastructure.Persistence.Repositories;

public class MotoHourRepository : IMotoHourRepository
{
    private readonly ISmartMixDatabase _database;
    private readonly ILogger<MotoHourRepository> _logger;

    public MotoHourRepository(ISmartMixDatabase database, ILogger<MotoHourRepository> logger)
    {
        _database = database;
        _logger = logger;
    }

    public async Task RecordAsync(int mechanismType, int mechanismNumber, decimal hours, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO moto_hours (mechanism_type, mechanism_number, hours, recorded_at)
            VALUES (@MechanismType, @MechanismNumber, @Hours, NOW());";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { MechanismType = mechanismType, MechanismNumber = mechanismNumber, Hours = hours });
    }

    public async Task<IReadOnlyList<MotoHourRecord>> GetByMechanismAsync(int mechanismType, int mechanismNumber, DateTime? from = null, DateTime? to = null, CancellationToken ct = default)
    {
        const string sql = @"
            SELECT id, mechanism_type, mechanism_number, hours, recorded_at
            FROM moto_hours
            WHERE mechanism_type = @MechanismType AND mechanism_number = @MechanismNumber
              AND (@From IS NULL OR recorded_at >= @From)
              AND (@To IS NULL OR recorded_at <= @To)
            ORDER BY recorded_at DESC;";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<MotoHourRecord>(sql, new { MechanismType = mechanismType, MechanismNumber = mechanismNumber, From = from, To = to })).ToList();
    }

    public async Task<IReadOnlyList<MotoHourRecord>> GetAllAsync(DateTime? from = null, DateTime? to = null, CancellationToken ct = default)
    {
        const string sql = @"
            SELECT id, mechanism_type, mechanism_number, hours, recorded_at
            FROM moto_hours
            WHERE (@From IS NULL OR recorded_at >= @From)
              AND (@To IS NULL OR recorded_at <= @To)
            ORDER BY recorded_at DESC;";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<MotoHourRecord>(sql, new { From = from, To = to })).ToList();
    }

    public async Task<IReadOnlyList<MotoHourRecord>> GetByTypeAsync(int mechanismType, DateTime? from = null, DateTime? to = null, CancellationToken ct = default)
    {
        const string sql = @"
            SELECT id, mechanism_type, mechanism_number, hours, recorded_at
            FROM moto_hours
            WHERE mechanism_type = @MechanismType
              AND (@From IS NULL OR recorded_at >= @From)
              AND (@To IS NULL OR recorded_at <= @To)
            ORDER BY recorded_at DESC;";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<MotoHourRecord>(sql, new { MechanismType = mechanismType, From = from, To = to })).ToList();
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        const string sql = "DELETE FROM moto_hours WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = id });
    }
}