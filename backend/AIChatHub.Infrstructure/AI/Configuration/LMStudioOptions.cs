namespace AIChatHub.Infrastructure.AI.Configuration;

public class LMStudioOptions
{
    public const string SectionName = "LMStudio";

    public string BaseUrl { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;
}