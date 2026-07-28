using AIChatHub.Application.Features.Chat.Contracts;
using AIChatHub.Application.Models;

namespace AIChatHub.Application.Features.Chat.Services;

public interface IChatApplicationService
{
    Task<ChatResponse> GetResponseAsync(ChatRequest request);
    IAsyncEnumerable<ChatChunk> StreamResponseAsync(ChatRequest request);

}