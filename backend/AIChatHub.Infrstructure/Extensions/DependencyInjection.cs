using AIChatHub.Application.Interfaces;
using AIChatHub.Infrastructure.AI.Configuration;
using AIChatHub.Infrstructure.AI.Providers.Ollama;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace AIChatHub.Infrstructure.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
          var options = configuration
        .GetSection(OllamaOptions.SectionName)
        .Get<OllamaOptions>();
        services.AddHttpClient<IAIProvider, OllamaProvider>(client =>
        {
            client.BaseAddress = new Uri(options!.BaseUrl);// new Uri("http://localhost:11434");
                client.Timeout = TimeSpan.FromMinutes(5);

        });

        return services;
    }
}