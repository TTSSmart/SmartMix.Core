using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Domain.Entities;

namespace SmartMix.Core.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ISmartMixDatabase _database;
    private readonly ILogger<UserRepository> _logger;

    public UserRepository(ISmartMixDatabase database, ILogger<UserRepository> logger)
    {
        _database = database;
        _logger = logger;
    }

    public async Task<User?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM users WHERE id = @Id";
        using var conn = _database.GetConnection();
        return await conn.QueryFirstOrDefaultAsync<User>(sql, new { Id = id });
    }

    public async Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM users WHERE username = @Username";
        using var conn = _database.GetConnection();
        return await conn.QueryFirstOrDefaultAsync<User>(sql, new { Username = username });
    }

    public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM users ORDER BY name";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<User>(sql)).ToList();
    }

    public async Task<IReadOnlyList<User>> GetActiveAsync(CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM users WHERE is_active = true ORDER BY name";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<User>(sql)).ToList();
    }

    public async Task<int> CreateAsync(User user, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO users (username, password_hash, name, role, is_active, created_at)
            VALUES (@Username, @PasswordHash, @Name, @Role, @IsActive, @CreatedAt);
            RETURNING id;";
        using var conn = _database.GetConnection();
        return await conn.ExecuteScalarAsync<int>(sql, user);
    }

    public async Task UpdateAsync(User user, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE users SET
                username = @Username, password_hash = @PasswordHash, name = @Name,
                role = @Role, is_active = @IsActive
            WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, user);
    }

    public async Task<IReadOnlyList<User>> GetByRoleAsync(string role, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM users WHERE role = @Role ORDER BY name";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<User>(sql, new { Role = role })).ToList();
    }

    public async Task<IReadOnlyList<User>> SearchAsync(string term, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM users WHERE name ILIKE @Term ORDER BY name";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<User>(sql, new { Term = $"%{term}%" })).ToList();
    }

    public async Task SetActiveAsync(int userId, bool isActive, CancellationToken ct = default)
    {
        const string sql = "UPDATE users SET is_active = @IsActive WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = userId, IsActive = isActive });
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        const string sql = "UPDATE users SET is_active = false WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = id });
    }
}