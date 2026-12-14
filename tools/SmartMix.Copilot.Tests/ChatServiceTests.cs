using SmartMix.Copilot.Abstractions;
using SmartMix.Copilot.Infrastructure;
using SmartMix.Copilot.Models;
using SmartMix.Copilot.Services;
using SmartMix.Copilot.Tools;
using Xunit;

namespace SmartMix.Copilot.Tests;

public class ChatServiceTests
{
    [Fact]
    public async Task Ask_WhyApplicationNotStarted_ReturnsDiagnosisAndSources()
    {
        ISmartMixReadClient client = new StubSmartMixReadClient();
        ILLMClient llm = new StubLlmClient();
        var service = new ChatService(new ICopilotTool[]
        {
            new GetQueueTool(client),
            new GetActiveAlarmsTool(client),
            new GetApplicationStatusTool(client),
            new GetBunkerStateTool(client),
            new GetRecentEventsTool(client)
        }, llm);

        var response = await service.AskAsync(new ChatRequest("Почему не стартует заявка 124?"), CancellationToken.None);

        Assert.Contains("Doser2Timeout", response.Answer);
        Assert.Contains("read-only", response.Answer, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("get_application_status", response.Sources);
        Assert.Contains("get_active_alarms", response.Sources);
        Assert.Contains("get_queue", response.Sources);
        Assert.NotEmpty(response.ToolCalls);
    }
}
