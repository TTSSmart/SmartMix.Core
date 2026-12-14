using SmartMix.Copilot;
using SmartMix.Copilot.Abstractions;
using SmartMix.Copilot.Infrastructure;
using SmartMix.Copilot.Models;
using SmartMix.Copilot.Services;
using SmartMix.Copilot.Tools;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<CopilotOptions>(builder.Configuration.GetSection("Copilot"));
builder.Services.AddSingleton<ISmartMixReadClient, StubSmartMixReadClient>();
builder.Services.AddSingleton<ILLMClient, StubLlmClient>();
builder.Services.AddSingleton<ICopilotTool, GetQueueTool>();
builder.Services.AddSingleton<ICopilotTool, GetActiveAlarmsTool>();
builder.Services.AddSingleton<ICopilotTool, GetApplicationStatusTool>();
builder.Services.AddSingleton<ICopilotTool, GetBunkerStateTool>();
builder.Services.AddSingleton<ICopilotTool, GetRecentEventsTool>();
builder.Services.AddScoped<ChatService>();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "smartmix-copilot" }));

app.MapPost("/chat", async (ChatRequest request, ChatService chat, CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(request.Question))
        return Results.BadRequest(new { error = "Question is required" });

    var response = await chat.AskAsync(request, ct);
    return Results.Ok(response);
});

app.MapGet("/tools", (IEnumerable<ICopilotTool> tools) =>
    Results.Ok(tools.Select(t => new { t.Name, t.Description })));

app.Run();

