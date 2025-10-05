using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Shared.MCP.Interfaces;
using Shared.MCP.Models;

namespace MCP.Orchestrator.Services;

/// <summary>
/// Resource provider for Orchestrator MCP operations
/// </summary>
public class OrchestratorResourceProvider : IMcpResourceProvider
{
    private readonly IOrchestratorManagerClient _orchestratorClient;
    private readonly ILogger<OrchestratorResourceProvider> _logger;

    public OrchestratorResourceProvider(
        IOrchestratorManagerClient orchestratorClient,
        ILogger<OrchestratorResourceProvider> logger)
    {
        _orchestratorClient = orchestratorClient;
        _logger = logger;
    }

    /// <summary>
    /// Lists all available resources
    /// </summary>
    public Task<ListResourcesResponse> ListResourcesAsync(ListResourcesRequest request, CancellationToken cancellationToken = default)
    {
        var resources = new List<McpResource>
        {
            new McpResource
            {
                Uri = "orchestrator://active",
                Name = "Active Orchestrations",
                Description = "List of all currently active orchestrations",
                MimeType = "application/json"
            },
            new McpResource
            {
                Uri = "orchestrator://scheduled",
                Name = "Scheduled Orchestrations",
                Description = "List of all currently scheduled orchestrations",
                MimeType = "application/json"
            },
            new McpResource
            {
                Uri = "orchestrator://metrics",
                Name = "Orchestration Metrics",
                Description = "Current orchestration metrics and statistics",
                MimeType = "application/json"
            },
            new McpResource
            {
                Uri = "orchestrator://health",
                Name = "Health Status",
                Description = "Current health status of the orchestrator",
                MimeType = "application/json"
            }
        };

        return Task.FromResult(new ListResourcesResponse { Resources = resources });
    }

    /// <summary>
    /// Reads a specific resource
    /// </summary>
    public async Task<ReadResourceResponse> ReadResourceAsync(ReadResourceRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Reading orchestrator resource: {Uri}", request.Uri);

            return request.Uri switch
            {
                "orchestrator://active" => await ReadActiveOrchestrationsAsync(),
                "orchestrator://scheduled" => await ReadScheduledOrchestrationsAsync(),
                "orchestrator://metrics" => await ReadOrchestrationMetricsAsync(),
                "orchestrator://health" => await ReadHealthStatusAsync(),
                _ => new ReadResourceResponse
                {
                    Contents = new List<McpResourceContent>
                    {
                        new McpResourceContent
                        {
                            Uri = request.Uri,
                            MimeType = "text/plain",
                            Text = $"Unknown resource: {request.Uri}"
                        }
                    }
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reading orchestrator resource: {Uri}", request.Uri);
            
            return new ReadResourceResponse
            {
                Contents = new List<McpResourceContent>
                {
                    new McpResourceContent
                    {
                        Uri = request.Uri,
                        MimeType = "text/plain",
                        Text = $"Error reading resource: {ex.Message}"
                    }
                }
            };
        }
    }

    /// <summary>
    /// Checks if a resource exists
    /// </summary>
    public Task<bool> ResourceExistsAsync(string uri, CancellationToken cancellationToken = default)
    {
        var validUris = new[] {
            "orchestrator://active",
            "orchestrator://scheduled", 
            "orchestrator://metrics",
            "orchestrator://health"
        };

        return Task.FromResult(validUris.Contains(uri));
    }

    private async Task<ReadResourceResponse> ReadActiveOrchestrationsAsync()
    {
        var activeOrchestrations = await _orchestratorClient.GetActiveOrchestrationsAsync();
        
        return new ReadResourceResponse
        {
            Contents = new List<McpResourceContent>
            {
                new McpResourceContent
                {
                    Uri = "orchestrator://active",
                    MimeType = "application/json",
                    Text = JsonConvert.SerializeObject(activeOrchestrations, Formatting.Indented)
                }
            }
        };
    }

    private async Task<ReadResourceResponse> ReadScheduledOrchestrationsAsync()
    {
        var scheduledOrchestrations = await _orchestratorClient.GetScheduledOrchestrationsAsync();
        
        return new ReadResourceResponse
        {
            Contents = new List<McpResourceContent>
            {
                new McpResourceContent
                {
                    Uri = "orchestrator://scheduled",
                    MimeType = "application/json",
                    Text = JsonConvert.SerializeObject(scheduledOrchestrations, Formatting.Indented)
                }
            }
        };
    }

    private async Task<ReadResourceResponse> ReadOrchestrationMetricsAsync()
    {
        var metrics = await _orchestratorClient.GetOrchestrationMetricsAsync();
        
        return new ReadResourceResponse
        {
            Contents = new List<McpResourceContent>
            {
                new McpResourceContent
                {
                    Uri = "orchestrator://metrics",
                    MimeType = "application/json",
                    Text = metrics != null 
                        ? JsonConvert.SerializeObject(metrics, Formatting.Indented)
                        : "No metrics available"
                }
            }
        };
    }

    private async Task<ReadResourceResponse> ReadHealthStatusAsync()
    {
        var health = await _orchestratorClient.GetHealthStatusAsync();
        
        return new ReadResourceResponse
        {
            Contents = new List<McpResourceContent>
            {
                new McpResourceContent
                {
                    Uri = "orchestrator://health",
                    MimeType = "application/json",
                    Text = health != null 
                        ? JsonConvert.SerializeObject(health, Formatting.Indented)
                        : "Health status unavailable"
                }
            }
        };
    }
}
