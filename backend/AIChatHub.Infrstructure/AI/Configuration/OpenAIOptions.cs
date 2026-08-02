public class OpenAIOptions
{
    public const string SectionName = "OpenAI";

    public string BaseUrl { get; set; } =
        "https://api.openai.com";

    public string ApiKey { get; set; } = string.Empty;

    public string Model { get; set; } =
        "gpt-4o-mini";
}