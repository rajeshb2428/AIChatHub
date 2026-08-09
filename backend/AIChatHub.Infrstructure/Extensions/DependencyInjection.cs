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


            services.AddHttpClient<OllamaProvider>(client =>
            {
                var options = configuration
                .GetSection(OllamaOptions.SectionName)
                .Get<OllamaOptions>();
                client.BaseAddress = new Uri(options!.BaseUrl);// new Uri("http://localhost:11434");
                client.Timeout = TimeSpan.FromMinutes(5);

            });

            services.AddHttpClient<HuggingFaceProvider>(client =>
            {
                var options = configuration
                .GetSection(HuggingFaceOptions.SectionName)
                .Get<HuggingFaceOptions>();
                client.BaseAddress = new Uri("https://router.huggingface.co");
                client.Timeout = TimeSpan.FromMinutes(5);
            });
        

            services.AddHttpClient<OpenAIProvider>(client =>
            {
                 var options = configuration
                .GetSection(OpenAIOptions.SectionName)
                .Get<OpenAIOptions>();
                client.BaseAddress = new Uri(options!.BaseUrl);
                client.Timeout = TimeSpan.FromMinutes(5);
            });
        
            services.AddHttpClient<AzureOpenAIProvider>(client =>
            {
                 var options = configuration
                .GetSection(AzureOpenAIOptions.SectionName)
                .Get<AzureOpenAIOptions>();
                client.BaseAddress = new Uri(options!.Endpoint);
                client.Timeout = TimeSpan.FromMinutes(5);
            });

            services.AddHttpClient<IEmbeddingProvider, PythonEmbeddingProvider>(
            client =>
            {
                client.BaseAddress =
                    new Uri("http://localhost:8001");

                client.Timeout =
                    TimeSpan.FromMinutes(5);
            });

            services.AddHttpClient<IVectorStore, ChromaVectorStore>(
            client =>
            {
                client.BaseAddress =
                    new Uri("http://localhost:8000");

                client.Timeout =
                    TimeSpan.FromMinutes(5);
            });

        return services;

    }
}