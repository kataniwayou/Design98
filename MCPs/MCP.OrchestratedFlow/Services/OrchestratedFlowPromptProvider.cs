using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Shared.Entities;
using Shared.MCP.Models;
using Shared.MCP.Interfaces;

namespace MCP.OrchestratedFlow.Services;

/// <summary>
/// Prompt provider for OrchestratedFlow MCP operations
/// </summary>
public class OrchestratedFlowPromptProvider : IMcpPromptProvider
{
    private readonly IOrchestratedFlowManagerClient _managerClient;
    private readonly ILogger<OrchestratedFlowPromptProvider> _logger;

    public OrchestratedFlowPromptProvider(IOrchestratedFlowManagerClient managerClient, ILogger<OrchestratedFlowPromptProvider> logger)
    {
        _managerClient = managerClient;
        _logger = logger;
    }

    public Task<ListPromptsResponse> ListPromptsAsync(ListPromptsRequest request, CancellationToken cancellationToken = default)
    {
        var prompts = new List<McpPrompt>
        {
            new McpPrompt
            {
                Name = "analyze-orchestrated-flow",
                Description = "Analyze an orchestrated flow configuration and provide insights",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument
                    {
                        Name = "orchestratedFlowId",
                        Description = "ID of the orchestrated flow to analyze",
                        Required = true
                    }
                }
            },
            new McpPrompt
            {
                Name = "create-orchestrated-flow-plan",
                Description = "Create a comprehensive plan for a new orchestrated flow",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument
                    {
                        Name = "workflowId",
                        Description = "ID of the workflow to orchestrate",
                        Required = true
                    },
                    new McpPromptArgument
                    {
                        Name = "requirements",
                        Description = "Requirements and constraints for the orchestrated flow",
                        Required = false
                    }
                }
            },
            new McpPrompt
            {
                Name = "optimize-orchestrated-flow-schedule",
                Description = "Optimize the scheduling configuration for an orchestrated flow",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument
                    {
                        Name = "orchestratedFlowId",
                        Description = "ID of the orchestrated flow to optimize",
                        Required = true
                    },
                    new McpPromptArgument
                    {
                        Name = "constraints",
                        Description = "Scheduling constraints and preferences",
                        Required = false
                    }
                }
            },
            new McpPrompt
            {
                Name = "troubleshoot-orchestrated-flow",
                Description = "Troubleshoot issues with an orchestrated flow",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument
                    {
                        Name = "orchestratedFlowId",
                        Description = "ID of the orchestrated flow with issues",
                        Required = true
                    },
                    new McpPromptArgument
                    {
                        Name = "symptoms",
                        Description = "Description of the issues or symptoms",
                        Required = false
                    }
                }
            },
            new McpPrompt
            {
                Name = "compare-orchestrated-flows",
                Description = "Compare multiple orchestrated flows and highlight differences",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument
                    {
                        Name = "orchestratedFlowIds",
                        Description = "Comma-separated list of orchestrated flow IDs to compare",
                        Required = true
                    }
                }
            },
            new McpPrompt
            {
                Name = "validate-orchestrated-flow-dependencies",
                Description = "Validate dependencies and relationships for an orchestrated flow",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument
                    {
                        Name = "orchestratedFlowId",
                        Description = "ID of the orchestrated flow to validate",
                        Required = true
                    }
                }
            },
            new McpPrompt
            {
                Name = "generate-orchestrated-flow-documentation",
                Description = "Generate comprehensive documentation for an orchestrated flow",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument
                    {
                        Name = "orchestratedFlowId",
                        Description = "ID of the orchestrated flow to document",
                        Required = true
                    },
                    new McpPromptArgument
                    {
                        Name = "includeDetails",
                        Description = "Whether to include detailed technical information",
                        Required = false
                    }
                }
            },
            new McpPrompt
            {
                Name = "suggest-orchestrated-flow-improvements",
                Description = "Suggest improvements for an orchestrated flow configuration",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument
                    {
                        Name = "orchestratedFlowId",
                        Description = "ID of the orchestrated flow to improve",
                        Required = true
                    },
                    new McpPromptArgument
                    {
                        Name = "focusAreas",
                        Description = "Specific areas to focus on for improvements",
                        Required = false
                    }
                }
            }
        };

        return Task.FromResult(new ListPromptsResponse { Prompts = prompts });
    }

    public async Task<GetPromptResponse> GetPromptAsync(GetPromptRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            return request.Name switch
            {
                "analyze-orchestrated-flow" => await AnalyzeOrchestratedFlowPromptAsync(request.Arguments),
                "create-orchestrated-flow-plan" => await CreateOrchestratedFlowPlanPromptAsync(request.Arguments),
                "optimize-orchestrated-flow-schedule" => await OptimizeOrchestratedFlowSchedulePromptAsync(request.Arguments),
                "troubleshoot-orchestrated-flow" => await TroubleshootOrchestratedFlowPromptAsync(request.Arguments),
                "compare-orchestrated-flows" => await CompareOrchestratedFlowsPromptAsync(request.Arguments),
                "validate-orchestrated-flow-dependencies" => await ValidateOrchestratedFlowDependenciesPromptAsync(request.Arguments),
                "generate-orchestrated-flow-documentation" => await GenerateOrchestratedFlowDocumentationPromptAsync(request.Arguments),
                "suggest-orchestrated-flow-improvements" => await SuggestOrchestratedFlowImprovementsPromptAsync(request.Arguments),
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
                                Text = $"Unknown prompt: {request.Name}"
                            }
                        }
                    }
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting prompt: {PromptName}", request.Name);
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
                            Text = $"Error getting prompt {request.Name}: {ex.Message}"
                        }
                    }
                }
            };
        }
    }

    private async Task<GetPromptResponse> AnalyzeOrchestratedFlowPromptAsync(Dictionary<string, object>? arguments)
    {
        if (arguments == null || !arguments.TryGetValue("orchestratedFlowId", out var orchestratedFlowIdObj) ||
            !Guid.TryParse(orchestratedFlowIdObj.ToString(), out var orchestratedFlowId))
        {
            return new GetPromptResponse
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
            };
        }

        var orchestratedFlow = await _managerClient.GetByIdAsync(orchestratedFlowId);
        if (orchestratedFlow == null)
        {
            return new GetPromptResponse
            {
                Description = "OrchestratedFlow not found",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent
                        {
                            Type = "text",
                            Text = $"OrchestratedFlow with ID {orchestratedFlowId} not found"
                        }
                    }
                }
            };
        }

        var orchestratedFlowJson = JsonConvert.SerializeObject(orchestratedFlow, Formatting.Indented);

        return new GetPromptResponse
        {
            Description = $"Analyze OrchestratedFlow: {orchestratedFlow.Name}",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent
                    {
                        Type = "text",
                        Text = $@"Please analyze the following orchestrated flow configuration and provide insights:

OrchestratedFlow Details:
{orchestratedFlowJson}

Please analyze:
1. Configuration completeness and validity
2. Scheduling setup (cron expression, enabled status, one-time execution)
3. Workflow and assignment relationships
4. Potential issues or improvements
5. Best practices compliance
6. Performance considerations
7. Maintenance recommendations

Provide a comprehensive analysis with actionable recommendations."
                    }
                }
            }
        };
    }

    private Task<GetPromptResponse> CreateOrchestratedFlowPlanPromptAsync(Dictionary<string, object>? arguments)
    {
        if (arguments == null || !arguments.TryGetValue("workflowId", out var workflowIdObj) ||
            !Guid.TryParse(workflowIdObj.ToString(), out var workflowId))
        {
            return Task.FromResult(new GetPromptResponse
            {
                Description = "Error: workflowId is required",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent
                        {
                            Type = "text",
                            Text = "Error: workflowId parameter is required and must be a valid GUID"
                        }
                    }
                }
            });
        }

        var requirements = arguments.TryGetValue("requirements", out var reqObj) ? reqObj.ToString() : "No specific requirements provided";

        return Task.FromResult(new GetPromptResponse
        {
            Description = $"Create OrchestratedFlow plan for workflow {workflowId}",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent
                    {
                        Type = "text",
                        Text = $@"Please create a comprehensive plan for a new orchestrated flow with the following details:

Workflow ID: {workflowId}
Requirements: {requirements}

Please provide a detailed plan including:
1. Orchestrated flow configuration structure
2. Recommended naming convention (version and name)
3. Scheduling strategy and cron expression recommendations
4. Assignment selection and organization
5. Error handling and monitoring considerations
6. Testing and validation approach
7. Deployment and maintenance plan
8. Performance optimization suggestions
9. Security and compliance considerations
10. Documentation requirements

Provide specific, actionable recommendations for each area."
                    }
                }
            }
        });
    }

    private async Task<GetPromptResponse> OptimizeOrchestratedFlowSchedulePromptAsync(Dictionary<string, object>? arguments)
    {
        if (arguments == null || !arguments.TryGetValue("orchestratedFlowId", out var orchestratedFlowIdObj) ||
            !Guid.TryParse(orchestratedFlowIdObj.ToString(), out var orchestratedFlowId))
        {
            return new GetPromptResponse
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
            };
        }

        var orchestratedFlow = await _managerClient.GetByIdAsync(orchestratedFlowId);
        if (orchestratedFlow == null)
        {
            return new GetPromptResponse
            {
                Description = "OrchestratedFlow not found",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent
                        {
                            Type = "text",
                            Text = $"OrchestratedFlow with ID {orchestratedFlowId} not found"
                        }
                    }
                }
            };
        }

        var constraints = arguments.TryGetValue("constraints", out var constraintsObj) ? constraintsObj.ToString() : "No specific constraints provided";
        var orchestratedFlowJson = JsonConvert.SerializeObject(orchestratedFlow, Formatting.Indented);

        return new GetPromptResponse
        {
            Description = $"Optimize schedule for OrchestratedFlow: {orchestratedFlow.Name}",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent
                    {
                        Type = "text",
                        Text = $@"Please optimize the scheduling configuration for the following orchestrated flow:

OrchestratedFlow Details:
{orchestratedFlowJson}

Constraints: {constraints}

Please provide optimization recommendations for:
1. Cron expression optimization for efficiency and resource usage
2. Schedule timing to avoid conflicts and peak loads
3. One-time vs recurring execution strategy
4. Error handling and retry mechanisms
5. Monitoring and alerting setup
6. Performance impact considerations
7. Maintenance window planning
8. Resource allocation optimization
9. Dependency management
10. Scalability considerations

Provide specific cron expressions and configuration recommendations."
                    }
                }
            }
        };
    }

    private async Task<GetPromptResponse> TroubleshootOrchestratedFlowPromptAsync(Dictionary<string, object>? arguments)
    {
        if (arguments == null || !arguments.TryGetValue("orchestratedFlowId", out var orchestratedFlowIdObj) ||
            !Guid.TryParse(orchestratedFlowIdObj.ToString(), out var orchestratedFlowId))
        {
            return new GetPromptResponse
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
            };
        }

        var orchestratedFlow = await _managerClient.GetByIdAsync(orchestratedFlowId);
        if (orchestratedFlow == null)
        {
            return new GetPromptResponse
            {
                Description = "OrchestratedFlow not found",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent
                        {
                            Type = "text",
                            Text = $"OrchestratedFlow with ID {orchestratedFlowId} not found"
                        }
                    }
                }
            };
        }

        var symptoms = arguments.TryGetValue("symptoms", out var symptomsObj) ? symptomsObj.ToString() : "No specific symptoms provided";
        var orchestratedFlowJson = JsonConvert.SerializeObject(orchestratedFlow, Formatting.Indented);

        return new GetPromptResponse
        {
            Description = $"Troubleshoot OrchestratedFlow: {orchestratedFlow.Name}",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent
                    {
                        Type = "text",
                        Text = $@"Please help troubleshoot issues with the following orchestrated flow:

OrchestratedFlow Details:
{orchestratedFlowJson}

Reported Symptoms: {symptoms}

Please provide troubleshooting guidance for:
1. Common configuration issues and fixes
2. Scheduling problems and solutions
3. Workflow and assignment dependency issues
4. Performance bottlenecks and optimizations
5. Error patterns and resolution strategies
6. Monitoring and logging recommendations
7. Testing and validation approaches
8. Recovery and rollback procedures
9. Preventive measures and best practices
10. Escalation procedures

Provide step-by-step troubleshooting instructions and diagnostic commands."
                    }
                }
            }
        };
    }

    private async Task<GetPromptResponse> CompareOrchestratedFlowsPromptAsync(Dictionary<string, object>? arguments)
    {
        if (arguments == null || !arguments.TryGetValue("orchestratedFlowIds", out var orchestratedFlowIdsObj))
        {
            return new GetPromptResponse
            {
                Description = "Error: orchestratedFlowIds is required",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent
                        {
                            Type = "text",
                            Text = "Error: orchestratedFlowIds parameter is required (comma-separated list of GUIDs)"
                        }
                    }
                }
            };
        }

        var orchestratedFlowIdStrings = orchestratedFlowIdsObj.ToString()?.Split(',', StringSplitOptions.RemoveEmptyEntries) ?? Array.Empty<string>();
        var orchestratedFlowIds = orchestratedFlowIdStrings.Where(id => Guid.TryParse(id.Trim(), out _))
                                                           .Select(id => Guid.Parse(id.Trim()))
                                                           .ToList();

        if (orchestratedFlowIds.Count < 2)
        {
            return new GetPromptResponse
            {
                Description = "Error: At least 2 valid orchestrated flow IDs required",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent
                        {
                            Type = "text",
                            Text = "Error: At least 2 valid orchestrated flow IDs are required for comparison"
                        }
                    }
                }
            };
        }

        var orchestratedFlows = new List<OrchestratedFlowEntity>();
        foreach (var id in orchestratedFlowIds)
        {
            var orchestratedFlow = await _managerClient.GetByIdAsync(id);
            if (orchestratedFlow != null)
            {
                orchestratedFlows.Add(orchestratedFlow);
            }
        }

        if (orchestratedFlows.Count < 2)
        {
            return new GetPromptResponse
            {
                Description = "Error: Not enough orchestrated flows found",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent
                        {
                            Type = "text",
                            Text = "Error: Not enough orchestrated flows found for comparison"
                        }
                    }
                }
            };
        }

        var orchestratedFlowsJson = JsonConvert.SerializeObject(orchestratedFlows, Formatting.Indented);

        return new GetPromptResponse
        {
            Description = $"Compare {orchestratedFlows.Count} OrchestratedFlows",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent
                    {
                        Type = "text",
                        Text = $@"Please compare the following orchestrated flows and highlight differences:

OrchestratedFlows to Compare:
{orchestratedFlowsJson}

Please provide a detailed comparison including:
1. Configuration differences (versions, names, descriptions)
2. Workflow and assignment variations
3. Scheduling differences (cron expressions, enabled status)
4. Execution type differences (one-time vs recurring)
5. Performance characteristics comparison
6. Complexity and maintainability analysis
7. Best practices compliance comparison
8. Recommendations for standardization
9. Migration or consolidation opportunities
10. Risk assessment for each configuration

Provide a comprehensive comparison matrix and recommendations."
                    }
                }
            }
        };
    }

    private async Task<GetPromptResponse> ValidateOrchestratedFlowDependenciesPromptAsync(Dictionary<string, object>? arguments)
    {
        if (arguments == null || !arguments.TryGetValue("orchestratedFlowId", out var orchestratedFlowIdObj) ||
            !Guid.TryParse(orchestratedFlowIdObj.ToString(), out var orchestratedFlowId))
        {
            return new GetPromptResponse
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
            };
        }

        var orchestratedFlow = await _managerClient.GetByIdAsync(orchestratedFlowId);
        if (orchestratedFlow == null)
        {
            return new GetPromptResponse
            {
                Description = "OrchestratedFlow not found",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent
                        {
                            Type = "text",
                            Text = $"OrchestratedFlow with ID {orchestratedFlowId} not found"
                        }
                    }
                }
            };
        }

        var orchestratedFlowJson = JsonConvert.SerializeObject(orchestratedFlow, Formatting.Indented);

        return new GetPromptResponse
        {
            Description = $"Validate dependencies for OrchestratedFlow: {orchestratedFlow.Name}",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent
                    {
                        Type = "text",
                        Text = $@"Please validate dependencies and relationships for the following orchestrated flow:

OrchestratedFlow Details:
{orchestratedFlowJson}

Please validate:
1. Workflow dependency validation (WorkflowId exists and is valid)
2. Assignment dependencies (all AssignmentIds exist and are valid)
3. Cross-dependencies between assignments
4. Resource availability and constraints
5. Scheduling conflicts and dependencies
6. Data flow and processing dependencies
7. Security and access control dependencies
8. Infrastructure and service dependencies
9. Version compatibility checks
10. Circular dependency detection

Provide a comprehensive dependency validation report with recommendations."
                    }
                }
            }
        };
    }

    private async Task<GetPromptResponse> GenerateOrchestratedFlowDocumentationPromptAsync(Dictionary<string, object>? arguments)
    {
        if (arguments == null || !arguments.TryGetValue("orchestratedFlowId", out var orchestratedFlowIdObj) ||
            !Guid.TryParse(orchestratedFlowIdObj.ToString(), out var orchestratedFlowId))
        {
            return new GetPromptResponse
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
            };
        }

        var orchestratedFlow = await _managerClient.GetByIdAsync(orchestratedFlowId);
        if (orchestratedFlow == null)
        {
            return new GetPromptResponse
            {
                Description = "OrchestratedFlow not found",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent
                        {
                            Type = "text",
                            Text = $"OrchestratedFlow with ID {orchestratedFlowId} not found"
                        }
                    }
                }
            };
        }

        var includeDetails = arguments.TryGetValue("includeDetails", out var includeDetailsObj) &&
                           bool.TryParse(includeDetailsObj.ToString(), out var details) && details;
        var orchestratedFlowJson = JsonConvert.SerializeObject(orchestratedFlow, Formatting.Indented);

        return new GetPromptResponse
        {
            Description = $"Generate documentation for OrchestratedFlow: {orchestratedFlow.Name}",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent
                    {
                        Type = "text",
                        Text = $@"Please generate comprehensive documentation for the following orchestrated flow:

OrchestratedFlow Details:
{orchestratedFlowJson}

Include detailed technical information: {includeDetails}

Please generate documentation including:
1. Executive summary and purpose
2. Configuration overview and specifications
3. Workflow and assignment details
4. Scheduling configuration and timing
5. Dependencies and relationships
6. Performance characteristics and requirements
7. Monitoring and alerting setup
8. Troubleshooting guide and common issues
9. Maintenance procedures and schedules
10. Security considerations and compliance
{(includeDetails ? @"11. Technical implementation details
12. API endpoints and integration points
13. Database schema and data flow
14. Error handling and recovery procedures
15. Testing and validation procedures" : "")}

Generate professional, comprehensive documentation suitable for technical teams."
                    }
                }
            }
        };
    }

    private async Task<GetPromptResponse> SuggestOrchestratedFlowImprovementsPromptAsync(Dictionary<string, object>? arguments)
    {
        if (arguments == null || !arguments.TryGetValue("orchestratedFlowId", out var orchestratedFlowIdObj) ||
            !Guid.TryParse(orchestratedFlowIdObj.ToString(), out var orchestratedFlowId))
        {
            return new GetPromptResponse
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
            };
        }

        var orchestratedFlow = await _managerClient.GetByIdAsync(orchestratedFlowId);
        if (orchestratedFlow == null)
        {
            return new GetPromptResponse
            {
                Description = "OrchestratedFlow not found",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent
                        {
                            Type = "text",
                            Text = $"OrchestratedFlow with ID {orchestratedFlowId} not found"
                        }
                    }
                }
            };
        }

        var focusAreas = arguments.TryGetValue("focusAreas", out var focusAreasObj) ? focusAreasObj.ToString() : "All areas";
        var orchestratedFlowJson = JsonConvert.SerializeObject(orchestratedFlow, Formatting.Indented);

        return new GetPromptResponse
        {
            Description = $"Suggest improvements for OrchestratedFlow: {orchestratedFlow.Name}",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent
                    {
                        Type = "text",
                        Text = $@"Please suggest improvements for the following orchestrated flow configuration:

OrchestratedFlow Details:
{orchestratedFlowJson}

Focus Areas: {focusAreas}

Please provide improvement suggestions for:
1. Configuration optimization and best practices
2. Scheduling efficiency and resource utilization
3. Performance improvements and bottleneck elimination
4. Error handling and resilience enhancements
5. Monitoring and observability improvements
6. Security and compliance enhancements
7. Maintainability and documentation improvements
8. Scalability and future-proofing considerations
9. Cost optimization and resource efficiency
10. Integration and dependency optimization

Provide specific, actionable recommendations with implementation priorities and expected benefits."
                    }
                }
            }
        };
    }

    public Task<bool> PromptExistsAsync(string name, CancellationToken cancellationToken = default)
    {
        var validPrompts = new[] {
            "analyze-orchestrated-flow", "create-orchestrated-flow-plan", "optimize-orchestrated-flow-schedule",
            "troubleshoot-orchestrated-flow", "compare-orchestrated-flows", "validate-orchestrated-flow-dependencies",
            "generate-orchestrated-flow-documentation", "suggest-orchestrated-flow-improvements"
        };
        return Task.FromResult(validPrompts.Contains(name));
    }
}
