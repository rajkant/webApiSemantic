using Azure.AI.OpenAI;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.AzureOpenAI;
using Microsoft.SemanticKernel.Memory;
using MongoDB.Driver;
using WebApiSemantic;
using WebApiSemantic.Plugins;

internal class Program
{
    private static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();
        builder.Services.AddOpenApi();

        string endpoint = builder.Configuration.GetValue<string>("endpoint");
        string apiKey = builder.Configuration.GetValue<string>("key");
        string deployment = builder.Configuration.GetValue<string>("deployment");
        string textdeploy = builder.Configuration.GetValue<string>("TextEmbeddingDeploymentName");

        #pragma warning disable SKEXP0001, SKEXP0010, SKEXP0020, SKEXP0050
        MemoryBuilder memoryBuilder = new MemoryBuilder();
        memoryBuilder.WithTextEmbeddingGeneration(
                   (loggerFactory, httpClient) =>
                   {
                       return new AzureOpenAITextEmbeddingGenerationService(
                           textdeploy,
                           endpoint,
                           apiKey,
                           httpClient: httpClient,
                           loggerFactory: loggerFactory
                       );
                   }
               );

        memoryBuilder.WithMemoryStore(new VolatileMemoryStore());

        ISemanticTextMemory memory = memoryBuilder.Build();
        builder.Services.AddSingleton(memory);

        var openAIClient = new AzureOpenAIClient(new Uri(endpoint), new System.ClientModel.ApiKeyCredential(apiKey));
        builder.Services.AddKernel().AddAzureOpenAIChatCompletion(deployment, openAIClient);
        builder.Services.AddAzureOpenAITextEmbeddingGeneration(textdeploy, endpoint, apiKey);

        builder.Services.AddScoped(sp => KernelPluginFactory.CreateFromType<EmbeddingPlugin>(serviceProvider: sp));
        builder.Services.AddScoped(sp => KernelPluginFactory.CreateFromType<WebApiPlugin>(serviceProvider: sp));

        builder.Services.AddSingleton<IStartupTask, Startup>();
        builder.Services.AddHttpClient();

        builder.Services.AddSwaggerGen(c =>
        {
            c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
            c.CustomSchemaIds(type => type.ToString());
        });

        builder.Services.AddOpenApi();
        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseSwagger(); 
            app.UseSwaggerUI();
        }

        var tsk = app.Services.GetService<IStartupTask>();
        //Run this everytime if using Volatile memory. Onetime for MongoDb
        await tsk.EmbedData(memory);

        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();
        app.Run();
    }
}