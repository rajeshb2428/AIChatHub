
using AIChatHub.Application.Models;

namespace AIChatHub.Application.Interfaces;

public interface IAIProvider
{
    Task<string> GetResponseAsync(string prompt);
    IAsyncEnumerable<ChatChunk> StreamResponseAsync(string prompt);

}