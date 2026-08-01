using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json;
using AIChatHub.Application.Interfaces;
using AIChatHub.Application.Models;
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
    public async IAsyncEnumerable<ChatChunk> StreamResponseAsync(string prompt)
    {
        var request = new OllamaGenerateRequest
        {
            // Model = _options.Value.Model,
            // Prompt = prompt,
            // Stream = true
             Model = _options.Value.Model,
            Stream = true,
            Messages = new()
            {
                new OllamaMessage
                {
                    Role = "user",
                    Content = prompt
                }
            }
        };

        // var response = await _httpClient.PostAsJsonAsync(
        //     "/api/generate",
        //     request);

        var httpRequest = new HttpRequestMessage(
    HttpMethod.Post,
    "/api/chat");

httpRequest.Content = JsonContent.Create(request);

var response = await _httpClient.SendAsync(
    httpRequest,
    HttpCompletionOption.ResponseHeadersRead);

response.EnsureSuccessStatusCode();

        Console.WriteLine($"Ollama response {response.Content.ReadAsStreamAsync()} ms");

        var stream = await response.Content.ReadAsStreamAsync();

        using var reader = new StreamReader(stream);

        while (!reader.EndOfStream)
        {
            var line = await reader.ReadLineAsync();
// Console.WriteLine($"RAW LINE: {line}");
            if (string.IsNullOrWhiteSpace(line))
                continue;

            var chunk =
                JsonSerializer.Deserialize<OllamaGenerateResponse>(line);
        // Console.WriteLine($"Ollama chunk {chunk?.Message?.Content}");

            yield return new ChatChunk
            {
                Content = chunk?.Message?.Content    ?? "",
                IsCompleted = chunk?.Done ?? false
            };
        }
    }
}