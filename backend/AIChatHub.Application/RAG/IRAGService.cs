public interface IRagService
{
    Task<string> GetAnswerAsync(
        string question);
}