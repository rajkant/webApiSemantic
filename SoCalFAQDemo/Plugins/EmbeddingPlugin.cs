using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Memory;
using System.ComponentModel;

#pragma warning disable
public class EmbeddingPlugin
{
    private ISemanticTextMemory _memory;

    public EmbeddingPlugin(ISemanticTextMemory memory)
    {
        _memory = memory;
    }

    [KernelFunction, Description("Find details of Billing, Help, FAQ, How to, Profile and Care")]
    public async Task<List<string>> GetSolarSystemInfo([Description("Find details of Billing, Help, FAQ, How to, Profile and Care")] string userInput)
    {
        var memories = _memory.SearchAsync("FAQ", userInput, limit: 3, minRelevanceScore: 0.6);

        List<string> recommend = new();
        await foreach (var res in memories)
        {
            recommend.Add(res.Metadata.Text);
        }
        return recommend;
    }
}
