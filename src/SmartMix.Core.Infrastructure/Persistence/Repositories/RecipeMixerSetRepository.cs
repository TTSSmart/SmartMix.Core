using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Domain.Entities;

namespace SmartMix.Core.Infrastructure.Persistence.Repositories;

public class RecipeMixerSetRepository : IRecipeMixerSetRepository
{
    private readonly ISmartMixDatabase _database;
    private readonly ILogger<RecipeMixerSetRepository> _logger;

    public RecipeMixerSetRepository(ISmartMixDatabase database, ILogger<RecipeMixerSetRepository> logger)
    {
        _database = database;
        _logger = logger;
    }

    public async Task<RecipeMixerSet?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM recipe_mixer_sets WHERE id = @Id";
        using var conn = _database.GetConnection();
        var set = await conn.QueryFirstOrDefaultAsync<RecipeMixerSet>(sql, new { Id = id });
        if (set != null)
        {
            const string gatesSql = "SELECT * FROM recipe_mixer_set_items WHERE mixer_set_id = @Id";
            set.Gates = (await conn.QueryAsync<RecipeMixerGateSetting>(gatesSql, new { Id = id })).ToList();
        }
        return set;
    }

    public async Task<IReadOnlyList<RecipeMixerSet>> GetAllAsync(CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM recipe_mixer_sets ORDER BY name";
        using var conn = _database.GetConnection();
        var sets = (await conn.QueryAsync<RecipeMixerSet>(sql)).ToList();
        foreach (var s in sets)
        {
            const string gatesSql = "SELECT * FROM recipe_mixer_set_items WHERE mixer_set_id = @Id";
            s.Gates = (await conn.QueryAsync<RecipeMixerGateSetting>(gatesSql, new { Id = s.Id })).ToList();
        }
        return sets;
    }

    public async Task<int> CreateAsync(RecipeMixerSet mixerSet, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO recipe_mixer_sets (name)
            VALUES (@Name);
            RETURNING id;";
        using var conn = _database.GetConnection();
        var id = await conn.ExecuteScalarAsync<int>(sql, mixerSet);
        if (mixerSet.Gates != null)
        {
            foreach (var gate in mixerSet.Gates)
            {
                const string gateSql = @"
                    INSERT INTO recipe_mixer_set_items (mixer_set_id, gate_number, pulse_count, pulse_time, delay_time, dont_close_after_impulse)
                    VALUES (@MixerSetId, @GateNumber, @PulseCount, @PulseTime, @DelayTime, @DontCloseAfterImpulse);
                    RETURNING id;";
                await conn.ExecuteScalarAsync<int>(gateSql, new
                {
                    MixerSetId = id,
                    gate.GateNumber,
                    gate.PulseCount,
                    gate.PulseTime,
                    gate.DelayTime,
                    gate.DontCloseAfterImpulse
                });
            }
        }
        return id;
    }

    public async Task UpdateAsync(RecipeMixerSet mixerSet, CancellationToken ct = default)
    {
        const string sql = "UPDATE recipe_mixer_sets SET name = @Name WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, mixerSet);
    }

    public async Task<IReadOnlyList<RecipeMixerSet>> SearchAsync(string term, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM recipe_mixer_sets WHERE name ILIKE @Term ORDER BY name";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<RecipeMixerSet>(sql, new { Term = $"%{term}%" })).ToList();
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        const string sql = "DELETE FROM recipe_mixer_sets WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = id });
    }
}
