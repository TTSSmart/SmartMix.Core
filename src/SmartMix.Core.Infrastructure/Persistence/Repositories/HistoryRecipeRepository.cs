using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Domain.Entities;

namespace SmartMix.Core.Infrastructure.Persistence.Repositories;

public class HistoryRecipeRepository : IHistoryRecipeRepository
{
    private readonly ISmartMixDatabase _database;
    private readonly ILogger<HistoryRecipeRepository> _logger;

    public HistoryRecipeRepository(ISmartMixDatabase database, ILogger<HistoryRecipeRepository> logger)
    {
        _database = database;
        _logger = logger;
    }

    public async Task<IReadOnlyList<Recipe>> GetByOldIdAsync(int oldId, int startIndex, int count, CancellationToken ct = default)
    {
        const string sql = @"
            SELECT * FROM history_recipes
            WHERE old_id = @OldId
            ORDER BY edit_date DESC
            LIMIT @Count OFFSET @StartIndex;";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<Recipe>(sql, new { OldId = oldId, StartIndex = startIndex, Count = count })).ToList();
    }

    public async Task<int> GetCountAsync(int oldId, CancellationToken ct = default)
    {
        const string sql = "SELECT COUNT(*) FROM history_recipes WHERE old_id = @OldId";
        using var conn = _database.GetConnection();
        return await conn.ExecuteScalarAsync<int>(sql, new { OldId = oldId });
    }

    public async Task<int> CreateAsync(Recipe recipe, int userId, string hash, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO history_recipes (recipe_id, old_id, name, category_id, user_id, edit_date, hash)
            VALUES (@RecipeId, @OldId, @Name, @CategoryId, @UserId, @EditDate, @Hash);
            RETURNING id;";
        using var conn = _database.GetConnection();
        var id = await conn.ExecuteScalarAsync<int>(sql, new
        {
            RecipeId = recipe.Id,
            OldId = recipe.Id,
            recipe.Name,
            CategoryId = recipe.RecipeCategory?.Id,
            UserId = userId,
            recipe.EditDate,
            Hash = hash
        });

        foreach (var c in recipe.Components)
        {
            const string compSql = @"
                INSERT INTO history_recipe_structures (history_recipe_id, component_id, component_name, amount, mix_order, correct)
                VALUES (@HistoryRecipeId, @ComponentId, @ComponentName, @Amount, @MixOrder, @Correct);";
            await conn.ExecuteAsync(compSql, new
            {
                HistoryRecipeId = id,
                ComponentId = (int)c.ComponentId,
                c.ComponentName,
                Amount = c.Percentage,
                MixOrder = 0,
                c.Correct
            });
        }

        return id;
    }
}