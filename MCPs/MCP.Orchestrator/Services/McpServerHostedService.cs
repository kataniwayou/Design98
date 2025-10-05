using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Shared.MCP.Configuration;
using Shared.MCP.Interfaces;
using Shared.MCP.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MCP.Orchestrator.Services;

/// <summary>
/// Hosted service for running the MCP server
/// </summary>
public class McpServerHostedService : IHostedService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<McpServerHostedService> _logger;
    private readonly McpServerOptions _options;
    private readonly CancellationTokenSource _cancellationTokenSource;

    public McpServerHostedService(
        IServiceProvider serviceProvider,
        ILogger<McpServerHostedService> logger,
        IOptions<McpServerOptions> options)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _options = options.Value;
        _cancellationTokenSource = new CancellationTokenSource();
    }

    /// <summary>
    /// Starts the MCP server
    /// </summary>
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Starting MCP Server");

        try
        {
            var mcpServer = _serviceProvider.GetRequiredService<IMcpServer>();
            var transport = _serviceProvider.GetRequiredService<IMcpTransport>();

            var transportType = _options.Transport?.ToUpperInvariant() ?? "STDIO";

            // Connect transport MessageReceived event to MCP server
            transport.MessageReceived += async (message) =>
            {
                await ProcessMcpMessageAsync(message, mcpServer, transport);
            };

            // Start the transport
            await transport.StartAsync(cancellationToken);

            _logger.LogInformation("MCP Server started successfully with {TransportType} transport", transportType);

            if (transportType == "STDIO")
            {
                _logger.LogInformation("Ready to receive JSON-RPC messages on stdin");
            }
            else if (transportType == "HTTP_SSE")
            {
                _logger.LogInformation("Ready to receive HTTP SSE connections on {Host}:{Port}{BasePath}",
                    _options.Http.Host, _options.Http.Port, _options.Http.BasePath);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to start MCP Server");
            throw;
        }
    }

    /// <summary>
    /// Stops the MCP server
    /// </summary>
    public async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Stopping MCP Server");

        try
        {
            _cancellationTokenSource.Cancel();

            var transport = _serviceProvider.GetRequiredService<IMcpTransport>();
            await transport.StopAsync(cancellationToken);

            _logger.LogInformation("MCP Server stopped successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error stopping MCP Server");
        }
    }

    /// <summary>
    /// Processes incoming MCP messages
    /// </summary>
    private async Task ProcessMcpMessageAsync(string message, IMcpServer mcpServer, IMcpTransport transport)
    {
        try
        {
            _logger.LogDebug("Processing MCP message: {Message}", message);

            // Check if this is a notification (no id field) or a request (has id field)
            using var doc = JsonDocument.Parse(message);
            var hasId = doc.RootElement.TryGetProperty("id", out _);

            if (hasId)
            {
                // This is a request - deserialize and process
                var request = JsonSerializer.Deserialize<McpRequest>(message);
                if (request != null)
                {
                    _logger.LogInformation("Processing MCP request: {Method}", request.Method);
                    var response = await mcpServer.ProcessRequestAsync(request, _cancellationTokenSource.Token);

                    // Serialize with options to ignore null values (JSON-RPC spec compliance)
                    var jsonOptions = new JsonSerializerOptions
                    {
                        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    };
                    var responseJson = JsonSerializer.Serialize(response, jsonOptions);

                    _logger.LogInformation("Sending MCP response: {ResponseLength} characters", responseJson.Length);

                    // Send response back through transport
                    await transport.SendMessageAsync(responseJson, _cancellationTokenSource.Token);
                }
            }
            else
            {
                // This is a notification - deserialize and process
                var notification = JsonSerializer.Deserialize<McpNotification>(message);
                if (notification != null)
                {
                    _logger.LogInformation("Processing MCP notification: {Method}", notification.Method);
                    await mcpServer.HandleNotificationAsync(notification, _cancellationTokenSource.Token);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing MCP message: {Message}", message);

            // Try to extract the id from the malformed request
            object? requestId = null;
            try
            {
                using var doc = JsonDocument.Parse(message);
                if (doc.RootElement.TryGetProperty("id", out var idElement))
                {
                    requestId = idElement.ValueKind switch
                    {
                        JsonValueKind.Number => idElement.GetInt32(),
                        JsonValueKind.String => idElement.GetString(),
                        _ => null
                    };
                }
            }
            catch
            {
                // If we can't parse the message at all, id remains null
            }

            // Send an error response - don't use WhenWritingNull because id must always be present
            var errorResponse = new
            {
                jsonrpc = "2.0",
                id = requestId,
                error = new
                {
                    code = -32603,
                    message = ex.Message
                }
            };

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            var errorJson = JsonSerializer.Serialize(errorResponse, jsonOptions);

            await transport.SendMessageAsync(errorJson, _cancellationTokenSource.Token);
        }
    }
}
