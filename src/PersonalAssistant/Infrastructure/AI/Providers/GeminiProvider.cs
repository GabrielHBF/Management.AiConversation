using Google.GenAI;
using Microsoft.Extensions.AI;
using PersonalAssistant.Application.Constants;
using PersonalAssistant.Application.Interfaces;
using PersonalAssistant.Infrastructure.Configurations;

namespace PersonalAssistant.Infrastructure.AI.Providers;

public class GeminiProvider : IAIClientProvider
{
    public string Name => AiConstants.GeminiProviderName;

    public IChatClient Create(AIOptionsModel options)
    {
        var chatClient = new Client(vertexAI: false, apiKey: options.ApiKey);

        return chatClient.AsIChatClient(options.Model);
    }
}