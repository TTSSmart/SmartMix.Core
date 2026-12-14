namespace SmartMix.Copilot;

public sealed class CopilotOptions
{
    public bool Enabled { get; set; } = true;
    public string LlmProvider { get; set; } = "Stub";
    public string Model { get; set; } = "stub-model";
    public string SmartMixApiBaseUrl { get; set; } = "http://localhost:5000";
    public bool AllowCommands { get; set; } // must remain false in MVP
    public int MaxToolCalls { get; set; } = 5;
}
