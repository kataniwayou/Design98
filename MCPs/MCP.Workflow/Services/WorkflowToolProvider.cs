using Microsoft.Extensions.Logging;
using Shared.MCP.Interfaces;
using Shared.MCP.Models;
using System.Text.Json;

namespace MCP.Workflow.Services;

/// <summary>
/// Tool provider for Workflow MCP operations
/// </summary>
public class WorkflowToolProvider : IMcpToolProvider
{
    private readonly IWorkflowManagerClient _workflowClient;
    private readonly ILogger<WorkflowToolProvider> _logger;

    public WorkflowToolProvider(IWorkflowManagerClient workflowClient, ILogger<WorkflowToolProvider> logger)
    {
        _workflowClient = workflowClient;
        _logger = logger;
    }

    public Task<ListToolsResponse> ListToolsAsync(ListToolsRequest request, CancellationToken cancellationToken = default)
    {
        var tools = new List<McpTool>
        {
            new McpTool
            {
                Name = "get-workflow",
                Description = "Get a workflow by ID or composite key (version_name)",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        id = new { type = "string", description = "Workflow ID (GUID)" },
                        version = new { type = "string", description = "Workflow version (for composite key)" },
                        name = new { type = "string", description = "Workflow name (for composite key)" }
                    },
                    oneOf = new[]
                    {
                        new { required = new[] { "id" } },
                        new { required = new[] { "version", "name" } }
                    }
                }
            },
            new McpTool
            {
                Name = "list-workflows",
                Description = "List workflows with optional filtering",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        version = new { type = "string", description = "Filter by version" },
                        name = new { type = "string", description = "Filter by name" },
                        stepId = new { type = "string", description = "Filter by step ID (GUID)" }
                    }
                }
            },
            new McpTool
            {
                Name = "validate-workflow",
                Description = "Validate workflow configuration and step references",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        id = new { type = "string", description = "Workflow ID to validate" },
                        version = new { type = "string", description = "Workflow version (for composite key)" },
                        name = new { type = "string", description = "Workflow name (for composite key)" }
                    },
                    oneOf = new[]
                    {
                        new { required = new[] { "id" } },
                        new { required = new[] { "version", "name" } }
                    }
                }
            },
            new McpTool
            {
                Name = "search-workflows",
                Description = "Search workflows with advanced filtering",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        query = new { type = "string", description = "Search query for name or description" },
                        version = new { type = "string", description = "Filter by version" },
                        name = new { type = "string", description = "Filter by name" }
                    }
                }
            },
            new McpTool
            {
                Name = "get-paged-workflows",
                Description = "Get workflows with pagination",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        page = new { type = "integer", description = "Page number (1-based)", minimum = 1 },
                        pageSize = new { type = "integer", description = "Number of items per page", minimum = 1, maximum = 100 }
                    },
                    required = new[] { "page", "pageSize" }
                }
            },
            new McpTool
            {
                Name = "get-workflows-by-step",
                Description = "Get workflows that contain a specific step",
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
                Name = "get-workflows-by-steps",
                Description = "Get workflows that contain any of the specified steps",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        stepIds = new { type = "array", items = new { type = "string" }, description = "Array of step IDs (GUIDs)" }
                    },
                    required = new[] { "stepIds" }
                }
            },
            new McpTool
            {
                Name = "check-workflow-exists",
                Description = "Check if a workflow exists by ID",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        id = new { type = "string", description = "Workflow ID (GUID)" }
                    },
                    required = new[] { "id" }
                }
            },
            new McpTool
            {
                Name = "create-workflow",
                Description = "Create a new workflow",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        version = new { type = "string", description = "Workflow version" },
                        name = new { type = "string", description = "Workflow name" },
                        description = new { type = "string", description = "Workflow description" },
                        stepIds = new { type = "array", items = new { type = "string" }, description = "Array of step IDs (GUIDs)" },
                        createdBy = new { type = "string", description = "User creating the workflow" }
                    },
                    required = new[] { "version", "name", "stepIds" }
                }
            },
            new McpTool
            {
                Name = "update-workflow",
                Description = "Update an existing workflow",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        id = new { type = "string", description = "Workflow ID (GUID)" },
                        version = new { type = "string", description = "Workflow version" },
                        name = new { type = "string", description = "Workflow name" },
                        description = new { type = "string", description = "Workflow description" },
                        stepIds = new { type = "array", items = new { type = "string" }, description = "Array of step IDs (GUIDs)" },
                        updatedBy = new { type = "string", description = "User updating the workflow" }
                    },
                    required = new[] { "id", "version", "name", "stepIds" }
                }
            },
            new McpTool
            {
                Name = "delete-workflow",
                Description = "Delete a workflow by ID",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        id = new { type = "string", description = "Workflow ID (GUID)" }
                    },
                    required = new[] { "id" }
                }
            }
        };

        return Task.FromResult(new ListToolsResponse { Tools = tools });
    }

    public async Task<CallToolResponse> CallToolAsync(CallToolRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            return request.Name switch
            {
                "get-workflow" => await GetWorkflowAsync(request.Arguments, cancellationToken),
                "list-workflows" => await ListWorkflowsAsync(request.Arguments, cancellationToken),
                "validate-workflow" => await ValidateWorkflowAsync(request.Arguments, cancellationToken),
                "search-workflows" => await SearchWorkflowsAsync(request.Arguments, cancellationToken),
                "get-paged-workflows" => await GetPagedWorkflowsAsync(request.Arguments, cancellationToken),
                "get-workflows-by-step" => await GetWorkflowsByStepAsync(request.Arguments, cancellationToken),
                "get-workflows-by-steps" => await GetWorkflowsByStepsAsync(request.Arguments, cancellationToken),
                "check-workflow-exists" => await CheckWorkflowExistsAsync(request.Arguments, cancellationToken),
                "create-workflow" => await CreateWorkflowAsync(request.Arguments, cancellationToken),
                "update-workflow" => await UpdateWorkflowAsync(request.Arguments, cancellationToken),
                "delete-workflow" => await DeleteWorkflowAsync(request.Arguments, cancellationToken),
                _ => throw new InvalidOperationException($"Unknown tool: {request.Name}")
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing tool {ToolName}", request.Name);
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent
                    {
                        Type = "text",
                        Text = $"Error: {ex.Message}"
                    }
                }
            };
        }
    }

    public Task<bool> ToolExistsAsync(string name, CancellationToken cancellationToken = default)
    {
        var toolNames = new[]
        {
            "get-workflow", "list-workflows", "validate-workflow", "search-workflows",
            "get-paged-workflows", "get-workflows-by-step", "get-workflows-by-steps",
            "check-workflow-exists", "create-workflow", "update-workflow", "delete-workflow"
        };
        return Task.FromResult(toolNames.Contains(name));
    }

    private async Task<CallToolResponse> GetWorkflowAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var id = arguments?.GetValueOrDefault("id")?.ToString();
        var version = arguments?.GetValueOrDefault("version")?.ToString();
        var name = arguments?.GetValueOrDefault("name")?.ToString();

        WorkflowEntityDto? workflow = null;

        if (!string.IsNullOrEmpty(id) && Guid.TryParse(id, out var workflowId))
        {
            workflow = await _workflowClient.GetWorkflowByIdAsync(workflowId, cancellationToken);
        }
        else if (!string.IsNullOrEmpty(version) && !string.IsNullOrEmpty(name))
        {
            workflow = await _workflowClient.GetWorkflowByCompositeKeyAsync(version, name, cancellationToken);
        }
        else
        {
            throw new ArgumentException("Either 'id' or both 'version' and 'name' must be provided");
        }

        if (workflow == null)
        {
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = "Workflow not found" }
                }
            };
        }

        var result = JsonSerializer.Serialize(workflow, new JsonSerializerOptions { WriteIndented = true });
        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = result }
            }
        };
    }

    private async Task<CallToolResponse> ListWorkflowsAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var version = arguments?.GetValueOrDefault("version")?.ToString();
        var name = arguments?.GetValueOrDefault("name")?.ToString();
        var stepIdStr = arguments?.GetValueOrDefault("stepId")?.ToString();

        List<WorkflowEntityDto> workflows;

        if (!string.IsNullOrEmpty(stepIdStr) && Guid.TryParse(stepIdStr, out var stepId))
        {
            workflows = await _workflowClient.GetWorkflowsByStepIdAsync(stepId, cancellationToken);
        }
        else if (!string.IsNullOrEmpty(version))
        {
            workflows = await _workflowClient.GetWorkflowsByVersionAsync(version, cancellationToken);
        }
        else if (!string.IsNullOrEmpty(name))
        {
            workflows = await _workflowClient.GetWorkflowsByNameAsync(name, cancellationToken);
        }
        else
        {
            workflows = await _workflowClient.GetAllWorkflowsAsync(cancellationToken);
        }

        var result = JsonSerializer.Serialize(workflows, new JsonSerializerOptions { WriteIndented = true });
        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = result }
            }
        };
    }

    private async Task<CallToolResponse> ValidateWorkflowAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var id = arguments?.GetValueOrDefault("id")?.ToString();
        var version = arguments?.GetValueOrDefault("version")?.ToString();
        var name = arguments?.GetValueOrDefault("name")?.ToString();

        WorkflowEntityDto? workflow = null;

        if (!string.IsNullOrEmpty(id) && Guid.TryParse(id, out var workflowId))
        {
            workflow = await _workflowClient.GetWorkflowByIdAsync(workflowId, cancellationToken);
        }
        else if (!string.IsNullOrEmpty(version) && !string.IsNullOrEmpty(name))
        {
            workflow = await _workflowClient.GetWorkflowByCompositeKeyAsync(version, name, cancellationToken);
        }
        else
        {
            throw new ArgumentException("Either 'id' or both 'version' and 'name' must be provided");
        }

        if (workflow == null)
        {
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = "Workflow not found" }
                }
            };
        }

        var validation = new
        {
            IsValid = true,
            WorkflowId = workflow.Id,
            CompositeKey = workflow.CompositeKey,
            StepCount = workflow.StepIds.Count,
            HasSteps = workflow.StepIds.Count > 0,
            StepIds = workflow.StepIds,
            ValidationChecks = new
            {
                HasValidId = workflow.Id != Guid.Empty,
                HasVersion = !string.IsNullOrEmpty(workflow.Version),
                HasName = !string.IsNullOrEmpty(workflow.Name),
                HasSteps = workflow.StepIds.Count > 0,
                NoEmptyStepIds = workflow.StepIds.All(id => id != Guid.Empty)
            }
        };

        var result = JsonSerializer.Serialize(validation, new JsonSerializerOptions { WriteIndented = true });
        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = result }
            }
        };
    }

    private async Task<CallToolResponse> SearchWorkflowsAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var query = arguments?.GetValueOrDefault("query")?.ToString();
        var version = arguments?.GetValueOrDefault("version")?.ToString();
        var name = arguments?.GetValueOrDefault("name")?.ToString();

        var workflows = await _workflowClient.SearchWorkflowsAsync(query, version, name, cancellationToken);

        var result = JsonSerializer.Serialize(workflows, new JsonSerializerOptions { WriteIndented = true });
        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = result }
            }
        };
    }

    private async Task<CallToolResponse> GetPagedWorkflowsAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var pageStr = arguments?.GetValueOrDefault("page")?.ToString();
        var pageSizeStr = arguments?.GetValueOrDefault("pageSize")?.ToString();

        if (!int.TryParse(pageStr, out var page) || page < 1)
            throw new ArgumentException("Page must be a positive integer");

        if (!int.TryParse(pageSizeStr, out var pageSize) || pageSize < 1 || pageSize > 100)
            throw new ArgumentException("PageSize must be between 1 and 100");

        var (workflows, totalCount) = await _workflowClient.GetPagedWorkflowsAsync(page, pageSize, cancellationToken);

        var result = new
        {
            Workflows = workflows,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
        };

        var json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = json }
            }
        };
    }

    private async Task<CallToolResponse> GetWorkflowsByStepAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var stepIdStr = arguments?.GetValueOrDefault("stepId")?.ToString();

        if (string.IsNullOrEmpty(stepIdStr) || !Guid.TryParse(stepIdStr, out var stepId))
            throw new ArgumentException("Valid stepId (GUID) is required");

        var workflows = await _workflowClient.GetWorkflowsByStepIdAsync(stepId, cancellationToken);

        var result = JsonSerializer.Serialize(workflows, new JsonSerializerOptions { WriteIndented = true });
        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = result }
            }
        };
    }

    private async Task<CallToolResponse> GetWorkflowsByStepsAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var stepIdsObj = arguments?.GetValueOrDefault("stepIds");

        if (stepIdsObj is not JsonElement stepIdsElement || stepIdsElement.ValueKind != JsonValueKind.Array)
            throw new ArgumentException("stepIds must be an array of GUIDs");

        var stepIds = new List<Guid>();
        foreach (var element in stepIdsElement.EnumerateArray())
        {
            if (element.ValueKind == JsonValueKind.String && Guid.TryParse(element.GetString(), out var stepId))
            {
                stepIds.Add(stepId);
            }
        }

        if (stepIds.Count == 0)
            throw new ArgumentException("At least one valid stepId (GUID) is required");

        var workflows = await _workflowClient.GetWorkflowsByStepIdsAsync(stepIds, cancellationToken);

        var result = JsonSerializer.Serialize(workflows, new JsonSerializerOptions { WriteIndented = true });
        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = result }
            }
        };
    }

    private async Task<CallToolResponse> CheckWorkflowExistsAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var idStr = arguments?.GetValueOrDefault("id")?.ToString();

        if (string.IsNullOrEmpty(idStr) || !Guid.TryParse(idStr, out var id))
            throw new ArgumentException("Valid id (GUID) is required");

        var exists = await _workflowClient.WorkflowExistsAsync(id, cancellationToken);

        var result = new { Exists = exists, Id = id };
        var json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = json }
            }
        };
    }

    private async Task<CallToolResponse> CreateWorkflowAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var version = arguments?.GetValueOrDefault("version")?.ToString();
        var name = arguments?.GetValueOrDefault("name")?.ToString();
        var description = arguments?.GetValueOrDefault("description")?.ToString() ?? "";
        var createdBy = arguments?.GetValueOrDefault("createdBy")?.ToString() ?? "";
        var stepIdsObj = arguments?.GetValueOrDefault("stepIds");

        if (string.IsNullOrEmpty(version))
            throw new ArgumentException("Version is required");
        if (string.IsNullOrEmpty(name))
            throw new ArgumentException("Name is required");

        if (stepIdsObj is not JsonElement stepIdsElement || stepIdsElement.ValueKind != JsonValueKind.Array)
            throw new ArgumentException("stepIds must be an array of GUIDs");

        var stepIds = new List<Guid>();
        foreach (var element in stepIdsElement.EnumerateArray())
        {
            if (element.ValueKind == JsonValueKind.String && Guid.TryParse(element.GetString(), out var stepId))
            {
                stepIds.Add(stepId);
            }
        }

        if (stepIds.Count == 0)
            throw new ArgumentException("At least one valid stepId (GUID) is required");

        var workflow = new WorkflowEntityDto
        {
            Version = version,
            Name = name,
            Description = description,
            StepIds = stepIds,
            CreatedBy = createdBy
        };

        var created = await _workflowClient.CreateWorkflowAsync(workflow, cancellationToken);

        var result = JsonSerializer.Serialize(created, new JsonSerializerOptions { WriteIndented = true });
        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = result }
            }
        };
    }

    private async Task<CallToolResponse> UpdateWorkflowAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var idStr = arguments?.GetValueOrDefault("id")?.ToString();
        var version = arguments?.GetValueOrDefault("version")?.ToString();
        var name = arguments?.GetValueOrDefault("name")?.ToString();
        var description = arguments?.GetValueOrDefault("description")?.ToString() ?? "";
        var updatedBy = arguments?.GetValueOrDefault("updatedBy")?.ToString() ?? "";
        var stepIdsObj = arguments?.GetValueOrDefault("stepIds");

        if (string.IsNullOrEmpty(idStr) || !Guid.TryParse(idStr, out var id))
            throw new ArgumentException("Valid id (GUID) is required");
        if (string.IsNullOrEmpty(version))
            throw new ArgumentException("Version is required");
        if (string.IsNullOrEmpty(name))
            throw new ArgumentException("Name is required");

        if (stepIdsObj is not JsonElement stepIdsElement || stepIdsElement.ValueKind != JsonValueKind.Array)
            throw new ArgumentException("stepIds must be an array of GUIDs");

        var stepIds = new List<Guid>();
        foreach (var element in stepIdsElement.EnumerateArray())
        {
            if (element.ValueKind == JsonValueKind.String && Guid.TryParse(element.GetString(), out var stepId))
            {
                stepIds.Add(stepId);
            }
        }

        if (stepIds.Count == 0)
            throw new ArgumentException("At least one valid stepId (GUID) is required");

        var workflow = new WorkflowEntityDto
        {
            Id = id,
            Version = version,
            Name = name,
            Description = description,
            StepIds = stepIds,
            UpdatedBy = updatedBy
        };

        var updated = await _workflowClient.UpdateWorkflowAsync(id, workflow, cancellationToken);

        var result = JsonSerializer.Serialize(updated, new JsonSerializerOptions { WriteIndented = true });
        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = result }
            }
        };
    }

    private async Task<CallToolResponse> DeleteWorkflowAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var idStr = arguments?.GetValueOrDefault("id")?.ToString();

        if (string.IsNullOrEmpty(idStr) || !Guid.TryParse(idStr, out var id))
            throw new ArgumentException("Valid id (GUID) is required");

        await _workflowClient.DeleteWorkflowAsync(id, cancellationToken);

        var result = new { Success = true, Message = "Workflow deleted successfully", Id = id };
        var json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = json }
            }
        };
    }
}
