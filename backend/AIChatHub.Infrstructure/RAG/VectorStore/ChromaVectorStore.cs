using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;


public class ChromaVectorStore : IVectorStore
{
    private readonly HttpClient _httpClient;
    private readonly ChromaOptions _options;

    private string? _collectionId;


    public ChromaVectorStore(
        HttpClient httpClient,
        IOptions<ChromaOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }


    private async Task<string> GetCollectionIdAsync()
    {
        if (_collectionId != null)
            return _collectionId;

        Console.WriteLine($"the url is , {_httpClient.BaseAddress}, the data is {_options.Tenant}, {_options.Database}, {_options.CollectionName}");
        
        // var collections =
        //     await _httpClient.GetFromJsonAsync<List<ChromaCollection>>(
        //         $"/api/v2/collections/{_options.Tenant}:{_options.Database}:{_options.CollectionName}");


 var collectionsUrl =
        $"/api/v2/tenants/{_options.Tenant}" +
        $"/databases/{_options.Database}" +
        "/collections";

//  var collectionsUrl =
//         $"/api/v2/tenants/default_tenant/databases/default_database/collections";

    var collections =
        await _httpClient
        .GetFromJsonAsync<List<ChromaCollection>>(
            collectionsUrl);

        var existing =
            collections?
            .FirstOrDefault(x =>
                x.Name == _options.CollectionName);


        if(existing != null)
        {
            _collectionId = existing.Id;
            return _collectionId;
        }
        
        Console.WriteLine("this is success");

        var response =
            await _httpClient.PostAsJsonAsync(
            $"/api/v2/tenants/{_options.Tenant}/databases/{_options.Database}/collections",
            new
            {
                name = _options.CollectionName
            });



        response.EnsureSuccessStatusCode();


        var collection =
            await response.Content
            .ReadFromJsonAsync<ChromaCollection>();


        _collectionId = collection!.Id;


        return _collectionId;
    }



    public async Task AddAsync(
        DocumentChunk chunk)
    {
        var collectionId =
            await GetCollectionIdAsync();


        var request = new
        {
            ids = new[]
            {
                chunk.Id
            },


            documents = new[]
            {
                chunk.Content
            },


            embeddings = new[]
            {
                chunk.Embedding
            },


            metadatas = new[]
            {
                new
                {
                    source = chunk.Source
                }
            }
        };


        var response =
            await _httpClient.PostAsJsonAsync(
            $"/api/v2/tenants/{_options.Tenant}/databases/{_options.Database}/collections/{collectionId}/add",
            request);


        response.EnsureSuccessStatusCode();
    }



    public async Task<List<DocumentChunk>> SearchAsync(
        float[] embedding,
        int limit = 5)
    {

        var collectionId =
            await GetCollectionIdAsync();


        var request = new
        {
            query_embeddings = new[]
            {
                embedding
            },


            n_results = limit
        };


        var response =
            await _httpClient.PostAsJsonAsync(
           $"/api/v2/tenants/{_options.Tenant}/databases/{_options.Database}/collections/{collectionId}/query",
            request);


        response.EnsureSuccessStatusCode();


        var result =
            await response.Content
            .ReadFromJsonAsync<ChromaQueryResponse>();


        var documents =
            new List<DocumentChunk>();


        if(result?.Documents == null)
            return documents;



        for(int i=0;i<result.Documents[0].Count;i++)
        {
            documents.Add(
                new DocumentChunk
                {
                    Id =
                    result.Ids[0][i],

                    Content =
                    result.Documents[0][i],

                    Source =
                    result.Metadatas[0][i]
                    ["source"]
                    .ToString()
                });
        }


        return documents;
    }
}