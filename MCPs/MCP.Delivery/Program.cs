using MCP.Delivery.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Shared.MCP.Configuration;
using Shared.MCP.Interfaces;

namespace MCP.Delivery;

/// <summary>
/// Main program class for MCP.Delivery server
/// </summary>
public  class Program
{
    public static async Task Main(string[] args)
    {
        try
        {
            var host = CreateHostBuilder(args).Build();

            var logger = host.Services.GetRequiredService<ILogger<Program>>();
            logger.LogInformation("MCP.Delivery Server starting up");

            await host.RunAsync();
        }
        catch (Exception ex)
        {
            // Log to stderr to avoid interfering with STDIO JSON-RPC on stdout
            Console.Error.WriteLine($"❌ Fatal error starting MCP.Delivery Server: {ex.Message}");
            Console.Error.WriteLine(ex.ToString());
            Environment.Exit(1);
        }
    }

    /// <summary>
    /// Creates and configures the host builder with all necessary services
    /// </summary>
    /// <param name="args">Command line arguments</param>
    /// <returns>Configured host builder</returns>
    public static IHostBuilder CreateHostBuilder(string[] args)
    {
        // Use the executable's directory as the base path
        // This ensures appsettings.json is found regardless of the current working directory
        var executablePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
        var executableDir = Path.GetDirectoryName(executablePath) ?? Directory.GetCurrentDirectory();

        return Host.CreateDefaultBuilder(args)
            .UseContentRoot(executableDir)
            .UseEnvironment(Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development")
            .ConfigureLogging(logging =>
            {
                // Clear default providers - OpenTelemetry will handle logging
                logging.ClearProviders();
            })
            .ConfigureAppConfiguration((context, config) =>
            {
                // Configure appsettings files with the same pattern as other projects
                config.SetBasePath(executableDir)
                      .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                      .AddJsonFile($"appsettings.{context.HostingEnvironment.EnvironmentName}.json", optional: true, reloadOnChange: true)
                      .AddEnvironmentVariables()
                      .AddCommandLine(args);
            })
            .ConfigureServices((context, services) =>
            {
                var configuration = context.Configuration;
                
                // Configure MCP server options
                services.Configure<McpServerOptions>(configuration.GetSection("McpServer"));

                // Add MCP server with custom providers
                services.AddMcpServer(
                    configuration,
                    configuration["OpenTelemetry:ServiceName"] ?? "MCP.Delivery",
                    configuration["OpenTelemetry:ServiceVersion"] ?? "1.0.0",
                    providers =>
                    {
                        // Add Delivery-specific MCP providers
                        providers.AddSingleton<IMcpResourceProvider, DeliveryResourceProvider>();
                        providers.AddSingleton<IMcpPromptProvider, DeliveryPromptProvider>();
                        providers.AddSingleton<IMcpToolProvider, DeliveryToolProvider>();
                    });

                // Add HTTP client for Delivery Manager communication
                services.AddManagerHttpClient(configuration, "Delivery");

                // Add Delivery Manager HTTP client service (Singleton because MCP providers are Singleton)
                services.AddSingleton<IDeliveryManagerClient, DeliveryManagerClient>();

                // Add hosted service for MCP server
                services.AddHostedService<McpServerHostedService>();
            });
    }
}
