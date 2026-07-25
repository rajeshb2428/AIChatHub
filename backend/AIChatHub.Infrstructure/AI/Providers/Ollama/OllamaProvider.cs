using System.Diagnostics;
using System.Net.Http.Json;
using AIChatHub.Application.Interfaces;
using AIChatHub.Infrastructure.AI.Configuration;
using AIChatHub.Infrstructure.AI.Models;
using Microsoft.Extensions.Options;

namespace AIChatHub.Infrstructure.AI.Providers.Ollama;

public class OllamaProvider : IAIProvider
{
    private readonly HttpClient _httpClient;
    private readonly IOptions<OllamaOptions> _options;
    public OllamaProvider(HttpClient httpClient, IOptions<OllamaOptions> options)
    {
        _httpClient = httpClient;
        _options = options;
    }

    public async Task<string> GetResponseAsync(string prompt)
    {
        var request = new OllamaGenerateRequest
        {
            Model = _options.Value.Model,// "phi3:mini",
            Prompt = prompt,
            Stream = false
        };
        var stopwatch = Stopwatch.StartNew();
        var response = await _httpClient.PostAsJsonAsync("/api/generate", request);
        stopwatch.Stop();
        Console.WriteLine($"Ollama took {stopwatch.ElapsedMilliseconds} ms");
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<OllamaGenerateResponse>();

        return result?.Response ?? string.Empty;
    }
}