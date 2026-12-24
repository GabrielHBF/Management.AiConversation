using Microsoft.Extensions.AI;
using OpenAI.Chat;
using PersonalAssistant.Application.Constants;
using PersonalAssistant.Application.Interfaces;
using PersonalAssistant.Infrastructure.Configurations;
using System.ClientModel;

namespace PersonalAssistant.Infrastructure.AI.Providers;

public class NvidiaProvider : IAIClientProvider
{
    public string Name => AiConstants.NvidiaProviderName;

    public IChatClient Create(AIOptionsModel options)
    {
        var chatClient = new ChatClient(
            model: options.Model,
            credential: new ApiKeyCredential(options.ApiKey ?? string.Empty),
            options: new OpenAI.OpenAIClientOptions
            {
                Endpoint = new Uri(options.Endpoint ?? string.Empty)
            }
        );

        return chatClient.AsIChatClient();
    }
}