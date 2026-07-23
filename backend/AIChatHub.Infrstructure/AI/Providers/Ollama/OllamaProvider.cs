using System.Net.Http.Json;
using AIChatHub.Application.Interfaces;
using AIChatHub.Infrstructure.AI.Models;

namespace AIChatHub.Infrstructure.AI.Providers.Ollama;

public class OllamaProvider : IAIProvider
{
    private readonly HttpClient _httpClient;

    public OllamaProvider(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string> GetResponseAsync(string prompt)
    {
        var request = new OllamaGenerateRequest
        {
            Model = "phi3:mini",
            Prompt = prompt,
            Stream = false
        };

        var response = await _httpClient.PostAsJsonAsync("/api/generate", request);

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<OllamaGenerateResponse>();

        return result?.Response ?? string.Empty;
    }
}