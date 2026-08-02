using System.Net.Http.Json;
using System.Text.Json;
using AIChatHub.Application.Interfaces;
using AIChatHub.Application.Models;
using Microsoft.Extensions.Options;

public class OpenAIProvider : IAIProvider
{
    private readonly HttpClient _httpClient;
    private readonly OpenAIOptions _options;


    public OpenAIProvider(
        HttpClient httpClient,
        IOptions<OpenAIOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }


    public async Task<string> GetResponseAsync(
        List<ChatMessage> messages)
    {
         var request = new OpenAIChatRequest
        {
            Model = _options.Model,
            Stream = false,

            Messages = messages.Select(x =>
                new OpenAIMessage
                {
                    Role = x.Role,
                    Content = x.Content
                })
                .ToList()
        };


        using var httpRequest = new HttpRequestMessage(
            HttpMethod.Post,
            "/v1/chat/completions");


        httpRequest.Headers.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue(
                "Bearer",
                _options.ApiKey);


        httpRequest.Content =
            JsonContent.Create(request);


        var response =
            await _httpClient.SendAsync(httpRequest);


        if (!response.IsSuccessStatusCode)
        {
            var error =
                await response.Content.ReadAsStringAsync();

            throw new Exception(
                $"OpenAI Error: {response.StatusCode} - {error}");
        }


        var result =
            await response.Content
            .ReadFromJsonAsync<OpenAIChatResponse>();


        return result?
            .Choices
            .FirstOrDefault()?
            .Message
            .Content
            ?? string.Empty;
    }


    public async IAsyncEnumerable<ChatChunk> StreamResponseAsync(
        List<ChatMessage> messages)
    {
         var request = new OpenAIChatRequest
        {
            Model = _options.Model,
            Stream = true,

            Messages = messages.Select(x =>
                new OpenAIMessage
                {
                    Role = x.Role,
                    Content = x.Content
                })
                .ToList()
        };


        using var httpRequest =
            new HttpRequestMessage(
                HttpMethod.Post,
                "/v1/chat/completions");


        httpRequest.Headers.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue(
                "Bearer",
                _options.ApiKey);


        httpRequest.Content =
            JsonContent.Create(request);


        var response =
            await _httpClient.SendAsync(
                httpRequest,
                HttpCompletionOption.ResponseHeadersRead);


        response.EnsureSuccessStatusCode();


        var stream =
            await response.Content.ReadAsStreamAsync();


        using var reader =
            new StreamReader(stream);


        while (!reader.EndOfStream)
        {
            var line =
                await reader.ReadLineAsync();


            if (string.IsNullOrWhiteSpace(line))
                continue;


            if (line.StartsWith("data:"))
            {
                var data =
                    line.Replace("data:", "").Trim();


                if (data == "[DONE]")
                    break;


                var chunk =
                    JsonSerializer.Deserialize
                    <OpenAIStreamResponse>(data);


                var content =
                    chunk?
                    .Choices
                    .FirstOrDefault()?
                    .Delta?
                    .Content;


                if (!string.IsNullOrEmpty(content))
                {
                    yield return new ChatChunk
                    {
                        Content = content,
                        IsCompleted = false
                    };
                }
            }
        }


        yield return new ChatChunk
        {
            Content = string.Empty,
            IsCompleted = true
        };
    }
}