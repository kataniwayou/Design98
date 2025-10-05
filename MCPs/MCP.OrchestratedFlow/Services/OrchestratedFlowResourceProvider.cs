using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Shared.MCP.Interfaces;
using Shared.MCP.Models;

namespace MCP.OrchestratedFlow.Services;

/// <summary>
/// Resource provider for OrchestratedFlow MCP operations
/// </summary>
public class OrchestratedFlowResourceProvider : IMcpResourceProvider
{
    private readonly IOrchestratedFlowManagerClient _managerClient;
    private readonly ILogger<OrchestratedFlowResourceProvider> _logger;

    public OrchestratedFlowResourceProvider(IOrchestratedFlowManagerClient managerClient, ILogger<OrchestratedFlowResourceProvider> logger)
    {
        _managerClient = managerClient;
        _logger = logger;
    }

    public Task<ListResourcesResponse> ListResourcesAsync(ListResourcesRequest request, CancellationToken cancellationToken = default)
    {
        var resources = new List<McpResource>
        {
            new McpResource
            {
                Uri = "orchestrated-flow://all",
                Name = "All OrchestratedFlows",
                Description = "Complete list of all orchestrated flows in the system",
                MimeType = "application/json"
            },
            new McpResource
            {
                Uri = "orchestrated-flow://active",
                Name = "Active OrchestratedFlows",
                Description = "List of orchestrated flows with scheduling enabled",
                MimeType = "application/json"
            },
            new McpResource
            {
                Uri = "orchestrated-flow://scheduled",
                Name = "Scheduled OrchestratedFlows",
                Description = "List of orchestrated flows with cron expressions and scheduling enabled",
                MimeType = "application/json"
            },
            new McpResource
            {
                Uri = "orchestrated-flow://one-time",
                Name = "One-Time OrchestratedFlows",
                Description = "List of orchestrated flows configured for one-time execution",
                MimeType = "application/json"
            }
        };

        return Task.FromResult(new ListResourcesResponse { Resources = resources });
    }

    public async Task<ReadResourceResponse> ReadResourceAsync(ReadResourceRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            return request.Uri switch
            {
                "orchestrated-flow://all" => await GetAllOrchestratedFlowsResourceAsync(),
                "orchestrated-flow://active" => await GetActiveOrchestratedFlowsResourceAsync(),
                "orchestrated-flow://scheduled" => await GetScheduledOrchestratedFlowsResourceAsync(),
                "orchestrated-flow://one-time" => await GetOneTimeOrchestratedFlowsResourceAsync(),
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
            _logger.LogError(ex, "Error reading resource: {Uri}", request.Uri);
            return new ReadResourceResponse
            {
                Contents = new List<McpResourceContent>
                {
                    new McpResourceContent
                    {
                        Uri = request.Uri,
                        MimeType = "text/plain",
                        Text = $"Error reading resource {request.Uri}: {ex.Message}"
                    }
                }
            };
        }
    }

    private async Task<ReadResourceResponse> GetAllOrchestratedFlowsResourceAsync()
    {
        var orchestratedFlows = await _managerClient.GetAllAsync();
        var json = JsonConvert.SerializeObject(orchestratedFlows, Formatting.Indented);

        return new ReadResourceResponse
        {
            Contents = new List<McpResourceContent>
            {
                new McpResourceContent
                {
                    Uri = "orchestrated-flow://all",
                    MimeType = "application/json",
                    Text = json
                }
            }
        };
    }

    private async Task<ReadResourceResponse> GetActiveOrchestratedFlowsResourceAsync()
    {
        var allOrchestratedFlows = await _managerClient.GetAllAsync();
        var activeOrchestratedFlows = allOrchestratedFlows.Where(of => of.IsScheduleEnabled).ToList();
        var json = JsonConvert.SerializeObject(activeOrchestratedFlows, Formatting.Indented);

        return new ReadResourceResponse
        {
            Contents = new List<McpResourceContent>
            {
                new McpResourceContent
                {
                    Uri = "orchestrated-flow://active",
                    MimeType = "application/json",
                    Text = json
                }
            }
        };
    }

    private async Task<ReadResourceResponse> GetScheduledOrchestratedFlowsResourceAsync()
    {
        var allOrchestratedFlows = await _managerClient.GetAllAsync();
        var scheduledOrchestratedFlows = allOrchestratedFlows.Where(of => of.IsScheduleEnabled && !string.IsNullOrEmpty(of.CronExpression)).ToList();
        var json = JsonConvert.SerializeObject(scheduledOrchestratedFlows, Formatting.Indented);

        return new ReadResourceResponse
        {
            Contents = new List<McpResourceContent>
            {
                new McpResourceContent
                {
                    Uri = "orchestrated-flow://scheduled",
                    MimeType = "application/json",
                    Text = json
                }
            }
        };
    }

    private async Task<ReadResourceResponse> GetOneTimeOrchestratedFlowsResourceAsync()
    {
        var allOrchestratedFlows = await _managerClient.GetAllAsync();
        var oneTimeOrchestratedFlows = allOrchestratedFlows.Where(of => of.IsOneTimeExecution).ToList();
        var json = JsonConvert.SerializeObject(oneTimeOrchestratedFlows, Formatting.Indented);

        return new ReadResourceResponse
        {
            Contents = new List<McpResourceContent>
            {
                new McpResourceContent
                {
                    Uri = "orchestrated-flow://one-time",
                    MimeType = "application/json",
                    Text = json
                }
            }
        };
    }

    public Task<bool> ResourceExistsAsync(string uri, CancellationToken cancellationToken = default)
    {
        var validUris = new[] {
            "orchestrated-flow://all",
            "orchestrated-flow://active",
            "orchestrated-flow://scheduled",
            "orchestrated-flow://one-time"
        };
        return Task.FromResult(validUris.Contains(uri));
    }
}
