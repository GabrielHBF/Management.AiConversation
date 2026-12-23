namespace PersonalAssistant.Infrastructure.Configurations;

public class AIOptionsModel
{
    public required string Provider { get; set; }
    public required string Model { get; set; }
    public required string Endpoint { get; set; }
    public string? ApiKey { get; set; }
}