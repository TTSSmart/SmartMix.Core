using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Domain.Entities;
using SmartMix.Core.Domain.ValueObjects;

namespace SmartMix.Core.Infrastructure.Persistence.Repositories;

public class RecipeRepository : IRecipeRepository
{
    private readonly ISmartMixDatabase _database;
    private readonly ILogger<RecipeRepository> _logger;

    public RecipeRepository(ISmartMixDatabase database, ILogger<RecipeRepository> logger)
    {
        _database = database;
        _logger = logger;
    }

    public async Task<Recipe?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM recipes WHERE id = @Id";
        using var conn = _database.GetConnection();
        return await conn.QueryFirstOrDefaultAsync<Recipe>(sql, new { Id = id });
    }

    public async Task<IReadOnlyList<Recipe>> GetAllAsync(CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM recipes WHERE consider = true ORDER BY name";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<Recipe>(sql)).ToList();
    }

    public async Task<IReadOnlyList<Recipe>> GetByCategoryAsync(int categoryId, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM recipes WHERE category_id = @CategoryId AND consider = true ORDER BY name";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<Recipe>(sql, new { CategoryId = categoryId })).ToList();
    }

    public async Task<IReadOnlyList<Recipe>> GetByClientAsync(int clientId, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM recipes WHERE client_id = @ClientId AND consider = true ORDER BY name";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<Recipe>(sql, new { ClientId = clientId })).ToList();
    }

    public async Task<IReadOnlyList<Recipe>> SearchAsync(string term, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM recipes WHERE consider = true AND name ILIKE @Term ORDER BY name";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<Recipe>(sql, new { Term = $"%{term}%" })).ToList();
    }

    public async Task<int> CreateAsync(Recipe recipe, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO recipes (name, consider, use_auto_correction, user_id, client_id, edit_date,
                time_set_id, category_id, mixer_set_id, _1c_guid, _1c_number)
            VALUES (@Name, @Consider, @UseAutoCorrection, @UserId, @ClientId, @EditDate,
                @TimeSetId, @CategoryId, @MixerSetId, @_1CGuid, @_1CNumber);
            RETURNING id;";

        using var conn = _database.GetConnection();
        return await conn.ExecuteScalarAsync<int>(sql, recipe);
    }

    public async Task UpdateAsync(Recipe recipe, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE recipes SET
                name = @Name, consider = @Consider, use_auto_correction = @UseAutoCorrection,
                user_id = @UserId, client_id = @ClientId, edit_date = @EditDate, time_set_id = @TimeSetId,
                category_id = @CategoryId, mixer_set_id = @MixerSetId, _1c_guid = @_1CGuid, _1c_number = @_1CNumber
            WHERE id = @Id";

        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, recipe);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        const string sql = "UPDATE recipes SET consider = false WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = id });
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken ct = default)
    {
        const string sql = "SELECT COUNT(1) FROM recipes WHERE id = @Id";
        using var conn = _database.GetConnection();
        return await conn.ExecuteScalarAsync<int>(sql, new { Id = id }) > 0;
    }

    public async Task SetComponentCorrectionAsync(int recipeId, int componentId, decimal correction, CancellationToken ct = default)
    {
        const string sql = "UPDATE recipe_structures SET correct = @Correction WHERE recipe_id = @RecipeId AND component_id = @ComponentId";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { RecipeId = recipeId, ComponentId = componentId, Correction = correction });
    }

    public async Task TruncateStructureCorrectAsync(CancellationToken ct = default)
    {
        const string sql = "UPDATE recipe_structures SET correct = 0 WHERE correct > 0";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql);
    }

    public async Task<IReadOnlyDictionary<int, int>> GetMostUsedAsync(CancellationToken ct = default)
    {
        const string sql = @"
            SELECT recipe_id, COUNT(*) AS use_count
            FROM application_layers
            WHERE recipe_id IS NOT NULL
            GROUP BY recipe_id
            ORDER BY use_count DESC;";
        using var conn = _database.GetConnection();
        var rows = await conn.QueryAsync<(int recipe_id, int use_count)>(sql);
        return rows.ToDictionary(r => r.recipe_id, r => r.use_count);
    }

    public async Task<IReadOnlyList<RecipeComponent>> GetComponentsAsync(int recipeId, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM recipe_structures WHERE recipe_id = @RecipeId ORDER BY mix_order";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<RecipeComponent>(sql, new { RecipeId = recipeId })).ToList();
    }

    public async Task SaveComponentsAsync(int recipeId, IEnumerable<RecipeComponent> components, CancellationToken ct = default)
    {
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync("DELETE FROM recipe_structures WHERE recipe_id = @RecipeId", new { RecipeId = recipeId });
        foreach (var c in components)
        {
            const string sql = @"
                INSERT INTO recipe_structures (recipe_id, component_id, component_name, percentage, target_weight, correct)
                VALUES (@RecipeId, @ComponentId, @ComponentName, @Percentage, @TargetWeight, @Correct);";
            await conn.ExecuteAsync(sql, new
            {
                RecipeId = recipeId,
                ComponentId = (int)c.ComponentId,
                c.ComponentName,
                c.Percentage,
                TargetWeight = (decimal)c.TargetWeight,
                c.Correct
            });
        }
    }

    public async Task SetConsiderAsync(int recipeId, bool consider, CancellationToken ct = default)
    {
        const string sql = "UPDATE recipes SET consider = @Consider WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = recipeId, Consider = consider });
    }
}