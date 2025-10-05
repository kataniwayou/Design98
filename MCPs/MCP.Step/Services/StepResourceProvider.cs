using System.Text.Json;
using Shared.Entities.Enums;
using Shared.MCP.Interfaces;
using Shared.MCP.Models;

namespace MCP.Step.Services;

/// <summary>
/// Provides MCP resources for step management and workflow analysis
/// </summary>
public class StepResourceProvider : IMcpResourceProvider
{
    private readonly IStepManagerClient _stepManagerClient;

    public StepResourceProvider(IStepManagerClient stepManagerClient)
    {
        _stepManagerClient = stepManagerClient;
    }

    public async Task<ListResourcesResponse> ListResourcesAsync(ListResourcesRequest request, CancellationToken cancellationToken = default)
    {
        var resources = new List<McpResource>
        {
            new McpResource
            {
                Uri = "step://all",
                Name = "All Steps",
                Description = "Complete list of all steps in the system",
                MimeType = "application/json"
            },
            new McpResource
            {
                Uri = "step://statistics",
                Name = "Step Statistics",
                Description = "Statistical information about steps including counts by entry condition, processor usage, and workflow complexity",
                MimeType = "application/json"
            },
            new McpResource
            {
                Uri = "step://workflow-analysis",
                Name = "Workflow Analysis",
                Description = "Analysis of workflow patterns, step dependencies, and potential bottlenecks",
                MimeType = "application/json"
            }
        };

        // Add dynamic resources for specific steps by composite key
        var allSteps = await _stepManagerClient.GetAllStepsAsync(cancellationToken);
        foreach (var step in allSteps)
        {
            resources.Add(new McpResource
            {
                Uri = $"step://{step.CompositeKey}",
                Name = $"Step: {step.Name} v{step.Version}",
                Description = $"Detailed information about step {step.Name} version {step.Version}",
                MimeType = "application/json"
            });
        }

        return new ListResourcesResponse { Resources = resources };
    }

    public async Task<ReadResourceResponse> ReadResourceAsync(ReadResourceRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            return request.Uri switch
            {
                "step://all" => await GetAllStepsResourceAsync(cancellationToken),
                "step://statistics" => await GetStepStatisticsResourceAsync(cancellationToken),
                "step://workflow-analysis" => await GetWorkflowAnalysisResourceAsync(cancellationToken),
                var uri when uri.StartsWith("step://") && uri.Length > 7 => await GetStepByCompositeKeyResourceAsync(uri[7..], cancellationToken),
                _ => new ReadResourceResponse
                {
                    Contents = new List<McpResourceContent>
                    {
                        new McpResourceContent { Uri = request.Uri, MimeType = "text/plain", Text = $"Resource not found: {request.Uri}" }
                    }
                }
            };
        }
        catch (Exception ex)
        {
            return new ReadResourceResponse
            {
                Contents = new List<McpResourceContent>
                {
                    new McpResourceContent { Uri = request.Uri, MimeType = "text/plain", Text = $"Error reading resource {request.Uri}: {ex.Message}" }
                }
            };
        }
    }

    public async Task<bool> ResourceExistsAsync(string uri, CancellationToken cancellationToken = default)
    {
        if (uri == "step://all" || uri == "step://statistics" || uri == "step://workflow-analysis")
            return true;

        if (uri.StartsWith("step://") && uri.Length > 7)
        {
            var compositeKey = uri[7..];
            if (compositeKey.Contains('_'))
            {
                var parts = compositeKey.Split('_', 2);
                if (parts.Length == 2)
                {
                    var step = await _stepManagerClient.GetStepByCompositeKeyAsync(parts[0], parts[1], cancellationToken);
                    return step != null;
                }
            }
        }

        return false;
    }

    private async Task<ReadResourceResponse> GetAllStepsResourceAsync(CancellationToken cancellationToken)
    {
        var steps = await _stepManagerClient.GetAllStepsAsync(cancellationToken);
        var stepsJson = JsonSerializer.Serialize(steps, new JsonSerializerOptions { WriteIndented = true });

        return new ReadResourceResponse
        {
            Contents = new List<McpResourceContent>
            {
                new McpResourceContent { Uri = "step://all", MimeType = "application/json", Text = $"All Steps ({steps.Count} total):\n{stepsJson}" }
            }
        };
    }

    private async Task<ReadResourceResponse> GetStepStatisticsResourceAsync(CancellationToken cancellationToken)
    {
        var steps = await _stepManagerClient.GetAllStepsAsync(cancellationToken);
        
        var statistics = new
        {
            TotalSteps = steps.Count,
            StepsByEntryCondition = steps.GroupBy(s => s.EntryCondition)
                .ToDictionary(g => g.Key.ToString(), g => g.Count()),
            StepsByVersion = steps.GroupBy(s => s.Version)
                .ToDictionary(g => g.Key, g => g.Count()),
            ProcessorUsage = steps.GroupBy(s => s.ProcessorId)
                .ToDictionary(g => g.Key.ToString(), g => new { Count = g.Count(), Steps = g.Select(s => s.CompositeKey).ToList() }),
            WorkflowComplexity = new
            {
                StepsWithNoNextSteps = steps.Count(s => !s.NextStepIds.Any()),
                StepsWithSingleNextStep = steps.Count(s => s.NextStepIds.Count == 1),
                StepsWithMultipleNextSteps = steps.Count(s => s.NextStepIds.Count > 1),
                MaxNextStepsCount = steps.Any() ? steps.Max(s => s.NextStepIds.Count) : 0,
                AverageNextStepsCount = steps.Any() ? steps.Average(s => s.NextStepIds.Count) : 0
            },
            EntryConditionDistribution = new
            {
                PreviousCompleted = steps.Count(s => s.EntryCondition == StepEntryCondition.PreviousCompleted),
                PreviousProcessing = steps.Count(s => s.EntryCondition == StepEntryCondition.PreviousProcessing),
                PreviousFailed = steps.Count(s => s.EntryCondition == StepEntryCondition.PreviousFailed),
                PreviousCancelled = steps.Count(s => s.EntryCondition == StepEntryCondition.PreviousCancelled),
                Always = steps.Count(s => s.EntryCondition == StepEntryCondition.Always),
                Never = steps.Count(s => s.EntryCondition == StepEntryCondition.Never)
            }
        };

        var statisticsJson = JsonSerializer.Serialize(statistics, new JsonSerializerOptions { WriteIndented = true });

        return new ReadResourceResponse
        {
            Contents = new List<McpResourceContent>
            {
                new McpResourceContent { Uri = "step://statistics", MimeType = "application/json", Text = $"Step Statistics:\n{statisticsJson}" }
            }
        };
    }

    private async Task<ReadResourceResponse> GetWorkflowAnalysisResourceAsync(CancellationToken cancellationToken)
    {
        var steps = await _stepManagerClient.GetAllStepsAsync(cancellationToken);
        
        // Build workflow graph analysis
        var stepLookup = steps.ToDictionary(s => s.Id, s => s);
        var incomingConnections = new Dictionary<Guid, List<Guid>>();
        
        // Build incoming connections map
        foreach (var step in steps)
        {
            foreach (var nextStepId in step.NextStepIds)
            {
                if (!incomingConnections.ContainsKey(nextStepId))
                    incomingConnections[nextStepId] = new List<Guid>();
                incomingConnections[nextStepId].Add(step.Id);
            }
        }

        var analysis = new
        {
            WorkflowPatterns = new
            {
                StartingSteps = steps.Where(s => !incomingConnections.ContainsKey(s.Id))
                    .Select(s => new { s.Id, s.CompositeKey, s.EntryCondition }).ToList(),
                TerminalSteps = steps.Where(s => !s.NextStepIds.Any())
                    .Select(s => new { s.Id, s.CompositeKey, s.EntryCondition }).ToList(),
                BranchingSteps = steps.Where(s => s.NextStepIds.Count > 1)
                    .Select(s => new { s.Id, s.CompositeKey, NextStepCount = s.NextStepIds.Count }).ToList(),
                ConvergingSteps = incomingConnections.Where(kvp => kvp.Value.Count > 1)
                    .Select(kvp => new { 
                        StepId = kvp.Key, 
                        CompositeKey = stepLookup.ContainsKey(kvp.Key) ? stepLookup[kvp.Key].CompositeKey : "Unknown",
                        IncomingCount = kvp.Value.Count 
                    }).ToList()
            },
            PotentialIssues = new
            {
                OrphanedSteps = steps.Where(s => !incomingConnections.ContainsKey(s.Id) && s.EntryCondition != StepEntryCondition.Always)
                    .Select(s => new { s.Id, s.CompositeKey, s.EntryCondition }).ToList(),
                DeadEndSteps = steps.Where(s => !s.NextStepIds.Any() && s.EntryCondition == StepEntryCondition.Never)
                    .Select(s => new { s.Id, s.CompositeKey }).ToList(),
                BrokenReferences = steps.SelectMany(s => s.NextStepIds.Where(id => !stepLookup.ContainsKey(id))
                    .Select(id => new { SourceStep = s.CompositeKey, BrokenNextStepId = id })).ToList()
            },
            ComplexityMetrics = new
            {
                TotalConnections = steps.Sum(s => s.NextStepIds.Count),
                AverageConnectionsPerStep = steps.Any() ? steps.Average(s => s.NextStepIds.Count) : 0,
                MaxDepthEstimate = EstimateMaxWorkflowDepth(steps, stepLookup),
                CyclicDependencies = DetectCycles(steps, stepLookup)
            }
        };

        var analysisJson = JsonSerializer.Serialize(analysis, new JsonSerializerOptions { WriteIndented = true });

        return new ReadResourceResponse
        {
            Contents = new List<McpResourceContent>
            {
                new McpResourceContent { Uri = "step://workflow-analysis", MimeType = "application/json", Text = $"Workflow Analysis:\n{analysisJson}" }
            }
        };
    }

    private async Task<ReadResourceResponse> GetStepByCompositeKeyResourceAsync(string compositeKey, CancellationToken cancellationToken)
    {
        if (!compositeKey.Contains('_'))
        {
            return new ReadResourceResponse
            {
                Contents = new List<McpResourceContent>
                {
                    new McpResourceContent { Uri = $"step://{compositeKey}", MimeType = "text/plain", Text = $"Invalid composite key format: {compositeKey}. Expected format: version_name" }
                }
            };
        }

        var parts = compositeKey.Split('_', 2);
        var step = await _stepManagerClient.GetStepByCompositeKeyAsync(parts[0], parts[1], cancellationToken);
        
        if (step == null)
        {
            return new ReadResourceResponse
            {
                Contents = new List<McpResourceContent>
                {
                    new McpResourceContent { Uri = $"step://{compositeKey}", MimeType = "text/plain", Text = $"Step not found: {compositeKey}" }
                }
            };
        }

        var stepJson = JsonSerializer.Serialize(step, new JsonSerializerOptions { WriteIndented = true });

        return new ReadResourceResponse
        {
            Contents = new List<McpResourceContent>
            {
                new McpResourceContent { Uri = $"step://{compositeKey}", MimeType = "application/json", Text = $"Step Details for {compositeKey}:\n{stepJson}" }
            }
        };
    }

    private static int EstimateMaxWorkflowDepth(List<StepEntityDto> steps, Dictionary<Guid, StepEntityDto> stepLookup)
    {
        var visited = new HashSet<Guid>();
        var maxDepth = 0;

        foreach (var step in steps)
        {
            if (!visited.Contains(step.Id))
            {
                var depth = CalculateDepthFromStep(step.Id, stepLookup, new HashSet<Guid>());
                maxDepth = Math.Max(maxDepth, depth);
            }
        }

        return maxDepth;
    }

    private static int CalculateDepthFromStep(Guid stepId, Dictionary<Guid, StepEntityDto> stepLookup, HashSet<Guid> currentPath)
    {
        if (currentPath.Contains(stepId) || !stepLookup.ContainsKey(stepId))
            return 0;

        currentPath.Add(stepId);
        var step = stepLookup[stepId];
        var maxChildDepth = 0;

        foreach (var nextStepId in step.NextStepIds)
        {
            var childDepth = CalculateDepthFromStep(nextStepId, stepLookup, currentPath);
            maxChildDepth = Math.Max(maxChildDepth, childDepth);
        }

        currentPath.Remove(stepId);
        return 1 + maxChildDepth;
    }

    private static List<string> DetectCycles(List<StepEntityDto> steps, Dictionary<Guid, StepEntityDto> stepLookup)
    {
        var cycles = new List<string>();
        var visited = new HashSet<Guid>();
        var recursionStack = new HashSet<Guid>();

        foreach (var step in steps)
        {
            if (!visited.Contains(step.Id))
            {
                DetectCyclesFromStep(step.Id, stepLookup, visited, recursionStack, new List<string>(), cycles);
            }
        }

        return cycles;
    }

    private static void DetectCyclesFromStep(Guid stepId, Dictionary<Guid, StepEntityDto> stepLookup, 
        HashSet<Guid> visited, HashSet<Guid> recursionStack, List<string> currentPath, List<string> cycles)
    {
        if (!stepLookup.ContainsKey(stepId))
            return;

        visited.Add(stepId);
        recursionStack.Add(stepId);
        var step = stepLookup[stepId];
        currentPath.Add(step.CompositeKey);

        foreach (var nextStepId in step.NextStepIds)
        {
            if (!visited.Contains(nextStepId))
            {
                DetectCyclesFromStep(nextStepId, stepLookup, visited, recursionStack, currentPath, cycles);
            }
            else if (recursionStack.Contains(nextStepId))
            {
                var cycleStart = currentPath.FindIndex(name => name == stepLookup[nextStepId].CompositeKey);
                if (cycleStart >= 0)
                {
                    var cycle = string.Join(" -> ", currentPath.Skip(cycleStart)) + " -> " + stepLookup[nextStepId].CompositeKey;
                    cycles.Add(cycle);
                }
            }
        }

        currentPath.RemoveAt(currentPath.Count - 1);
        recursionStack.Remove(stepId);
    }
}
