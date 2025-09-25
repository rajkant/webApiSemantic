using Microsoft.AspNetCore.Mvc;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace WebApiSemantic.Controllers;

#pragma warning disable SKEXP0001, SKEXP0010, SKEXP0020, SKEXP0050
[ApiController]
[Route("[controller]")]
public class ChatController : ControllerBase
{
    private IChatCompletionService _chatCompletionService;
    private Kernel _kernel;
    private readonly ILogger<ChatController> _logger;

    public ChatController(ILogger<ChatController> logger, IChatCompletionService chatCompletionService, Kernel kernel)
    {
        _logger = logger;
        _chatCompletionService = chatCompletionService;
        _kernel = kernel;
    }

    [HttpGet("Question", Name = "Question")]
    public async Task<string> Question(string userInput)
    {
        _logger.LogDebug(userInput);

        OpenAIPromptExecutionSettings settings = new()
        {
            ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions,
            Temperature = 0
        };

        ChatHistory history = [];
        history.AddUserMessage(userInput);

        var aiData = _chatCompletionService.GetStreamingChatMessageContentsAsync(history, settings, _kernel);

        string response = string.Empty;
        await foreach (var chunk in aiData)
        {
            response += chunk.Content;
        }

        return response;
    } 
}
