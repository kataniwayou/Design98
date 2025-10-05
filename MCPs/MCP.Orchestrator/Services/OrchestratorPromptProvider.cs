using Microsoft.Extensions.Logging;
using Shared.MCP.Interfaces;
using Shared.MCP.Models;

namespace MCP.Orchestrator.Services;

/// <summary>
/// Prompt provider for Orchestrator MCP operations
/// </summary>
public class OrchestratorPromptProvider : IMcpPromptProvider
{
    private readonly IOrchestratorManagerClient _orchestratorClient;
    private readonly ILogger<OrchestratorPromptProvider> _logger;

    public OrchestratorPromptProvider(
        IOrchestratorManagerClient orchestratorClient,
        ILogger<OrchestratorPromptProvider> logger)
    {
        _orchestratorClient = orchestratorClient;
        _logger = logger;
    }

    /// <summary>
    /// Lists all available prompts
    /// </summary>
    public Task<ListPromptsResponse> ListPromptsAsync(ListPromptsRequest request, CancellationToken cancellationToken = default)
    {
        var prompts = new List<McpPrompt>
        {
            new McpPrompt
            {
                Name = "analyze-orchestration-performance",
                Description = "Analyze orchestration performance and provide optimization recommendations",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument
                    {
                        Name = "orchestratedFlowId",
                        Description = "The orchestrated flow ID to analyze",
                        Required = true
                    },
                    new McpPromptArgument
                    {
                        Name = "timeRange",
                        Description = "Time range for analysis (e.g., '24h', '7d', '30d')",
                        Required = false
                    }
                }
            },
            new McpPrompt
            {
                Name = "troubleshoot-orchestration",
                Description = "Troubleshoot orchestration issues and provide solutions",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument
                    {
                        Name = "orchestratedFlowId",
                        Description = "The orchestrated flow ID experiencing issues",
                        Required = true
                    },
                    new McpPromptArgument
                    {
                        Name = "errorDescription",
                        Description = "Description of the error or issue",
                        Required = false
                    }
                }
            },
            new McpPrompt
            {
                Name = "optimize-orchestration-schedule",
                Description = "Optimize orchestration scheduling for better resource utilization",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument
                    {
                        Name = "orchestratedFlowId",
                        Description = "The orchestrated flow ID to optimize",
                        Required = true
                    },
                    new McpPromptArgument
                    {
                        Name = "constraints",
                        Description = "Scheduling constraints or requirements",
                        Required = false
                    }
                }
            },
            new McpPrompt
            {
                Name = "create-orchestration-plan",
                Description = "Create a comprehensive orchestration plan",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument
                    {
                        Name = "requirements",
                        Description = "Orchestration requirements and objectives",
                        Required = true
                    },
                    new McpPromptArgument
                    {
                        Name = "resources",
                        Description = "Available resources and constraints",
                        Required = false
                    }
                }
            },
            new McpPrompt
            {
                Name = "monitor-orchestration-health",
                Description = "Monitor orchestration health and provide alerts",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument
                    {
                        Name = "orchestratedFlowId",
                        Description = "The orchestrated flow ID to monitor",
                        Required = false
                    },
                    new McpPromptArgument
                    {
                        Name = "alertThresholds",
                        Description = "Alert thresholds and criteria",
                        Required = false
                    }
                }
            },
            new McpPrompt
            {
                Name = "generate-orchestration-report",
                Description = "Generate comprehensive orchestration reports",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument
                    {
                        Name = "reportType",
                        Description = "Type of report (performance, status, summary)",
                        Required = true
                    },
                    new McpPromptArgument
                    {
                        Name = "timeRange",
                        Description = "Time range for the report",
                        Required = false
                    }
                }
            }
        };

        return Task.FromResult(new ListPromptsResponse { Prompts = prompts });
    }

    /// <summary>
    /// Gets a specific prompt
    /// </summary>
    public async Task<GetPromptResponse> GetPromptAsync(GetPromptRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Getting orchestrator prompt: {Name}", request.Name);

            return request.Name switch
            {
                "analyze-orchestration-performance" => await AnalyzeOrchestrationPerformancePromptAsync(request.Arguments),
                "troubleshoot-orchestration" => await TroubleshootOrchestrationPromptAsync(request.Arguments),
                "optimize-orchestration-schedule" => await OptimizeOrchestrationSchedulePromptAsync(request.Arguments),
                "create-orchestration-plan" => await CreateOrchestrationPlanPromptAsync(request.Arguments),
                "monitor-orchestration-health" => await MonitorOrchestrationHealthPromptAsync(request.Arguments),
                "generate-orchestration-report" => await GenerateOrchestrationReportPromptAsync(request.Arguments),
                _ => new GetPromptResponse
                {
                    Description = $"Unknown prompt: {request.Name}",
                    Messages = new List<McpPromptMessage>
                    {
                        new McpPromptMessage
                        {
                            Role = "user",
                            Content = new McpPromptContent
                            {
                                Type = "text",
                                Text = $"Error: Unknown prompt '{request.Name}'"
                            }
                        }
                    }
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting orchestrator prompt: {Name}", request.Name);
            
            return new GetPromptResponse
            {
                Description = $"Error getting prompt: {request.Name}",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent
                        {
                            Type = "text",
                            Text = $"Error: {ex.Message}"
                        }
                    }
                }
            };
        }
    }

    /// <summary>
    /// Checks if a prompt exists
    /// </summary>
    public Task<bool> PromptExistsAsync(string name, CancellationToken cancellationToken = default)
    {
        var validPrompts = new[] {
            "analyze-orchestration-performance", "troubleshoot-orchestration",
            "optimize-orchestration-schedule", "create-orchestration-plan",
            "monitor-orchestration-health", "generate-orchestration-report"
        };

        return Task.FromResult(validPrompts.Contains(name));
    }

    private Task<GetPromptResponse> AnalyzeOrchestrationPerformancePromptAsync(Dictionary<string, object>? arguments)
    {
        if (arguments == null || !arguments.TryGetValue("orchestratedFlowId", out var flowIdObj) ||
            !Guid.TryParse(flowIdObj.ToString(), out var orchestratedFlowId))
        {
            return Task.FromResult(new GetPromptResponse
            {
                Description = "Error: orchestratedFlowId is required",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent
                        {
                            Type = "text",
                            Text = "Error: orchestratedFlowId parameter is required and must be a valid GUID"
                        }
                    }
                }
            });
        }

        var timeRange = arguments.TryGetValue("timeRange", out var timeObj) ? timeObj.ToString() : "24h";

        return Task.FromResult(new GetPromptResponse
        {
            Description = $"Analyze orchestration performance for flow {orchestratedFlowId}",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent
                    {
                        Type = "text",
                        Text = $@"Please analyze the orchestration performance for the following details:

Orchestrated Flow ID: {orchestratedFlowId}
Time Range: {timeRange}

Please provide a comprehensive performance analysis including:
1. Execution time trends and patterns
2. Success/failure rates and error analysis
3. Resource utilization metrics
4. Bottleneck identification
5. Performance comparison with historical data
6. Optimization recommendations
7. Capacity planning suggestions
8. Alert threshold recommendations

Focus on actionable insights and specific recommendations for improving orchestration performance."
                    }
                }
            }
        });
    }

    private Task<GetPromptResponse> TroubleshootOrchestrationPromptAsync(Dictionary<string, object>? arguments)
    {
        if (arguments == null || !arguments.TryGetValue("orchestratedFlowId", out var flowIdObj) ||
            !Guid.TryParse(flowIdObj.ToString(), out var orchestratedFlowId))
        {
            return Task.FromResult(new GetPromptResponse
            {
                Description = "Error: orchestratedFlowId is required",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent
                        {
                            Type = "text",
                            Text = "Error: orchestratedFlowId parameter is required and must be a valid GUID"
                        }
                    }
                }
            });
        }

        var errorDescription = arguments.TryGetValue("errorDescription", out var errorObj) ? errorObj.ToString() : "No specific error description provided";

        return Task.FromResult(new GetPromptResponse
        {
            Description = $"Troubleshoot orchestration issues for flow {orchestratedFlowId}",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent
                    {
                        Type = "text",
                        Text = $@"Please help troubleshoot orchestration issues for the following details:

Orchestrated Flow ID: {orchestratedFlowId}
Error Description: {errorDescription}

Please provide comprehensive troubleshooting guidance including:
1. Root cause analysis based on the error description
2. Step-by-step diagnostic procedures
3. Common issues and their solutions
4. Configuration validation checklist
5. Dependency verification steps
6. Log analysis recommendations
7. Recovery procedures
8. Prevention strategies for future occurrences

Focus on practical solutions and clear action items to resolve the issues."
                    }
                }
            }
        });
    }

    private Task<GetPromptResponse> OptimizeOrchestrationSchedulePromptAsync(Dictionary<string, object>? arguments)
    {
        var orchestratedFlowId = arguments?.GetValueOrDefault("orchestratedFlowId")?.ToString() ?? "unknown";
        var currentSchedule = arguments?.GetValueOrDefault("currentSchedule")?.ToString() ?? "not provided";
        var constraints = arguments?.GetValueOrDefault("constraints")?.ToString() ?? "none specified";

        return Task.FromResult(new GetPromptResponse
        {
            Description = "Optimize orchestration schedule for better performance and resource utilization",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent
                    {
                        Type = "text",
                        Text = $@"Please analyze and optimize the orchestration schedule for flow {orchestratedFlowId}.

Current Schedule: {currentSchedule}
Constraints: {constraints}

Provide optimization recommendations including:
1. Schedule efficiency analysis
2. Resource utilization improvements
3. Timing optimization suggestions
4. Dependency management enhancements
5. Performance impact assessment
6. Risk mitigation strategies
7. Implementation timeline
8. Monitoring recommendations

Focus on practical optimizations that improve overall system performance."
                    }
                }
            }
        });
    }

    private Task<GetPromptResponse> CreateOrchestrationPlanPromptAsync(Dictionary<string, object>? arguments)
    {
        var requirements = arguments?.GetValueOrDefault("requirements")?.ToString() ?? "not specified";
        var resources = arguments?.GetValueOrDefault("resources")?.ToString() ?? "unknown";
        var timeline = arguments?.GetValueOrDefault("timeline")?.ToString() ?? "flexible";

        return Task.FromResult(new GetPromptResponse
        {
            Description = "Create a comprehensive orchestration plan based on requirements",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent
                    {
                        Type = "text",
                        Text = $@"Please create a comprehensive orchestration plan with the following details:

Requirements: {requirements}
Available Resources: {resources}
Timeline: {timeline}

The plan should include:
1. Workflow design and structure
2. Step-by-step execution sequence
3. Resource allocation strategy
4. Dependency mapping
5. Error handling procedures
6. Monitoring and alerting setup
7. Performance optimization guidelines
8. Testing and validation approach
9. Deployment strategy
10. Maintenance and support procedures

Provide a detailed, actionable plan that ensures successful orchestration implementation."
                    }
                }
            }
        });
    }

    private Task<GetPromptResponse> MonitorOrchestrationHealthPromptAsync(Dictionary<string, object>? arguments)
    {
        var orchestratedFlowId = arguments?.GetValueOrDefault("orchestratedFlowId")?.ToString() ?? "unknown";
        var healthMetrics = arguments?.GetValueOrDefault("healthMetrics")?.ToString() ?? "not provided";
        var alertThresholds = arguments?.GetValueOrDefault("alertThresholds")?.ToString() ?? "default";

        return Task.FromResult(new GetPromptResponse
        {
            Description = "Monitor and analyze orchestration health status and metrics",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent
                    {
                        Type = "text",
                        Text = $@"Please analyze the health monitoring for orchestration flow {orchestratedFlowId}.

Current Health Metrics: {healthMetrics}
Alert Thresholds: {alertThresholds}

Provide health monitoring analysis including:
1. Current health status assessment
2. Performance trend analysis
3. Resource utilization review
4. Error rate evaluation
5. Alert threshold optimization
6. Proactive monitoring recommendations
7. Health dashboard design
8. Automated response procedures
9. Escalation protocols
10. Continuous improvement suggestions

Focus on maintaining optimal orchestration health and preventing issues."
                    }
                }
            }
        });
    }

    private Task<GetPromptResponse> GenerateOrchestrationReportPromptAsync(Dictionary<string, object>? arguments)
    {
        var orchestratedFlowId = arguments?.GetValueOrDefault("orchestratedFlowId")?.ToString() ?? "unknown";
        var reportType = arguments?.GetValueOrDefault("reportType")?.ToString() ?? "comprehensive";
        var timeRange = arguments?.GetValueOrDefault("timeRange")?.ToString() ?? "last 24 hours";
        var includeMetrics = arguments?.GetValueOrDefault("includeMetrics")?.ToString() ?? "true";

        return Task.FromResult(new GetPromptResponse
        {
            Description = "Generate comprehensive orchestration performance and status report",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent
                    {
                        Type = "text",
                        Text = $@"Please generate a {reportType} orchestration report for flow {orchestratedFlowId}.

Time Range: {timeRange}
Include Metrics: {includeMetrics}

The report should include:
1. Executive summary
2. Orchestration performance overview
3. Execution statistics and trends
4. Resource utilization analysis
5. Error and failure analysis
6. Success rate and reliability metrics
7. Performance bottleneck identification
8. Cost analysis and optimization opportunities
9. Compliance and audit information
10. Recommendations for improvement
11. Action items and next steps
12. Appendices with detailed data

Provide a professional, comprehensive report suitable for stakeholders and technical teams."
                    }
                }
            }
        });
    }
}
