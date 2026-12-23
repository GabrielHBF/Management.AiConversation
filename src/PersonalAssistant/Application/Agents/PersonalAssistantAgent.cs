using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace PersonalAssistant.Application.Agents
{
    public class PersonalAssistantAgent(IChatClient chatClient)
    {
        private readonly AIAgent _agent = chatClient.AsAIAgent(
            name: "PersonalAssistant",
            instructions: "Você é meu assistente pessoal."
            );

        public async Task StartAsync()
        {
            Console.WriteLine("Assistente iniciado!");

            while (true)
            {
                Console.Write("Você: ");
                var message = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(message))
                    continue;

                if (message.Equals("sair", StringComparison.OrdinalIgnoreCase))
                    break;

                var response = await _agent.RunAsync(message);

                Console.WriteLine($"Assistente: {response}");
            }
        }
    }
}