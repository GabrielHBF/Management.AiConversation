namespace PersonalAssistant.CrossCutting.Configurations;

public class AIOptionsModel
{
    public string Provider { get; set; } = "Ollama";
    public string Model { get; set; } = "qwen3.5:2b";
    public string? Endpoint { get; set; }
    public string? ApiKey { get; set; }
}