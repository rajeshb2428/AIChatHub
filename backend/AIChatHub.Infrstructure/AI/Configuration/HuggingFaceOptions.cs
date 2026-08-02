namespace AIChatHub.Infrastructure.AI.Configuration;

public class HuggingFaceOptions
{
    public const string SectionName = "HuggingFace";

    public string BaseUrl { get; set; } = string.Empty;
        // "https://api-inference.huggingface.co";

    public string Model { get; set; } = string.Empty;

    public string ApiKey { get; set; } = string.Empty;
}