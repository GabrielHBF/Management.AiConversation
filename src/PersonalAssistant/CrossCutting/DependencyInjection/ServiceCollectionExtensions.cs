using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using PersonalAssistant.CrossCutting.Configurations;

namespace PersonalAssistant.CrossCutting.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddAIOptions(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<AIOptionsModel>(configuration.GetSection("AIOptions"));

            services.AddSingleton<IChatClient>(sp =>
            {
                var options = sp.GetRequiredService<IOptions<AIOptionsModel>>()
                .Value;

                return options.Provider switch
                {
                    "Ollama" => new Creat
                }
            })
            return services;
        }
    }
}