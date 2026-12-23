using Microsoft.Extensions.AI;
using PersonalAssistant.CrossCutting.Configurations;

namespace PersonalAssistant.Application.Interfaces;

public interface IAIClientProvider
{
    string Name { get; }

    IChatClient Create(AIOptionsModel options);
}