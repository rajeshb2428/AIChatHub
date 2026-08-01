namespace AIChatHub.Application.Features.Chat.Contracts;

public class ChatRequest
{
    public string Message { get; set; } = string.Empty;
    public List<ConversationMessage> Messages { get; set; } = new();

}