using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Domain.Entities;

namespace SmartMix.Core.Infrastructure.Persistence.Repositories;

public class LicenseRepository : ILicenseRepository
{
    private readonly ISmartMixDatabase _database;
    private readonly ILogger<LicenseRepository> _logger;

    public LicenseRepository(ISmartMixDatabase database, ILogger<LicenseRepository> logger)
    {
        _database = database;
        _logger = logger;
    }

    public async Task<LicenseInfo?> GetCurrentAsync(CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM license_info WHERE is_active = true ORDER BY id DESC LIMIT 1";
        using var conn = _database.GetConnection();
        return await conn.QueryFirstOrDefaultAsync<LicenseInfo>(sql);
    }

    public async Task<int> CreateAsync(LicenseInfo license, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO license_info (serial_number, hardware_id, license_type, end_date, is_active, activated_at, max_lines, max_mixers)
            VALUES (@SerialNumber, @HardwareId, @LicenseType, @EndDate, @IsActive, @ActivatedAt, @MaxLines, @MaxMixers);
            RETURNING id;";
        using var conn = _database.GetConnection();
        return await conn.ExecuteScalarAsync<int>(sql, license);
    }

    public async Task UpdateAsync(LicenseInfo license, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE license_info SET
                serial_number = @SerialNumber, hardware_id = @HardwareId, license_type = @LicenseType,
                end_date = @EndDate, is_active = @IsActive, activated_at = @ActivatedAt,
                max_lines = @MaxLines, max_mixers = @MaxMixers
            WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, license);
    }

    public async Task DeactivateAsync(CancellationToken ct = default)
    {
        const string sql = "UPDATE license_info SET is_active = false";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql);
    }

    public async Task<IReadOnlyList<LicenseInfo>> SearchAsync(string term, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM license_info WHERE serial_number ILIKE @Term ORDER BY id DESC";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<LicenseInfo>(sql, new { Term = $"%{term}%" })).ToList();
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        const string sql = "DELETE FROM license_info WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = id });
    }
}