using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Domain.Entities;
using SmartMix.Core.Domain.Enums;

namespace SmartMix.Core.Infrastructure.Persistence.Repositories;

public class ComponentRepository : IComponentRepository
{
    private readonly ISmartMixDatabase _database;
    private readonly ILogger<ComponentRepository> _logger;

    public ComponentRepository(ISmartMixDatabase database, ILogger<ComponentRepository> logger)
    {
        _database = database;
        _logger = logger;
    }

    public async Task<Component?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM components WHERE id = @Id";
        using var conn = _database.GetConnection();
        return await conn.QueryFirstOrDefaultAsync<Component>(sql, new { Id = id });
    }

    public async Task<IReadOnlyList<Component>> GetAllAsync(CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM components WHERE is_active = true ORDER BY name";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<Component>(sql)).ToList();
    }

    public async Task<IReadOnlyList<Component>> GetActiveAsync(CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM components WHERE is_active = true ORDER BY sort_order, name";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<Component>(sql)).ToList();
    }

    public async Task<IReadOnlyList<Component>> GetByTypeAsync(ComponentType type, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM components WHERE type = @Type AND is_active = true ORDER BY name";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<Component>(sql, new { Type = (int)type })).ToList();
    }

    public async Task<int> CreateAsync(Component component, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO components (name, type, density, default_moisture, is_active, sort_order)
            VALUES (@Name, @Type, @Density, @DefaultMoisture, @IsActive, @SortOrder);
            RETURNING id;";
        using var conn = _database.GetConnection();
        return await conn.ExecuteScalarAsync<int>(sql, component);
    }

    public async Task UpdateAsync(Component component, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE components SET
                name = @Name, type = @Type, density = @Density,
                default_moisture = @DefaultMoisture, is_active = @IsActive, sort_order = @SortOrder
            WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, component);
    }

    public async Task<IReadOnlyList<Component>> SearchAsync(string term, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM components WHERE name ILIKE @Term ORDER BY name";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<Component>(sql, new { Term = $"%{term}%" })).ToList();
    }

    public async Task SetActiveAsync(int componentId, bool isActive, CancellationToken ct = default)
    {
        const string sql = "UPDATE components SET is_active = @IsActive WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = componentId, IsActive = isActive });
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        const string sql = "UPDATE components SET is_active = false WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = id });
    }
}