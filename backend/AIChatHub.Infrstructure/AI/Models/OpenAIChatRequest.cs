using System.Text.Json.Serialization;

public class OpenAIChatRequest
{
    [JsonPropertyName("model")]
    public string Model { get; set; } = string.Empty;


    [JsonPropertyName("messages")]
    public List<OpenAIMessage> Messages { get; set; } = new();


    [JsonPropertyName("stream")]
    public bool Stream { get; set; }
}


public class OpenAIMessage
{
    [JsonPropertyName("role")]
    public string Role { get; set; } = string.Empty;


    [JsonPropertyName("content")]
    public string Content { get; set; } = string.Empty;
}