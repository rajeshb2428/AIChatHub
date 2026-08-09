public interface IVectorStore
{
    Task AddAsync(
        DocumentChunk chunk);


    Task<List<DocumentChunk>> SearchAsync(
        float[] embedding,
        int limit = 5);
}