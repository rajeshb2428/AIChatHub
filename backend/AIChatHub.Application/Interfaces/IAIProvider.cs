
using AIChatHub.Application.Models;

namespace AIChatHub.Application.Interfaces;

// public interface IAIProvider
// {
//     Task<string> GetResponseAsync(string prompt);
//     IAsyncEnumerable<ChatChunk> StreamResponseAsync(string prompt);

// }

public interface IAIProvider
{
    Task<string> GetResponseAsync(
        List<ChatMessage> messages);


    IAsyncEnumerable<ChatChunk> StreamResponseAsync(
        List<ChatMessage> messages);
}