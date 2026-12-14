using Microsoft.Extensions.Logging;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Infrastructure.Persistence.Database;
using Npgsql;

namespace SmartMix.Core.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly ISmartMixDatabase _database;
    private readonly ILogger<UnitOfWork> _logger;
    private NpgsqlTransaction? _transaction;
    private NpgsqlConnection? _connection;
    private bool _disposed;

    public UnitOfWork(ISmartMixDatabase database, ILogger<UnitOfWork> logger)
    {
        _database = database;
        _logger = logger;
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        return await Task.FromResult(0);
    }

    public async Task BeginTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction != null)
            throw new InvalidOperationException("Transaction already started");

        _connection = await _database.GetConnectionAsync(ct);
        _transaction = await _connection.BeginTransactionAsync(ct);
        _logger.LogDebug("Transaction started");
    }

    public async Task CommitTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction == null)
            throw new InvalidOperationException("No active transaction");

        await _transaction.CommitAsync(ct);
        _transaction.Dispose();
        _transaction = null;
        await DisposeConnectionAsync();
        _logger.LogDebug("Transaction committed");
    }

    public async Task RollbackTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction == null)
            throw new InvalidOperationException("No active transaction");

        await _transaction.RollbackAsync(ct);
        _transaction.Dispose();
        _transaction = null;
        await DisposeConnectionAsync();
        _logger.LogDebug("Transaction rolled back");
    }

    public NpgsqlTransaction? CurrentTransaction => _transaction;

    private async ValueTask DisposeConnectionAsync()
    {
        if (_connection is not null)
        {
            await _connection.DisposeAsync();
            _connection = null;
        }
    }

    public void Dispose()
    {
        if (_disposed) return;

        _transaction?.Dispose();
        _connection?.Dispose();
        _disposed = true;
    }
}
