using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using PersonalAssistant.Application.Interfaces;
using PersonalAssistant.Infrastructure.AI.Providers;
using PersonalAssistant.Infrastructure.Configurations;

namespace PersonalAssistant.CrossCutting.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddAIOptions(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<AIOptionsModel>(configuration.GetSection("AIOptionsModel"));

            services.AddSingleton<IAIClientProvider, OllamaProvider>();
            services.AddSingleton<IAIClientProvider, GeminiProvider>();
            services.AddSingleton<IAIClientProvider, NvidiaProvider>();
            services.AddSingleton<IAIClientProvider, OpenAIProvider>();
            services.AddSingleton<IAIClientProvider, GrokProvider>();

            services.AddSingleton<IChatClient>(sp =>
            {
                var options = sp
                    .GetRequiredService<IOptions<AIOptionsModel>>()
                    .Value;

                var provider = sp
                    .GetServices<IAIClientProvider>()
                    .FirstOrDefault(p =>
                        p.Name.Equals(
                            options.Provider,
                            StringComparison.OrdinalIgnoreCase));

                if (provider is null)
                {
                    throw new NotSupportedException(
                        $"AI Provider '{options.Provider}' não suportado.");
                }

                return provider.Create(options);
            });

            return services;
        }
    }
}