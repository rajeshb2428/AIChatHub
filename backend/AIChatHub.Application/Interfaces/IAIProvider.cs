namespace AIChatHub.Application.Interfaces;

public interface IAIProvider
{
    Task<string> GetResponseAsync(string message);
}