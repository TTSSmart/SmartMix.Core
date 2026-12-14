using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Domain.Entities;

namespace SmartMix.Core.Infrastructure.Persistence.Repositories;

public class RecipeTimeSettingsRepository : IRecipeTimeSettingsRepository
{
    private readonly ISmartMixDatabase _database;
    private readonly ILogger<RecipeTimeSettingsRepository> _logger;

    public RecipeTimeSettingsRepository(ISmartMixDatabase database, ILogger<RecipeTimeSettingsRepository> logger)
    {
        _database = database;
        _logger = logger;
    }

    public async Task<RecipeTimeSettings?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM recipe_time_sets WHERE id = @Id";
        using var conn = _database.GetConnection();
        return await conn.QueryFirstOrDefaultAsync<RecipeTimeSettings>(sql, new { Id = id });
    }

    public async Task<IReadOnlyList<RecipeTimeSettings>> GetAllAsync(CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM recipe_time_sets ORDER BY name";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<RecipeTimeSettings>(sql)).ToList();
    }

    public async Task<int> CreateAsync(RecipeTimeSettings settings, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO recipe_time_sets (name, mix_time, unload_time, extra_unload_time)
            VALUES (@Name, @MixTime, @UnloadTime, @ExtraUnloadTime);
            RETURNING id;";
        using var conn = _database.GetConnection();
        return await conn.ExecuteScalarAsync<int>(sql, settings);
    }

    public async Task UpdateAsync(RecipeTimeSettings settings, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE recipe_time_sets SET
                name = @Name, mix_time = @MixTime, unload_time = @UnloadTime,
                extra_unload_time = @ExtraUnloadTime
            WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, settings);
    }

    public async Task<IReadOnlyList<RecipeTimeSettings>> SearchAsync(string term, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM recipe_time_sets WHERE name ILIKE @Term ORDER BY name";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<RecipeTimeSettings>(sql, new { Term = $"%{term}%" })).ToList();
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        const string sql = "DELETE FROM recipe_time_sets WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = id });
    }
}