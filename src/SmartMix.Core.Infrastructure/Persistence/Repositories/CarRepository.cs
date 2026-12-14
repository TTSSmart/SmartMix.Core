using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Domain.Entities;
using SmartMix.Core.Domain.ValueObjects;

namespace SmartMix.Core.Infrastructure.Persistence.Repositories;

public class CarRepository : ICarRepository
{
    private readonly ISmartMixDatabase _database;
    private readonly ILogger<CarRepository> _logger;

    public CarRepository(ISmartMixDatabase database, ILogger<CarRepository> logger)
    {
        _database = database;
        _logger = logger;
    }

    public async Task<Car?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM cars WHERE id = @Id";
        using var conn = _database.GetConnection();
        return await conn.QueryFirstOrDefaultAsync<Car>(sql, new { Id = id });
    }

    public async Task<IReadOnlyList<Car>> GetByClientAsync(int clientId, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM cars WHERE client_id = @ClientId ORDER BY number";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<Car>(sql, new { ClientId = clientId })).ToList();
    }

    public async Task<IReadOnlyList<Car>> GetAllAsync(CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM cars ORDER BY number";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<Car>(sql)).ToList();
    }

    public async Task<int> CreateAsync(Car car, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO cars (number, model, client_id, tara_weight, max_volume, is_active)
            VALUES (@Number, @Model, @ClientId, @TaraWeight, @MaxVolume, @IsActive);
            RETURNING id;";
        using var conn = _database.GetConnection();
        return await conn.ExecuteScalarAsync<int>(sql, car);
    }

    public async Task UpdateAsync(Car car, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE cars SET
                number = @Number, model = @Model, client_id = @ClientId,
                tara_weight = @TaraWeight, max_volume = @MaxVolume, is_active = @IsActive
            WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, car);
    }

    public async Task<IReadOnlyList<Car>> SearchAsync(string term, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM cars WHERE number ILIKE @Term ORDER BY number";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<Car>(sql, new { Term = $"%{term}%" })).ToList();
    }

    public async Task SetActiveAsync(int carId, bool isActive, CancellationToken ct = default)
    {
        const string sql = "UPDATE cars SET is_active = @IsActive WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = carId, IsActive = isActive });
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        const string sql = "UPDATE cars SET is_active = false WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = id });
    }
}