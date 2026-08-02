using System.Text.Json.Serialization;

namespace AIChatHub.Infrstructure.AI.Models;

public class OllamaGenerateRequest
{
    public string Model { get; set; } = string.Empty;

    public List<ChatMessage> Prompt { get; set; } = new();

    public bool Stream { get; set; } = false;
        public List<OllamaMessage> Messages { get; set; }
        = new();
}

public class OllamaMessage
{
[JsonPropertyName("role")]
    public string Role {get;set;} = "";

[JsonPropertyName("content")]
    public string Content {get;set;} = "";
}