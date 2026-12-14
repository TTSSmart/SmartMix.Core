using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Domain.Entities;

namespace SmartMix.Core.Infrastructure.Persistence.Repositories;

public class ClientRepository : IClientRepository
{
    private readonly ISmartMixDatabase _database;
    private readonly ILogger<ClientRepository> _logger;

    public ClientRepository(ISmartMixDatabase database, ILogger<ClientRepository> logger)
    {
        _database = database;
        _logger = logger;
    }

    public async Task<Client?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM clients WHERE id = @Id";
        using var conn = _database.GetConnection();
        return await conn.QueryFirstOrDefaultAsync<Client>(sql, new { Id = id });
    }

    public async Task<Client?> GetByCodeAsync(string code, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM clients WHERE code = @Code";
        using var conn = _database.GetConnection();
        return await conn.QueryFirstOrDefaultAsync<Client>(sql, new { Code = code });
    }

    public async Task<IReadOnlyList<Client>> GetAllAsync(CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM clients ORDER BY name";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<Client>(sql)).ToList();
    }

    public async Task<IReadOnlyList<Client>> GetActiveAsync(CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM clients WHERE is_active = true ORDER BY name";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<Client>(sql)).ToList();
    }

    public async Task<int> CreateAsync(Client client, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO clients (name, code, inn, address, phone, is_active)
            VALUES (@Name, @Code, @INN, @Address, @Phone, @IsActive);
            RETURNING id;";
        using var conn = _database.GetConnection();
        return await conn.ExecuteScalarAsync<int>(sql, client);
    }

    public async Task UpdateAsync(Client client, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE clients SET
                name = @Name, code = @Code, inn = @INN,
                address = @Address, phone = @Phone, is_active = @IsActive
            WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, client);
    }

    public async Task<IReadOnlyList<Client>> SearchAsync(string term, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM clients WHERE name ILIKE @Term ORDER BY name";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<Client>(sql, new { Term = $"%{term}%" })).ToList();
    }

    public async Task SetActiveAsync(int clientId, bool isActive, CancellationToken ct = default)
    {
        const string sql = "UPDATE clients SET is_active = @IsActive WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = clientId, IsActive = isActive });
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        const string sql = "UPDATE clients SET is_active = false WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = id });
    }
}