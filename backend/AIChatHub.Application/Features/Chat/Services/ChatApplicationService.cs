using AIChatHub.Application.Interfaces;
using AIChatHub.Application.Features.Chat.Contracts;
using AIChatHub.Application.Models;
using System.Text;

namespace AIChatHub.Application.Features.Chat.Services;

public class ChatApplicationService : IChatApplicationService
{
    private readonly IAIProvider _aiProvider;

    public ChatApplicationService(IAIProvider aiProvider)
    {
        _aiProvider = aiProvider;
    }

    public async Task<ChatResponse> GetResponseAsync(ChatRequest request)
    {
        var response = await _aiProvider.GetResponseAsync(request.Message);

        return new ChatResponse
        {
            Response = response
        };
    }
    public async IAsyncEnumerable<ChatChunk> StreamResponseAsync(ChatRequest request)
    {
        var prompt = BuildPrompt(request);
       
        await foreach (var chunk in _aiProvider.StreamResponseAsync(prompt))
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