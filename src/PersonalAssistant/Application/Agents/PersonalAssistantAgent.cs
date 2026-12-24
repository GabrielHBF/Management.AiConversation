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
                Console.Write("\nVocê: ");
                var message = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(message))
                    continue;

                if (message.Equals("sair", StringComparison.OrdinalIgnoreCase))
                    break;

                var response = await _agent.RunAsync(message, session);

                while (true)
                {
                    var approvals = response.Messages
                        .SelectMany(m => m.Contents)
                        .OfType<ToolApprovalRequestContent>()
                        .ToList();

                    Console.WriteLine(
                        $"[DEBUG] Aprovações pendentes: {approvals.Count}");

                    if (approvals.Count == 0)
                    {
                        Console.WriteLine($"\nAssistente: {response}");
                        break;
                    }

                    var approvalMessages = new List<ChatMessage>();

                    foreach (var approval in approvals)
                    {
                        var toolCall = (FunctionCallContent)approval.ToolCall;

                        Console.WriteLine("\nSolicitação de ferramenta:");
                        Console.WriteLine($"Nome: {toolCall.Name}");
                        Console.WriteLine($"Argumentos: {toolCall.Arguments}");

                        Console.Write("\nAutorizar execução? (sim/não): ");

                        var answer = Console.ReadLine()?.Trim();

                        bool approved =
                            answer?.Equals("sim", StringComparison.OrdinalIgnoreCase) == true ||
                            answer?.Equals("s", StringComparison.OrdinalIgnoreCase) == true ||
                            answer == "1";

                        approvalMessages.Add(
                            new ChatMessage(
                                ChatRole.User,
                                [approval.CreateResponse(approved)]
                            )
                        );
                    }

                    response = await _agent.RunAsync(
                        approvalMessages,
                        session
                    );
                }
            }
        }

        public ValueTask DisposeAsync()
        {
            return _shell.DisposeAsync();
        }
    }
}