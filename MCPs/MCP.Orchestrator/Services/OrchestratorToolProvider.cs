using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Shared.MCP.Interfaces;
using Shared.MCP.Models;

namespace MCP.Orchestrator.Services;

/// <summary>
/// Tool provider for Orchestrator MCP operations
/// </summary>
public class OrchestratorToolProvider : IMcpToolProvider
{
    private readonly IOrchestratorManagerClient _orchestratorClient;
    private readonly ILogger<OrchestratorToolProvider> _logger;

    public OrchestratorToolProvider(
        IOrchestratorManagerClient orchestratorClient,
        ILogger<OrchestratorToolProvider> logger)
    {
        _orchestratorClient = orchestratorClient;
        _logger = logger;
    }

    /// <summary>
    /// Lists all available tools
    /// </summary>
    public Task<ListToolsResponse> ListToolsAsync(ListToolsRequest request, CancellationToken cancellationToken = default)
    {
        var tools = new List<McpTool>
        {
            new McpTool
            {
                Name = "start-orchestration",
                Description = "Start orchestration for a specific orchestrated flow",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        orchestratedFlowId = new { type = "string", description = "The orchestrated flow ID to start" }
                    },
                    required = new[] { "orchestratedFlowId" }
                }
            },
            new McpTool
            {
                Name = "stop-orchestration",
                Description = "Stop orchestration for a specific orchestrated flow",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        orchestratedFlowId = new { type = "string", description = "The orchestrated flow ID to stop" }
                    },
                    required = new[] { "orchestratedFlowId" }
                }
            },
            new McpTool
            {
                Name = "get-orchestration-status",
                Description = "Get orchestration status for a specific orchestrated flow",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        orchestratedFlowId = new { type = "string", description = "The orchestrated flow ID to check" }
                    },
                    required = new[] { "orchestratedFlowId" }
                }
            },
            new McpTool
            {
                Name = "get-orchestration-cache",
                Description = "Get orchestration cache data for a specific orchestrated flow",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        orchestratedFlowId = new { type = "string", description = "The orchestrated flow ID to get cache for" }
                    },
                    required = new[] { "orchestratedFlowId" }
                }
            },
            new McpTool
            {
                Name = "clear-orchestration-cache",
                Description = "Clear orchestration cache for a specific orchestrated flow",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        orchestratedFlowId = new { type = "string", description = "The orchestrated flow ID to clear cache for" }
                    },
                    required = new[] { "orchestratedFlowId" }
                }
            },
            new McpTool
            {
                Name = "start-scheduler",
                Description = "Start scheduler for a specific orchestrated flow",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        orchestratedFlowId = new { type = "string", description = "The orchestrated flow ID to schedule" },
                        cronExpression = new { type = "string", description = "The cron expression for scheduling" }
                    },
                    required = new[] { "orchestratedFlowId", "cronExpression" }
                }
            },
            new McpTool
            {
                Name = "stop-scheduler",
                Description = "Stop scheduler for a specific orchestrated flow",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        orchestratedFlowId = new { type = "string", description = "The orchestrated flow ID to stop scheduling" }
                    },
                    required = new[] { "orchestratedFlowId" }
                }
            },
            new McpTool
            {
                Name = "get-scheduler-status",
                Description = "Get scheduler status for a specific orchestrated flow",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        orchestratedFlowId = new { type = "string", description = "The orchestrated flow ID to check scheduler status" }
                    },
                    required = new[] { "orchestratedFlowId" }
                }
            },
            new McpTool
            {
                Name = "get-active-orchestrations",
                Description = "Get all currently active orchestrations",
                InputSchema = new
                {
                    type = "object",
                    properties = new { }
                }
            },
            new McpTool
            {
                Name = "get-scheduled-orchestrations",
                Description = "Get all currently scheduled orchestrations",
                InputSchema = new
                {
                    type = "object",
                    properties = new { }
                }
            },
            new McpTool
            {
                Name = "get-orchestration-metrics",
                Description = "Get orchestration metrics and statistics",
                InputSchema = new
                {
                    type = "object",
                    properties = new { }
                }
            },
            new McpTool
            {
                Name = "get-health-status",
                Description = "Get health status of the orchestrator",
                InputSchema = new
                {
                    type = "object",
                    properties = new { }
                }
            },
            new McpTool
            {
                Name = "validate-orchestration",
                Description = "Validate orchestration configuration for a specific orchestrated flow",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        orchestratedFlowId = new { type = "string", description = "The orchestrated flow ID to validate" }
                    },
                    required = new[] { "orchestratedFlowId" }
                }
            },
            new McpTool
            {
                Name = "get-execution-history",
                Description = "Get orchestration execution history for a specific orchestrated flow",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        orchestratedFlowId = new { type = "string", description = "The orchestrated flow ID to get history for" },
                        limit = new { type = "integer", description = "Maximum number of records to return (optional)" }
                    },
                    required = new[] { "orchestratedFlowId" }
                }
            }
        };

        return Task.FromResult(new ListToolsResponse { Tools = tools });
    }

    /// <summary>
    /// Calls a specific tool
    /// </summary>
    public async Task<CallToolResponse> CallToolAsync(CallToolRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Calling orchestrator tool: {ToolName}", request.Name);

            return request.Name switch
            {
                "start-orchestration" => await StartOrchestrationAsync(request.Arguments),
                "stop-orchestration" => await StopOrchestrationAsync(request.Arguments),
                "get-orchestration-status" => await GetOrchestrationStatusAsync(request.Arguments),
                "get-orchestration-cache" => await GetOrchestrationCacheAsync(request.Arguments),
                "clear-orchestration-cache" => await ClearOrchestrationCacheAsync(request.Arguments),
                "start-scheduler" => await StartSchedulerAsync(request.Arguments),
                "stop-scheduler" => await StopSchedulerAsync(request.Arguments),
                "get-scheduler-status" => await GetSchedulerStatusAsync(request.Arguments),
                "get-active-orchestrations" => await GetActiveOrchestrationsAsync(request.Arguments),
                "get-scheduled-orchestrations" => await GetScheduledOrchestrationsAsync(request.Arguments),
                "get-orchestration-metrics" => await GetOrchestrationMetricsAsync(request.Arguments),
                "get-health-status" => await GetHealthStatusAsync(request.Arguments),
                "validate-orchestration" => await ValidateOrchestrationAsync(request.Arguments),
                "get-execution-history" => await GetExecutionHistoryAsync(request.Arguments),
                _ => new CallToolResponse
                {
                    Content = new List<McpToolContent>
                    {
                        new McpToolContent
                        {
                            Type = "text",
                            Text = $"Unknown tool: {request.Name}"
                        }
                    },
                    IsError = true
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling orchestrator tool: {Name}", request.Name);

            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent
                    {
                        Type = "text",
                        Text = $"Error: {ex.Message}"
                    }
                },
                IsError = true
            };
        }
    }

    /// <summary>
    /// Checks if a tool exists
    /// </summary>
    public Task<bool> ToolExistsAsync(string name, CancellationToken cancellationToken = default)
    {
        var validTools = new[] {
            "start-orchestration", "stop-orchestration", "get-orchestration-status",
            "get-orchestration-cache", "clear-orchestration-cache", "start-scheduler",
            "stop-scheduler", "get-scheduler-status", "get-active-orchestrations",
            "get-scheduled-orchestrations", "get-orchestration-metrics", "get-health-status",
            "validate-orchestration", "get-execution-history"
        };

        return Task.FromResult(validTools.Contains(name));
    }

    private async Task<CallToolResponse> StartOrchestrationAsync(Dictionary<string, object>? arguments)
    {
        if (arguments == null || !arguments.TryGetValue("orchestratedFlowId", out var flowIdObj) ||
            !Guid.TryParse(flowIdObj.ToString(), out var orchestratedFlowId))
        {
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent
                    {
                        Type = "text",
                        Text = "Error: orchestratedFlowId is required and must be a valid GUID"
                    }
                },
                IsError = true
            };
        }

        var success = await _orchestratorClient.StartOrchestrationAsync(orchestratedFlowId);

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent
                {
                    Type = "text",
                    Text = success
                        ? $"Successfully started orchestration for flow {orchestratedFlowId}"
                        : $"Failed to start orchestration for flow {orchestratedFlowId}"
                }
            },
            IsError = !success
        };
    }

    private async Task<CallToolResponse> StopOrchestrationAsync(Dictionary<string, object>? arguments)
    {
        if (arguments == null || !arguments.TryGetValue("orchestratedFlowId", out var flowIdObj) ||
            !Guid.TryParse(flowIdObj.ToString(), out var orchestratedFlowId))
        {
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent
                    {
                        Type = "text",
                        Text = "Error: orchestratedFlowId is required and must be a valid GUID"
                    }
                },
                IsError = true
            };
        }

        var success = await _orchestratorClient.StopOrchestrationAsync(orchestratedFlowId);

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent
                {
                    Type = "text",
                    Text = success
                        ? $"Successfully stopped orchestration for flow {orchestratedFlowId}"
                        : $"Failed to stop orchestration for flow {orchestratedFlowId}"
                }
            },
            IsError = !success
        };
    }

    private async Task<CallToolResponse> GetOrchestrationStatusAsync(Dictionary<string, object>? arguments)
    {
        if (arguments == null || !arguments.TryGetValue("orchestratedFlowId", out var flowIdObj) ||
            !Guid.TryParse(flowIdObj.ToString(), out var orchestratedFlowId))
        {
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent
                    {
                        Type = "text",
                        Text = "Error: orchestratedFlowId is required and must be a valid GUID"
                    }
                },
                IsError = true
            };
        }

        var status = await _orchestratorClient.GetOrchestrationStatusAsync(orchestratedFlowId);

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent
                {
                    Type = "text",
                    Text = status != null
                        ? JsonConvert.SerializeObject(status, Formatting.Indented)
                        : $"No status found for orchestrated flow {orchestratedFlowId}"
                }
            },
            IsError = status == null
        };
    }

    private async Task<CallToolResponse> GetOrchestrationCacheAsync(Dictionary<string, object>? arguments)
    {
        if (arguments == null || !arguments.TryGetValue("orchestratedFlowId", out var flowIdObj) ||
            !Guid.TryParse(flowIdObj.ToString(), out var orchestratedFlowId))
        {
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent
                    {
                        Type = "text",
                        Text = "Error: orchestratedFlowId is required and must be a valid GUID"
                    }
                },
                IsError = true
            };
        }

        var cache = await _orchestratorClient.GetOrchestrationCacheAsync(orchestratedFlowId);

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent
                {
                    Type = "text",
                    Text = cache != null
                        ? JsonConvert.SerializeObject(cache, Formatting.Indented)
                        : $"No cache found for orchestrated flow {orchestratedFlowId}"
                }
            },
            IsError = cache == null
        };
    }

    private async Task<CallToolResponse> ClearOrchestrationCacheAsync(Dictionary<string, object>? arguments)
    {
        if (arguments == null || !arguments.TryGetValue("orchestratedFlowId", out var flowIdObj) ||
            !Guid.TryParse(flowIdObj.ToString(), out var orchestratedFlowId))
        {
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent
                    {
                        Type = "text",
                        Text = "Error: orchestratedFlowId is required and must be a valid GUID"
                    }
                },
                IsError = true
            };
        }

        var success = await _orchestratorClient.ClearOrchestrationCacheAsync(orchestratedFlowId);

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent
                {
                    Type = "text",
                    Text = success
                        ? $"Successfully cleared cache for orchestrated flow {orchestratedFlowId}"
                        : $"Failed to clear cache for orchestrated flow {orchestratedFlowId}"
                }
            },
            IsError = !success
        };
    }

    private async Task<CallToolResponse> StartSchedulerAsync(Dictionary<string, object>? arguments)
    {
        if (arguments == null || !arguments.TryGetValue("orchestratedFlowId", out var flowIdObj) ||
            !Guid.TryParse(flowIdObj.ToString(), out var orchestratedFlowId))
        {
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent
                    {
                        Type = "text",
                        Text = "Error: orchestratedFlowId is required and must be a valid GUID"
                    }
                },
                IsError = true
            };
        }

        var cronExpression = arguments.GetValueOrDefault("cronExpression")?.ToString() ?? "0 0 * * *"; // Default to daily at midnight
        var success = await _orchestratorClient.StartSchedulerAsync(orchestratedFlowId, cronExpression);

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent
                {
                    Type = "text",
                    Text = success
                        ? $"Successfully started scheduler for orchestrated flow {orchestratedFlowId}"
                        : $"Failed to start scheduler for orchestrated flow {orchestratedFlowId}"
                }
            },
            IsError = !success
        };
    }

    private async Task<CallToolResponse> StopSchedulerAsync(Dictionary<string, object>? arguments)
    {
        if (arguments == null || !arguments.TryGetValue("orchestratedFlowId", out var flowIdObj) ||
            !Guid.TryParse(flowIdObj.ToString(), out var orchestratedFlowId))
        {
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent
                    {
                        Type = "text",
                        Text = "Error: orchestratedFlowId is required and must be a valid GUID"
                    }
                },
                IsError = true
            };
        }

        var success = await _orchestratorClient.StopSchedulerAsync(orchestratedFlowId);

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent
                {
                    Type = "text",
                    Text = success
                        ? $"Successfully stopped scheduler for orchestrated flow {orchestratedFlowId}"
                        : $"Failed to stop scheduler for orchestrated flow {orchestratedFlowId}"
                }
            },
            IsError = !success
        };
    }

    private async Task<CallToolResponse> GetSchedulerStatusAsync(Dictionary<string, object>? arguments)
    {
        if (arguments == null || !arguments.TryGetValue("orchestratedFlowId", out var flowIdObj) ||
            !Guid.TryParse(flowIdObj.ToString(), out var orchestratedFlowId))
        {
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent
                    {
                        Type = "text",
                        Text = "Error: orchestratedFlowId is required and must be a valid GUID"
                    }
                },
                IsError = true
            };
        }

        var status = await _orchestratorClient.GetSchedulerStatusAsync(orchestratedFlowId);

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent
                {
                    Type = "text",
                    Text = status != null
                        ? JsonConvert.SerializeObject(status, Formatting.Indented)
                        : $"No scheduler status found for orchestrated flow {orchestratedFlowId}"
                }
            },
            IsError = status == null
        };
    }

    private async Task<CallToolResponse> GetActiveOrchestrationsAsync(Dictionary<string, object>? arguments)
    {
        var orchestrations = await _orchestratorClient.GetActiveOrchestrationsAsync();

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent
                {
                    Type = "text",
                    Text = orchestrations?.Any() == true
                        ? JsonConvert.SerializeObject(orchestrations, Formatting.Indented)
                        : "No active orchestrations found"
                }
            },
            IsError = false
        };
    }

    private async Task<CallToolResponse> GetScheduledOrchestrationsAsync(Dictionary<string, object>? arguments)
    {
        var orchestrations = await _orchestratorClient.GetScheduledOrchestrationsAsync();

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent
                {
                    Type = "text",
                    Text = orchestrations?.Any() == true
                        ? JsonConvert.SerializeObject(orchestrations, Formatting.Indented)
                        : "No scheduled orchestrations found"
                }
            },
            IsError = false
        };
    }

    private async Task<CallToolResponse> GetOrchestrationMetricsAsync(Dictionary<string, object>? arguments)
    {
        var metrics = await _orchestratorClient.GetOrchestrationMetricsAsync();

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent
                {
                    Type = "text",
                    Text = metrics != null
                        ? JsonConvert.SerializeObject(metrics, Formatting.Indented)
                        : "No orchestration metrics available"
                }
            },
            IsError = metrics == null
        };
    }

    private async Task<CallToolResponse> GetHealthStatusAsync(Dictionary<string, object>? arguments)
    {
        var health = await _orchestratorClient.GetHealthStatusAsync();

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent
                {
                    Type = "text",
                    Text = health != null
                        ? JsonConvert.SerializeObject(health, Formatting.Indented)
                        : "Health status unavailable"
                }
            },
            IsError = health == null
        };
    }

    private async Task<CallToolResponse> ValidateOrchestrationAsync(Dictionary<string, object>? arguments)
    {
        if (arguments == null || !arguments.TryGetValue("orchestratedFlowId", out var flowIdObj) ||
            !Guid.TryParse(flowIdObj.ToString(), out var orchestratedFlowId))
        {
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent
                    {
                        Type = "text",
                        Text = "Error: orchestratedFlowId is required and must be a valid GUID"
                    }
                },
                IsError = true
            };
        }

        var validation = await _orchestratorClient.ValidateOrchestrationAsync(orchestratedFlowId);

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent
                {
                    Type = "text",
                    Text = validation != null
                        ? JsonConvert.SerializeObject(validation, Formatting.Indented)
                        : $"Validation failed for orchestrated flow {orchestratedFlowId}"
                }
            },
            IsError = validation == null
        };
    }

    private async Task<CallToolResponse> GetExecutionHistoryAsync(Dictionary<string, object>? arguments)
    {
        if (arguments == null || !arguments.TryGetValue("orchestratedFlowId", out var flowIdObj) ||
            !Guid.TryParse(flowIdObj.ToString(), out var orchestratedFlowId))
        {
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent
                    {
                        Type = "text",
                        Text = "Error: orchestratedFlowId is required and must be a valid GUID"
                    }
                },
                IsError = true
            };
        }

        var history = await _orchestratorClient.GetExecutionHistoryAsync(orchestratedFlowId);

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent
                {
                    Type = "text",
                    Text = history?.Any() == true
                        ? JsonConvert.SerializeObject(history, Formatting.Indented)
                        : $"No execution history found for orchestrated flow {orchestratedFlowId}"
                }
            },
            IsError = false
        };
    }
}
