using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Shared.Entities;
using Shared.MCP.Interfaces;
using Shared.MCP.Models;

namespace MCP.OrchestratedFlow.Services;

/// <summary>
/// Tool provider for OrchestratedFlow MCP operations
/// </summary>
public class OrchestratedFlowToolProvider : IMcpToolProvider
{
    private readonly IOrchestratedFlowManagerClient _managerClient;
    private readonly ILogger<OrchestratedFlowToolProvider> _logger;

    public OrchestratedFlowToolProvider(
        IOrchestratedFlowManagerClient managerClient,
        ILogger<OrchestratedFlowToolProvider> logger)
    {
        _managerClient = managerClient;
        _logger = logger;
    }

    public Task<ListToolsResponse> ListToolsAsync(ListToolsRequest request, CancellationToken cancellationToken = default)
    {
        var tools = new List<McpTool>
        {
            new McpTool
            {
                Name = "get-orchestrated-flow",
                Description = "Get orchestrated flow by ID or composite key (version_name)",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        id = new { type = "string", description = "Orchestrated flow ID" },
                        version = new { type = "string", description = "Version for composite key lookup" },
                        name = new { type = "string", description = "Name for composite key lookup" }
                    }
                }
            },
            new McpTool
            {
                Name = "list-orchestrated-flows",
                Description = "List orchestrated flows with optional filtering",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        workflowId = new { type = "string", description = "Filter by workflow ID" },
                        assignmentIds = new { type = "array", items = new { type = "string" }, description = "Filter by assignment IDs" },
                        version = new { type = "string", description = "Filter by version" },
                        name = new { type = "string", description = "Filter by name" }
                    }
                }
            },
            new McpTool
            {
                Name = "validate-orchestrated-flow",
                Description = "Validate orchestrated flow data",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        orchestratedFlow = new { type = "object", description = "Orchestrated flow data to validate" }
                    },
                    required = new[] { "orchestratedFlow" }
                }
            },
            new McpTool
            {
                Name = "search-orchestrated-flows",
                Description = "Search orchestrated flows with advanced filtering",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        query = new { type = "string", description = "Search query" },
                        workflowId = new { type = "string", description = "Filter by workflow ID" },
                        isScheduleEnabled = new { type = "boolean", description = "Filter by schedule enabled status" },
                        isOneTimeExecution = new { type = "boolean", description = "Filter by one-time execution status" }
                    }
                }
            },
            new McpTool
            {
                Name = "get-paged-orchestrated-flows",
                Description = "Get paginated orchestrated flows",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        page = new { type = "integer", description = "Page number (1-based)" },
                        pageSize = new { type = "integer", description = "Number of items per page" }
                    },
                    required = new[] { "page", "pageSize" }
                }
            },
            new McpTool
            {
                Name = "get-orchestrated-flows-by-workflow",
                Description = "Get orchestrated flows by workflow ID",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        workflowId = new { type = "string", description = "Workflow ID" }
                    },
                    required = new[] { "workflowId" }
                }
            },
            new McpTool
            {
                Name = "get-orchestrated-flows-by-assignments",
                Description = "Get orchestrated flows by assignment IDs",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        assignmentIds = new { type = "array", items = new { type = "string" }, description = "Assignment IDs" }
                    },
                    required = new[] { "assignmentIds" }
                }
            },
            new McpTool
            {
                Name = "check-orchestrated-flow-exists",
                Description = "Check if orchestrated flow exists",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        id = new { type = "string", description = "Orchestrated flow ID" }
                    },
                    required = new[] { "id" }
                }
            },
            new McpTool
            {
                Name = "create-orchestrated-flow",
                Description = "Create new orchestrated flow",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        version = new { type = "string", description = "Version" },
                        name = new { type = "string", description = "Name" },
                        description = new { type = "string", description = "Description" },
                        workflowId = new { type = "string", description = "Workflow ID" },
                        assignmentIds = new { type = "array", items = new { type = "string" }, description = "Assignment IDs" },
                        cronExpression = new { type = "string", description = "Cron expression for scheduling" },
                        isScheduleEnabled = new { type = "boolean", description = "Enable scheduling" },
                        isOneTimeExecution = new { type = "boolean", description = "One-time execution flag" },
                        createdBy = new { type = "string", description = "Creator" }
                    },
                    required = new[] { "version", "name", "workflowId", "createdBy" }
                }
            },
            new McpTool
            {
                Name = "update-orchestrated-flow",
                Description = "Update existing orchestrated flow",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        id = new { type = "string", description = "Orchestrated flow ID" },
                        version = new { type = "string", description = "Version" },
                        name = new { type = "string", description = "Name" },
                        description = new { type = "string", description = "Description" },
                        workflowId = new { type = "string", description = "Workflow ID" },
                        assignmentIds = new { type = "array", items = new { type = "string" }, description = "Assignment IDs" },
                        cronExpression = new { type = "string", description = "Cron expression for scheduling" },
                        isScheduleEnabled = new { type = "boolean", description = "Enable scheduling" },
                        isOneTimeExecution = new { type = "boolean", description = "One-time execution flag" },
                        updatedBy = new { type = "string", description = "Updater" }
                    },
                    required = new[] { "id", "updatedBy" }
                }
            },
            new McpTool
            {
                Name = "delete-orchestrated-flow",
                Description = "Delete orchestrated flow",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        id = new { type = "string", description = "Orchestrated flow ID" }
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
                "get-orchestrated-flow" => await GetOrchestratedFlowAsync(request.Arguments, cancellationToken),
                "list-orchestrated-flows" => await ListOrchestratedFlowsAsync(request.Arguments, cancellationToken),
                "validate-orchestrated-flow" => await ValidateOrchestratedFlowAsync(request.Arguments, cancellationToken),
                "search-orchestrated-flows" => await SearchOrchestratedFlowsAsync(request.Arguments, cancellationToken),
                "get-paged-orchestrated-flows" => await GetPagedOrchestratedFlowsAsync(request.Arguments, cancellationToken),
                "get-orchestrated-flows-by-workflow" => await GetOrchestratedFlowsByWorkflowAsync(request.Arguments, cancellationToken),
                "get-orchestrated-flows-by-assignments" => await GetOrchestratedFlowsByAssignmentsAsync(request.Arguments, cancellationToken),
                "check-orchestrated-flow-exists" => await CheckOrchestratedFlowExistsAsync(request.Arguments, cancellationToken),
                "create-orchestrated-flow" => await CreateOrchestratedFlowAsync(request.Arguments, cancellationToken),
                "update-orchestrated-flow" => await UpdateOrchestratedFlowAsync(request.Arguments, cancellationToken),
                "delete-orchestrated-flow" => await DeleteOrchestratedFlowAsync(request.Arguments, cancellationToken),
                _ => new CallToolResponse
                {
                    Content = new List<McpToolContent>
                    {
                        new McpToolContent
                        {
                            Type = "text",
                            Text = $"Unknown tool: {request.Name}"
                        }
                    }
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling tool: {ToolName}", request.Name);
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent
                    {
                        Type = "text",
                        Text = $"Error executing tool {request.Name}: {ex.Message}"
                    }
                }
            };
        }
    }

    public Task<bool> ToolExistsAsync(string name, CancellationToken cancellationToken = default)
    {
        var validTools = new[] {
            "get-orchestrated-flow", "list-orchestrated-flows", "validate-orchestrated-flow", "search-orchestrated-flows",
            "get-paged-orchestrated-flows", "get-orchestrated-flows-by-workflow", "get-orchestrated-flows-by-assignments",
            "check-orchestrated-flow-exists", "create-orchestrated-flow", "update-orchestrated-flow", "delete-orchestrated-flow"
        };
        return Task.FromResult(validTools.Contains(name));
    }

    private async Task<CallToolResponse> GetOrchestratedFlowAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var id = arguments?.GetValueOrDefault("id")?.ToString();
        var version = arguments?.GetValueOrDefault("version")?.ToString();
        var name = arguments?.GetValueOrDefault("name")?.ToString();

        if (string.IsNullOrEmpty(id) && (string.IsNullOrEmpty(version) || string.IsNullOrEmpty(name)))
            throw new ArgumentException("Either 'id' or both 'version' and 'name' must be provided");

        OrchestratedFlowEntity? orchestratedFlow = null;

        if (!string.IsNullOrEmpty(id) && Guid.TryParse(id, out var guidId))
        {
            orchestratedFlow = await _managerClient.GetByIdAsync(guidId);
        }
        else if (!string.IsNullOrEmpty(version) && !string.IsNullOrEmpty(name))
        {
            orchestratedFlow = await _managerClient.GetByCompositeKeyAsync(version, name);
        }

        if (orchestratedFlow == null)
        {
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = "OrchestratedFlow not found" }
                }
            };
        }

        var json = JsonConvert.SerializeObject(orchestratedFlow, Formatting.Indented);
        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = $"OrchestratedFlow Details:\n{json}" }
            }
        };
    }

    private async Task<CallToolResponse> ListOrchestratedFlowsAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var workflowId = arguments?.GetValueOrDefault("workflowId")?.ToString();
        var assignmentIdsJson = arguments?.GetValueOrDefault("assignmentIds")?.ToString();
        var version = arguments?.GetValueOrDefault("version")?.ToString();
        var name = arguments?.GetValueOrDefault("name")?.ToString();

        List<OrchestratedFlowEntity> orchestratedFlows;

        if (!string.IsNullOrEmpty(workflowId) && Guid.TryParse(workflowId, out var workflowGuid))
        {
            orchestratedFlows = await _managerClient.GetByWorkflowIdAsync(workflowGuid);
        }
        else if (!string.IsNullOrEmpty(assignmentIdsJson))
        {
            var assignmentIds = JsonConvert.DeserializeObject<List<string>>(assignmentIdsJson)?
                .Where(id => Guid.TryParse(id, out _))
                .Select(id => Guid.Parse(id))
                .ToList() ?? new List<Guid>();
            orchestratedFlows = await _managerClient.GetByAssignmentIdsAsync(assignmentIds);
        }
        else
        {
            orchestratedFlows = await _managerClient.GetAllAsync();
        }

        // Apply filters
        if (!string.IsNullOrEmpty(version))
        {
            orchestratedFlows = orchestratedFlows.Where(of => of.Version.Contains(version, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        if (!string.IsNullOrEmpty(name))
        {
            orchestratedFlows = orchestratedFlows.Where(of => of.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        var json = JsonConvert.SerializeObject(orchestratedFlows, Formatting.Indented);
        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = $"Found {orchestratedFlows.Count} orchestrated flows:\n{json}" }
            }
        };
    }

    private async Task<CallToolResponse> ValidateOrchestratedFlowAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var orchestratedFlowJson = arguments?.GetValueOrDefault("orchestratedFlow")?.ToString();

        if (string.IsNullOrEmpty(orchestratedFlowJson))
        {
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = "orchestratedFlow parameter is required" }
                }
            };
        }

        try
        {
            var orchestratedFlow = JsonConvert.DeserializeObject<OrchestratedFlowEntity>(orchestratedFlowJson);
            var isValid = await _managerClient.ValidateAsync(orchestratedFlow!);

            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = $"Validation result: {(isValid ? "Valid" : "Invalid")}" }
                }
            };
        }
        catch (Exception ex)
        {
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = $"Validation error: {ex.Message}" }
                }
            };
        }
    }

    private async Task<CallToolResponse> SearchOrchestratedFlowsAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var query = arguments?.GetValueOrDefault("query")?.ToString();
        var workflowId = arguments?.GetValueOrDefault("workflowId")?.ToString();
        var isScheduleEnabled = arguments?.GetValueOrDefault("isScheduleEnabled")?.ToString()?.ToLower() == "true";
        var isOneTimeExecution = arguments?.GetValueOrDefault("isOneTimeExecution")?.ToString()?.ToLower() == "true";

        var orchestratedFlows = await _managerClient.SearchAsync(query ?? string.Empty);

        // Apply additional filters
        if (!string.IsNullOrEmpty(workflowId) && Guid.TryParse(workflowId, out var workflowGuid))
        {
            orchestratedFlows = orchestratedFlows.Where(of => of.WorkflowId == workflowGuid).ToList();
        }

        if (arguments?.ContainsKey("isScheduleEnabled") == true)
        {
            orchestratedFlows = orchestratedFlows.Where(of => of.IsScheduleEnabled == isScheduleEnabled).ToList();
        }

        if (arguments?.ContainsKey("isOneTimeExecution") == true)
        {
            orchestratedFlows = orchestratedFlows.Where(of => of.IsOneTimeExecution == isOneTimeExecution).ToList();
        }

        var json = JsonConvert.SerializeObject(orchestratedFlows, Formatting.Indented);
        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = $"Search results ({orchestratedFlows.Count} found):\n{json}" }
            }
        };
    }

    private async Task<CallToolResponse> GetPagedOrchestratedFlowsAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var pageStr = arguments?.GetValueOrDefault("page")?.ToString();
        var pageSizeStr = arguments?.GetValueOrDefault("pageSize")?.ToString();

        if (!int.TryParse(pageStr, out var page) || !int.TryParse(pageSizeStr, out var pageSize))
        {
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = "Both 'page' and 'pageSize' must be valid integers" }
                }
            };
        }

        var result = await _managerClient.GetPagedAsync(page, pageSize);
        var json = JsonConvert.SerializeObject(result, Formatting.Indented);

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = $"Paged results (Page {page}, Size {pageSize}):\n{json}" }
            }
        };
    }

    private async Task<CallToolResponse> GetOrchestratedFlowsByWorkflowAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var workflowId = arguments?.GetValueOrDefault("workflowId")?.ToString();

        if (string.IsNullOrEmpty(workflowId) || !Guid.TryParse(workflowId, out var workflowGuid))
        {
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = "Valid 'workflowId' is required" }
                }
            };
        }

        var orchestratedFlows = await _managerClient.GetByWorkflowIdAsync(workflowGuid);
        var json = JsonConvert.SerializeObject(orchestratedFlows, Formatting.Indented);

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = $"Orchestrated flows for workflow {workflowId} ({orchestratedFlows.Count} found):\n{json}" }
            }
        };
    }

    private async Task<CallToolResponse> GetOrchestratedFlowsByAssignmentsAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var assignmentIdsJson = arguments?.GetValueOrDefault("assignmentIds")?.ToString();

        if (string.IsNullOrEmpty(assignmentIdsJson))
        {
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = "'assignmentIds' array is required" }
                }
            };
        }

        try
        {
            var assignmentIds = JsonConvert.DeserializeObject<List<string>>(assignmentIdsJson)?
                .Where(id => Guid.TryParse(id, out _))
                .Select(id => Guid.Parse(id))
                .ToList() ?? new List<Guid>();

            var orchestratedFlows = await _managerClient.GetByAssignmentIdsAsync(assignmentIds);
            var json = JsonConvert.SerializeObject(orchestratedFlows, Formatting.Indented);

            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = $"Orchestrated flows for assignments ({orchestratedFlows.Count} found):\n{json}" }
                }
            };
        }
        catch (Exception ex)
        {
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = $"Error parsing assignment IDs: {ex.Message}" }
                }
            };
        }
    }

    private async Task<CallToolResponse> CheckOrchestratedFlowExistsAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var id = arguments?.GetValueOrDefault("id")?.ToString();

        if (string.IsNullOrEmpty(id) || !Guid.TryParse(id, out var guidId))
        {
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = "Valid 'id' is required" }
                }
            };
        }

        var exists = await _managerClient.ExistsAsync(guidId);

        return new CallToolResponse
        {
            Content = new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = $"OrchestratedFlow {id} exists: {exists}" }
            }
        };
    }

    private async Task<CallToolResponse> CreateOrchestratedFlowAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var version = arguments?.GetValueOrDefault("version")?.ToString();
        var name = arguments?.GetValueOrDefault("name")?.ToString();
        var description = arguments?.GetValueOrDefault("description")?.ToString();
        var workflowId = arguments?.GetValueOrDefault("workflowId")?.ToString();
        var assignmentIdsJson = arguments?.GetValueOrDefault("assignmentIds")?.ToString();
        var cronExpression = arguments?.GetValueOrDefault("cronExpression")?.ToString();
        var isScheduleEnabled = arguments?.GetValueOrDefault("isScheduleEnabled")?.ToString()?.ToLower() == "true";
        var isOneTimeExecution = arguments?.GetValueOrDefault("isOneTimeExecution")?.ToString()?.ToLower() == "true";
        var createdBy = arguments?.GetValueOrDefault("createdBy")?.ToString();

        if (string.IsNullOrEmpty(version) || string.IsNullOrEmpty(name) ||
            string.IsNullOrEmpty(workflowId) || string.IsNullOrEmpty(createdBy))
        {
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = "Required fields: version, name, workflowId, createdBy" }
                }
            };
        }

        if (!Guid.TryParse(workflowId, out var workflowGuid))
        {
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = "Invalid workflowId format" }
                }
            };
        }

        try
        {
            var assignmentIds = new List<Guid>();
            if (!string.IsNullOrEmpty(assignmentIdsJson))
            {
                assignmentIds = JsonConvert.DeserializeObject<List<string>>(assignmentIdsJson)?
                    .Where(id => Guid.TryParse(id, out _))
                    .Select(id => Guid.Parse(id))
                    .ToList() ?? new List<Guid>();
            }

            var orchestratedFlow = new OrchestratedFlowEntity
            {
                Version = version,
                Name = name,
                Description = description ?? string.Empty,
                WorkflowId = workflowGuid,
                AssignmentIds = assignmentIds,
                CronExpression = cronExpression,
                IsScheduleEnabled = isScheduleEnabled,
                IsOneTimeExecution = isOneTimeExecution,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            var created = await _managerClient.CreateAsync(orchestratedFlow);
            var json = JsonConvert.SerializeObject(created, Formatting.Indented);

            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = $"OrchestratedFlow created successfully:\n{json}" }
                }
            };
        }
        catch (Exception ex)
        {
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = $"Error creating orchestrated flow: {ex.Message}" }
                }
            };
        }
    }

    private async Task<CallToolResponse> UpdateOrchestratedFlowAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var id = arguments?.GetValueOrDefault("id")?.ToString();
        var updatedBy = arguments?.GetValueOrDefault("updatedBy")?.ToString();

        if (string.IsNullOrEmpty(id) || !Guid.TryParse(id, out var guidId) || string.IsNullOrEmpty(updatedBy))
        {
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = "Required fields: id (valid GUID), updatedBy" }
                }
            };
        }

        try
        {
            var existing = await _managerClient.GetByIdAsync(guidId);
            if (existing == null)
            {
                return new CallToolResponse
                {
                    Content = new List<McpToolContent>
                    {
                        new McpToolContent { Type = "text", Text = "OrchestratedFlow not found" }
                    }
                };
            }

            // Update fields if provided
            if (arguments?.ContainsKey("version") == true)
                existing.Version = arguments["version"]?.ToString() ?? existing.Version;
            if (arguments?.ContainsKey("name") == true)
                existing.Name = arguments["name"]?.ToString() ?? existing.Name;
            if (arguments?.ContainsKey("description") == true)
                existing.Description = arguments["description"]?.ToString() ?? existing.Description;
            if (arguments?.ContainsKey("workflowId") == true && Guid.TryParse(arguments["workflowId"]?.ToString(), out var newWorkflowId))
                existing.WorkflowId = newWorkflowId;
            if (arguments?.ContainsKey("assignmentIds") == true)
            {
                var assignmentIdsJson = arguments["assignmentIds"]?.ToString();
                if (!string.IsNullOrEmpty(assignmentIdsJson))
                {
                    existing.AssignmentIds = JsonConvert.DeserializeObject<List<string>>(assignmentIdsJson)?
                        .Where(aid => Guid.TryParse(aid, out _))
                        .Select(aid => Guid.Parse(aid))
                        .ToList() ?? new List<Guid>();
                }
            }
            if (arguments?.ContainsKey("cronExpression") == true)
                existing.CronExpression = arguments["cronExpression"]?.ToString();
            if (arguments?.ContainsKey("isScheduleEnabled") == true)
                existing.IsScheduleEnabled = arguments["isScheduleEnabled"]?.ToString()?.ToLower() == "true";
            if (arguments?.ContainsKey("isOneTimeExecution") == true)
                existing.IsOneTimeExecution = arguments["isOneTimeExecution"]?.ToString()?.ToLower() == "true";

            existing.UpdatedBy = updatedBy;
            existing.UpdatedAt = DateTime.UtcNow;

            var updated = await _managerClient.UpdateAsync(existing);
            var json = JsonConvert.SerializeObject(updated, Formatting.Indented);

            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = $"OrchestratedFlow updated successfully:\n{json}" }
                }
            };
        }
        catch (Exception ex)
        {
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = $"Error updating orchestrated flow: {ex.Message}" }
                }
            };
        }
    }

    private async Task<CallToolResponse> DeleteOrchestratedFlowAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var id = arguments?.GetValueOrDefault("id")?.ToString();

        if (string.IsNullOrEmpty(id) || !Guid.TryParse(id, out var guidId))
        {
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = "Valid 'id' is required" }
                }
            };
        }

        try
        {
            var success = await _managerClient.DeleteAsync(guidId);

            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = $"OrchestratedFlow deletion {(success ? "successful" : "failed")}" }
                }
            };
        }
        catch (Exception ex)
        {
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = $"Error deleting orchestrated flow: {ex.Message}" }
                }
            };
        }
    }
}
