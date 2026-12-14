using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;
using SmartMix.Core.Application.Interfaces;

namespace SmartMix.Core.Infrastructure.Persistence.Repositories;

public class SettingsRepository : ISettingsRepository
{
    private readonly ISmartMixDatabase _database;
    private readonly ILogger<SettingsRepository> _logger;

    public SettingsRepository(ISmartMixDatabase database, ILogger<SettingsRepository> logger)
    {
        _database = database;
        _logger = logger;
    }

    public async Task<string?> GetAsync(string key, int lineNumber, CancellationToken ct = default)
    {
        const string sql = "SELECT setting_value FROM settings WHERE setting_key = @Key AND line_number = @LineNumber";
        using var conn = _database.GetConnection();
        return await conn.QueryFirstOrDefaultAsync<string>(sql, new { Key = key, LineNumber = lineNumber });
    }

    public async Task SetAsync(string key, string value, int lineNumber, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO settings (setting_key, setting_value, line_number, updated_at)
            VALUES (@Key, @Value, @LineNumber, NOW())
            ON CONFLICT (setting_key, line_number) DO UPDATE SET
                setting_value = EXCLUDED.setting_value,
                updated_at = EXCLUDED.updated_at;";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Key = key, Value = value, LineNumber = lineNumber });
    }

    public async Task<IReadOnlyList<KeyValuePair<string, string>>> GetAllAsync(int lineNumber, CancellationToken ct = default)
    {
        const string sql = "SELECT setting_key, setting_value FROM settings WHERE line_number = @LineNumber";
        using var conn = _database.GetConnection();
        var rows = await conn.QueryAsync<(string key, string value)>(sql, new { LineNumber = lineNumber });
        return rows.Select(r => new KeyValuePair<string, string>(r.key, r.value)).ToList();
    }

    public async Task<IReadOnlyList<KeyValuePair<string, string>>> SearchAsync(string term, int lineNumber, CancellationToken ct = default)
    {
        const string sql = "SELECT setting_key, setting_value FROM settings WHERE line_number = @LineNumber AND setting_key ILIKE @Term";
        using var conn = _database.GetConnection();
        var rows = await conn.QueryAsync<(string key, string value)>(sql, new { LineNumber = lineNumber, Term = $"%{term}%" });
        return rows.Select(r => new KeyValuePair<string, string>(r.key, r.value)).ToList();
    }

    public async Task DeleteAsync(string key, int lineNumber, CancellationToken ct = default)
    {
        const string sql = "DELETE FROM settings WHERE setting_key = @Key AND line_number = @LineNumber";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Key = key, LineNumber = lineNumber });
    }
}