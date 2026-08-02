using System.Net.Http.Json;
using System.Text.Json;
using AIChatHub.Application.Interfaces;
using AIChatHub.Application.Models;
using Microsoft.Extensions.Options;

public class AzureOpenAIProvider : IAIProvider
{
    private readonly HttpClient _httpClient;
    private readonly AzureOpenAIOptions _options;


    public AzureOpenAIProvider(
        HttpClient httpClient,
        IOptions<AzureOpenAIOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }
    public async Task<string> GetResponseAsync(
    List<ChatMessage> messages)
    {
        var request = new OpenAIChatRequest
        {
            Stream = false,

            Messages = messages.Select(x =>
                new OpenAIMessage
                {
                    Role = x.Role,
                    Content = x.Content
                })
                .ToList()
        };


        var url =
            $"/openai/deployments/{_options.DeploymentName}" +
            $"/chat/completions" +
            $"?api-version={_options.ApiVersion}";


        using var httpRequest =
            new HttpRequestMessage(
                HttpMethod.Post,
                url);


        httpRequest.Headers.Add(
            "api-key",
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
                $"Azure OpenAI Error: {response.StatusCode} - {error}");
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
            Stream = true,

            Messages = messages.Select(x =>
                new OpenAIMessage
                {
                    Role = x.Role,
                    Content = x.Content
                })
                .ToList()
        };


        var url =
            $"/openai/deployments/{_options.DeploymentName}" +
            $"/chat/completions" +
            $"?api-version={_options.ApiVersion}";


        using var httpRequest =
            new HttpRequestMessage(
                HttpMethod.Post,
                url);


        httpRequest.Headers.Add(
            "api-key",
            _options.ApiKey);


        httpRequest.Content =
            JsonContent.Create(request);


        var response =
            await _httpClient.SendAsync(
                httpRequest,
                HttpCompletionOption.ResponseHeadersRead);


        if (!response.IsSuccessStatusCode)
        {
            var error =
                await response.Content.ReadAsStringAsync();

            throw new Exception(
                $"Azure OpenAI Error: {response.StatusCode} - {error}");
        }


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


            if (!line.StartsWith("data:"))
                continue;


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


        yield return new ChatChunk
        {
            Content = string.Empty,
            IsCompleted = true
        };
    }
}