namespace AIChatHub.Application.Models;

public class ChatChunk
{
    public string Content { get; set; } = string.Empty;

    public bool IsCompleted { get; set; }
}