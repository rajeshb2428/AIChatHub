using System.Net.Http.Json;
using System.Text.Json;

public class PythonEmbeddingProvider : IEmbeddingProvider
{
    private readonly HttpClient _httpClient;


    public PythonEmbeddingProvider(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }


    public async Task<float[]> GenerateEmbeddingAsync(string text)
    {
        var request = new
        {
            text = text
        };


        var response =
            await _httpClient.PostAsJsonAsync(
                "/embed",
                request);


        response.EnsureSuccessStatusCode();


        var result =
            await response.Content
            .ReadFromJsonAsync<EmbeddingResponse>();


        return result?.Embedding 
               ?? Array.Empty<float>();
    }
}


public class EmbeddingResponse
{
    public float[] Embedding { get; set; }
        = Array.Empty<float>();
}