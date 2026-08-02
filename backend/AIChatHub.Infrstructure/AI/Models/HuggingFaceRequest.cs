public class HuggingFaceRequest
{
    public string Inputs { get; set; } = string.Empty;

    public HuggingFaceParameters Parameters { get; set; } = new();
}


public class HuggingFaceParameters
{
    public int Max_New_Tokens { get; set; } = 512;

    public double Temperature { get; set; } = 0.7;
}