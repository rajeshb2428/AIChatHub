public class ChromaQueryResponse
{
    public List<List<string>> Documents {get;set;}
        = new();


    public List<List<string>> Ids {get;set;}
        = new();


    public List<List<Dictionary<string,object>>> Metadatas 
        {get;set;}
        = new();
}