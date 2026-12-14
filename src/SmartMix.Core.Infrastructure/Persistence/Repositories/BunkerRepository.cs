using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Domain.Entities;
using SmartMix.Core.Domain.ValueObjects;

namespace SmartMix.Core.Infrastructure.Persistence.Repositories;

public class BunkerRepository : IBunkerRepository
{
    private readonly ISmartMixDatabase _database;
    private readonly ILogger<BunkerRepository> _logger;

    public BunkerRepository(ISmartMixDatabase database, ILogger<BunkerRepository> logger)
    {
        _database = database;
        _logger = logger;
    }

    public async Task<Bunker?> GetByNumberAsync(int bunkerNumber, int lineNumber, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM bunkers WHERE number = @Number AND line_number = @LineNumber";
        using var conn = _database.GetConnection();
        return await conn.QueryFirstOrDefaultAsync<Bunker>(sql, new { Number = bunkerNumber, LineNumber = lineNumber });
    }

    public async Task<IReadOnlyList<Bunker>> GetAllAsync(int lineNumber, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM bunkers WHERE line_number = @LineNumber ORDER BY number";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<Bunker>(sql, new { LineNumber = lineNumber })).ToList();
    }

    public async Task<IReadOnlyList<Bunker>> GetActiveAsync(int lineNumber, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM bunkers WHERE line_number = @LineNumber AND is_on = true ORDER BY number";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<Bunker>(sql, new { LineNumber = lineNumber })).ToList();
    }

    public async Task<int> CreateAsync(Bunker bunker, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO bunkers (number, line_number, is_on, component_id, title, use_manual_fore, manual_fore, use_humidity, humidity, use_humidity_sensor, min_dose, accuracy, flow_percent, load_time)
            VALUES (@Number, @LineNumber, @IsOn, @ComponentId, @Title, @UseManualFore, @ManualFore, @UseHumidity, @Humidity, @UseHumiditySensor, @MinDose, @Accuracy, @FlowPercent, @LoadTime);
            RETURNING id;";
        using var conn = _database.GetConnection();
        return await conn.ExecuteScalarAsync<int>(sql, bunker);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        const string sql = "DELETE FROM bunkers WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = id });
    }

    public async Task UpdateAsync(Bunker bunker, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE bunkers SET
                is_on = @IsOn, component_id = @ComponentId, title = @Title
            WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, bunker);
    }

    public async Task<Bunker?> GetByMaterialAsync(int materialId, int lineNumber, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM bunkers WHERE component_id = @MaterialId AND line_number = @LineNumber AND is_on = true";
        using var conn = _database.GetConnection();
        return await conn.QueryFirstOrDefaultAsync<Bunker>(sql, new { MaterialId = materialId, LineNumber = lineNumber });
    }

    public async Task<IReadOnlyList<Bunker>> SearchAsync(string term, int lineNumber, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM bunkers WHERE line_number = @LineNumber AND title ILIKE @Term ORDER BY number";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<Bunker>(sql, new { LineNumber = lineNumber, Term = $"%{term}%" })).ToList();
    }

    public async Task UpdateCalibrationAsync(int bunkerId, decimal humidity, decimal minDose, decimal accuracy, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE bunkers SET
                humidity = @Humidity, min_dose = @MinDose, accuracy = @Accuracy
            WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = bunkerId, Humidity = humidity, MinDose = minDose, Accuracy = accuracy });
    }

    public async Task SetComponentAsync(int bunkerId, int componentId, CancellationToken ct = default)
    {
        const string sql = "UPDATE bunkers SET component_id = @ComponentId WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = bunkerId, ComponentId = componentId });
    }

    public async Task SetActiveAsync(int bunkerId, bool isActive, CancellationToken ct = default)
    {
        const string sql = "UPDATE bunkers SET is_on = @IsActive WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = bunkerId, IsActive = isActive });
    }
}