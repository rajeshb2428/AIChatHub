using AIChatHub.Application.Interfaces;
using AIChatHub.Infrastructure.AI.Configuration;
using Microsoft.Extensions.Options;

public class LMStudioProvider //: IAIProvider
{
    private readonly HttpClient _httpClient;
    private readonly IOptions<LMStudioOptions> _options;
    public LMStudioProvider(HttpClient httpClient, IOptions<LMStudioOptions> options)
    {
        _httpClient = httpClient;
        _options = options;
    }

   
}