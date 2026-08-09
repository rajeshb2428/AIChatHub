using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/rag-test")]
public class RAGTestController : ControllerBase
{
    private readonly IVectorStore _vectorStore;
    private readonly IEmbeddingProvider _embeddingProvider;


    public RAGTestController(
        IVectorStore vectorStore,
        IEmbeddingProvider embeddingProvider)
    {
        _vectorStore = vectorStore;
        _embeddingProvider = embeddingProvider;
    }


    [HttpPost("add")]
    public async Task<IActionResult> Add()
    {
        var text =
            "Dependency Injection allows loose coupling between classes in ASP.NET Core";


        var embedding =
            await _embeddingProvider
            .GenerateEmbeddingAsync(text);


        var chunk = new DocumentChunk
        {
            Id = Guid.NewGuid().ToString(),

            Content = text,

            Source = "test.txt",

            Embedding = embedding
        };

        Console.WriteLine("In vector store block");
        await _vectorStore.AddAsync(chunk);


        return Ok(new
        {
            message = "Document added",
            vectorSize = embedding.Length
        });
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search(
        string question)
    {
        var embedding =
            await _embeddingProvider
            .GenerateEmbeddingAsync(question);


        var results =
            await _vectorStore.SearchAsync(
                embedding,
                3);


        return Ok(results);
    }
}