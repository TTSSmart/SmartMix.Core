using Microsoft.Extensions.Options;
using MySql.Data.MySqlClient;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Infrastructure.Configuration;

namespace SmartMix.Core.Infrastructure.Persistence.Database;

public class SmartMixDatabase : ISmartMixDatabase
{
    private readonly IOptions<DatabaseOptions> _options;
    private readonly MySqlConnection _connection;

    public SmartMixDatabase(IOptions<DatabaseOptions> options)
    {
        _options = options;
        _connection = new MySqlConnection(_options.Value.ConnectionString);
    }

    public IDbConnection GetConnection()
    {
        if (_connection.State != ConnectionState.Open)
            _connection.Open();
        return _connection;
    }

    public async Task<IDbConnection> GetConnectionAsync(CancellationToken ct = default)
    {
        if (_connection.State != ConnectionState.Open)
            await _connection.OpenAsync(ct);
        return _connection;
    }

    public void Dispose()
    {
        _connection.Dispose();
    }

    public async ValueTask DisposeAsync()
    {
        await _connection.DisposeAsync();
    }
}

public interface ISmartMixDatabase
{
    IDbConnection GetConnection();
    Task<IDbConnection> GetConnectionAsync(CancellationToken ct = default);
}