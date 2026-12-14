using Microsoft.Extensions.Options;
using Npgsql;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Infrastructure.Configuration;

namespace SmartMix.Core.Infrastructure.Persistence.Database;

public class SmartMixDatabase : ISmartMixDatabase
{
    private readonly NpgsqlDataSource _dataSource;

    public SmartMixDatabase(IOptions<DatabaseOptions> options)
    {
        _dataSource = new NpgsqlDataSourceBuilder(options.Value.ConnectionString).Build();
    }

    /// <summary>
    /// Creates a caller-owned connection. The caller must dispose it after the operation.
    /// Npgsql's connection pool is owned by the shared data source.
    /// </summary>
    public NpgsqlConnection GetConnection()
    {
        return _dataSource.CreateConnection();
    }

    /// <summary>Creates and opens a caller-owned connection.</summary>
    public async Task<NpgsqlConnection> GetConnectionAsync(CancellationToken ct = default)
    {
        var connection = _dataSource.CreateConnection();
        try
        {
            await connection.OpenAsync(ct);
            return connection;
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }

    public void Dispose()
    {
        _dataSource.Dispose();
    }

    public async ValueTask DisposeAsync()
    {
        await _dataSource.DisposeAsync();
    }
}

public interface ISmartMixDatabase : IDisposable, IAsyncDisposable
{
    NpgsqlConnection GetConnection();
    Task<NpgsqlConnection> GetConnectionAsync(CancellationToken ct = default);
}
