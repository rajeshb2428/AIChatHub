using System.Text.Json.Serialization;

public class OpenAIStreamResponse
{
    [JsonPropertyName("choices")]
    public List<OpenAIStreamChoice> Choices { get; set; }
        = new();
}


public class OpenAIStreamChoice
{
    [JsonPropertyName("delta")]
    public OpenAIDelta Delta { get; set; }
        = new();
}


public class OpenAIDelta
{
    [JsonPropertyName("content")]
    public string? Content { get; set; }
}