using AIChatHub.Application.Interfaces;
using AIChatHub.Infrstructure.AI.Providers.Ollama;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

public class AIProviderFactory : IAIProviderFactory
{
    private readonly IServiceProvider _serviceProvider;
    private readonly AIProviderOptions _options;


    public AIProviderFactory(
        IServiceProvider serviceProvider,
        IOptions<AIProviderOptions> options)
    {
        _serviceProvider = serviceProvider;
        _options = options.Value;
    }


    public IAIProvider CreateProvider()
    {
        return _options.Provider.ToLower() switch
        {
            "ollama" =>
                _serviceProvider
                .GetRequiredService<OllamaProvider>(),


            "openai" =>
                _serviceProvider
                .GetRequiredService<OpenAIProvider>(),


            "azureopenai" =>
                _serviceProvider
                .GetRequiredService<AzureOpenAIProvider>(),


            _ =>
                throw new InvalidOperationException(
                    $"Unsupported AI Provider: {_options.Provider}")
        };
    }
}