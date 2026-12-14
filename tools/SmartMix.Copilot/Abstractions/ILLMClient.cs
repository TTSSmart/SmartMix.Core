namespace SmartMix.Copilot.Abstractions;

public sealed record LlmPrompt(string System, string User, IReadOnlyList<string> Facts);

public interface ILLMClient
{
    Task<string> CompleteAsync(LlmPrompt prompt, CancellationToken cancellationToken);
}
