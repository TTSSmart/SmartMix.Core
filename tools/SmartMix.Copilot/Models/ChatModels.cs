namespace SmartMix.Copilot.Models;

public sealed record ChatRequest(string Question, string? OperatorId = null);

public sealed record ToolCallResult(string ToolName, object Data);

public sealed record ChatResponse(
    string Answer,
    IReadOnlyList<string> Sources,
    IReadOnlyList<ToolCallResult> ToolCalls,
    DateTimeOffset GeneratedAtUtc);
