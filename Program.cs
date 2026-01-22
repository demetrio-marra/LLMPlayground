using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using LLMPlayground.Configuration;
using LLMPlayground.Services;
using LLMPlayground.Sandbox;

internal class Program
{
    private static async Task Main(string[] args)
    {
        // Build configuration
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") 
                          ?? Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") 
                          ?? "Production";
        
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables()
            .Build();

        // Setup Dependency Injection
        var services = new ServiceCollection();
        
        // Register configuration
        services.AddSingleton<IConfiguration>(configuration);
        
        // Configure OpenAI options
        services.Configure<OpenAIConfiguration>(configuration.GetSection("OpenAI"));
        
        // Register OpenAIConfiguration as a factory for easy access
        services.AddSingleton(sp => sp.GetRequiredService<IOptions<OpenAIConfiguration>>().Value);
        
        // Register services
        services.AddTransient<IJSSandbox, SESJSSandbox>();
        services.AddTransient<IChatCompletionParser, ChatCompletionParser>();
        services.AddTransient<MyOpenAIPlayground>();
        
        // Build service provider
        var serviceProvider = services.BuildServiceProvider();

        // Create and run the playground
        var playground = serviceProvider.GetRequiredService<MyOpenAIPlayground>();
        await playground.Run();
    }
}