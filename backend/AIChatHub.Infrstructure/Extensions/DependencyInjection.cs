using AIChatHub.Application.Interfaces;
using AIChatHub.Infrstructure.AI.Providers.Ollama;
using Microsoft.Extensions.DependencyInjection;

namespace AIChatHub.Infrstructure.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddHttpClient<IAIProvider, OllamaProvider>(client =>
        {
            client.BaseAddress = new Uri("http://localhost:11434");
        });

        return services;
    }
}