using AIChatHub.Application.Features.Chat.Contracts;

namespace AIChatHub.Application.Features.Chat.Services;

public interface IChatApplicationService
{
    Task<ChatResponse> GetResponseAsync(ChatRequest request);
}