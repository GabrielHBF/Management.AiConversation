using Microsoft.Extensions.AI;
using OllamaSharp;
using PersonalAssistant.Application.Constants;
using PersonalAssistant.Application.Interfaces;
using PersonalAssistant.Infrastructure.Configurations;

namespace PersonalAssistant.Infrastructure.AI.Providers;

public class OllamaProvider : IAIClientProvider
{
    public string Name => AiConstants.OllamaProviderName;
    public IChatClient Create(AIOptionsModel options)
    {
        return new OllamaApiClient(
            new Uri(options.Endpoint ?? string.Empty),
            options.Model);
    }
}