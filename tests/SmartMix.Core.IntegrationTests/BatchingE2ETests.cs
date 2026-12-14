using SmartMix.Core.Domain.Services;
using SmartMix.Core.Domain.Entities;
using SmartMix.Core.Domain.ValueObjects;

namespace SmartMix.Core.IntegrationTests;

/// <summary>
/// E2E тесты: полный цикл дозирования.
/// </summary>
public class BatchingE2ETests
{
    [Fact(Skip = "Требует ПЛК и БД")]
    public void StartBatch_CreatesContext()
    {
        var publisher = new InMemoryDomainEventPublisher();
        var orchestrator = new BatchingOrchestrator(publisher);

        var app = new Application { Id = 1, Volume = Volume.FromCubicMeters(1.0m) };
        var recipe = new Recipe { Id = 1, Name = "Test Recipe" };

        var result = orchestrator.StartBatch(app, 1, recipe);
        Assert.True(result.Success);
        Assert.NotNull(result.Context);
    }

    [Fact(Skip = "Требует ПЛК и БД")]
    public void CompleteBatch_RemovesContext()
    {
        var publisher = new InMemoryDomainEventPublisher();
        var orchestrator = new BatchingOrchestrator(publisher);

        var app = new Application { Id = 1, Volume = Volume.FromCubicMeters(1.0m) };
        var recipe = new Recipe { Id = 1, Name = "Test Recipe" };

        orchestrator.StartBatch(app, 1, recipe);
        var result = orchestrator.CompleteBatch(1, true);
        Assert.True(result.Success);
    }
}