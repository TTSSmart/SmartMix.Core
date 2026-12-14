using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;
using SmartMix.Core.Application.Interfaces;

namespace SmartMix.Core.Infrastructure.Persistence.Repositories;

public class AlarmLogRepository : IAlarmLogRepository
{
    private readonly ISmartMixDatabase _database;
    private readonly ILogger<AlarmLogRepository> _logger;

    public AlarmLogRepository(ISmartMixDatabase database, ILogger<AlarmLogRepository> logger)
    {
        _database = database;
        _logger = logger;
    }

    public async Task RaiseAsync(int mechanismType, int mechanismNumber, int alarmCode, int alarmLevel, string message, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO alarms_log (mechanism_type, mechanism_number, alarm_code, alarm_level, message, raised_at)
            VALUES (@MechanismType, @MechanismNumber, @AlarmCode, @AlarmLevel, @Message, NOW());";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { MechanismType = mechanismType, MechanismNumber = mechanismNumber, AlarmCode = alarmCode, AlarmLevel = alarmLevel, Message = message });
    }

    public async Task ClearAsync(long alarmId, CancellationToken ct = default)
    {
        const string sql = "UPDATE alarms_log SET cleared_at = NOW() WHERE id = @Id AND cleared_at IS NULL";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = alarmId });
    }

    public async Task AcknowledgeAsync(long alarmId, int userId, CancellationToken ct = default)
    {
        const string sql = "UPDATE alarms_log SET acknowledged_by = @UserId, acknowledged_at = NOW() WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = alarmId, UserId = userId });
    }

    public async Task<IReadOnlyList<AlarmLogRecord>> GetActiveAsync(CancellationToken ct = default)
    {
        const string sql = @"
            SELECT id, mechanism_type, mechanism_number, alarm_code, alarm_level, message, raised_at, cleared_at, acknowledged_by, acknowledged_at
            FROM alarms_log
            WHERE cleared_at IS NULL
            ORDER BY raised_at DESC;";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<AlarmLogRecord>(sql)).ToList();
    }

    public async Task<IReadOnlyList<AlarmLogRecord>> GetAsync(DateTime? from = null, DateTime? to = null, CancellationToken ct = default)
    {
        const string sql = @"
            SELECT id, mechanism_type, mechanism_number, alarm_code, alarm_level, message, raised_at, cleared_at, acknowledged_by, acknowledged_at
            FROM alarms_log
            WHERE (@From IS NULL OR raised_at >= @From)
              AND (@To IS NULL OR raised_at <= @To)
            ORDER BY raised_at DESC;";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<AlarmLogRecord>(sql, new { From = from, To = to })).ToList();
    }

    public async Task<IReadOnlyList<AlarmLogRecord>> SearchAsync(string term, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM alarms_log WHERE message ILIKE @Term ORDER BY raised_at DESC";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<AlarmLogRecord>(sql, new { Term = $"%{term}%" })).ToList();
    }

    public async Task DeleteAsync(long id, CancellationToken ct = default)
    {
        const string sql = "DELETE FROM alarms_log WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = id });
    }
}