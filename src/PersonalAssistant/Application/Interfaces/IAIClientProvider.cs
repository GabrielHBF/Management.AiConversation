using Microsoft.Extensions.AI;
using PersonalAssistant.Infrastructure.Configurations;

namespace PersonalAssistant.Application.Interfaces;

public interface IAIClientProvider
{
    string Name { get; }

    IChatClient Create(AIOptionsModel options);
}