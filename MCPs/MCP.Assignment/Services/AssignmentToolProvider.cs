using Microsoft.Extensions.Logging;
using Shared.MCP.Interfaces;
using Shared.MCP.Models;
using System.Text.Json;

namespace MCP.Assignment.Services;

/// <summary>
/// Provides MCP tools for assignment management operations
/// </summary>
public class AssignmentToolProvider : IMcpToolProvider
{
    private readonly IAssignmentManagerClient _assignmentClient;
    private readonly ILogger<AssignmentToolProvider> _logger;

    public AssignmentToolProvider(IAssignmentManagerClient assignmentClient, ILogger<AssignmentToolProvider> logger)
    {
        _assignmentClient = assignmentClient;
        _logger = logger;
    }

    public Task<ListToolsResponse> ListToolsAsync(ListToolsRequest request, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new ListToolsResponse
        {
            Tools = new List<McpTool>
            {
                new McpTool
                {
                    Name = "get-assignment",
                    Description = "Get assignment by ID or composite key (version_name)",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            id = new { type = "string", description = "Assignment ID (GUID)" },
                            composite_key = new { type = "string", description = "Composite key in format 'version_name'" }
                        }
                    }
                },
                new McpTool
                {
                    Name = "list-assignments",
                    Description = "List all assignments with optional filtering",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            version = new { type = "string", description = "Filter by version" },
                            name = new { type = "string", description = "Filter by name" },
                            stepId = new { type = "string", description = "Filter by step ID (GUID)" },
                            entityId = new { type = "string", description = "Filter by entity ID (GUID)" }
                        }
                    }
                },
                new McpTool
                {
                    Name = "validate-assignment",
                    Description = "Validate an assignment configuration",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            assignment = new { type = "object", description = "Assignment object to validate" }
                        },
                        required = new[] { "assignment" }
                    }
                },
                new McpTool
                {
                    Name = "search-assignments",
                    Description = "Search assignments with advanced filtering",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            version = new { type = "string", description = "Filter by version" },
                            name = new { type = "string", description = "Filter by name" },
                            stepId = new { type = "string", description = "Filter by step ID" },
                            entityId = new { type = "string", description = "Filter by entity ID" }
                        }
                    }
                },
                new McpTool
                {
                    Name = "get-paged-assignments",
                    Description = "Get assignments with pagination support",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            pageNumber = new { type = "integer", description = "Page number (1-based)", minimum = 1 },
                            pageSize = new { type = "integer", description = "Number of items per page", minimum = 1, maximum = 100 }
                        },
                        required = new[] { "pageNumber", "pageSize" }
                    }
                },
                new McpTool
                {
                    Name = "get-assignments-by-step",
                    Description = "Get all assignments for a specific step",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            stepId = new { type = "string", description = "Step ID (GUID)" }
                        },
                        required = new[] { "stepId" }
                    }
                },
                new McpTool
                {
                    Name = "get-assignments-by-entity",
                    Description = "Get all assignments containing a specific entity",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            entityId = new { type = "string", description = "Entity ID (GUID)" }
                        },
                        required = new[] { "entityId" }
                    }
                },
                new McpTool
                {
                    Name = "check-assignment-exists",
                    Description = "Check if an assignment exists by ID",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            id = new { type = "string", description = "Assignment ID (GUID)" }
                        },
                        required = new[] { "id" }
                    }
                },
                new McpTool
                {
                    Name = "create-assignment",
                    Description = "Create a new assignment",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            version = new { type = "string", description = "Assignment version" },
                            name = new { type = "string", description = "Assignment name" },
                            description = new { type = "string", description = "Assignment description" },
                            stepId = new { type = "string", description = "Step ID (GUID)" },
                            entityIds = new { type = "array", items = new { type = "string" }, description = "List of entity IDs (GUIDs)" }
                        },
                        required = new[] { "version", "name", "stepId", "entityIds" }
                    }
                },
                new McpTool
                {
                    Name = "update-assignment",
                    Description = "Update an existing assignment",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            id = new { type = "string", description = "Assignment ID (GUID)" },
                            version = new { type = "string", description = "Assignment version" },
                            name = new { type = "string", description = "Assignment name" },
                            description = new { type = "string", description = "Assignment description" },
                            stepId = new { type = "string", description = "Step ID (GUID)" },
                            entityIds = new { type = "array", items = new { type = "string" }, description = "List of entity IDs (GUIDs)" }
                        },
                        required = new[] { "id", "version", "name", "stepId", "entityIds" }
                    }
                },
                new McpTool
                {
                    Name = "delete-assignment",
                    Description = "Delete an assignment by ID",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            id = new { type = "string", description = "Assignment ID (GUID)" }
                        },
                        required = new[] { "id" }
                    }
                }
            }
        });
    }

    public async Task<CallToolResponse> CallToolAsync(CallToolRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            return request.Name switch
            {
                "get-assignment" => await GetAssignmentAsync(request.Arguments, cancellationToken),
                "list-assignments" => await ListAssignmentsAsync(request.Arguments, cancellationToken),
                "validate-assignment" => await ValidateAssignmentAsync(request.Arguments, cancellationToken),
                "search-assignments" => await SearchAssignmentsAsync(request.Arguments, cancellationToken),
                "get-paged-assignments" => await GetPagedAssignmentsAsync(request.Arguments, cancellationToken),
                "get-assignments-by-step" => await GetAssignmentsByStepAsync(request.Arguments, cancellationToken),
                "get-assignments-by-entity" => await GetAssignmentsByEntityAsync(request.Arguments, cancellationToken),
                "check-assignment-exists" => await CheckAssignmentExistsAsync(request.Arguments, cancellationToken),
                "create-assignment" => await CreateAssignmentAsync(request.Arguments, cancellationToken),
                "update-assignment" => await UpdateAssignmentAsync(request.Arguments, cancellationToken),
                "delete-assignment" => await DeleteAssignmentAsync(request.Arguments, cancellationToken),
                _ => new CallToolResponse
                {
                    Content = new List<McpToolContent>
                    {
                        new McpToolContent { Type = "text", Text = $"Unknown tool: {request.Name}" }
                    }
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing assignment tool: {ToolName}", request.Name);
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = $"Error executing tool {request.Name}: {ex.Message}" }
                }
            };
        }
    }

    private async Task<CallToolResponse> GetAssignmentAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var id = arguments?.GetValueOrDefault("id")?.ToString();
        var compositeKey = arguments?.GetValueOrDefault("composite_key")?.ToString();

        if (string.IsNullOrEmpty(id) && string.IsNullOrEmpty(compositeKey))
            throw new ArgumentException("Either 'id' or 'composite_key' must be provided");

        AssignmentEntityDto? assignment = null;

        if (!string.IsNullOrEmpty(id) && Guid.TryParse(id, out var guidId))
        {
            assignment = await _assignmentClient.GetAssignmentByIdAsync(guidId, cancellationToken);
        }
        else if (!string.IsNullOrEmpty(compositeKey))
        {
            var parts = compositeKey.Split('_', 2);
            if (parts.Length == 2)
            {
                assignment = await _assignmentClient.GetAssignmentByCompositeKeyAsync(parts[0], parts[1], cancellationToken);
            }
        }

        if (assignment == null)
        {
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = "Assignment not found" }
                }
            };
        }

        var assignmentJson = JsonSerializer.Serialize(assignment, new JsonSerializerOptions { WriteIndented = true });
        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = $"Assignment Details:\n{assignmentJson}" }
            }
        };
    }

    private async Task<CallToolResponse> ListAssignmentsAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var version = arguments?.GetValueOrDefault("version")?.ToString();
        var name = arguments?.GetValueOrDefault("name")?.ToString();
        var stepIdStr = arguments?.GetValueOrDefault("stepId")?.ToString();
        var entityIdStr = arguments?.GetValueOrDefault("entityId")?.ToString();

        List<AssignmentEntityDto> assignments;

        if (!string.IsNullOrEmpty(version))
        {
            assignments = await _assignmentClient.GetAssignmentsByVersionAsync(version, cancellationToken);
        }
        else if (!string.IsNullOrEmpty(name))
        {
            assignments = await _assignmentClient.GetAssignmentsByNameAsync(name, cancellationToken);
        }
        else if (!string.IsNullOrEmpty(stepIdStr) && Guid.TryParse(stepIdStr, out var stepId))
        {
            assignments = await _assignmentClient.GetAssignmentsByStepIdAsync(stepId, cancellationToken);
        }
        else if (!string.IsNullOrEmpty(entityIdStr) && Guid.TryParse(entityIdStr, out var entityId))
        {
            assignments = await _assignmentClient.GetAssignmentsByEntityIdAsync(entityId, cancellationToken);
        }
        else
        {
            assignments = await _assignmentClient.GetAllAssignmentsAsync(cancellationToken);
        }

        var assignmentsJson = JsonSerializer.Serialize(assignments, new JsonSerializerOptions { WriteIndented = true });
        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = $"Assignments ({assignments.Count} total):\n{assignmentsJson}" }
            }
        };
    }

    private async Task<CallToolResponse> ValidateAssignmentAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var assignmentObj = arguments?.GetValueOrDefault("assignment");
        if (assignmentObj == null)
            throw new ArgumentException("Assignment object is required");

        var assignmentJson = JsonSerializer.Serialize(assignmentObj);
        var assignment = JsonSerializer.Deserialize<AssignmentEntityDto>(assignmentJson);
        if (assignment == null)
            throw new ArgumentException("Invalid assignment object");

        var result = await _assignmentClient.ValidateAssignmentAsync(assignment, cancellationToken);
        var resultJson = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = $"Assignment Validation Result:\n{resultJson}" }
            }
        };
    }

    private async Task<CallToolResponse> SearchAssignmentsAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var version = arguments?.GetValueOrDefault("version")?.ToString();
        var name = arguments?.GetValueOrDefault("name")?.ToString();
        var stepIdStr = arguments?.GetValueOrDefault("stepId")?.ToString();
        var entityIdStr = arguments?.GetValueOrDefault("entityId")?.ToString();

        var assignments = await _assignmentClient.GetAllAssignmentsAsync(cancellationToken);

        // Apply filters
        if (!string.IsNullOrEmpty(version))
            assignments = assignments.Where(a => a.Version.Contains(version, StringComparison.OrdinalIgnoreCase)).ToList();

        if (!string.IsNullOrEmpty(name))
            assignments = assignments.Where(a => a.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();

        if (!string.IsNullOrEmpty(stepIdStr) && Guid.TryParse(stepIdStr, out var stepId))
            assignments = assignments.Where(a => a.StepId == stepId).ToList();

        if (!string.IsNullOrEmpty(entityIdStr) && Guid.TryParse(entityIdStr, out var entityId))
            assignments = assignments.Where(a => a.EntityIds.Contains(entityId)).ToList();

        var assignmentsJson = JsonSerializer.Serialize(assignments, new JsonSerializerOptions { WriteIndented = true });
        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = $"Search Results ({assignments.Count} assignments):\n{assignmentsJson}" }
            }
        };
    }

    private async Task<CallToolResponse> GetPagedAssignmentsAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var pageNumberStr = arguments?.GetValueOrDefault("pageNumber")?.ToString();
        var pageSizeStr = arguments?.GetValueOrDefault("pageSize")?.ToString();

        if (!int.TryParse(pageNumberStr, out var pageNumber) || pageNumber < 1)
            throw new ArgumentException("Valid pageNumber (>= 1) is required");

        if (!int.TryParse(pageSizeStr, out var pageSize) || pageSize < 1 || pageSize > 100)
            throw new ArgumentException("Valid pageSize (1-100) is required");

        var result = await _assignmentClient.GetPagedAssignmentsAsync(pageNumber, pageSize, cancellationToken);
        var resultJson = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = $"Paged Assignments (Page {pageNumber}):\n{resultJson}" }
            }
        };
    }

    private async Task<CallToolResponse> GetAssignmentsByStepAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var stepIdStr = arguments?.GetValueOrDefault("stepId")?.ToString();
        if (string.IsNullOrEmpty(stepIdStr) || !Guid.TryParse(stepIdStr, out var stepId))
            throw new ArgumentException("Valid stepId (GUID) is required");

        var assignments = await _assignmentClient.GetAssignmentsByStepIdAsync(stepId, cancellationToken);
        var assignmentsJson = JsonSerializer.Serialize(assignments, new JsonSerializerOptions { WriteIndented = true });

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = $"Assignments for Step {stepId} ({assignments.Count} total):\n{assignmentsJson}" }
            }
        };
    }

    private async Task<CallToolResponse> GetAssignmentsByEntityAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var entityIdStr = arguments?.GetValueOrDefault("entityId")?.ToString();
        if (string.IsNullOrEmpty(entityIdStr) || !Guid.TryParse(entityIdStr, out var entityId))
            throw new ArgumentException("Valid entityId (GUID) is required");

        var assignments = await _assignmentClient.GetAssignmentsByEntityIdAsync(entityId, cancellationToken);
        var assignmentsJson = JsonSerializer.Serialize(assignments, new JsonSerializerOptions { WriteIndented = true });

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = $"Assignments containing Entity {entityId} ({assignments.Count} total):\n{assignmentsJson}" }
            }
        };
    }

    private async Task<CallToolResponse> CheckAssignmentExistsAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var idStr = arguments?.GetValueOrDefault("id")?.ToString();
        if (string.IsNullOrEmpty(idStr) || !Guid.TryParse(idStr, out var id))
            throw new ArgumentException("Valid id (GUID) is required");

        var exists = await _assignmentClient.AssignmentExistsAsync(id, cancellationToken);

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = $"Assignment {id} exists: {exists}" }
            }
        };
    }

    private async Task<CallToolResponse> CreateAssignmentAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var version = arguments?.GetValueOrDefault("version")?.ToString();
        var name = arguments?.GetValueOrDefault("name")?.ToString();
        var description = arguments?.GetValueOrDefault("description")?.ToString();
        var stepIdStr = arguments?.GetValueOrDefault("stepId")?.ToString();
        var entityIdsObj = arguments?.GetValueOrDefault("entityIds");

        if (string.IsNullOrEmpty(version))
            throw new ArgumentException("Version is required");
        if (string.IsNullOrEmpty(name))
            throw new ArgumentException("Name is required");
        if (string.IsNullOrEmpty(stepIdStr) || !Guid.TryParse(stepIdStr, out var stepId))
            throw new ArgumentException("Valid stepId (GUID) is required");

        var entityIds = new List<Guid>();
        if (entityIdsObj is JsonElement jsonElement && jsonElement.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in jsonElement.EnumerateArray())
            {
                if (Guid.TryParse(item.GetString(), out var entityId))
                    entityIds.Add(entityId);
            }
        }

        if (entityIds.Count == 0)
            throw new ArgumentException("At least one valid entityId is required");

        var assignment = new AssignmentEntityDto
        {
            Version = version,
            Name = name,
            Description = description,
            StepId = stepId,
            EntityIds = entityIds
        };

        var created = await _assignmentClient.CreateAssignmentAsync(assignment, cancellationToken);
        var createdJson = JsonSerializer.Serialize(created, new JsonSerializerOptions { WriteIndented = true });

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = $"Assignment created successfully:\n{createdJson}" }
            }
        };
    }

    private async Task<CallToolResponse> UpdateAssignmentAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var idStr = arguments?.GetValueOrDefault("id")?.ToString();
        var version = arguments?.GetValueOrDefault("version")?.ToString();
        var name = arguments?.GetValueOrDefault("name")?.ToString();
        var description = arguments?.GetValueOrDefault("description")?.ToString();
        var stepIdStr = arguments?.GetValueOrDefault("stepId")?.ToString();
        var entityIdsObj = arguments?.GetValueOrDefault("entityIds");

        if (string.IsNullOrEmpty(idStr) || !Guid.TryParse(idStr, out var id))
            throw new ArgumentException("Valid id (GUID) is required");
        if (string.IsNullOrEmpty(version))
            throw new ArgumentException("Version is required");
        if (string.IsNullOrEmpty(name))
            throw new ArgumentException("Name is required");
        if (string.IsNullOrEmpty(stepIdStr) || !Guid.TryParse(stepIdStr, out var stepId))
            throw new ArgumentException("Valid stepId (GUID) is required");

        var entityIds = new List<Guid>();
        if (entityIdsObj is JsonElement jsonElement && jsonElement.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in jsonElement.EnumerateArray())
            {
                if (Guid.TryParse(item.GetString(), out var entityId))
                    entityIds.Add(entityId);
            }
        }

        if (entityIds.Count == 0)
            throw new ArgumentException("At least one valid entityId is required");

        var assignment = new AssignmentEntityDto
        {
            Id = id,
            Version = version,
            Name = name,
            Description = description,
            StepId = stepId,
            EntityIds = entityIds
        };

        var updated = await _assignmentClient.UpdateAssignmentAsync(assignment, cancellationToken);
        var updatedJson = JsonSerializer.Serialize(updated, new JsonSerializerOptions { WriteIndented = true });

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = $"Assignment updated successfully:\n{updatedJson}" }
            }
        };
    }

    private async Task<CallToolResponse> DeleteAssignmentAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var idStr = arguments?.GetValueOrDefault("id")?.ToString();
        if (string.IsNullOrEmpty(idStr) || !Guid.TryParse(idStr, out var id))
            throw new ArgumentException("Valid id (GUID) is required");

        var success = await _assignmentClient.DeleteAssignmentAsync(id, cancellationToken);

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = $"Assignment {id} deletion: {(success ? "successful" : "failed")}" }
            }
        };
    }

    /// <summary>
    /// Checks if a tool exists
    /// </summary>
    public Task<bool> ToolExistsAsync(string name, CancellationToken cancellationToken = default)
    {
        var validTools = new[] {
            "get-assignment", "list-assignments", "validate-assignment", "search-assignments",
            "get-paged-assignments", "get-assignments-by-step", "get-assignments-by-entity", "check-assignment-exists",
            "create-assignment", "update-assignment", "delete-assignment"
        };
        return Task.FromResult(validTools.Contains(name));
    }
}
