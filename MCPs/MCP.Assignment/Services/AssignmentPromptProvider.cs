using Microsoft.Extensions.Logging;
using Shared.MCP.Interfaces;
using Shared.MCP.Models;
using System.Text.Json;

namespace MCP.Assignment.Services;

/// <summary>
/// Provides MCP prompts for assignment analysis and management
/// </summary>
public class AssignmentPromptProvider : IMcpPromptProvider
{
    private readonly IAssignmentManagerClient _assignmentClient;
    private readonly ILogger<AssignmentPromptProvider> _logger;

    public AssignmentPromptProvider(IAssignmentManagerClient assignmentClient, ILogger<AssignmentPromptProvider> logger)
    {
        _assignmentClient = assignmentClient;
        _logger = logger;
    }

    public Task<ListPromptsResponse> ListPromptsAsync(ListPromptsRequest request, CancellationToken cancellationToken = default)
    {
        var prompts = new List<McpPrompt>
        {
            new McpPrompt
            {
                Name = "analyze-assignment-distribution",
                Description = "Analyze assignment distribution across steps and entities to identify patterns and potential optimization opportunities",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "focus", Description = "Analysis focus: 'steps', 'entities', 'versions', or 'all'", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "compare-assignments",
                Description = "Compare multiple assignments to identify similarities, differences, and potential consolidation opportunities",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "assignmentIds", Description = "Comma-separated list of assignment IDs or composite keys to compare", Required = true },
                    new McpPromptArgument { Name = "criteria", Description = "Comparison criteria: 'entities', 'steps', 'structure', or 'all'", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "validate-assignment-integrity",
                Description = "Validate assignment integrity including step references, entity relationships, and configuration consistency",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "assignmentId", Description = "Assignment ID or composite key to validate (optional - validates all if not provided)", Required = false },
                    new McpPromptArgument { Name = "checkLevel", Description = "Validation level: 'basic', 'detailed', or 'comprehensive'", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "suggest-assignment-optimization",
                Description = "Suggest optimization strategies for assignment configurations based on usage patterns and performance metrics",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "optimizationGoal", Description = "Optimization goal: 'performance', 'maintainability', 'scalability', or 'all'", Required = false },
                    new McpPromptArgument { Name = "scope", Description = "Optimization scope: 'single', 'step', 'version', or 'global'", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "assignment-dependency-analysis",
                Description = "Analyze assignment dependencies and their impact on workflow execution and entity relationships",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "assignmentId", Description = "Assignment ID or composite key to analyze", Required = true },
                    new McpPromptArgument { Name = "analysisDepth", Description = "Analysis depth: 'immediate', 'extended', or 'complete'", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "assignment-migration-plan",
                Description = "Create a migration plan for updating assignments between versions or restructuring entity relationships",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "sourceVersion", Description = "Source version to migrate from", Required = true },
                    new McpPromptArgument { Name = "targetVersion", Description = "Target version to migrate to", Required = true },
                    new McpPromptArgument { Name = "migrationStrategy", Description = "Migration strategy: 'conservative', 'aggressive', or 'balanced'", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "assignment-performance-analysis",
                Description = "Analyze assignment performance characteristics and identify potential bottlenecks or optimization opportunities",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "timeframe", Description = "Analysis timeframe: 'recent', 'historical', or 'all'", Required = false },
                    new McpPromptArgument { Name = "metrics", Description = "Performance metrics to focus on: 'execution', 'resource', 'throughput', or 'all'", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "assignment-troubleshooting",
                Description = "Troubleshoot assignment issues and provide recommendations for resolution",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "issueType", Description = "Type of issue: 'configuration', 'performance', 'dependency', or 'execution'", Required = false },
                    new McpPromptArgument { Name = "assignmentId", Description = "Assignment ID or composite key experiencing issues (optional)", Required = false }
                }
            }
        };

        return Task.FromResult(new ListPromptsResponse { Prompts = prompts });
    }

    public async Task<GetPromptResponse> GetPromptAsync(GetPromptRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Getting assignment prompt: {Name}", request.Name);

            return request.Name switch
            {
                "analyze-assignment-distribution" => await GetAnalyzeDistributionPromptAsync(request.Arguments, cancellationToken),
                "compare-assignments" => await GetCompareAssignmentsPromptAsync(request.Arguments, cancellationToken),
                "validate-assignment-integrity" => await GetValidateIntegrityPromptAsync(request.Arguments, cancellationToken),
                "suggest-assignment-optimization" => await GetOptimizationPromptAsync(request.Arguments, cancellationToken),
                "assignment-dependency-analysis" => await GetDependencyAnalysisPromptAsync(request.Arguments, cancellationToken),
                "assignment-migration-plan" => await GetMigrationPlanPromptAsync(request.Arguments, cancellationToken),
                "assignment-performance-analysis" => await GetPerformanceAnalysisPromptAsync(request.Arguments, cancellationToken),
                "assignment-troubleshooting" => await GetTroubleshootingPromptAsync(request.Arguments, cancellationToken),
                _ => new GetPromptResponse
                {
                    Description = $"Unknown prompt: {request.Name}",
                    Messages = new List<McpPromptMessage>
                    {
                        new McpPromptMessage
                        {
                            Role = "user",
                            Content = new McpPromptContent { Type = "text", Text = $"Unknown assignment prompt: {request.Name}" }
                        }
                    }
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting assignment prompt: {Name}", request.Name);
            return new GetPromptResponse
            {
                Description = $"Error getting prompt: {request.Name}",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent { Type = "text", Text = $"Error getting assignment prompt {request.Name}: {ex.Message}" }
                    }
                }
            };
        }
    }

    private async Task<GetPromptResponse> GetAnalyzeDistributionPromptAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var focus = arguments?.GetValueOrDefault("focus")?.ToString() ?? "all";
        var assignments = await _assignmentClient.GetAllAssignmentsAsync(cancellationToken);
        var assignmentsJson = JsonSerializer.Serialize(assignments, new JsonSerializerOptions { WriteIndented = true });

        var prompt = $@"Analyze the assignment distribution with focus on '{focus}'. Here's the current assignment data:

{assignmentsJson}

Please provide:
1. Distribution patterns across {(focus == "all" ? "steps, entities, and versions" : focus)}
2. Identification of potential imbalances or bottlenecks
3. Recommendations for optimization
4. Risk assessment for current distribution
5. Suggested improvements for better load balancing

Focus your analysis on {focus} aspects and provide actionable insights.";

        return new GetPromptResponse
        {
            Description = "Analyze assignment distribution",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent { Type = "text", Text = prompt }
                }
            }
        };
    }

    private async Task<GetPromptResponse> GetCompareAssignmentsPromptAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var assignmentIds = arguments?.GetValueOrDefault("assignmentIds")?.ToString() ?? "";
        var criteria = arguments?.GetValueOrDefault("criteria")?.ToString() ?? "all";

        if (string.IsNullOrEmpty(assignmentIds))
        {
            return new GetPromptResponse
            {
                Description = "Compare assignments",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent { Type = "text", Text = "Please provide assignment IDs or composite keys to compare." }
                    }
                }
            };
        }

        var ids = assignmentIds.Split(',').Select(id => id.Trim()).ToList();
        var assignments = new List<AssignmentEntityDto>();

        foreach (var id in ids)
        {
            AssignmentEntityDto? assignment = null;
            
            if (Guid.TryParse(id, out var guidId))
            {
                assignment = await _assignmentClient.GetAssignmentByIdAsync(guidId, cancellationToken);
            }
            else if (id.Contains('_'))
            {
                var parts = id.Split('_', 2);
                if (parts.Length == 2)
                {
                    assignment = await _assignmentClient.GetAssignmentByCompositeKeyAsync(parts[0], parts[1], cancellationToken);
                }
            }

            if (assignment != null)
                assignments.Add(assignment);
        }

        var assignmentsJson = JsonSerializer.Serialize(assignments, new JsonSerializerOptions { WriteIndented = true });

        var prompt = $@"Compare the following assignments based on '{criteria}' criteria:

{assignmentsJson}

Please provide:
1. Detailed comparison of {(criteria == "all" ? "entities, steps, and structure" : criteria)}
2. Similarities and differences analysis
3. Potential consolidation opportunities
4. Risk assessment for any proposed changes
5. Recommendations for optimization or standardization

Focus your comparison on {criteria} aspects and identify actionable improvements.";

        return new GetPromptResponse
        {
            Description = "Compare assignments",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent { Type = "text", Text = prompt }
                }
            }
        };
    }

    private async Task<GetPromptResponse> GetValidateIntegrityPromptAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var assignmentId = arguments?.GetValueOrDefault("assignmentId")?.ToString();
        var checkLevel = arguments?.GetValueOrDefault("checkLevel")?.ToString() ?? "detailed";

        List<AssignmentEntityDto> assignments;

        if (!string.IsNullOrEmpty(assignmentId))
        {
            AssignmentEntityDto? assignment = null;
            
            if (Guid.TryParse(assignmentId, out var guidId))
            {
                assignment = await _assignmentClient.GetAssignmentByIdAsync(guidId, cancellationToken);
            }
            else if (assignmentId.Contains('_'))
            {
                var parts = assignmentId.Split('_', 2);
                if (parts.Length == 2)
                {
                    assignment = await _assignmentClient.GetAssignmentByCompositeKeyAsync(parts[0], parts[1], cancellationToken);
                }
            }

            assignments = assignment != null ? new List<AssignmentEntityDto> { assignment } : new List<AssignmentEntityDto>();
        }
        else
        {
            assignments = await _assignmentClient.GetAllAssignmentsAsync(cancellationToken);
        }

        var assignmentsJson = JsonSerializer.Serialize(assignments, new JsonSerializerOptions { WriteIndented = true });

        var prompt = $@"Validate assignment integrity at '{checkLevel}' level for the following assignments:

{assignmentsJson}

Please provide:
1. Step reference validation (ensure all step IDs are valid)
2. Entity relationship consistency checks
3. Configuration validation (required fields, data types, constraints)
4. Cross-assignment dependency validation
5. Version compatibility assessment
6. Identification of orphaned or invalid references
7. Recommendations for fixing any issues found

Perform a {checkLevel} validation and provide specific actionable recommendations for any issues discovered.";

        return new GetPromptResponse
        {
            Description = "Validate assignment integrity",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent { Type = "text", Text = prompt }
                }
            }
        };
    }

    private async Task<GetPromptResponse> GetOptimizationPromptAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var optimizationGoal = arguments?.GetValueOrDefault("optimizationGoal")?.ToString() ?? "all";
        var scope = arguments?.GetValueOrDefault("scope")?.ToString() ?? "global";
        var assignments = await _assignmentClient.GetAllAssignmentsAsync(cancellationToken);
        var assignmentsJson = JsonSerializer.Serialize(assignments, new JsonSerializerOptions { WriteIndented = true });

        var prompt = $@"Suggest assignment optimization strategies with goal '{optimizationGoal}' and scope '{scope}':

{assignmentsJson}

Please provide:
1. Current state analysis and bottleneck identification
2. Optimization opportunities for {optimizationGoal} improvement
3. Specific recommendations for {scope} scope optimization
4. Implementation roadmap with priorities
5. Risk assessment and mitigation strategies
6. Expected benefits and success metrics
7. Monitoring and maintenance recommendations

Focus on {optimizationGoal} optimization at {scope} level and provide actionable strategies.";

        return new GetPromptResponse
        {
            Description = "Suggest assignment optimization",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent { Type = "text", Text = prompt }
                }
            }
        };
    }

    private async Task<GetPromptResponse> GetDependencyAnalysisPromptAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var assignmentId = arguments?.GetValueOrDefault("assignmentId")?.ToString() ?? "";
        var analysisDepth = arguments?.GetValueOrDefault("analysisDepth")?.ToString() ?? "extended";

        if (string.IsNullOrEmpty(assignmentId))
        {
            return new GetPromptResponse
            {
                Description = "Assignment dependency analysis",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent { Type = "text", Text = "Please provide an assignment ID or composite key to analyze." }
                    }
                }
            };
        }

        AssignmentEntityDto? assignment = null;

        if (Guid.TryParse(assignmentId, out var guidId))
        {
            assignment = await _assignmentClient.GetAssignmentByIdAsync(guidId, cancellationToken);
        }
        else if (assignmentId.Contains('_'))
        {
            var parts = assignmentId.Split('_', 2);
            if (parts.Length == 2)
            {
                assignment = await _assignmentClient.GetAssignmentByCompositeKeyAsync(parts[0], parts[1], cancellationToken);
            }
        }

        if (assignment == null)
        {
            return new GetPromptResponse
            {
                Description = "Assignment dependency analysis",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent { Type = "text", Text = $"Assignment not found: {assignmentId}" }
                    }
                }
            };
        }

        var allAssignments = await _assignmentClient.GetAllAssignmentsAsync(cancellationToken);
        var assignmentJson = JsonSerializer.Serialize(assignment, new JsonSerializerOptions { WriteIndented = true });
        var allAssignmentsJson = JsonSerializer.Serialize(allAssignments, new JsonSerializerOptions { WriteIndented = true });

        var prompt = $@"Analyze assignment dependencies at '{analysisDepth}' depth for:

Target Assignment:
{assignmentJson}

All Assignments Context:
{allAssignmentsJson}

Please provide:
1. Direct dependencies (step and entity relationships)
2. Indirect dependencies (shared entities, related steps)
3. Impact analysis (what would be affected by changes)
4. Dependency chain mapping
5. Risk assessment for dependency changes
6. Recommendations for dependency management
7. Potential circular dependencies or conflicts

Perform {analysisDepth} analysis and provide comprehensive dependency insights.";

        return new GetPromptResponse
        {
            Description = "Assignment dependency analysis",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent { Type = "text", Text = prompt }
                }
            }
        };
    }

    private async Task<GetPromptResponse> GetMigrationPlanPromptAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var sourceVersion = arguments?.GetValueOrDefault("sourceVersion")?.ToString() ?? "";
        var targetVersion = arguments?.GetValueOrDefault("targetVersion")?.ToString() ?? "";
        var migrationStrategy = arguments?.GetValueOrDefault("migrationStrategy")?.ToString() ?? "balanced";

        if (string.IsNullOrEmpty(sourceVersion) || string.IsNullOrEmpty(targetVersion))
        {
            return new GetPromptResponse
            {
                Description = "Assignment migration plan",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent { Type = "text", Text = "Please provide both source and target versions for migration planning." }
                    }
                }
            };
        }

        var sourceAssignments = await _assignmentClient.GetAssignmentsByVersionAsync(sourceVersion, cancellationToken);
        var targetAssignments = await _assignmentClient.GetAssignmentsByVersionAsync(targetVersion, cancellationToken);
        var allAssignments = await _assignmentClient.GetAllAssignmentsAsync(cancellationToken);

        var sourceJson = JsonSerializer.Serialize(sourceAssignments, new JsonSerializerOptions { WriteIndented = true });
        var targetJson = JsonSerializer.Serialize(targetAssignments, new JsonSerializerOptions { WriteIndented = true });

        var prompt = $@"Create assignment migration plan from version '{sourceVersion}' to '{targetVersion}' using '{migrationStrategy}' strategy:

Source Version Assignments ({sourceVersion}):
{sourceJson}

Target Version Assignments ({targetVersion}):
{targetJson}

Please provide:
1. Migration impact assessment
2. Step-by-step migration plan
3. Data transformation requirements
4. Risk mitigation strategies
5. Rollback procedures
6. Testing and validation approach
7. Timeline and resource estimates
8. Post-migration verification steps

Use {migrationStrategy} migration strategy and ensure minimal disruption to operations.";

        return new GetPromptResponse
        {
            Description = "Assignment migration plan",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent { Type = "text", Text = prompt }
                }
            }
        };
    }

    private async Task<GetPromptResponse> GetPerformanceAnalysisPromptAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var timeframe = arguments?.GetValueOrDefault("timeframe")?.ToString() ?? "all";
        var metrics = arguments?.GetValueOrDefault("metrics")?.ToString() ?? "all";
        var assignments = await _assignmentClient.GetAllAssignmentsAsync(cancellationToken);
        var assignmentsJson = JsonSerializer.Serialize(assignments, new JsonSerializerOptions { WriteIndented = true });

        var prompt = $@"Analyze assignment performance characteristics for '{timeframe}' timeframe focusing on '{metrics}' metrics:

{assignmentsJson}

Please provide:
1. Performance baseline establishment
2. Bottleneck identification and analysis
3. Resource utilization patterns
4. Throughput and efficiency metrics
5. Scalability assessment
6. Performance optimization recommendations
7. Monitoring and alerting suggestions
8. Capacity planning insights

Focus on {metrics} performance metrics over {timeframe} timeframe and provide actionable optimization strategies.";

        return new GetPromptResponse
        {
            Description = "Assignment performance analysis",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent { Type = "text", Text = prompt }
                }
            }
        };
    }

    private async Task<GetPromptResponse> GetTroubleshootingPromptAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var issueType = arguments?.GetValueOrDefault("issueType")?.ToString() ?? "all";
        var assignmentId = arguments?.GetValueOrDefault("assignmentId")?.ToString();

        List<AssignmentEntityDto> assignments;

        if (!string.IsNullOrEmpty(assignmentId))
        {
            AssignmentEntityDto? assignment = null;

            if (Guid.TryParse(assignmentId, out var guidId))
            {
                assignment = await _assignmentClient.GetAssignmentByIdAsync(guidId, cancellationToken);
            }
            else if (assignmentId.Contains('_'))
            {
                var parts = assignmentId.Split('_', 2);
                if (parts.Length == 2)
                {
                    assignment = await _assignmentClient.GetAssignmentByCompositeKeyAsync(parts[0], parts[1], cancellationToken);
                }
            }

            assignments = assignment != null ? new List<AssignmentEntityDto> { assignment } : new List<AssignmentEntityDto>();
        }
        else
        {
            assignments = await _assignmentClient.GetAllAssignmentsAsync(cancellationToken);
        }

        var assignmentsJson = JsonSerializer.Serialize(assignments, new JsonSerializerOptions { WriteIndented = true });

        var prompt = $@"Troubleshoot assignment issues of type '{issueType}' for the following assignments:

{assignmentsJson}

Please provide:
1. Issue identification and root cause analysis
2. Diagnostic steps and validation procedures
3. Immediate remediation actions
4. Long-term prevention strategies
5. Monitoring and early warning recommendations
6. Recovery procedures and rollback options
7. Documentation and knowledge sharing suggestions

Focus on {issueType} issues and provide comprehensive troubleshooting guidance with actionable solutions.";

        return new GetPromptResponse
        {
            Description = "Assignment troubleshooting",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent { Type = "text", Text = prompt }
                }
            }
        };
    }

    /// <summary>
    /// Checks if a prompt exists
    /// </summary>
    public Task<bool> PromptExistsAsync(string name, CancellationToken cancellationToken = default)
    {
        var validPrompts = new[] {
            "analyze-assignment-distribution", "compare-assignments", "validate-assignment-integrity", "suggest-assignment-optimization",
            "assignment-dependency-analysis", "assignment-migration-plan", "assignment-performance-analysis", "assignment-troubleshooting"
        };
        return Task.FromResult(validPrompts.Contains(name));
    }
}
