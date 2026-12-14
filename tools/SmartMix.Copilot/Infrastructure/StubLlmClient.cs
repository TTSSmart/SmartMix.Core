using SmartMix.Copilot.Abstractions;

namespace SmartMix.Copilot.Infrastructure;

/// <summary>
/// Stub LLM: deterministic rule-based answer from facts. No network calls.
/// Replace with real provider (OpenAI/Azure/Ollama) behind ILLMClient.
/// </summary>
public sealed class StubLlmClient : ILLMClient
{
    public Task<string> CompleteAsync(LlmPrompt prompt, CancellationToken cancellationToken)
    {
        var factsText = string.Join("\n", prompt.Facts);
        var lines = new List<string>();

        if (factsText.Contains("Doser2Timeout", StringComparison.OrdinalIgnoreCase))
            lines.Add("Причина: активная авария Doser2Timeout (дозатор 2, превышено время дозирования).");

        if (factsText.Contains("\"Status\":\"Waiting\"", StringComparison.OrdinalIgnoreCase))
            lines.Add("Заявка ожидает: запуск заблокирован аварией/очередью.");

        if (factsText.Contains("\"Mixer1\"", StringComparison.OrdinalIgnoreCase))
            lines.Add("Очередь миксера 1 прочитана; проверьте порядок и текущую выполняемую заявку.");

        if (lines.Count == 0)
            lines.Add("По доступным данным явной блокировки не найдено. Проверьте очередь, аварии и состояние бункеров.");

        lines.Add("Что проверить оператору: снять/подтвердить аварию дозатора 2 после проверки оборудования, затем повторить старт заявки.");
        lines.Add("Команды в оборудование не выполнялись (read-only режим).");

        return Task.FromResult(string.Join("\n- ", new[] { "Диагноз" }.Concat(lines)));
    }
}

