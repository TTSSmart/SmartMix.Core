using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Domain.Entities;

namespace SmartMix.Core.Infrastructure.Persistence.Repositories;

public class RecipeCategoryRepository : IRecipeCategoryRepository
{
    private readonly ISmartMixDatabase _database;
    private readonly ILogger<RecipeCategoryRepository> _logger;

    public RecipeCategoryRepository(ISmartMixDatabase database, ILogger<RecipeCategoryRepository> logger)
    {
        _database = database;
        _logger = logger;
    }

    public async Task<RecipeCategory?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM recipe_categories WHERE id = @Id";
        using var conn = _database.GetConnection();
        return await conn.QueryFirstOrDefaultAsync<RecipeCategory>(sql, new { Id = id });
    }

    public async Task<IReadOnlyList<RecipeCategory>> GetAllAsync(CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM recipe_categories ORDER BY name";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<RecipeCategory>(sql)).ToList();
    }

    public async Task<int> CreateAsync(RecipeCategory category, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO recipe_categories (name, description)
            VALUES (@Name, @Description);
            RETURNING id;";
        using var conn = _database.GetConnection();
        return await conn.ExecuteScalarAsync<int>(sql, category);
    }

    public async Task UpdateAsync(RecipeCategory category, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE recipe_categories SET
                name = @Name, description = @Description
            WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, category);
    }

    public async Task<IReadOnlyList<RecipeCategory>> SearchAsync(string term, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM recipe_categories WHERE name ILIKE @Term ORDER BY name";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<RecipeCategory>(sql, new { Term = $"%{term}%" })).ToList();
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        const string sql = "DELETE FROM recipe_categories WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = id });
    }
}