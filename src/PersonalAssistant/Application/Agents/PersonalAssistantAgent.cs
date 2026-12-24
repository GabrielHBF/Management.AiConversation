using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using PersonalAssistant.Application.Constants;
using PersonalAssistant.Infrastructure.AI.Tools;

namespace PersonalAssistant.Application.Agents
{
    public class PersonalAssistantAgent
    {
        private readonly ShellToolSession _shell;
        private readonly AIAgent _agent;

        public PersonalAssistantAgent(IChatClient chatClient)
        {
            var workspace = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                AiConstants.WorkspaceFolderName);

            _shell = new ShellToolSession(workspace);

            var promptPath = Path.Combine(AppContext.BaseDirectory, "Prompts", AiConstants.SystemPromptFileName);
            var systemPrompt = File.ReadAllText(promptPath);

            _agent = chatClient.AsAIAgent(
                new ChatClientAgentOptions
                {
                    ChatOptions = new ChatOptions
                    {
                        Instructions = systemPrompt,
                        Tools = [_shell.Tool]
                    },

                    AIContextProviders = [
                        _shell.EnvironmentProvider
                    ]
                });
        }

        public async Task StartAsync()
        {
            Console.WriteLine("Assistente iniciado!");

            var session = await _agent.CreateSessionAsync();

            while (true)
            {
                Console.Write("Você: ");
                var message = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(message))
                    continue;

                if (message.Equals(
                    "sair",
                    StringComparison.OrdinalIgnoreCase))
                    break;

                var response = await _agent.RunAsync(
                    message, session);

                Console.WriteLine($"Assistente: {response}");
            }
        }

        public ValueTask DisposeAsync()
        {
            return _shell.DisposeAsync();
        }
    }
}