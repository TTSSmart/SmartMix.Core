using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Domain.Entities;

namespace SmartMix.Core.Infrastructure.Persistence.Repositories;

public class ArchiveRecipeRepository : IArchiveRecipeRepository
{
    private readonly ISmartMixDatabase _database;
    private readonly ILogger<ArchiveRecipeRepository> _logger;

    public ArchiveRecipeRepository(ISmartMixDatabase database, ILogger<ArchiveRecipeRepository> logger)
    {
        _database = database;
        _logger = logger;
    }

    public async Task<IReadOnlyList<Recipe>> GetByRecipeIdAsync(int recipeId, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM archive_recipes WHERE recipe_id = @RecipeId ORDER BY edit_date DESC";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<Recipe>(sql, new { RecipeId = recipeId })).ToList();
    }

    public async Task<int> CreateAsync(Recipe recipe, int oldId, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO archive_recipes (recipe_id, old_id, name, category_id, user_id, edit_date, consider)
            VALUES (@RecipeId, @OldId, @Name, @CategoryId, @UserId, @EditDate, @Consider);
            RETURNING id;";
        using var conn = _database.GetConnection();
        var id = await conn.ExecuteScalarAsync<int>(sql, new
        {
            RecipeId = recipe.Id,
            OldId = oldId,
            recipe.Name,
            CategoryId = recipe.RecipeCategory?.Id,
            recipe.UserId,
            recipe.EditDate,
            recipe.Consider
        });

        // Сохранение компонентов
        foreach (var c in recipe.Components)
        {
            const string compSql = @"
                INSERT INTO archive_recipe_structures (archive_recipe_id, component_id, component_name, percentage, target_weight, correct, mix_order)
                VALUES (@ArchiveRecipeId, @ComponentId, @ComponentName, @Percentage, @TargetWeight, @Correct, @MixOrder);";
            await conn.ExecuteAsync(compSql, new
            {
                ArchiveRecipeId = id,
                ComponentId = (int)c.ComponentId,
                c.ComponentName,
                c.Percentage,
                TargetWeight = (decimal)c.TargetWeight,
                c.Correct,
                MixOrder = 0
            });
        }

        return id;
    }
}