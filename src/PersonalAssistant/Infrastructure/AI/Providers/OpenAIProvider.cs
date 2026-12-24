using Microsoft.Extensions.AI;
using OpenAI;
using PersonalAssistant.Application.Constants;
using PersonalAssistant.Application.Interfaces;
using PersonalAssistant.Infrastructure.Configurations;

namespace PersonalAssistant.Infrastructure.AI.Providers;

public class OpenAIProvider : IAIClientProvider
{
    public string Name => AiConstants.OpenAIProviderName;

    public IChatClient Create(AIOptionsModel options)
    {
        var client = new OpenAIClient(options.ApiKey);

        return client
            .GetChatClient(options.Model)
            .AsIChatClient();
    }
}