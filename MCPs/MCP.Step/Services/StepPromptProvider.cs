using Shared.MCP.Interfaces;
using Shared.MCP.Models;

namespace MCP.Step.Services;

/// <summary>
/// Provides MCP prompts for step management and workflow analysis
/// </summary>
public class StepPromptProvider : IMcpPromptProvider
{
    private readonly IStepManagerClient _stepManagerClient;

    public StepPromptProvider(IStepManagerClient stepManagerClient)
    {
        _stepManagerClient = stepManagerClient;
    }

    public Task<ListPromptsResponse> ListPromptsAsync(ListPromptsRequest request, CancellationToken cancellationToken = default)
    {
        var prompts = new List<McpPrompt>
        {
            new McpPrompt
            {
                Name = "analyze-workflow",
                Description = "Analyze workflow patterns and step dependencies to identify potential issues and optimization opportunities",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "focus", Description = "Analysis focus: 'performance', 'reliability', 'complexity', or 'all'", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "compare-steps",
                Description = "Compare multiple steps to identify similarities, differences, and potential consolidation opportunities",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "stepIds", Description = "Comma-separated list of step IDs or composite keys to compare", Required = true },
                    new McpPromptArgument { Name = "criteria", Description = "Comparison criteria: 'configuration', 'dependencies', 'usage', or 'all'", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "validate-workflow-integrity",
                Description = "Validate workflow integrity by checking step references, entry conditions, and potential deadlocks",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "startingStepId", Description = "Starting step ID for validation (optional, validates all if not provided)", Required = false },
                    new McpPromptArgument { Name = "depth", Description = "Maximum depth to validate (default: unlimited)", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "suggest-step-optimization",
                Description = "Suggest optimizations for step configuration, entry conditions, and workflow efficiency",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "stepId", Description = "Step ID or composite key to optimize", Required = true },
                    new McpPromptArgument { Name = "optimizationGoal", Description = "Optimization goal: 'performance', 'reliability', 'maintainability', or 'all'", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "step-dependency-analysis",
                Description = "Analyze step dependencies and their impact on workflow execution",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "stepId", Description = "Step ID to analyze dependencies for", Required = true },
                    new McpPromptArgument { Name = "direction", Description = "Analysis direction: 'upstream', 'downstream', or 'both'", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "workflow-migration-plan",
                Description = "Create a migration plan for updating workflow steps with minimal disruption",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "sourceVersion", Description = "Source workflow version", Required = true },
                    new McpPromptArgument { Name = "targetVersion", Description = "Target workflow version", Required = true },
                    new McpPromptArgument { Name = "migrationStrategy", Description = "Migration strategy: 'gradual', 'parallel', or 'immediate'", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "step-performance-analysis",
                Description = "Analyze step performance characteristics and bottleneck identification",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "stepId", Description = "Step ID or composite key to analyze", Required = true },
                    new McpPromptArgument { Name = "timeframe", Description = "Analysis timeframe: 'hour', 'day', 'week', or 'month'", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "workflow-troubleshooting",
                Description = "Troubleshoot workflow execution issues and provide resolution recommendations",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "issueDescription", Description = "Description of the workflow issue", Required = true },
                    new McpPromptArgument { Name = "affectedSteps", Description = "Comma-separated list of affected step IDs", Required = false },
                    new McpPromptArgument { Name = "errorContext", Description = "Additional error context or logs", Required = false }
                }
            }
        };

        return Task.FromResult(new ListPromptsResponse { Prompts = prompts });
    }

    public async Task<GetPromptResponse> GetPromptAsync(GetPromptRequest request, CancellationToken cancellationToken = default)
    {
        return request.Name switch
        {
            "analyze-workflow" => await GetAnalyzeWorkflowPromptAsync(request.Arguments, cancellationToken),
            "compare-steps" => await GetCompareStepsPromptAsync(request.Arguments, cancellationToken),
            "validate-workflow-integrity" => await GetValidateWorkflowIntegrityPromptAsync(request.Arguments, cancellationToken),
            "suggest-step-optimization" => await GetSuggestStepOptimizationPromptAsync(request.Arguments, cancellationToken),
            "step-dependency-analysis" => await GetStepDependencyAnalysisPromptAsync(request.Arguments, cancellationToken),
            "workflow-migration-plan" => await GetWorkflowMigrationPlanPromptAsync(request.Arguments, cancellationToken),
            "step-performance-analysis" => await GetStepPerformanceAnalysisPromptAsync(request.Arguments, cancellationToken),
            "workflow-troubleshooting" => await GetWorkflowTroubleshootingPromptAsync(request.Arguments, cancellationToken),
            _ => new GetPromptResponse
            {
                Description = $"Unknown prompt: {request.Name}",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent { Type = "text", Text = $"Prompt '{request.Name}' not found." }
                    }
                }
            }
        };
    }

    public Task<bool> PromptExistsAsync(string name, CancellationToken cancellationToken = default)
    {
        var promptNames = new[]
        {
            "analyze-workflow", "compare-steps", "validate-workflow-integrity", "suggest-step-optimization",
            "step-dependency-analysis", "workflow-migration-plan", "step-performance-analysis", "workflow-troubleshooting"
        };
        
        return Task.FromResult(promptNames.Contains(name));
    }

    private async Task<GetPromptResponse> GetAnalyzeWorkflowPromptAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var focus = arguments?.GetValueOrDefault("focus")?.ToString() ?? "all";
        var steps = await _stepManagerClient.GetAllStepsAsync(cancellationToken);

        var prompt = $@"Please analyze the workflow patterns in this step configuration system.

**Analysis Focus:** {focus}

**Current Step Configuration:**
- Total Steps: {steps.Count}
- Entry Conditions: {string.Join(", ", steps.GroupBy(s => s.EntryCondition).Select(g => $"{g.Key}: {g.Count()}"))}
- Workflow Complexity: {steps.Count(s => s.NextStepIds.Count > 1)} branching steps, {steps.Count(s => !s.NextStepIds.Any())} terminal steps

**Analysis Areas:**
1. **Workflow Patterns**: Identify common patterns, branching logic, and execution flows
2. **Potential Bottlenecks**: Steps that might cause performance issues or delays
3. **Reliability Concerns**: Entry conditions that might cause workflow failures
4. **Optimization Opportunities**: Areas where workflow efficiency can be improved
5. **Complexity Assessment**: Overall workflow complexity and maintainability

Please provide specific recommendations for improving workflow design, performance, and reliability based on the current configuration.";

        return new GetPromptResponse
        {
            Description = "Workflow analysis prompt with current step configuration",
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

    private async Task<GetPromptResponse> GetCompareStepsPromptAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var stepIds = arguments?.GetValueOrDefault("stepIds")?.ToString() ?? "";
        var criteria = arguments?.GetValueOrDefault("criteria")?.ToString() ?? "all";

        if (string.IsNullOrEmpty(stepIds))
        {
            return new GetPromptResponse
            {
                Description = "Step comparison prompt - missing step IDs",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent { Type = "text", Text = "Please provide step IDs to compare using the stepIds parameter." }
                    }
                }
            };
        }

        var stepIdList = stepIds.Split(',').Select(id => id.Trim()).ToList();
        var stepDetails = new List<string>();

        foreach (var stepId in stepIdList)
        {
            if (Guid.TryParse(stepId, out var guidId))
            {
                var step = await _stepManagerClient.GetStepByIdAsync(guidId, cancellationToken);
                if (step != null)
                {
                    stepDetails.Add($"**{step.CompositeKey}**: Processor: {step.ProcessorId}, Entry: {step.EntryCondition}, Next Steps: {step.NextStepIds.Count}");
                }
            }
            else if (stepId.Contains('_'))
            {
                var parts = stepId.Split('_', 2);
                if (parts.Length == 2)
                {
                    var step = await _stepManagerClient.GetStepByCompositeKeyAsync(parts[0], parts[1], cancellationToken);
                    if (step != null)
                    {
                        stepDetails.Add($"**{step.CompositeKey}**: Processor: {step.ProcessorId}, Entry: {step.EntryCondition}, Next Steps: {step.NextStepIds.Count}");
                    }
                }
            }
        }

        var prompt = $@"Please compare the following workflow steps based on the specified criteria.

**Comparison Criteria:** {criteria}

**Steps to Compare:**
{string.Join("\n", stepDetails)}

**Comparison Areas:**
1. **Configuration Similarities**: Common patterns in processor usage, entry conditions
2. **Dependency Differences**: Variations in next step configurations and workflow paths
3. **Usage Patterns**: How these steps are typically used in workflows
4. **Consolidation Opportunities**: Potential for merging or standardizing similar steps
5. **Performance Implications**: Differences that might affect execution performance

Please provide detailed analysis and recommendations for optimizing these step configurations.";

        return new GetPromptResponse
        {
            Description = "Step comparison analysis prompt",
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

    private async Task<GetPromptResponse> GetValidateWorkflowIntegrityPromptAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var startingStepId = arguments?.GetValueOrDefault("startingStepId")?.ToString();
        var depth = arguments?.GetValueOrDefault("depth")?.ToString();

        var steps = await _stepManagerClient.GetAllStepsAsync(cancellationToken);
        var stepLookup = steps.ToDictionary(s => s.Id, s => s);

        // Analyze workflow integrity
        var brokenReferences = new List<string>();
        var orphanedSteps = new List<string>();
        var potentialDeadlocks = new List<string>();

        foreach (var step in steps)
        {
            // Check for broken references
            foreach (var nextStepId in step.NextStepIds)
            {
                if (!stepLookup.ContainsKey(nextStepId))
                {
                    brokenReferences.Add($"{step.CompositeKey} -> {nextStepId} (missing)");
                }
            }

            // Check for orphaned steps (no incoming connections and not always-execute)
            var hasIncomingConnections = steps.Any(s => s.NextStepIds.Contains(step.Id));
            if (!hasIncomingConnections && step.EntryCondition != Shared.Entities.Enums.StepEntryCondition.Always)
            {
                orphanedSteps.Add(step.CompositeKey);
            }

            // Check for potential deadlocks (Never condition with no alternative paths)
            if (step.EntryCondition == Shared.Entities.Enums.StepEntryCondition.Never && !step.NextStepIds.Any())
            {
                potentialDeadlocks.Add(step.CompositeKey);
            }
        }

        var prompt = $@"Please validate the integrity of this workflow configuration and identify potential issues.

**Validation Scope:** {(string.IsNullOrEmpty(startingStepId) ? "All workflows" : $"Starting from step {startingStepId}")}
**Analysis Depth:** {depth ?? "Unlimited"}

**Integrity Analysis Results:**

**Broken References ({brokenReferences.Count}):**
{(brokenReferences.Any() ? string.Join("\n", brokenReferences) : "None found")}

**Orphaned Steps ({orphanedSteps.Count}):**
{(orphanedSteps.Any() ? string.Join("\n", orphanedSteps) : "None found")}

**Potential Deadlocks ({potentialDeadlocks.Count}):**
{(potentialDeadlocks.Any() ? string.Join("\n", potentialDeadlocks) : "None found")}

**Total Steps Analyzed:** {steps.Count}

Please provide:
1. **Critical Issues**: Problems that will prevent workflow execution
2. **Warning Issues**: Potential problems that might cause issues under certain conditions
3. **Recommendations**: Specific steps to resolve identified issues
4. **Best Practices**: Suggestions for improving workflow integrity and maintainability";

        return new GetPromptResponse
        {
            Description = "Workflow integrity validation prompt",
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

    private async Task<GetPromptResponse> GetSuggestStepOptimizationPromptAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var stepId = arguments?.GetValueOrDefault("stepId")?.ToString() ?? "";
        var optimizationGoal = arguments?.GetValueOrDefault("optimizationGoal")?.ToString() ?? "all";

        if (string.IsNullOrEmpty(stepId))
        {
            return new GetPromptResponse
            {
                Description = "Step optimization prompt - missing step ID",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent { Type = "text", Text = "Please provide a step ID to optimize using the stepId parameter." }
                    }
                }
            };
        }

        StepEntityDto? step = null;

        if (Guid.TryParse(stepId, out var guidId))
        {
            step = await _stepManagerClient.GetStepByIdAsync(guidId, cancellationToken);
        }
        else if (stepId.Contains('_'))
        {
            var parts = stepId.Split('_', 2);
            if (parts.Length == 2)
            {
                step = await _stepManagerClient.GetStepByCompositeKeyAsync(parts[0], parts[1], cancellationToken);
            }
        }

        if (step == null)
        {
            return new GetPromptResponse
            {
                Description = "Step optimization prompt - step not found",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent { Type = "text", Text = $"Step not found: {stepId}" }
                    }
                }
            };
        }

        var prompt = $@"Please analyze this workflow step and suggest optimizations based on the specified goal.

**Optimization Goal:** {optimizationGoal}

**Current Step Configuration:**
- **Name:** {step.Name} (v{step.Version})
- **Processor ID:** {step.ProcessorId}
- **Entry Condition:** {step.EntryCondition}
- **Next Steps:** {step.NextStepIds.Count} configured
- **Description:** {step.Description ?? "Not provided"}

**Optimization Areas to Consider:**

1. **Performance Optimization:**
   - Entry condition efficiency
   - Processor selection appropriateness
   - Next step configuration impact

2. **Reliability Optimization:**
   - Error handling through entry conditions
   - Fallback step configurations
   - Dependency management

3. **Maintainability Optimization:**
   - Step naming and versioning strategy
   - Documentation and description clarity
   - Configuration simplicity

Please provide specific, actionable recommendations for optimizing this step configuration to achieve the stated goal.";

        return new GetPromptResponse
        {
            Description = "Step optimization analysis prompt",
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

    private async Task<GetPromptResponse> GetStepDependencyAnalysisPromptAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var stepId = arguments?.GetValueOrDefault("stepId")?.ToString() ?? "";
        var direction = arguments?.GetValueOrDefault("direction")?.ToString() ?? "both";

        if (string.IsNullOrEmpty(stepId))
        {
            return new GetPromptResponse
            {
                Description = "Step dependency analysis prompt - missing step ID",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent { Type = "text", Text = "Please provide a step ID to analyze using the stepId parameter." }
                    }
                }
            };
        }

        if (!Guid.TryParse(stepId, out var guidId))
        {
            return new GetPromptResponse
            {
                Description = "Step dependency analysis prompt - invalid step ID",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent { Type = "text", Text = "Please provide a valid GUID step ID." }
                    }
                }
            };
        }

        var targetStep = await _stepManagerClient.GetStepByIdAsync(guidId, cancellationToken);
        if (targetStep == null)
        {
            return new GetPromptResponse
            {
                Description = "Step dependency analysis prompt - step not found",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent { Type = "text", Text = $"Step not found: {stepId}" }
                    }
                }
            };
        }

        var allSteps = await _stepManagerClient.GetAllStepsAsync(cancellationToken);
        var stepLookup = allSteps.ToDictionary(s => s.Id, s => s);

        // Find upstream dependencies (steps that lead to this step)
        var upstreamSteps = allSteps.Where(s => s.NextStepIds.Contains(guidId)).ToList();

        // Find downstream dependencies (steps this step leads to)
        var downstreamSteps = targetStep.NextStepIds
            .Where(id => stepLookup.ContainsKey(id))
            .Select(id => stepLookup[id])
            .ToList();

        var prompt = $@"Please analyze the dependencies for this workflow step and their impact on execution.

**Target Step:** {targetStep.CompositeKey}
**Analysis Direction:** {direction}

**Step Details:**
- **Processor ID:** {targetStep.ProcessorId}
- **Entry Condition:** {targetStep.EntryCondition}
- **Description:** {targetStep.Description ?? "Not provided"}

**Upstream Dependencies ({upstreamSteps.Count}):**
{(upstreamSteps.Any() ? string.Join("\n", upstreamSteps.Select(s => $"- {s.CompositeKey} (Entry: {s.EntryCondition})")) : "None - this appears to be a starting step")}

**Downstream Dependencies ({downstreamSteps.Count}):**
{(downstreamSteps.Any() ? string.Join("\n", downstreamSteps.Select(s => $"- {s.CompositeKey} (Entry: {s.EntryCondition})")) : "None - this appears to be a terminal step")}

**Analysis Areas:**
1. **Dependency Impact**: How changes to this step affect upstream and downstream steps
2. **Critical Path Analysis**: Whether this step is on a critical execution path
3. **Bottleneck Assessment**: Potential for this step to become a workflow bottleneck
4. **Failure Impact**: What happens if this step fails or is modified
5. **Optimization Opportunities**: Ways to reduce dependency complexity

Please provide detailed analysis and recommendations for managing these dependencies effectively.";

        return new GetPromptResponse
        {
            Description = "Step dependency analysis prompt",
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

    private async Task<GetPromptResponse> GetWorkflowMigrationPlanPromptAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var sourceVersion = arguments?.GetValueOrDefault("sourceVersion")?.ToString() ?? "";
        var targetVersion = arguments?.GetValueOrDefault("targetVersion")?.ToString() ?? "";
        var migrationStrategy = arguments?.GetValueOrDefault("migrationStrategy")?.ToString() ?? "gradual";

        if (string.IsNullOrEmpty(sourceVersion) || string.IsNullOrEmpty(targetVersion))
        {
            return new GetPromptResponse
            {
                Description = "Workflow migration plan prompt - missing version information",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent { Type = "text", Text = "Please provide both sourceVersion and targetVersion parameters." }
                    }
                }
            };
        }

        var sourceSteps = await _stepManagerClient.GetStepsByVersionAsync(sourceVersion, cancellationToken);
        var targetSteps = await _stepManagerClient.GetStepsByVersionAsync(targetVersion, cancellationToken);

        var prompt = $@"Please create a migration plan for updating workflow steps from version {sourceVersion} to {targetVersion}.

**Migration Strategy:** {migrationStrategy}

**Source Version ({sourceVersion}) - {sourceSteps.Count} steps:**
{(sourceSteps.Any() ? string.Join("\n", sourceSteps.Select(s => $"- {s.Name} (Processor: {s.ProcessorId}, Entry: {s.EntryCondition})")) : "No steps found")}

**Target Version ({targetVersion}) - {targetSteps.Count} steps:**
{(targetSteps.Any() ? string.Join("\n", targetSteps.Select(s => $"- {s.Name} (Processor: {s.ProcessorId}, Entry: {s.EntryCondition})")) : "No steps found")}

**Migration Plan Requirements:**
1. **Impact Assessment**: Identify changes between versions and their impact
2. **Risk Analysis**: Potential risks and mitigation strategies
3. **Migration Steps**: Detailed step-by-step migration process
4. **Rollback Plan**: How to revert if migration fails
5. **Testing Strategy**: How to validate the migration
6. **Timeline**: Recommended migration timeline and phases

Please provide a comprehensive migration plan that minimizes disruption and ensures workflow continuity.";

        return new GetPromptResponse
        {
            Description = "Workflow migration planning prompt",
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

    private async Task<GetPromptResponse> GetStepPerformanceAnalysisPromptAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var stepId = arguments?.GetValueOrDefault("stepId")?.ToString() ?? "";
        var timeframe = arguments?.GetValueOrDefault("timeframe")?.ToString() ?? "day";

        if (string.IsNullOrEmpty(stepId))
        {
            return new GetPromptResponse
            {
                Description = "Step performance analysis prompt - missing step ID",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent { Type = "text", Text = "Please provide a step ID to analyze using the stepId parameter." }
                    }
                }
            };
        }

        StepEntityDto? step = null;

        if (Guid.TryParse(stepId, out var guidId))
        {
            step = await _stepManagerClient.GetStepByIdAsync(guidId, cancellationToken);
        }
        else if (stepId.Contains('_'))
        {
            var parts = stepId.Split('_', 2);
            if (parts.Length == 2)
            {
                step = await _stepManagerClient.GetStepByCompositeKeyAsync(parts[0], parts[1], cancellationToken);
            }
        }

        if (step == null)
        {
            return new GetPromptResponse
            {
                Description = "Step performance analysis prompt - step not found",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent { Type = "text", Text = $"Step not found: {stepId}" }
                    }
                }
            };
        }

        var prompt = $@"Please analyze the performance characteristics of this workflow step and identify potential bottlenecks.

**Step:** {step.CompositeKey}
**Analysis Timeframe:** {timeframe}

**Step Configuration:**
- **Processor ID:** {step.ProcessorId}
- **Entry Condition:** {step.EntryCondition}
- **Next Steps:** {step.NextStepIds.Count} configured
- **Description:** {step.Description ?? "Not provided"}

**Performance Analysis Areas:**

1. **Execution Characteristics:**
   - Entry condition evaluation efficiency
   - Processor execution patterns
   - Next step transition overhead

2. **Bottleneck Identification:**
   - Potential blocking conditions
   - Resource contention points
   - Dependency-related delays

3. **Scalability Assessment:**
   - Performance under increased load
   - Parallel execution capabilities
   - Resource utilization patterns

4. **Optimization Recommendations:**
   - Configuration improvements
   - Alternative processor options
   - Workflow restructuring suggestions

Please provide detailed performance analysis and specific recommendations for optimizing this step's execution characteristics.

Note: This analysis is based on step configuration. For actual performance metrics, integration with monitoring systems would be required.";

        return new GetPromptResponse
        {
            Description = "Step performance analysis prompt",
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

    private async Task<GetPromptResponse> GetWorkflowTroubleshootingPromptAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var issueDescription = arguments?.GetValueOrDefault("issueDescription")?.ToString() ?? "";
        var affectedSteps = arguments?.GetValueOrDefault("affectedSteps")?.ToString() ?? "";
        var errorContext = arguments?.GetValueOrDefault("errorContext")?.ToString() ?? "";

        if (string.IsNullOrEmpty(issueDescription))
        {
            return new GetPromptResponse
            {
                Description = "Workflow troubleshooting prompt - missing issue description",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent { Type = "text", Text = "Please provide an issue description using the issueDescription parameter." }
                    }
                }
            };
        }

        var stepDetails = new List<string>();
        if (!string.IsNullOrEmpty(affectedSteps))
        {
            var stepIds = affectedSteps.Split(',').Select(id => id.Trim()).ToList();
            foreach (var stepId in stepIds)
            {
                if (Guid.TryParse(stepId, out var guidId))
                {
                    var step = await _stepManagerClient.GetStepByIdAsync(guidId, cancellationToken);
                    if (step != null)
                    {
                        stepDetails.Add($"- **{step.CompositeKey}**: Processor {step.ProcessorId}, Entry: {step.EntryCondition}, Next Steps: {step.NextStepIds.Count}");
                    }
                }
            }
        }

        var prompt = $@"Please help troubleshoot this workflow execution issue and provide resolution recommendations.

**Issue Description:**
{issueDescription}

**Affected Steps:**
{(stepDetails.Any() ? string.Join("\n", stepDetails) : "No specific steps identified")}

**Additional Error Context:**
{(string.IsNullOrEmpty(errorContext) ? "No additional context provided" : errorContext)}

**Troubleshooting Analysis:**

1. **Issue Classification:**
   - Determine the type of workflow issue (configuration, execution, dependency, etc.)
   - Assess severity and impact scope

2. **Root Cause Analysis:**
   - Identify potential causes based on step configuration
   - Analyze entry conditions and dependencies
   - Check for common workflow anti-patterns

3. **Resolution Strategies:**
   - Immediate fixes for critical issues
   - Configuration adjustments needed
   - Workflow redesign recommendations

4. **Prevention Measures:**
   - Best practices to prevent similar issues
   - Monitoring and alerting recommendations
   - Configuration validation suggestions

Please provide a comprehensive troubleshooting analysis with specific, actionable resolution steps.";

        return new GetPromptResponse
        {
            Description = "Workflow troubleshooting analysis prompt",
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
}
