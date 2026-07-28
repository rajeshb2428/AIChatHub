using AIChatHub.Application.Interfaces;
using AIChatHub.Application.Features.Chat.Contracts;
using AIChatHub.Application.Models;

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
        await foreach (var chunk in _aiProvider.StreamResponseAsync(request.Message))
        {
            yield return chunk;
        }
    }
}