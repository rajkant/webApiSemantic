using Microsoft.SemanticKernel.Memory;
using UglyToad.PdfPig;

#pragma warning disable SKEXP0001, SKEXP0010, SKEXP0020, SKEXP0050
namespace WebApiSemantic
{
    public interface IStartupTask
    {
        Task EmbedData(ISemanticTextMemory memory);
    }

    public class Startup: IStartupTask
    {
        public async Task EmbedData(ISemanticTextMemory memory)
        {
            Console.WriteLine("Embedding PDF Started.");

            var files = Directory.EnumerateFiles(@"Data").Where(file => file.EndsWith(".pdf"));

            foreach (string file in files)
            {
                var fn = Path.GetFileNameWithoutExtension(file);
                using (PdfDocument document = PdfDocument.Open(file))
                {
                    int pageCount = document.NumberOfPages;
                    foreach (var page in document.GetPages())
                    {
                        string text = page.Text;
                        if (!string.IsNullOrEmpty(page.Text))
                        {
                            await memory.SaveInformationAsync("FAQ", id: fn + $"page{page.Number}", text: page.Text);
                        }
                    }
                }
            }

            Console.WriteLine("Embedding PDF Ended.");
        }
    }
}
