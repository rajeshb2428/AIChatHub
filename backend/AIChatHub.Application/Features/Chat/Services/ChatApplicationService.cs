using AIChatHub.Application.Interfaces;
using AIChatHub.Application.Features.Chat.Contracts;
using AIChatHub.Application.Models;
using System.Text;

namespace AIChatHub.Application.Features.Chat.Services;

public class ChatApplicationService : IChatApplicationService
{
    private readonly IAIProviderFactory _providerFactory;
    private readonly IAIProvider _aiProvider;

    public ChatApplicationService(IAIProviderFactory providerFactory)
    {
        _providerFactory = providerFactory;
        _aiProvider = _providerFactory.CreateProvider();
    }

    public async Task<ChatResponse> GetResponseAsync(ChatRequest request)
    {
        var messages = request.Messages
        .Select(x => new ChatMessage
        {
            Role = x.Role,
            Content = x.Content
        })
        .ToList();
        var response = await _aiProvider.GetResponseAsync(messages);

        return new ChatResponse
        {
            Response = response
        };
    }
    public async IAsyncEnumerable<ChatChunk> StreamResponseAsync(ChatRequest request)
    {
        // var prompt = BuildPrompt(request);

           var messages = request.Messages
        .Select(x => new ChatMessage
        {
            Role = x.Role,
            Content = x.Content
        })
        .ToList();
       
        await foreach (var chunk in _aiProvider.StreamResponseAsync(messages))
        {
            yield return chunk;
        }
    }

    private string BuildPrompt(ChatRequest request)
    {
        var builder = new StringBuilder();

        foreach (var message in request.Messages)
        {
            builder.AppendLine(
                $"{message.Role}: {message.Content}");
            builder.AppendLine();
        }

        builder.AppendLine($"User: {request.Message}");

        builder.AppendLine();

        builder.Append("Assistant:");

        return builder.ToString();
    }
}