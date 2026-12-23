using Microsoft.Extensions.AI;

namespace PersonalAssistant.Agents
{
    public class PersonalAssistantAgent
    {
        public void start()
        {
            IChatClient chatClient = new OllamaChatClient();
        }
    }
}
