using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;
using SmartMix.Core.Application.Interfaces;

namespace SmartMix.Core.Infrastructure.Persistence.Repositories;

public class EventLogRepository : IEventLogRepository
{
    private readonly ISmartMixDatabase _database;
    private readonly ILogger<EventLogRepository> _logger;

    public EventLogRepository(ISmartMixDatabase database, ILogger<EventLogRepository> logger)
    {
        _database = database;
        _logger = logger;
    }

    public async Task LogAsync(int eventType, int eventLevel, string message, int? mechanismType = null, int? mechanismNumber = null, string? details = null, int? applicationId = null, int? userId = null, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO events_log (event_type, event_level, mechanism_type, mechanism_number, message, details, application_id, user_id, recorded_at)
            VALUES (@EventType, @EventLevel, @MechanismType, @MechanismNumber, @Message, @Details, @ApplicationId, @UserId, NOW());";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new
        {
            EventType = eventType,
            EventLevel = eventLevel,
            MechanismType = mechanismType,
            MechanismNumber = mechanismNumber,
            Message = message,
            Details = details,
            ApplicationId = applicationId,
            UserId = userId
        });
    }

    public async Task<IReadOnlyList<EventLogRecord>> GetAsync(DateTime? from = null, DateTime? to = null, int? applicationId = null, int? level = null, CancellationToken ct = default)
    {
        const string sql = @"
            SELECT id, event_type, event_level, mechanism_type, mechanism_number, message, details, application_id, user_id, recorded_at
            FROM events_log
            WHERE (@From IS NULL OR recorded_at >= @From)
              AND (@To IS NULL OR recorded_at <= @To)
              AND (@ApplicationId IS NULL OR application_id = @ApplicationId)
              AND (@Level IS NULL OR event_level = @Level)
            ORDER BY recorded_at DESC;";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<EventLogRecord>(sql, new { From = from, To = to, ApplicationId = applicationId, Level = level })).ToList();
    }

    public async Task<IReadOnlyList<EventLogRecord>> SearchAsync(string term, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM events_log WHERE message ILIKE @Term ORDER BY recorded_at DESC";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<EventLogRecord>(sql, new { Term = $"%{term}%" })).ToList();
    }

    public async Task DeleteAsync(long id, CancellationToken ct = default)
    {
        const string sql = "DELETE FROM events_log WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = id });
    }
}