using System.Text.RegularExpressions;
using System.Text.Json;
using SmartMix.Copilot.Abstractions;
using SmartMix.Copilot.Models;

namespace SmartMix.Copilot.Services;

/// <summary>
/// Minimal orchestration: parse simple questions -> call read-only tools -> ask LLM.
/// No command/control tools are registered.
/// </summary>
public sealed class ChatService
{
    private readonly IReadOnlyList<ICopilotTool> _tools;
    private readonly ILLMClient _llm;

    public ChatService(IEnumerable<ICopilotTool> tools, ILLMClient llm)
    {
        _tools = tools.ToList();
        _llm = llm;
    }

    public async Task<ChatResponse> AskAsync(ChatRequest request, CancellationToken cancellationToken)
    {
        var facts = new List<string>();
        var toolCalls = new List<ToolCallResult>();
        var question = request.Question ?? string.Empty;

        async Task CallAsync(string toolName, IReadOnlyDictionary<string, string>? args = null)
        {
            var tool = _tools.FirstOrDefault(t => t.Name == toolName);
            if (tool is null) return;
            var data = await tool.ExecuteAsync(args ?? new Dictionary<string, string>(), cancellationToken);
            toolCalls.Add(new ToolCallResult(tool.Name, data));
            facts.Add($"{tool.Name}: {JsonSerializer.Serialize(data)}");
        }

        if (Regex.IsMatch(question, @"очеред|заявк|старт", RegexOptions.IgnoreCase))
            await CallAsync("get_queue");

        var appMatch = Regex.Match(question, @"(?:заявк[а-я]*\s*№?\s*|application\s*)(\d+)", RegexOptions.IgnoreCase);
        if (appMatch.Success)
            await CallAsync("get_application_status", new Dictionary<string, string> { ["applicationId"] = appMatch.Groups[1].Value });

        if (Regex.IsMatch(question, @"авари|ошиб|останов|не работает|не старт|почему|блок", RegexOptions.IgnoreCase))
            await CallAsync("get_active_alarms");

        if (Regex.IsMatch(question, @"бункер|материал|остат", RegexOptions.IgnoreCase))
        {
            var bunkerMatch = Regex.Match(question, @"бункер\s*(\d+)", RegexOptions.IgnoreCase);
            var args = bunkerMatch.Success
                ? new Dictionary<string, string> { ["bunkerNumber"] = bunkerMatch.Groups[1].Value }
                : new Dictionary<string, string> { ["bunkerNumber"] = "1" };
            await CallAsync("get_bunker_state", args);
        }

        if (facts.Count == 0)
            await CallAsync("get_active_alarms");

        var system = "Ты помощник оператора БСУ. Отвечай по-русски, кратко. " +
                     "Используй только переданные факты. Ниогда не придумывай данные. " +
                     "Не давай команд управления оборудованием. Всегда указывай, что проверить.";
        var answer = await _llm.CompleteAsync(new LlmPrompt(system, question, facts), cancellationToken);

        return new ChatResponse(answer, toolCalls.Select(t => t.ToolName).ToList(), toolCalls, DateTimeOffset.UtcNow);
    }
}
