using System.Text.Json.Serialization;

namespace AIChatHub.Infrstructure.AI.Models;

public class OllamaGenerateResponse
{
    [JsonPropertyName("response")]
    public string Response { get; set; } = string.Empty;
    public bool Done { get; set; }
    [JsonPropertyName("message")]
        public OllamaMessage Message { get; set; } = new();


}