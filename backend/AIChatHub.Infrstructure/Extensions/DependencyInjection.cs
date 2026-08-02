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
        Console.WriteLine("AIProviderOptions.SectionName"
        + AIProviderOptions.SectionName);

        var provider = configuration
    .GetSection(AIProviderOptions.SectionName)
    .Get<AIProviderOptions>();

        if (provider?.Provider == "Ollama")
        {
            Console.WriteLine(" I am in Ollama");
            var options = configuration
            .GetSection(OllamaOptions.SectionName)
            .Get<OllamaOptions>();

            services.AddHttpClient<IAIProvider, OllamaProvider>(client =>
            {
            client.BaseAddress = new Uri(options!.BaseUrl);// new Uri("http://localhost:11434");
            client.Timeout = TimeSpan.FromMinutes(5);

            });
        }
        else if(provider?.Provider == "HuggingFace")
        {
             var options = configuration
            .GetSection(HuggingFaceOptions.SectionName)
            .Get<HuggingFaceOptions>();
            Console.WriteLine(" I am in hugging face"+options!.BaseUrl);

            services.AddHttpClient<IAIProvider, HuggingFaceProvider>(client =>
            {
                client.BaseAddress = new Uri("https://router.huggingface.co");
                client.Timeout = TimeSpan.FromMinutes(5);
            });
        }
        else if(provider?.Provider == "OpenAI")
        {
             var options = configuration
            .GetSection(OpenAIOptions.SectionName)
            .Get<OpenAIOptions>();

            services.AddHttpClient<IAIProvider, OpenAIProvider>(client =>
            {
                client.BaseAddress = new Uri(options.BaseUrl);
                client.Timeout = TimeSpan.FromMinutes(5);
            });
        }

        return services;
    }
}