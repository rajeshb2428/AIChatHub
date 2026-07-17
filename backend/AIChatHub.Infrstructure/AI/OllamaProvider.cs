using System.Net.Http.Json;
using AIChatHub.Application.Interfaces;

namespace AIChatHub.Infrastructure.AI;

public class OllamaProvider : IAIProvider
{
    private readonly HttpClient _httpClient;

    public OllamaProvider(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }


    public async Task<string> GetResponseAsync(string message)
    {
        var request = new
        {
            model = "phi3:mini",
            prompt = message,
            stream = false
        };


        var response = await _httpClient.PostAsJsonAsync(
            "http://localhost:11434/api/generate",
            request);


        var result = await response.Content
            .ReadFromJsonAsync<OllamaResponse>();


        return result?.Response ?? "";
    }


    private class OllamaResponse
    {
        public string Response { get; set; } = "";
    }
}