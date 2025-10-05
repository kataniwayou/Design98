using System.Text.Json;
using Shared.Entities.Enums;
using Shared.MCP.Interfaces;
using Shared.MCP.Models;

namespace MCP.Step.Services;

/// <summary>
/// Provides MCP tools for step management operations
/// </summary>
public class StepToolProvider : IMcpToolProvider
{
    private readonly IStepManagerClient _stepManagerClient;

    public StepToolProvider(IStepManagerClient stepManagerClient)
    {
        _stepManagerClient = stepManagerClient;
    }

    public Task<ListToolsResponse> ListToolsAsync(ListToolsRequest request, CancellationToken cancellationToken = default)
    {
        var tools = new List<McpTool>
        {
            new McpTool
            {
                Name = "get-step",
                Description = "Get a step by ID or composite key (version_name)",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        id = new { type = "string", description = "Step ID (GUID) or composite key (version_name)" }
                    },
                    required = new[] { "id" }
                }
            },
            new McpTool
            {
                Name = "list-steps",
                Description = "List steps with optional filtering by version, name, processor, or entry condition",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        version = new { type = "string", description = "Filter by version" },
                        name = new { type = "string", description = "Filter by name" },
                        processorId = new { type = "string", description = "Filter by processor ID" },
                        entryCondition = new { type = "string", description = "Filter by entry condition (PreviousProcessing, PreviousCompleted, PreviousFailed, PreviousCancelled, Always, Never)" }
                    }
                }
            },
            new McpTool
            {
                Name = "validate-step",
                Description = "Validate step configuration including processor and next step references",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        id = new { type = "string", description = "Step ID to validate" }
                    },
                    required = new[] { "id" }
                }
            },
            new McpTool
            {
                Name = "search-steps",
                Description = "Search steps with advanced filtering and workflow analysis",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        query = new { type = "string", description = "Search query for name or description" },
                        version = new { type = "string", description = "Filter by version" },
                        processorId = new { type = "string", description = "Filter by processor ID" },
                        entryCondition = new { type = "string", description = "Filter by entry condition" },
                        hasNextSteps = new { type = "boolean", description = "Filter by whether step has next steps" }
                    }
                }
            },
            new McpTool
            {
                Name = "get-paged-steps",
                Description = "Get steps with pagination support",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        pageNumber = new { type = "integer", description = "Page number (default: 1)" },
                        pageSize = new { type = "integer", description = "Page size (default: 10)" }
                    }
                }
            },
            new McpTool
            {
                Name = "get-steps-by-processor",
                Description = "Get all steps that use a specific processor",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        processorId = new { type = "string", description = "Processor ID to search for" }
                    },
                    required = new[] { "processorId" }
                }
            },
            new McpTool
            {
                Name = "get-steps-by-next-step",
                Description = "Get all steps that have a specific step as their next step",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        nextStepId = new { type = "string", description = "Next step ID to search for" }
                    },
                    required = new[] { "nextStepId" }
                }
            },
            new McpTool
            {
                Name = "check-step-exists",
                Description = "Check if a step exists by ID",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        id = new { type = "string", description = "Step ID to check" }
                    },
                    required = new[] { "id" }
                }
            },
            new McpTool
            {
                Name = "create-step",
                Description = "Create a new step",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        version = new { type = "string", description = "Step version" },
                        name = new { type = "string", description = "Step name" },
                        description = new { type = "string", description = "Step description" },
                        processorId = new { type = "string", description = "Processor ID that will execute this step" },
                        nextStepIds = new { type = "array", items = new { type = "string" }, description = "Array of next step IDs" },
                        entryCondition = new { type = "string", description = "Entry condition (PreviousProcessing, PreviousCompleted, PreviousFailed, PreviousCancelled, Always, Never)" }
                    },
                    required = new[] { "version", "name", "processorId", "entryCondition" }
                }
            },
            new McpTool
            {
                Name = "update-step",
                Description = "Update an existing step",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        id = new { type = "string", description = "Step ID to update" },
                        version = new { type = "string", description = "Step version" },
                        name = new { type = "string", description = "Step name" },
                        description = new { type = "string", description = "Step description" },
                        processorId = new { type = "string", description = "Processor ID that will execute this step" },
                        nextStepIds = new { type = "array", items = new { type = "string" }, description = "Array of next step IDs" },
                        entryCondition = new { type = "string", description = "Entry condition (PreviousProcessing, PreviousCompleted, PreviousFailed, PreviousCancelled, Always, Never)" }
                    },
                    required = new[] { "id", "version", "name", "processorId", "entryCondition" }
                }
            },
            new McpTool
            {
                Name = "delete-step",
                Description = "Delete a step by ID",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        id = new { type = "string", description = "Step ID to delete" }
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
                "get-step" => await GetStepAsync(request.Arguments, cancellationToken),
                "list-steps" => await ListStepsAsync(request.Arguments, cancellationToken),
                "validate-step" => await ValidateStepAsync(request.Arguments, cancellationToken),
                "search-steps" => await SearchStepsAsync(request.Arguments, cancellationToken),
                "get-paged-steps" => await GetPagedStepsAsync(request.Arguments, cancellationToken),
                "get-steps-by-processor" => await GetStepsByProcessorAsync(request.Arguments, cancellationToken),
                "get-steps-by-next-step" => await GetStepsByNextStepAsync(request.Arguments, cancellationToken),
                "check-step-exists" => await CheckStepExistsAsync(request.Arguments, cancellationToken),
                "create-step" => await CreateStepAsync(request.Arguments, cancellationToken),
                "update-step" => await UpdateStepAsync(request.Arguments, cancellationToken),
                "delete-step" => await DeleteStepAsync(request.Arguments, cancellationToken),
                _ => new CallToolResponse
                {
                    Content = new List<McpToolContent>
                    {
                        new McpToolContent { Type = "text", Text = $"Unknown tool: {request.Name}" }
                    },
                    IsError = true
                }
            };
        }
        catch (Exception ex)
        {
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = $"Error executing tool {request.Name}: {ex.Message}" }
                },
                IsError = true
            };
        }
    }

    public Task<bool> ToolExistsAsync(string name, CancellationToken cancellationToken = default)
    {
        var toolNames = new[]
        {
            "get-step", "list-steps", "validate-step", "search-steps", "get-paged-steps",
            "get-steps-by-processor", "get-steps-by-next-step", "check-step-exists",
            "create-step", "update-step", "delete-step"
        };

        return Task.FromResult(toolNames.Contains(name));
    }

    private async Task<CallToolResponse> GetStepAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var id = arguments?.GetValueOrDefault("id")?.ToString();
        if (string.IsNullOrEmpty(id))
            throw new ArgumentException("Step ID is required");

        StepEntityDto? step = null;

        // Try as GUID first
        if (Guid.TryParse(id, out var guidId))
        {
            step = await _stepManagerClient.GetStepByIdAsync(guidId, cancellationToken);
        }
        else if (id.Contains('_'))
        {
            // Try as composite key (version_name)
            var parts = id.Split('_', 2);
            if (parts.Length == 2)
            {
                step = await _stepManagerClient.GetStepByCompositeKeyAsync(parts[0], parts[1], cancellationToken);
            }
        }

        if (step == null)
        {
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = $"Step not found: {id}" }
                },
                IsError = true
            };
        }

        var stepJson = JsonSerializer.Serialize(step, new JsonSerializerOptions { WriteIndented = true });
        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = $"Step Details:\n{stepJson}" }
            }
        };
    }

    private async Task<CallToolResponse> ListStepsAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var version = arguments?.GetValueOrDefault("version")?.ToString();
        var name = arguments?.GetValueOrDefault("name")?.ToString();
        var processorIdStr = arguments?.GetValueOrDefault("processorId")?.ToString();
        var entryConditionStr = arguments?.GetValueOrDefault("entryCondition")?.ToString();

        List<StepEntityDto> steps;

        if (!string.IsNullOrEmpty(version))
        {
            steps = await _stepManagerClient.GetStepsByVersionAsync(version, cancellationToken);
        }
        else if (!string.IsNullOrEmpty(name))
        {
            steps = await _stepManagerClient.GetStepsByNameAsync(name, cancellationToken);
        }
        else if (!string.IsNullOrEmpty(processorIdStr) && Guid.TryParse(processorIdStr, out var processorId))
        {
            steps = await _stepManagerClient.GetStepsByProcessorIdAsync(processorId, cancellationToken);
        }
        else if (!string.IsNullOrEmpty(entryConditionStr) && Enum.TryParse<StepEntryCondition>(entryConditionStr, out var entryCondition))
        {
            steps = await _stepManagerClient.GetStepsByEntryConditionAsync(entryCondition, cancellationToken);
        }
        else
        {
            steps = await _stepManagerClient.GetAllStepsAsync(cancellationToken);
        }

        var stepsJson = JsonSerializer.Serialize(steps, new JsonSerializerOptions { WriteIndented = true });
        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = $"Steps ({steps.Count} found):\n{stepsJson}" }
            }
        };
    }

    private async Task<CallToolResponse> ValidateStepAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var idStr = arguments?.GetValueOrDefault("id")?.ToString();
        if (string.IsNullOrEmpty(idStr) || !Guid.TryParse(idStr, out var id))
            throw new ArgumentException("Valid step ID is required");

        var validation = await _stepManagerClient.ValidateStepAsync(id, cancellationToken);
        var validationJson = JsonSerializer.Serialize(validation, new JsonSerializerOptions { WriteIndented = true });

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = $"Step Validation Result:\n{validationJson}" }
            }
        };
    }

    private async Task<CallToolResponse> SearchStepsAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var query = arguments?.GetValueOrDefault("query")?.ToString();
        var version = arguments?.GetValueOrDefault("version")?.ToString();
        var processorIdStr = arguments?.GetValueOrDefault("processorId")?.ToString();
        var entryConditionStr = arguments?.GetValueOrDefault("entryCondition")?.ToString();
        var hasNextStepsStr = arguments?.GetValueOrDefault("hasNextSteps")?.ToString();

        var allSteps = await _stepManagerClient.GetAllStepsAsync(cancellationToken);
        var filteredSteps = allSteps.AsEnumerable();

        if (!string.IsNullOrEmpty(query))
        {
            filteredSteps = filteredSteps.Where(s =>
                s.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (s.Description?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        if (!string.IsNullOrEmpty(version))
        {
            filteredSteps = filteredSteps.Where(s => s.Version.Equals(version, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrEmpty(processorIdStr) && Guid.TryParse(processorIdStr, out var processorId))
        {
            filteredSteps = filteredSteps.Where(s => s.ProcessorId == processorId);
        }

        if (!string.IsNullOrEmpty(entryConditionStr) && Enum.TryParse<StepEntryCondition>(entryConditionStr, out var entryCondition))
        {
            filteredSteps = filteredSteps.Where(s => s.EntryCondition == entryCondition);
        }

        if (!string.IsNullOrEmpty(hasNextStepsStr) && bool.TryParse(hasNextStepsStr, out var hasNextSteps))
        {
            filteredSteps = filteredSteps.Where(s => s.NextStepIds.Any() == hasNextSteps);
        }

        var results = filteredSteps.ToList();
        var resultsJson = JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true });

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = $"Search Results ({results.Count} found):\n{resultsJson}" }
            }
        };
    }

    private async Task<CallToolResponse> GetPagedStepsAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var pageNumberStr = arguments?.GetValueOrDefault("pageNumber")?.ToString();
        var pageSizeStr = arguments?.GetValueOrDefault("pageSize")?.ToString();

        var pageNumber = int.TryParse(pageNumberStr, out var pn) ? pn : 1;
        var pageSize = int.TryParse(pageSizeStr, out var ps) ? ps : 10;

        var pagedResult = await _stepManagerClient.GetPagedStepsAsync(pageNumber, pageSize, cancellationToken);
        var resultJson = JsonSerializer.Serialize(pagedResult, new JsonSerializerOptions { WriteIndented = true });

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = $"Paged Steps Result:\n{resultJson}" }
            }
        };
    }

    private async Task<CallToolResponse> GetStepsByProcessorAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var processorIdStr = arguments?.GetValueOrDefault("processorId")?.ToString();
        if (string.IsNullOrEmpty(processorIdStr) || !Guid.TryParse(processorIdStr, out var processorId))
            throw new ArgumentException("Valid processor ID is required");

        var steps = await _stepManagerClient.GetStepsByProcessorIdAsync(processorId, cancellationToken);
        var stepsJson = JsonSerializer.Serialize(steps, new JsonSerializerOptions { WriteIndented = true });

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = $"Steps using Processor {processorId} ({steps.Count} found):\n{stepsJson}" }
            }
        };
    }

    private async Task<CallToolResponse> GetStepsByNextStepAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var nextStepIdStr = arguments?.GetValueOrDefault("nextStepId")?.ToString();
        if (string.IsNullOrEmpty(nextStepIdStr) || !Guid.TryParse(nextStepIdStr, out var nextStepId))
            throw new ArgumentException("Valid next step ID is required");

        var steps = await _stepManagerClient.GetStepsByNextStepIdAsync(nextStepId, cancellationToken);
        var stepsJson = JsonSerializer.Serialize(steps, new JsonSerializerOptions { WriteIndented = true });

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = $"Steps with Next Step {nextStepId} ({steps.Count} found):\n{stepsJson}" }
            }
        };
    }

    private async Task<CallToolResponse> CheckStepExistsAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var idStr = arguments?.GetValueOrDefault("id")?.ToString();
        if (string.IsNullOrEmpty(idStr) || !Guid.TryParse(idStr, out var id))
            throw new ArgumentException("Valid step ID is required");

        var exists = await _stepManagerClient.StepExistsAsync(id, cancellationToken);

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = $"Step {id} exists: {exists}" }
            }
        };
    }

    private async Task<CallToolResponse> CreateStepAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var version = arguments?.GetValueOrDefault("version")?.ToString();
        var name = arguments?.GetValueOrDefault("name")?.ToString();
        var description = arguments?.GetValueOrDefault("description")?.ToString();
        var processorIdStr = arguments?.GetValueOrDefault("processorId")?.ToString();
        var entryConditionStr = arguments?.GetValueOrDefault("entryCondition")?.ToString();

        if (string.IsNullOrEmpty(version))
            throw new ArgumentException("Version is required");
        if (string.IsNullOrEmpty(name))
            throw new ArgumentException("Name is required");
        if (string.IsNullOrEmpty(processorIdStr) || !Guid.TryParse(processorIdStr, out var processorId))
            throw new ArgumentException("Valid processor ID is required");
        if (string.IsNullOrEmpty(entryConditionStr) || !Enum.TryParse<StepEntryCondition>(entryConditionStr, out var entryCondition))
            throw new ArgumentException("Valid entry condition is required");

        var nextStepIds = new List<Guid>();
        if (arguments?.GetValueOrDefault("nextStepIds") is JsonElement nextStepIdsElement && nextStepIdsElement.ValueKind == JsonValueKind.Array)
        {
            foreach (var element in nextStepIdsElement.EnumerateArray())
            {
                if (Guid.TryParse(element.GetString(), out var nextStepId))
                {
                    nextStepIds.Add(nextStepId);
                }
            }
        }

        var step = new StepEntityDto
        {
            Version = version,
            Name = name,
            Description = description,
            ProcessorId = processorId,
            NextStepIds = nextStepIds,
            EntryCondition = entryCondition
        };

        var created = await _stepManagerClient.CreateStepAsync(step, cancellationToken);
        var createdJson = JsonSerializer.Serialize(created, new JsonSerializerOptions { WriteIndented = true });

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = $"Step created successfully:\n{createdJson}" }
            }
        };
    }

    private async Task<CallToolResponse> UpdateStepAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var idStr = arguments?.GetValueOrDefault("id")?.ToString();
        var version = arguments?.GetValueOrDefault("version")?.ToString();
        var name = arguments?.GetValueOrDefault("name")?.ToString();
        var description = arguments?.GetValueOrDefault("description")?.ToString();
        var processorIdStr = arguments?.GetValueOrDefault("processorId")?.ToString();
        var entryConditionStr = arguments?.GetValueOrDefault("entryCondition")?.ToString();

        if (string.IsNullOrEmpty(idStr) || !Guid.TryParse(idStr, out var id))
            throw new ArgumentException("Valid step ID is required");
        if (string.IsNullOrEmpty(version))
            throw new ArgumentException("Version is required");
        if (string.IsNullOrEmpty(name))
            throw new ArgumentException("Name is required");
        if (string.IsNullOrEmpty(processorIdStr) || !Guid.TryParse(processorIdStr, out var processorId))
            throw new ArgumentException("Valid processor ID is required");
        if (string.IsNullOrEmpty(entryConditionStr) || !Enum.TryParse<StepEntryCondition>(entryConditionStr, out var entryCondition))
            throw new ArgumentException("Valid entry condition is required");

        var nextStepIds = new List<Guid>();
        if (arguments?.GetValueOrDefault("nextStepIds") is JsonElement nextStepIdsElement && nextStepIdsElement.ValueKind == JsonValueKind.Array)
        {
            foreach (var element in nextStepIdsElement.EnumerateArray())
            {
                if (Guid.TryParse(element.GetString(), out var nextStepId))
                {
                    nextStepIds.Add(nextStepId);
                }
            }
        }

        var step = new StepEntityDto
        {
            Id = id,
            Version = version,
            Name = name,
            Description = description,
            ProcessorId = processorId,
            NextStepIds = nextStepIds,
            EntryCondition = entryCondition
        };

        var updated = await _stepManagerClient.UpdateStepAsync(id, step, cancellationToken);
        var updatedJson = JsonSerializer.Serialize(updated, new JsonSerializerOptions { WriteIndented = true });

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = $"Step updated successfully:\n{updatedJson}" }
            }
        };
    }

    private async Task<CallToolResponse> DeleteStepAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var idStr = arguments?.GetValueOrDefault("id")?.ToString();
        if (string.IsNullOrEmpty(idStr) || !Guid.TryParse(idStr, out var id))
            throw new ArgumentException("Valid step ID is required");

        var success = await _stepManagerClient.DeleteStepAsync(id, cancellationToken);

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = success ? $"Step {id} deleted successfully" : $"Failed to delete step {id}" }
            }
        };
    }
}
