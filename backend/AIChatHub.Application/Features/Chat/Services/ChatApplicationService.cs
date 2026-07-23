using AIChatHub.Application.Interfaces;
using AIChatHub.Application.Features.Chat.Contracts;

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
}