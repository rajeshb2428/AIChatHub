using System.Net.Http.Json;
using System.Text;
using AIChatHub.Application.Interfaces;
using AIChatHub.Application.Models;
using AIChatHub.Infrastructure.AI.Configuration;
using Microsoft.Extensions.Options;

public class HuggingFaceProvider : IAIProvider
{
    private readonly HttpClient _httpClient;
    private readonly HuggingFaceOptions _options;


    public HuggingFaceProvider(
        HttpClient httpClient,
        IOptions<HuggingFaceOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }


    public async Task<string> GetResponseAsync(
        List<ChatMessage>  messages)
    {
        var prompt = BuildPrompt(messages);


        var request = new HuggingFaceRequest
        {
            Inputs = prompt
        };


        using var httpRequest = new HttpRequestMessage(
            HttpMethod.Post,
            $"/models/{_options.Model}");


        httpRequest.Headers.Add(
            "Authorization",
            $"Bearer {_options.ApiKey}");


        httpRequest.Content =
            JsonContent.Create(request);


        var response =
            await _httpClient.SendAsync(httpRequest);


        response.EnsureSuccessStatusCode();


        var result =
            await response.Content
            .ReadFromJsonAsync<List<HuggingFaceResponse>>();


        return result?
            .FirstOrDefault()?
            .Generated_Text
            ?? string.Empty;
        }


        public async IAsyncEnumerable<ChatChunk> StreamResponseAsync(
            List<ChatMessage>  messages)
        {
            var prompt = BuildPrompt(messages);


        var request = new HuggingFaceRequest
        {
            Inputs = prompt
        };


        // using var httpRequest = new HttpRequestMessage(
        //     HttpMethod.Post,
        //     $"/models/{_options.Model}");

            using var httpRequest = new HttpRequestMessage(
    HttpMethod.Post,
    $"/hf-inference/models/{_options.Model}");

        Console.WriteLine("Model:"+ _options.Model);

        httpRequest.Headers.Add(
            "Authorization",
            $"Bearer {_options.ApiKey}");


        httpRequest.Content =
            JsonContent.Create(request);


        var response =
            await _httpClient.SendAsync(httpRequest);


        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();

            throw new Exception(
                $"HuggingFace Error: {response.StatusCode} - {error}");
        }


        var result =
            await response.Content
            .ReadFromJsonAsync<List<HuggingFaceResponse>>();


        var text =
            result?
            .FirstOrDefault()?
            .Generated_Text
            ?? string.Empty;


        yield return new ChatChunk
        {
            Content = text,
            IsCompleted = true
        };
    }
    private string BuildPrompt(
    List<ChatMessage> messages)
    {
        var builder = new StringBuilder();


        foreach(var message in messages)
        {
            builder.AppendLine(
                $"{message.Role}: {message.Content}");
        }


        builder.AppendLine("assistant:");

        return builder.ToString();
    }
}