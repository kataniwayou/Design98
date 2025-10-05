using Microsoft.Extensions.Logging;
using Shared.MCP.Interfaces;
using Shared.MCP.Models;
using System.Text.Json;

namespace MCP.Assignment.Services;

/// <summary>
/// Provides MCP resources for assignment data access
/// </summary>
public class AssignmentResourceProvider : IMcpResourceProvider
{
    private readonly IAssignmentManagerClient _assignmentClient;
    private readonly ILogger<AssignmentResourceProvider> _logger;

    public AssignmentResourceProvider(IAssignmentManagerClient assignmentClient, ILogger<AssignmentResourceProvider> logger)
    {
        _assignmentClient = assignmentClient;
        _logger = logger;
    }

    /// <summary>
    /// Lists all available assignment resources
    /// </summary>
    public async Task<ListResourcesResponse> ListResourcesAsync(ListResourcesRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Listing assignment resources");

            var assignments = await _assignmentClient.GetAllAssignmentsAsync(cancellationToken);

            var resources = new List<McpResource>
        {
            new McpResource
            {
                Uri = "assignment://all",
                Name = "All Assignments",
                Description = "Complete list of all assignments in the system",
                MimeType = "application/json"
            },
            new McpResource
            {
                Uri = "assignment://statistics",
                Name = "Assignment Statistics",
                Description = "Statistical information about assignments including counts by step and entity distribution",
                MimeType = "application/json"
            },
            new McpResource
            {
                Uri = "assignment://step-analysis",
                Name = "Step Assignment Analysis",
                Description = "Analysis of assignment distribution across steps and entity usage patterns",
                MimeType = "application/json"
            },
            new McpResource
            {
                Uri = "assignment://entity-mapping",
                Name = "Entity Assignment Mapping",
                Description = "Mapping of entities to their assignments and step relationships",
                MimeType = "application/json"
            }
        };

            // Add dynamic resources for each assignment
            foreach (var assignment in assignments)
            {
                resources.Add(new McpResource
                {
                    Uri = $"assignment://{assignment.CompositeKey}",
                    Name = $"Assignment: {assignment.Name} v{assignment.Version}",
                    Description = $"Details for assignment {assignment.Name} version {assignment.Version}",
                    MimeType = "application/json"
                });
            }

            return new ListResourcesResponse { Resources = resources };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing assignment resources");
            return new ListResourcesResponse { Resources = new List<McpResource>() };
        }
    }

    /// <summary>
    /// Reads assignment resource content
    /// </summary>
    public async Task<ReadResourceResponse> ReadResourceAsync(ReadResourceRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Reading assignment resource: {Uri}", request.Uri);

            return request.Uri switch
            {
                "assignment://all" => await GetAllAssignmentsResourceAsync(cancellationToken),
                "assignment://statistics" => await GetAssignmentStatisticsResourceAsync(cancellationToken),
                "assignment://step-analysis" => await GetStepAnalysisResourceAsync(cancellationToken),
                "assignment://entity-mapping" => await GetEntityMappingResourceAsync(cancellationToken),
                var uri when uri.StartsWith("assignment://") => await GetSpecificAssignmentResourceAsync(uri, cancellationToken),
                _ => new ReadResourceResponse
                {
                    Contents = new List<McpResourceContent>
                    {
                        new McpResourceContent
                        {
                            Uri = request.Uri,
                            MimeType = "text/plain",
                            Text = $"Unknown assignment resource: {request.Uri}"
                        }
                    }
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reading assignment resource: {Uri}", request.Uri);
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

    private async Task<ReadResourceResponse> GetAllAssignmentsResourceAsync(CancellationToken cancellationToken)
    {
        var assignments = await _assignmentClient.GetAllAssignmentsAsync(cancellationToken);
        var assignmentsJson = JsonSerializer.Serialize(assignments, new JsonSerializerOptions { WriteIndented = true });

        return new ReadResourceResponse
        {
            Contents = new List<McpResourceContent>
            {
                new McpResourceContent
                {
                    Uri = "assignment://all",
                    MimeType = "application/json",
                    Text = $"All Assignments ({assignments.Count} total):\n{assignmentsJson}"
                }
            }
        };
    }

    private async Task<ReadResourceResponse> GetAssignmentStatisticsResourceAsync(CancellationToken cancellationToken)
    {
        var assignments = await _assignmentClient.GetAllAssignmentsAsync(cancellationToken);

        var statistics = new
        {
            TotalAssignments = assignments.Count,
            UniqueVersions = assignments.Select(a => a.Version).Distinct().Count(),
            UniqueNames = assignments.Select(a => a.Name).Distinct().Count(),
            UniqueSteps = assignments.Select(a => a.StepId).Distinct().Count(),
            TotalEntities = assignments.SelectMany(a => a.EntityIds).Distinct().Count(),
            VersionDistribution = assignments.GroupBy(a => a.Version)
                .Select(g => new { Version = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count),
            StepDistribution = assignments.GroupBy(a => a.StepId)
                .Select(g => new { StepId = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count),
            EntityUsage = assignments.SelectMany(a => a.EntityIds)
                .GroupBy(e => e)
                .Select(g => new { EntityId = g.Key, AssignmentCount = g.Count() })
                .OrderByDescending(x => x.AssignmentCount),
            AverageEntitiesPerAssignment = assignments.Count > 0 ? assignments.Average(a => a.EntityIds.Count) : 0,
            MaxEntitiesInAssignment = assignments.Count > 0 ? assignments.Max(a => a.EntityIds.Count) : 0,
            MinEntitiesInAssignment = assignments.Count > 0 ? assignments.Min(a => a.EntityIds.Count) : 0
        };

        var statisticsJson = JsonSerializer.Serialize(statistics, new JsonSerializerOptions { WriteIndented = true });

        return new ReadResourceResponse
        {
            Contents = new List<McpResourceContent>
            {
                new McpResourceContent
                {
                    Uri = "assignment://statistics",
                    MimeType = "application/json",
                    Text = $"Assignment Statistics:\n{statisticsJson}"
                }
            }
        };
    }

    private async Task<ReadResourceResponse> GetStepAnalysisResourceAsync(CancellationToken cancellationToken)
    {
        var assignments = await _assignmentClient.GetAllAssignmentsAsync(cancellationToken);

        var stepAnalysis = assignments.GroupBy(a => a.StepId)
            .Select(g => new
            {
                StepId = g.Key,
                AssignmentCount = g.Count(),
                Assignments = g.Select(a => new { a.Id, a.CompositeKey, a.Name, a.Version, EntityCount = a.EntityIds.Count }),
                TotalEntities = g.SelectMany(a => a.EntityIds).Distinct().Count(),
                UniqueVersions = g.Select(a => a.Version).Distinct().ToList(),
                AverageEntitiesPerAssignment = g.Average(a => a.EntityIds.Count)
            })
            .OrderByDescending(x => x.AssignmentCount);

        var analysisJson = JsonSerializer.Serialize(stepAnalysis, new JsonSerializerOptions { WriteIndented = true });

        return new ReadResourceResponse
        {
            Contents = new List<McpResourceContent>
            {
                new McpResourceContent
                {
                    Uri = "assignment://step-analysis",
                    MimeType = "application/json",
                    Text = $"Step Assignment Analysis:\n{analysisJson}"
                }
            }
        };
    }

    private async Task<ReadResourceResponse> GetEntityMappingResourceAsync(CancellationToken cancellationToken)
    {
        var assignments = await _assignmentClient.GetAllAssignmentsAsync(cancellationToken);

        var entityMapping = assignments.SelectMany(a => a.EntityIds.Select(e => new { EntityId = e, Assignment = a }))
            .GroupBy(x => x.EntityId)
            .Select(g => new
            {
                EntityId = g.Key,
                AssignmentCount = g.Count(),
                Assignments = g.Select(x => new
                {
                    x.Assignment.Id,
                    x.Assignment.CompositeKey,
                    x.Assignment.Name,
                    x.Assignment.Version,
                    x.Assignment.StepId
                }).ToList(),
                UniqueSteps = g.Select(x => x.Assignment.StepId).Distinct().Count(),
                UniqueVersions = g.Select(x => x.Assignment.Version).Distinct().Count()
            })
            .OrderByDescending(x => x.AssignmentCount);

        var mappingJson = JsonSerializer.Serialize(entityMapping, new JsonSerializerOptions { WriteIndented = true });

        return new ReadResourceResponse
        {
            Contents = new List<McpResourceContent>
            {
                new McpResourceContent
                {
                    Uri = "assignment://entity-mapping",
                    MimeType = "application/json",
                    Text = $"Entity Assignment Mapping:\n{mappingJson}"
                }
            }
        };
    }

    private async Task<ReadResourceResponse> GetSpecificAssignmentResourceAsync(string uri, CancellationToken cancellationToken)
    {
        var compositeKey = uri.Replace("assignment://", "");
        var parts = compositeKey.Split('_', 2);

        if (parts.Length != 2)
        {
            return new ReadResourceResponse
            {
                Contents = new List<McpResourceContent>
                {
                    new McpResourceContent
                    {
                        Uri = uri,
                        MimeType = "text/plain",
                        Text = $"Invalid assignment composite key format: {compositeKey}. Expected format: version_name"
                    }
                }
            };
        }

        var assignment = await _assignmentClient.GetAssignmentByCompositeKeyAsync(parts[0], parts[1], cancellationToken);

        if (assignment == null)
        {
            return new ReadResourceResponse
            {
                Contents = new List<McpResourceContent>
                {
                    new McpResourceContent
                    {
                        Uri = uri,
                        MimeType = "text/plain",
                        Text = $"Assignment not found: {compositeKey}"
                    }
                }
            };
        }

        var assignmentJson = JsonSerializer.Serialize(assignment, new JsonSerializerOptions { WriteIndented = true });

        return new ReadResourceResponse
        {
            Contents = new List<McpResourceContent>
            {
                new McpResourceContent
                {
                    Uri = uri,
                    MimeType = "application/json",
                    Text = $"Assignment Details ({assignment.CompositeKey}):\n{assignmentJson}"
                }
            }
        };
    }

    /// <summary>
    /// Checks if a resource exists
    /// </summary>
    public async Task<bool> ResourceExistsAsync(string uri, CancellationToken cancellationToken = default)
    {
        try
        {
            if (!uri.StartsWith("assignment://"))
                return false;

            var resourcePath = uri.Substring("assignment://".Length);

            switch (resourcePath)
            {
                case "all":
                case "statistics":
                case "step-analysis":
                case "entity-mapping":
                    return true;
                default:
                    // Check if it's a specific assignment by composite key
                    var parts = resourcePath.Split('_', 2);
                    if (parts.Length == 2)
                    {
                        var assignment = await _assignmentClient.GetAssignmentByCompositeKeyAsync(parts[0], parts[1], cancellationToken);
                        return assignment != null;
                    }
                    return false;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if assignment resource exists: {Uri}", uri);
            return false;
        }
    }
}
