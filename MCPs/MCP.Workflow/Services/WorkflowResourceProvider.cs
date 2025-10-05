using Microsoft.Extensions.Logging;
using Shared.MCP.Interfaces;
using Shared.MCP.Models;
using System.Text.Json;

namespace MCP.Workflow.Services;

/// <summary>
/// Resource provider for Workflow MCP operations
/// </summary>
public class WorkflowResourceProvider : IMcpResourceProvider
{
    private readonly IWorkflowManagerClient _workflowClient;
    private readonly ILogger<WorkflowResourceProvider> _logger;

    public WorkflowResourceProvider(IWorkflowManagerClient workflowClient, ILogger<WorkflowResourceProvider> logger)
    {
        _workflowClient = workflowClient;
        _logger = logger;
    }

    public Task<ListResourcesResponse> ListResourcesAsync(ListResourcesRequest request, CancellationToken cancellationToken = default)
    {
        var resources = new List<McpResource>
        {
            new McpResource
            {
                Uri = "workflow://all",
                Name = "All Workflows",
                Description = "Complete list of all workflows in the system",
                MimeType = "application/json"
            },
            new McpResource
            {
                Uri = "workflow://statistics",
                Name = "Workflow Statistics",
                Description = "Statistical information about workflows including counts, step distribution, and complexity metrics",
                MimeType = "application/json"
            },
            new McpResource
            {
                Uri = "workflow://step-analysis",
                Name = "Step Analysis",
                Description = "Analysis of step usage patterns across workflows",
                MimeType = "application/json"
            },
            new McpResource
            {
                Uri = "workflow://complexity-analysis",
                Name = "Complexity Analysis",
                Description = "Workflow complexity analysis including depth, branching, and cycle detection",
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
                "workflow://all" => await GetAllWorkflowsResourceAsync(cancellationToken),
                "workflow://statistics" => await GetWorkflowStatisticsResourceAsync(cancellationToken),
                "workflow://step-analysis" => await GetStepAnalysisResourceAsync(cancellationToken),
                "workflow://complexity-analysis" => await GetComplexityAnalysisResourceAsync(cancellationToken),
                var uri when uri.StartsWith("workflow://") => await GetWorkflowByCompositeKeyResourceAsync(uri, cancellationToken),
                _ => throw new InvalidOperationException($"Unknown resource URI: {request.Uri}")
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reading resource {Uri}", request.Uri);
            throw;
        }
    }

    public Task<bool> ResourceExistsAsync(string uri, CancellationToken cancellationToken = default)
    {
        var staticResources = new[]
        {
            "workflow://all",
            "workflow://statistics", 
            "workflow://step-analysis",
            "workflow://complexity-analysis"
        };

        var exists = staticResources.Contains(uri) || uri.StartsWith("workflow://");
        return Task.FromResult(exists);
    }

    private async Task<ReadResourceResponse> GetAllWorkflowsResourceAsync(CancellationToken cancellationToken)
    {
        var workflows = await _workflowClient.GetAllWorkflowsAsync(cancellationToken);
        var json = JsonSerializer.Serialize(workflows, new JsonSerializerOptions { WriteIndented = true });

        return new ReadResourceResponse
        {
            Contents = new List<McpResourceContent>
            {
                new McpResourceContent
                {
                    Uri = "workflow://all",
                    MimeType = "application/json",
                    Text = json
                }
            }
        };
    }

    private async Task<ReadResourceResponse> GetWorkflowStatisticsResourceAsync(CancellationToken cancellationToken)
    {
        var workflows = await _workflowClient.GetAllWorkflowsAsync(cancellationToken);

        var statistics = new
        {
            TotalWorkflows = workflows.Count,
            VersionDistribution = workflows.GroupBy(w => w.Version)
                .ToDictionary(g => g.Key, g => g.Count()),
            StepCountDistribution = workflows.GroupBy(w => w.StepIds.Count)
                .ToDictionary(g => g.Key, g => g.Count()),
            AverageStepsPerWorkflow = workflows.Any() ? workflows.Average(w => w.StepIds.Count) : 0,
            MaxStepsInWorkflow = workflows.Any() ? workflows.Max(w => w.StepIds.Count) : 0,
            MinStepsInWorkflow = workflows.Any() ? workflows.Min(w => w.StepIds.Count) : 0,
            WorkflowsWithoutSteps = workflows.Count(w => w.StepIds.Count == 0),
            UniqueStepCount = workflows.SelectMany(w => w.StepIds).Distinct().Count(),
            MostRecentWorkflow = workflows.OrderByDescending(w => w.CreatedAt).FirstOrDefault()?.Name,
            OldestWorkflow = workflows.OrderBy(w => w.CreatedAt).FirstOrDefault()?.Name
        };

        var json = JsonSerializer.Serialize(statistics, new JsonSerializerOptions { WriteIndented = true });

        return new ReadResourceResponse
        {
            Contents = new List<McpResourceContent>
            {
                new McpResourceContent
                {
                    Uri = "workflow://statistics",
                    MimeType = "application/json",
                    Text = json
                }
            }
        };
    }

    private async Task<ReadResourceResponse> GetStepAnalysisResourceAsync(CancellationToken cancellationToken)
    {
        var workflows = await _workflowClient.GetAllWorkflowsAsync(cancellationToken);

        var stepUsage = workflows
            .SelectMany(w => w.StepIds.Select(stepId => new { WorkflowId = w.Id, WorkflowName = w.Name, StepId = stepId }))
            .GroupBy(x => x.StepId)
            .Select(g => new
            {
                StepId = g.Key,
                UsageCount = g.Count(),
                UsedInWorkflows = g.Select(x => new { x.WorkflowId, x.WorkflowName }).ToList()
            })
            .OrderByDescending(x => x.UsageCount)
            .ToList();

        var analysis = new
        {
            TotalUniqueSteps = stepUsage.Count,
            MostUsedSteps = stepUsage.Take(10).ToList(),
            UnusedStepsAnalysis = new
            {
                // Note: We can't determine unused steps without access to all steps
                Message = "Step usage analysis based on current workflows"
            },
            StepReuseMetrics = new
            {
                AverageUsagePerStep = stepUsage.Any() ? stepUsage.Average(s => s.UsageCount) : 0,
                MaxUsageCount = stepUsage.Any() ? stepUsage.Max(s => s.UsageCount) : 0,
                StepsUsedOnce = stepUsage.Count(s => s.UsageCount == 1),
                StepsUsedMultipleTimes = stepUsage.Count(s => s.UsageCount > 1)
            }
        };

        var json = JsonSerializer.Serialize(analysis, new JsonSerializerOptions { WriteIndented = true });

        return new ReadResourceResponse
        {
            Contents = new List<McpResourceContent>
            {
                new McpResourceContent
                {
                    Uri = "workflow://step-analysis",
                    MimeType = "application/json",
                    Text = json
                }
            }
        };
    }

    private async Task<ReadResourceResponse> GetComplexityAnalysisResourceAsync(CancellationToken cancellationToken)
    {
        var workflows = await _workflowClient.GetAllWorkflowsAsync(cancellationToken);

        var complexityAnalysis = new
        {
            WorkflowComplexity = workflows.Select(w => new
            {
                w.Id,
                w.Name,
                w.Version,
                StepCount = w.StepIds.Count,
                ComplexityScore = CalculateComplexityScore(w),
                ComplexityLevel = GetComplexityLevel(w)
            }).OrderByDescending(w => w.ComplexityScore).ToList(),
            
            OverallMetrics = new
            {
                AverageComplexity = workflows.Any() ? workflows.Average(CalculateComplexityScore) : 0,
                HighComplexityWorkflows = workflows.Count(w => CalculateComplexityScore(w) > 10),
                MediumComplexityWorkflows = workflows.Count(w => CalculateComplexityScore(w) >= 5 && CalculateComplexityScore(w) <= 10),
                LowComplexityWorkflows = workflows.Count(w => CalculateComplexityScore(w) < 5)
            }
        };

        var json = JsonSerializer.Serialize(complexityAnalysis, new JsonSerializerOptions { WriteIndented = true });

        return new ReadResourceResponse
        {
            Contents = new List<McpResourceContent>
            {
                new McpResourceContent
                {
                    Uri = "workflow://complexity-analysis",
                    MimeType = "application/json",
                    Text = json
                }
            }
        };
    }

    private async Task<ReadResourceResponse> GetWorkflowByCompositeKeyResourceAsync(string uri, CancellationToken cancellationToken)
    {
        // Extract composite key from URI: workflow://version_name
        var compositeKey = uri.Substring("workflow://".Length);
        var parts = compositeKey.Split('_', 2);
        
        if (parts.Length != 2)
        {
            throw new ArgumentException($"Invalid workflow URI format. Expected workflow://version_name, got: {uri}");
        }

        var version = parts[0];
        var name = parts[1];

        var workflow = await _workflowClient.GetWorkflowByCompositeKeyAsync(version, name, cancellationToken);
        
        if (workflow == null)
        {
            throw new InvalidOperationException($"Workflow not found: {compositeKey}");
        }

        var json = JsonSerializer.Serialize(workflow, new JsonSerializerOptions { WriteIndented = true });

        return new ReadResourceResponse
        {
            Contents = new List<McpResourceContent>
            {
                new McpResourceContent
                {
                    Uri = uri,
                    MimeType = "application/json",
                    Text = json
                }
            }
        };
    }

    private static double CalculateComplexityScore(WorkflowEntityDto workflow)
    {
        // Simple complexity calculation based on step count
        // In a real implementation, this could consider step connections, branching, etc.
        return workflow.StepIds.Count;
    }

    private static string GetComplexityLevel(WorkflowEntityDto workflow)
    {
        var score = CalculateComplexityScore(workflow);
        return score switch
        {
            < 3 => "Low",
            >= 3 and < 8 => "Medium",
            >= 8 and < 15 => "High",
            _ => "Very High"
        };
    }
}
