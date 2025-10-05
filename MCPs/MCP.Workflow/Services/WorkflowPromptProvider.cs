using Microsoft.Extensions.Logging;
using Shared.MCP.Interfaces;
using Shared.MCP.Models;
using System.Text.Json;

namespace MCP.Workflow.Services;

/// <summary>
/// Prompt provider for Workflow MCP operations
/// </summary>
public class WorkflowPromptProvider : IMcpPromptProvider
{
    private readonly IWorkflowManagerClient _workflowClient;
    private readonly ILogger<WorkflowPromptProvider> _logger;

    public WorkflowPromptProvider(IWorkflowManagerClient workflowClient, ILogger<WorkflowPromptProvider> logger)
    {
        _workflowClient = workflowClient;
        _logger = logger;
    }

    public Task<ListPromptsResponse> ListPromptsAsync(ListPromptsRequest request, CancellationToken cancellationToken = default)
    {
        var prompts = new List<McpPrompt>
        {
            new McpPrompt
            {
                Name = "analyze-workflow-distribution",
                Description = "Analyze workflow distribution across versions, step counts, and complexity levels",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "includeDetails", Description = "Include detailed breakdown", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "compare-workflows",
                Description = "Compare multiple workflows for differences and similarities",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "workflowIds", Description = "Comma-separated list of workflow IDs or composite keys", Required = true }
                }
            },
            new McpPrompt
            {
                Name = "validate-workflow-integrity",
                Description = "Validate workflow integrity including step references and configuration",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "workflowId", Description = "Workflow ID or composite key (version_name)", Required = true }
                }
            },
            new McpPrompt
            {
                Name = "suggest-workflow-optimization",
                Description = "Suggest optimizations for workflow structure and step organization",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "workflowId", Description = "Workflow ID or composite key", Required = true },
                    new McpPromptArgument { Name = "optimizationGoals", Description = "Optimization goals (performance, maintainability, complexity)", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "workflow-dependency-analysis",
                Description = "Analyze workflow dependencies and step relationships",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "workflowId", Description = "Workflow ID or composite key", Required = false },
                    new McpPromptArgument { Name = "includeStepDetails", Description = "Include detailed step information", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "workflow-migration-plan",
                Description = "Create a migration plan for workflow version updates",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "sourceVersion", Description = "Source workflow version", Required = true },
                    new McpPromptArgument { Name = "targetVersion", Description = "Target workflow version", Required = true },
                    new McpPromptArgument { Name = "workflowName", Description = "Specific workflow name (optional)", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "workflow-performance-analysis",
                Description = "Analyze workflow performance characteristics and bottlenecks",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "workflowId", Description = "Workflow ID or composite key", Required = true },
                    new McpPromptArgument { Name = "analysisDepth", Description = "Analysis depth (basic, detailed, comprehensive)", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "workflow-troubleshooting",
                Description = "Troubleshoot workflow issues and provide solutions",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "workflowId", Description = "Workflow ID or composite key", Required = true },
                    new McpPromptArgument { Name = "issueDescription", Description = "Description of the issue", Required = false }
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
                "analyze-workflow-distribution" => await AnalyzeWorkflowDistributionAsync(request.Arguments, cancellationToken),
                "compare-workflows" => await CompareWorkflowsAsync(request.Arguments, cancellationToken),
                "validate-workflow-integrity" => await ValidateWorkflowIntegrityAsync(request.Arguments, cancellationToken),
                "suggest-workflow-optimization" => await SuggestWorkflowOptimizationAsync(request.Arguments, cancellationToken),
                "workflow-dependency-analysis" => await WorkflowDependencyAnalysisAsync(request.Arguments, cancellationToken),
                "workflow-migration-plan" => await WorkflowMigrationPlanAsync(request.Arguments, cancellationToken),
                "workflow-performance-analysis" => await WorkflowPerformanceAnalysisAsync(request.Arguments, cancellationToken),
                "workflow-troubleshooting" => await WorkflowTroubleshootingAsync(request.Arguments, cancellationToken),
                _ => throw new InvalidOperationException($"Unknown prompt: {request.Name}")
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing prompt {PromptName}", request.Name);
            throw;
        }
    }

    public Task<bool> PromptExistsAsync(string name, CancellationToken cancellationToken = default)
    {
        var promptNames = new[]
        {
            "analyze-workflow-distribution", "compare-workflows", "validate-workflow-integrity",
            "suggest-workflow-optimization", "workflow-dependency-analysis", "workflow-migration-plan",
            "workflow-performance-analysis", "workflow-troubleshooting"
        };
        return Task.FromResult(promptNames.Contains(name));
    }

    private async Task<GetPromptResponse> AnalyzeWorkflowDistributionAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var includeDetails = arguments?.GetValueOrDefault("includeDetails")?.ToString()?.ToLower() == "true";
        var workflows = await _workflowClient.GetAllWorkflowsAsync(cancellationToken);

        var analysis = new
        {
            TotalWorkflows = workflows.Count,
            VersionDistribution = workflows.GroupBy(w => w.Version).ToDictionary(g => g.Key, g => g.Count()),
            StepCountDistribution = workflows.GroupBy(w => w.StepIds.Count).ToDictionary(g => g.Key, g => g.Count()),
            ComplexityDistribution = workflows.GroupBy(w => GetComplexityLevel(w.StepIds.Count)).ToDictionary(g => g.Key, g => g.Count()),
            Details = includeDetails ? workflows.Select(w => new { w.Id, w.Name, w.Version, StepCount = w.StepIds.Count }).ToList() : null
        };

        var content = $@"# Workflow Distribution Analysis

## Overview
- **Total Workflows**: {analysis.TotalWorkflows}

## Version Distribution
{string.Join("\n", analysis.VersionDistribution.Select(kvp => $"- **{kvp.Key}**: {kvp.Value} workflows"))}

## Step Count Distribution
{string.Join("\n", analysis.StepCountDistribution.Select(kvp => $"- **{kvp.Key} steps**: {kvp.Value} workflows"))}

## Complexity Distribution
{string.Join("\n", analysis.ComplexityDistribution.Select(kvp => $"- **{kvp.Key}**: {kvp.Value} workflows"))}

{(includeDetails ? $@"
## Detailed Breakdown
{JsonSerializer.Serialize(analysis.Details, new JsonSerializerOptions { WriteIndented = true })}
" : "")}

## Recommendations
- Consider consolidating workflows with similar step patterns
- Review high-complexity workflows for optimization opportunities
- Ensure version distribution aligns with deployment strategy
";

        return new GetPromptResponse
        {
            Description = "Analysis of workflow distribution across the system",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent { Type = "text", Text = content }
                }
            }
        };
    }

    private async Task<GetPromptResponse> CompareWorkflowsAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var workflowIdsStr = arguments?.GetValueOrDefault("workflowIds")?.ToString();
        if (string.IsNullOrEmpty(workflowIdsStr))
            throw new ArgumentException("workflowIds parameter is required");

        var workflowIds = workflowIdsStr.Split(',').Select(id => id.Trim()).ToList();
        var workflows = new List<WorkflowEntityDto>();

        foreach (var idOrKey in workflowIds)
        {
            WorkflowEntityDto? workflow = null;
            
            if (Guid.TryParse(idOrKey, out var guid))
            {
                workflow = await _workflowClient.GetWorkflowByIdAsync(guid, cancellationToken);
            }
            else if (idOrKey.Contains('_'))
            {
                var parts = idOrKey.Split('_', 2);
                if (parts.Length == 2)
                {
                    workflow = await _workflowClient.GetWorkflowByCompositeKeyAsync(parts[0], parts[1], cancellationToken);
                }
            }

            if (workflow != null)
                workflows.Add(workflow);
        }

        if (workflows.Count < 2)
            throw new ArgumentException("At least 2 valid workflows are required for comparison");

        var comparison = workflows.Select(w => new
        {
            w.Id,
            w.Name,
            w.Version,
            w.Description,
            StepCount = w.StepIds.Count,
            w.StepIds,
            ComplexityLevel = GetComplexityLevel(w.StepIds.Count),
            w.CreatedAt,
            w.UpdatedAt
        }).ToList();

        var content = $@"# Workflow Comparison

## Workflows Being Compared
{string.Join("\n", comparison.Select(w => $"- **{w.Name}** (v{w.Version}) - {w.StepCount} steps"))}

## Comparison Matrix
| Workflow | Version | Steps | Complexity | Created | Updated |
|----------|---------|-------|------------|---------|---------|
{string.Join("\n", comparison.Select(w => $"| {w.Name} | {w.Version} | {w.StepCount} | {w.ComplexityLevel} | {w.CreatedAt:yyyy-MM-dd} | {w.UpdatedAt:yyyy-MM-dd} |"))}

## Step Analysis
{string.Join("\n", comparison.Select(w => $@"
### {w.Name} (v{w.Version})
- **Step Count**: {w.StepCount}
- **Step IDs**: {string.Join(", ", w.StepIds.Take(5))}{(w.StepIds.Count > 5 ? "..." : "")}
"))}

## Similarities and Differences
- **Common Steps**: {GetCommonSteps(workflows)}
- **Unique Steps**: {GetUniqueSteps(workflows)}
- **Step Count Range**: {workflows.Min(w => w.StepIds.Count)} - {workflows.Max(w => w.StepIds.Count)}

## Recommendations
- Consider consolidating similar workflows
- Review unique steps for reusability
- Standardize naming conventions across versions
";

        return new GetPromptResponse
        {
            Description = "Detailed comparison of multiple workflows",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent { Type = "text", Text = content }
                }
            }
        };
    }

    private async Task<GetPromptResponse> ValidateWorkflowIntegrityAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var workflowId = arguments?.GetValueOrDefault("workflowId")?.ToString();
        if (string.IsNullOrEmpty(workflowId))
            throw new ArgumentException("workflowId parameter is required");

        WorkflowEntityDto? workflow = null;

        if (Guid.TryParse(workflowId, out var guid))
        {
            workflow = await _workflowClient.GetWorkflowByIdAsync(guid, cancellationToken);
        }
        else if (workflowId.Contains('_'))
        {
            var parts = workflowId.Split('_', 2);
            if (parts.Length == 2)
            {
                workflow = await _workflowClient.GetWorkflowByCompositeKeyAsync(parts[0], parts[1], cancellationToken);
            }
        }

        if (workflow == null)
            throw new ArgumentException($"Workflow not found: {workflowId}");

        var validation = new
        {
            IsValid = true,
            WorkflowId = workflow.Id,
            CompositeKey = workflow.CompositeKey,
            Checks = new
            {
                HasValidId = workflow.Id != Guid.Empty,
                HasVersion = !string.IsNullOrEmpty(workflow.Version),
                HasName = !string.IsNullOrEmpty(workflow.Name),
                HasSteps = workflow.StepIds.Count > 0,
                NoEmptyStepIds = workflow.StepIds.All(id => id != Guid.Empty),
                NoDuplicateSteps = workflow.StepIds.Count == workflow.StepIds.Distinct().Count()
            }
        };

        var content = $@"# Workflow Integrity Validation

## Workflow Information
- **ID**: {workflow.Id}
- **Name**: {workflow.Name}
- **Version**: {workflow.Version}
- **Composite Key**: {workflow.CompositeKey}

## Validation Results
- **Overall Status**: {(validation.Checks.HasValidId && validation.Checks.HasVersion && validation.Checks.HasName && validation.Checks.HasSteps && validation.Checks.NoEmptyStepIds && validation.Checks.NoDuplicateSteps ? "✅ VALID" : "❌ INVALID")}

## Detailed Checks
- **Valid ID**: {(validation.Checks.HasValidId ? "✅" : "❌")} {workflow.Id}
- **Has Version**: {(validation.Checks.HasVersion ? "✅" : "❌")} {workflow.Version}
- **Has Name**: {(validation.Checks.HasName ? "✅" : "❌")} {workflow.Name}
- **Has Steps**: {(validation.Checks.HasSteps ? "✅" : "❌")} {workflow.StepIds.Count} steps
- **No Empty Step IDs**: {(validation.Checks.NoEmptyStepIds ? "✅" : "❌")}
- **No Duplicate Steps**: {(validation.Checks.NoDuplicateSteps ? "✅" : "❌")}

## Step Analysis
- **Total Steps**: {workflow.StepIds.Count}
- **Unique Steps**: {workflow.StepIds.Distinct().Count()}
- **Step IDs**: {string.Join(", ", workflow.StepIds.Take(10))}{(workflow.StepIds.Count > 10 ? "..." : "")}

## Recommendations
{(validation.Checks.HasSteps ? "" : "- ⚠️ Workflow has no steps - consider adding steps or removing if obsolete\n")}{(!validation.Checks.NoDuplicateSteps ? "- ⚠️ Workflow has duplicate steps - review and remove duplicates\n" : "")}- Verify that all referenced steps exist in the system
- Ensure step order reflects intended workflow logic
- Consider adding description if missing
";

        return new GetPromptResponse
        {
            Description = "Comprehensive validation of workflow integrity",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent { Type = "text", Text = content }
                }
            }
        };
    }

    private async Task<GetPromptResponse> SuggestWorkflowOptimizationAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var workflowId = arguments?.GetValueOrDefault("workflowId")?.ToString();
        var optimizationGoals = arguments?.GetValueOrDefault("optimizationGoals")?.ToString() ?? "performance,maintainability";

        if (string.IsNullOrEmpty(workflowId))
            throw new ArgumentException("workflowId parameter is required");

        WorkflowEntityDto? workflow = null;

        if (Guid.TryParse(workflowId, out var guid))
        {
            workflow = await _workflowClient.GetWorkflowByIdAsync(guid, cancellationToken);
        }
        else if (workflowId.Contains('_'))
        {
            var parts = workflowId.Split('_', 2);
            if (parts.Length == 2)
            {
                workflow = await _workflowClient.GetWorkflowByCompositeKeyAsync(parts[0], parts[1], cancellationToken);
            }
        }

        if (workflow == null)
            throw new ArgumentException($"Workflow not found: {workflowId}");

        var goals = optimizationGoals.Split(',').Select(g => g.Trim().ToLower()).ToList();
        var stepCount = workflow.StepIds.Count;
        var complexityLevel = GetComplexityLevel(stepCount);

        var content = $@"# Workflow Optimization Suggestions

## Workflow Overview
- **Name**: {workflow.Name} (v{workflow.Version})
- **Current Step Count**: {stepCount}
- **Complexity Level**: {complexityLevel}
- **Optimization Goals**: {string.Join(", ", goals)}

## Analysis
{(stepCount == 0 ? "⚠️ **Empty Workflow**: This workflow has no steps and should be reviewed for removal or step addition.\n" : "")}
{(stepCount > 20 ? "⚠️ **High Complexity**: This workflow has many steps and may benefit from decomposition.\n" : "")}
{(workflow.StepIds.Count != workflow.StepIds.Distinct().Count() ? "⚠️ **Duplicate Steps**: This workflow contains duplicate step references.\n" : "")}

## Optimization Recommendations

{(goals.Contains("performance") ? $@"
### Performance Optimizations
- **Parallel Execution**: Identify steps that can run in parallel
- **Step Consolidation**: Consider combining simple sequential steps
- **Resource Optimization**: Review step resource requirements
{(stepCount > 15 ? "- **Workflow Splitting**: Consider breaking into smaller sub-workflows\n" : "")}
" : "")}

{(goals.Contains("maintainability") ? $@"
### Maintainability Improvements
- **Documentation**: Ensure all steps have clear descriptions
- **Naming Conventions**: Use consistent naming patterns
- **Version Management**: Implement proper versioning strategy
{(string.IsNullOrEmpty(workflow.Description) ? "- **Add Description**: Workflow lacks description\n" : "")}
" : "")}

{(goals.Contains("complexity") ? $@"
### Complexity Reduction
- **Step Grouping**: Group related steps into logical units
- **Conditional Logic**: Review if all steps are always necessary
- **Error Handling**: Implement proper error handling patterns
{(stepCount > 10 ? "- **Decomposition**: Consider breaking into smaller workflows\n" : "")}
" : "")}

## Implementation Priority
1. **High Priority**: {(stepCount == 0 ? "Add steps to workflow" : stepCount > 20 ? "Reduce complexity" : "Validate step references")}
2. **Medium Priority**: {(string.IsNullOrEmpty(workflow.Description) ? "Add documentation" : "Optimize step order")}
3. **Low Priority**: Performance tuning and advanced optimizations

## Next Steps
1. Review current workflow execution patterns
2. Identify bottlenecks and optimization opportunities
3. Plan incremental improvements
4. Test changes in development environment
5. Monitor performance after optimization
";

        return new GetPromptResponse
        {
            Description = "Comprehensive workflow optimization suggestions",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent { Type = "text", Text = content }
                }
            }
        };
    }

    private async Task<GetPromptResponse> WorkflowDependencyAnalysisAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var workflowId = arguments?.GetValueOrDefault("workflowId")?.ToString();
        var includeStepDetails = arguments?.GetValueOrDefault("includeStepDetails")?.ToString()?.ToLower() == "true";

        if (!string.IsNullOrEmpty(workflowId))
        {
            // Analyze specific workflow
            WorkflowEntityDto? workflow = null;

            if (Guid.TryParse(workflowId, out var guid))
            {
                workflow = await _workflowClient.GetWorkflowByIdAsync(guid, cancellationToken);
            }
            else if (workflowId.Contains('_'))
            {
                var parts = workflowId.Split('_', 2);
                if (parts.Length == 2)
                {
                    workflow = await _workflowClient.GetWorkflowByCompositeKeyAsync(parts[0], parts[1], cancellationToken);
                }
            }

            if (workflow == null)
                throw new ArgumentException($"Workflow not found: {workflowId}");

            var content = $@"# Workflow Dependency Analysis

## Workflow: {workflow.Name} (v{workflow.Version})

### Step Dependencies
- **Total Steps**: {workflow.StepIds.Count}
- **Step IDs**: {string.Join(", ", workflow.StepIds)}

### Analysis
- **Complexity**: {GetComplexityLevel(workflow.StepIds.Count)}
- **Step Reuse**: This workflow uses {workflow.StepIds.Distinct().Count()} unique steps
{(workflow.StepIds.Count != workflow.StepIds.Distinct().Count() ? $"- **Duplicates**: {workflow.StepIds.Count - workflow.StepIds.Distinct().Count()} duplicate step references found\n" : "")}

### Recommendations
- Review step execution order for optimization opportunities
- Consider step consolidation for better performance
- Validate all step references exist in the system
";

            return new GetPromptResponse
            {
                Description = "Dependency analysis for specific workflow",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent { Type = "text", Text = content }
                    }
                }
            };
        }
        else
        {
            // Analyze all workflows
            var workflows = await _workflowClient.GetAllWorkflowsAsync(cancellationToken);
            var stepUsage = workflows
                .SelectMany(w => w.StepIds.Select(stepId => new { WorkflowId = w.Id, WorkflowName = w.Name, StepId = stepId }))
                .GroupBy(x => x.StepId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var content = $@"# Global Workflow Dependency Analysis

## Overview
- **Total Workflows**: {workflows.Count}
- **Unique Steps Used**: {stepUsage.Count}
- **Total Step References**: {workflows.Sum(w => w.StepIds.Count)}

## Step Usage Analysis
### Most Used Steps
{string.Join("\n", stepUsage.OrderByDescending(kvp => kvp.Value.Count).Take(10).Select(kvp => $"- **{kvp.Key}**: Used in {kvp.Value.Count} workflows"))}

### Step Reuse Metrics
- **Average Usage per Step**: {(stepUsage.Any() ? stepUsage.Average(kvp => kvp.Value.Count) : 0):F2}
- **Steps Used Once**: {stepUsage.Count(kvp => kvp.Value.Count == 1)}
- **Steps Used Multiple Times**: {stepUsage.Count(kvp => kvp.Value.Count > 1)}

## Workflow Complexity Distribution
{string.Join("\n", workflows.GroupBy(w => GetComplexityLevel(w.StepIds.Count)).Select(g => $"- **{g.Key}**: {g.Count()} workflows"))}

## Recommendations
- Review single-use steps for consolidation opportunities
- Consider creating reusable step libraries
- Optimize high-usage steps for performance
- Standardize step naming and versioning
";

            return new GetPromptResponse
            {
                Description = "Global dependency analysis across all workflows",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent { Type = "text", Text = content }
                    }
                }
            };
        }
    }

    private async Task<GetPromptResponse> WorkflowMigrationPlanAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var sourceVersion = arguments?.GetValueOrDefault("sourceVersion")?.ToString();
        var targetVersion = arguments?.GetValueOrDefault("targetVersion")?.ToString();
        var workflowName = arguments?.GetValueOrDefault("workflowName")?.ToString();

        if (string.IsNullOrEmpty(sourceVersion) || string.IsNullOrEmpty(targetVersion))
            throw new ArgumentException("Both sourceVersion and targetVersion are required");

        var sourceWorkflows = await _workflowClient.GetWorkflowsByVersionAsync(sourceVersion, cancellationToken);
        var targetWorkflows = await _workflowClient.GetWorkflowsByVersionAsync(targetVersion, cancellationToken);

        if (!string.IsNullOrEmpty(workflowName))
        {
            sourceWorkflows = sourceWorkflows.Where(w => w.Name.Equals(workflowName, StringComparison.OrdinalIgnoreCase)).ToList();
            targetWorkflows = targetWorkflows.Where(w => w.Name.Equals(workflowName, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        var content = $@"# Workflow Migration Plan

## Migration Overview
- **Source Version**: {sourceVersion}
- **Target Version**: {targetVersion}
{(!string.IsNullOrEmpty(workflowName) ? $"- **Specific Workflow**: {workflowName}\n" : "")}

## Current State Analysis
- **Source Workflows**: {sourceWorkflows.Count}
- **Target Workflows**: {targetWorkflows.Count}

## Migration Analysis
{string.Join("\n", sourceWorkflows.Select(sw => {
    var targetWorkflow = targetWorkflows.FirstOrDefault(tw => tw.Name == sw.Name);
    return $@"
### {sw.Name}
- **Source Steps**: {sw.StepIds.Count}
- **Target Status**: {(targetWorkflow != null ? $"Exists ({targetWorkflow.StepIds.Count} steps)" : "Not found in target version")}
{(targetWorkflow != null ? $"- **Step Changes**: {(sw.StepIds.Count == targetWorkflow.StepIds.Count ? "Same count" : $"{sw.StepIds.Count} → {targetWorkflow.StepIds.Count}")}" : "")}";
}))}

## Migration Steps
1. **Pre-Migration**
   - Backup current workflows
   - Validate target environment
   - Test migration process in development

2. **Migration Process**
   - Export source workflows
   - Update step references if needed
   - Import to target version
   - Validate functionality

3. **Post-Migration**
   - Verify all workflows function correctly
   - Update documentation
   - Train users on changes

## Risk Assessment
- **Low Risk**: Workflows with identical step counts
- **Medium Risk**: Workflows with step count changes
- **High Risk**: Workflows missing in target version

## Recommendations
- Perform migration in phases
- Test thoroughly before production deployment
- Maintain rollback capability
- Document all changes
";

        return new GetPromptResponse
        {
            Description = "Comprehensive workflow migration plan",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent { Type = "text", Text = content }
                }
            }
        };
    }

    private async Task<GetPromptResponse> WorkflowPerformanceAnalysisAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var workflowId = arguments?.GetValueOrDefault("workflowId")?.ToString();
        var analysisDepth = arguments?.GetValueOrDefault("analysisDepth")?.ToString() ?? "basic";

        if (string.IsNullOrEmpty(workflowId))
            throw new ArgumentException("workflowId parameter is required");

        WorkflowEntityDto? workflow = null;

        if (Guid.TryParse(workflowId, out var guid))
        {
            workflow = await _workflowClient.GetWorkflowByIdAsync(guid, cancellationToken);
        }
        else if (workflowId.Contains('_'))
        {
            var parts = workflowId.Split('_', 2);
            if (parts.Length == 2)
            {
                workflow = await _workflowClient.GetWorkflowByCompositeKeyAsync(parts[0], parts[1], cancellationToken);
            }
        }

        if (workflow == null)
            throw new ArgumentException($"Workflow not found: {workflowId}");

        var stepCount = workflow.StepIds.Count;
        var complexityScore = stepCount; // Simple complexity calculation
        var estimatedExecutionTime = stepCount * 2; // Rough estimate: 2 seconds per step

        var content = $@"# Workflow Performance Analysis

## Workflow: {workflow.Name} (v{workflow.Version})

## Performance Metrics
- **Step Count**: {stepCount}
- **Complexity Score**: {complexityScore}
- **Estimated Execution Time**: {estimatedExecutionTime} seconds
- **Performance Level**: {GetPerformanceLevel(stepCount)}

## Analysis Results
{(analysisDepth == "detailed" || analysisDepth == "comprehensive" ? $@"
### Detailed Analysis
- **Sequential Steps**: {stepCount} (assuming all sequential)
- **Potential Parallelization**: Review step dependencies for parallel execution
- **Resource Requirements**: Depends on individual step implementations
- **Bottleneck Risk**: {(stepCount > 15 ? "High" : stepCount > 8 ? "Medium" : "Low")}
" : "")}

{(analysisDepth == "comprehensive" ? $@"
### Comprehensive Analysis
- **Memory Usage**: Estimated based on step count and data flow
- **CPU Utilization**: Varies by step implementation
- **I/O Operations**: Depends on step types and external dependencies
- **Scalability**: {(stepCount < 5 ? "Excellent" : stepCount < 10 ? "Good" : stepCount < 20 ? "Fair" : "Poor")}
" : "")}

## Performance Recommendations
{(stepCount > 20 ? "- **Critical**: Reduce workflow complexity by breaking into smaller workflows\n" : "")}
{(stepCount > 10 ? "- **High Priority**: Identify steps that can run in parallel\n" : "")}
- **Medium Priority**: Optimize individual step performance
- **Low Priority**: Implement caching where appropriate

## Optimization Opportunities
1. **Parallel Execution**: Identify independent steps
2. **Step Consolidation**: Combine simple sequential operations
3. **Caching**: Cache results of expensive operations
4. **Resource Optimization**: Right-size resource allocation

## Monitoring Recommendations
- Track actual execution times
- Monitor resource utilization
- Set up performance alerts
- Regular performance reviews
";

        return new GetPromptResponse
        {
            Description = "Performance analysis and optimization recommendations",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent { Type = "text", Text = content }
                }
            }
        };
    }

    private async Task<GetPromptResponse> WorkflowTroubleshootingAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var workflowId = arguments?.GetValueOrDefault("workflowId")?.ToString();
        var issueDescription = arguments?.GetValueOrDefault("issueDescription")?.ToString();

        if (string.IsNullOrEmpty(workflowId))
            throw new ArgumentException("workflowId parameter is required");

        WorkflowEntityDto? workflow = null;

        if (Guid.TryParse(workflowId, out var guid))
        {
            workflow = await _workflowClient.GetWorkflowByIdAsync(guid, cancellationToken);
        }
        else if (workflowId.Contains('_'))
        {
            var parts = workflowId.Split('_', 2);
            if (parts.Length == 2)
            {
                workflow = await _workflowClient.GetWorkflowByCompositeKeyAsync(parts[0], parts[1], cancellationToken);
            }
        }

        if (workflow == null)
            throw new ArgumentException($"Workflow not found: {workflowId}");

        var content = $@"# Workflow Troubleshooting Guide

## Workflow: {workflow.Name} (v{workflow.Version})
{(!string.IsNullOrEmpty(issueDescription) ? $"## Reported Issue\n{issueDescription}\n" : "")}

## Quick Diagnostics
- **Workflow ID**: {workflow.Id}
- **Step Count**: {workflow.StepIds.Count}
- **Has Steps**: {(workflow.StepIds.Count > 0 ? "✅ Yes" : "❌ No")}
- **Duplicate Steps**: {(workflow.StepIds.Count != workflow.StepIds.Distinct().Count() ? "⚠️ Found" : "✅ None")}
- **Empty Step IDs**: {(workflow.StepIds.Any(id => id == Guid.Empty) ? "❌ Found" : "✅ None")}

## Common Issues and Solutions

### 1. Workflow Not Executing
**Possible Causes:**
- Missing or invalid step references
- Workflow not properly activated
- Permission issues

**Solutions:**
- Verify all step IDs exist in the system
- Check workflow activation status
- Validate user permissions

### 2. Performance Issues
**Possible Causes:**
- Too many sequential steps ({workflow.StepIds.Count} steps detected)
- Resource-intensive operations
- Inefficient step ordering

**Solutions:**
{(workflow.StepIds.Count > 15 ? "- Consider breaking workflow into smaller parts\n" : "")}
- Identify steps that can run in parallel
- Optimize individual step performance
- Review step execution order

### 3. Data Flow Issues
**Possible Causes:**
- Incorrect step sequencing
- Data transformation problems
- Missing input/output mappings

**Solutions:**
- Review step dependencies
- Validate data transformations
- Check input/output schemas

## Debugging Steps
1. **Validate Configuration**
   - Check all step references
   - Verify workflow metadata
   - Validate permissions

2. **Test Individual Steps**
   - Run steps in isolation
   - Verify step functionality
   - Check step dependencies

3. **Monitor Execution**
   - Enable detailed logging
   - Track execution progress
   - Monitor resource usage

4. **Review Logs**
   - Check application logs
   - Review error messages
   - Analyze execution patterns

## Next Steps
1. Implement suggested solutions
2. Test in development environment
3. Monitor production deployment
4. Document resolution for future reference

## Support Resources
- Check system documentation
- Review similar workflow configurations
- Contact system administrators if needed
";

        return new GetPromptResponse
        {
            Description = "Comprehensive troubleshooting guide for workflow issues",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent { Type = "text", Text = content }
                }
            }
        };
    }

    // Helper methods
    private static string GetComplexityLevel(int stepCount)
    {
        return stepCount switch
        {
            0 => "Empty",
            < 3 => "Low",
            >= 3 and < 8 => "Medium",
            >= 8 and < 15 => "High",
            _ => "Very High"
        };
    }

    private static string GetPerformanceLevel(int stepCount)
    {
        return stepCount switch
        {
            < 5 => "Excellent",
            >= 5 and < 10 => "Good",
            >= 10 and < 20 => "Fair",
            _ => "Poor"
        };
    }

    private static string GetCommonSteps(List<WorkflowEntityDto> workflows)
    {
        if (workflows.Count < 2) return "N/A";

        var commonSteps = workflows.First().StepIds.AsEnumerable();
        foreach (var workflow in workflows.Skip(1))
        {
            commonSteps = commonSteps.Intersect(workflow.StepIds);
        }

        return commonSteps.Any() ? $"{commonSteps.Count()} common steps" : "No common steps";
    }

    private static string GetUniqueSteps(List<WorkflowEntityDto> workflows)
    {
        var allSteps = workflows.SelectMany(w => w.StepIds).ToList();
        var uniqueSteps = allSteps.Distinct().Count();
        return $"{uniqueSteps} unique steps across all workflows";
    }
}
