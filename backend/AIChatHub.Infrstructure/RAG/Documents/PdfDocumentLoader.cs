using System.Text;

public class PdfDocumentLoader : IDocumentLoader
{
    public async Task<string> LoadAsync(string filePath)
    {
        var builder = new StringBuilder();

        // using var pdf =
        //     PdfDocument.Open(filePath);


        // foreach(var page in pdf.GetPages())
        // {
        //     builder.AppendLine(
        //         page.Text);
        // }

        return builder.ToString();
    }
}

public interface IDocumentLoader
{
    Task<string> LoadAsync(string filePath);
}