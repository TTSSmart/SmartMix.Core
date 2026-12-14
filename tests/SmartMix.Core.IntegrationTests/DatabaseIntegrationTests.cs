using SmartMix.Core.Domain.Entities;
using SmartMix.Core.Infrastructure.Persistence.Database;
using SmartMix.Core.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Npgsql;

namespace SmartMix.Core.IntegrationTests;

/// <summary>
/// Интеграционные тесты для работы с PostgreSQL.
/// Требует запущенный PostgreSQL или Testcontainers.
/// </summary>
public class DatabaseIntegrationTests
{
    private readonly string _connectionString = "Host=localhost;Port=5432;Database=smartmix_test;Username=postgres;Password=postgres";

    [Fact(Skip = "Требует запущенный PostgreSQL")]
    public async Task RecipeRepository_CreateAndGet_Works()
    {
        var options = Options.Create(new DatabaseOptions { ConnectionString = _connectionString });
        var db = new SmartMixDatabase(options);
        var logger = LoggerFactory.Create(b => b.AddConsole()).CreateLogger<RecipeRepository>();
        var repo = new RecipeRepository(db, logger);

        var recipe = new Recipe { Name = "Test Recipe", UserId = 1 };
        var id = await repo.CreateAsync(recipe);
        Assert.True(id > 0);

        var loaded = await repo.GetByIdAsync(id);
        Assert.NotNull(loaded);
        Assert.Equal("Test Recipe", loaded.Name);
    }

    [Fact(Skip = "Требует запущенный PostgreSQL")]
    public async Task ClientRepository_CreateAndGet_Works()
    {
        var options = Options.Create(new DatabaseOptions { ConnectionString = _connectionString });
        var db = new SmartMixDatabase(options);
        var logger = LoggerFactory.Create(b => b.AddConsole()).CreateLogger<ClientRepository>();
        var repo = new ClientRepository(db, logger);

        var client = new Client { Name = "Test Client", Code = "TC001" };
        var id = await repo.CreateAsync(client);
        Assert.True(id > 0);

        var loaded = await repo.GetByIdAsync(id);
        Assert.NotNull(loaded);
        Assert.Equal("Test Client", loaded.Name);
    }
}