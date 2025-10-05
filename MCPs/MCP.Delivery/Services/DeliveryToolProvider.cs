using Microsoft.Extensions.Logging;
using Shared.MCP.Interfaces;
using Shared.MCP.Models;
using System.Text.Json;

namespace MCP.Delivery.Services;

/// <summary>
/// Provides MCP tools for delivery management operations
/// </summary>
public class DeliveryToolProvider : IMcpToolProvider
{
    private readonly IDeliveryManagerClient _deliveryClient;
    private readonly ILogger<DeliveryToolProvider> _logger;

    public DeliveryToolProvider(IDeliveryManagerClient deliveryClient, ILogger<DeliveryToolProvider> logger)
    {
        _deliveryClient = deliveryClient;
        _logger = logger;
    }

    /// <summary>
    /// Lists all available delivery tools
    /// </summary>
    public Task<ListToolsResponse> ListToolsAsync(ListToolsRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Listing delivery tools");

        var tools = new List<McpTool>
        {
            new McpTool
            {
                Name = "get-delivery",
                Description = "Retrieve a specific delivery by ID or composite key",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        id = new { type = "string", description = "Delivery ID (GUID)" },
                        composite_key = new { type = "string", description = "Composite key (version_name)" }
                    },
                    oneOf = new[]
                    {
                        new { required = new[] { "id" } },
                        new { required = new[] { "composite_key" } }
                    }
                }
            },
            new McpTool
            {
                Name = "list-deliveries",
                Description = "List deliveries with optional filtering",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        version = new { type = "string", description = "Filter by version" },
                        name = new { type = "string", description = "Filter by name" },
                        schema_id = new { type = "string", description = "Filter by schema ID" },
                        limit = new { type = "integer", description = "Maximum number of results", minimum = 1, maximum = 100 }
                    }
                }
            },
            new McpTool
            {
                Name = "validate-delivery",
                Description = "Validate a delivery payload against its schema",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        payload = new { type = "string", description = "Delivery payload to validate" },
                        schema_id = new { type = "string", description = "Schema ID to validate against" }
                    },
                    required = new[] { "payload", "schema_id" }
                }
            },
            new McpTool
            {
                Name = "search-deliveries",
                Description = "Search deliveries by various criteria",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        query = new { type = "string", description = "Search query" },
                        version = new { type = "string", description = "Filter by version" },
                        payload = new { type = "string", description = "Filter by payload content" }
                    },
                    required = new[] { "query" }
                }
            },
            new McpTool
            {
                Name = "get-paged-deliveries",
                Description = "Get paginated list of deliveries with metadata",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        page = new { type = "integer", description = "Page number (1-based)", minimum = 1 },
                        page_size = new { type = "integer", description = "Page size (1-100)", minimum = 1, maximum = 100 }
                    }
                }
            },
            new McpTool
            {
                Name = "get-deliveries-by-payload",
                Description = "Find all deliveries that match a specific payload",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        payload = new { type = "string", description = "Payload content to search for" }
                    },
                    required = new[] { "payload" }
                }
            },
            new McpTool
            {
                Name = "get-deliveries-by-schema",
                Description = "Find all deliveries that use a specific schema",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        schema_id = new { type = "string", description = "Schema ID to search for" }
                    },
                    required = new[] { "schema_id" }
                }
            },
            new McpTool
            {
                Name = "check-delivery-exists",
                Description = "Check if a delivery exists by ID",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        id = new { type = "string", description = "Delivery ID (GUID)" }
                    },
                    required = new[] { "id" }
                }
            },
            new McpTool
            {
                Name = "create-delivery",
                Description = "Create a new delivery entity",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        version = new { type = "string", description = "Delivery version" },
                        name = new { type = "string", description = "Delivery name" },
                        description = new { type = "string", description = "Delivery description (optional)" },
                        payload = new { type = "string", description = "Delivery payload content" },
                        schema_id = new { type = "string", description = "Schema ID for validation" }
                    },
                    required = new[] { "version", "name", "payload", "schema_id" }
                }
            },
            new McpTool
            {
                Name = "update-delivery",
                Description = "Update an existing delivery (validates payload against schema)",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        id = new { type = "string", description = "Delivery ID (GUID)" },
                        version = new { type = "string", description = "Delivery version" },
                        name = new { type = "string", description = "Delivery name" },
                        description = new { type = "string", description = "Delivery description (optional)" },
                        payload = new { type = "string", description = "Delivery payload content" },
                        schema_id = new { type = "string", description = "Schema ID for validation" }
                    },
                    required = new[] { "id", "version", "name", "payload", "schema_id" }
                }
            },
            new McpTool
            {
                Name = "delete-delivery",
                Description = "Delete a delivery (validates for references before deletion)",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        id = new { type = "string", description = "Delivery ID (GUID)" }
                    },
                    required = new[] { "id" }
                }
            }
        };

        _logger.LogDebug("Listed {Count} delivery tools", tools.Count);

        return Task.FromResult(new ListToolsResponse
        {
            Tools = tools
        });
    }

    /// <summary>
    /// Calls a specific delivery tool
    /// </summary>
    public async Task<CallToolResponse> CallToolAsync(CallToolRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Calling delivery tool: {Name}", request.Name);

            var content = new List<McpToolContent>();

            switch (request.Name)
            {
                case "get-delivery":
                    content = await ExecuteGetDeliveryTool(request.Arguments, cancellationToken);
                    break;
                case "list-deliveries":
                    content = await ExecuteListDeliveriesTool(request.Arguments, cancellationToken);
                    break;
                case "validate-delivery":
                    content = await ExecuteValidateDeliveryTool(request.Arguments, cancellationToken);
                    break;
                case "search-deliveries":
                    content = await ExecuteSearchDeliveriesTool(request.Arguments, cancellationToken);
                    break;
                case "get-paged-deliveries":
                    content = await ExecuteGetPagedDeliveriesTool(request.Arguments, cancellationToken);
                    break;
                case "get-deliveries-by-payload":
                    content = await ExecuteGetDeliveriesByPayloadTool(request.Arguments, cancellationToken);
                    break;
                case "get-deliveries-by-schema":
                    content = await ExecuteGetDeliveriesBySchemaIdTool(request.Arguments, cancellationToken);
                    break;
                case "check-delivery-exists":
                    content = await ExecuteCheckDeliveryExistsTool(request.Arguments, cancellationToken);
                    break;
                case "create-delivery":
                    content = await ExecuteCreateDeliveryTool(request.Arguments, cancellationToken);
                    break;
                case "update-delivery":
                    content = await ExecuteUpdateDeliveryTool(request.Arguments, cancellationToken);
                    break;
                case "delete-delivery":
                    content = await ExecuteDeleteDeliveryTool(request.Arguments, cancellationToken);
                    break;
                default:
                    _logger.LogWarning("Unknown delivery tool: {Name}", request.Name);
                    return new CallToolResponse
                    {
                        Content = new List<McpToolContent>
                        {
                            new McpToolContent
                            {
                                Type = "text",
                                Text = $"Unknown tool: {request.Name}"
                            }
                        },
                        IsError = true
                    };
            }

            return new CallToolResponse
            {
                Content = content,
                IsError = false
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling delivery tool: {Name}", request.Name);
            
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent
                    {
                        Type = "text",
                        Text = $"Error: {ex.Message}"
                    }
                },
                IsError = true
            };
        }
    }

    /// <summary>
    /// Checks if a tool exists
    /// </summary>
    public Task<bool> ToolExistsAsync(string name, CancellationToken cancellationToken = default)
    {
        var validTools = new[] {
            "get-delivery", "list-deliveries", "validate-delivery", "search-deliveries",
            "get-paged-deliveries", "get-deliveries-by-payload", "get-deliveries-by-schema", "check-delivery-exists",
            "create-delivery", "update-delivery", "delete-delivery"
        };
        return Task.FromResult(validTools.Contains(name));
    }

    /// <summary>
    /// Executes the get-delivery tool
    /// </summary>
    private async Task<List<McpToolContent>> ExecuteGetDeliveryTool(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var id = arguments?.GetValueOrDefault("id")?.ToString();
        var compositeKey = arguments?.GetValueOrDefault("composite_key")?.ToString();

        DeliveryEntityDto? delivery = null;

        if (!string.IsNullOrEmpty(id) && Guid.TryParse(id, out var deliveryId))
        {
            delivery = await _deliveryClient.GetDeliveryByIdAsync(deliveryId, cancellationToken);
        }
        else if (!string.IsNullOrEmpty(compositeKey))
        {
            delivery = await _deliveryClient.GetDeliveryByCompositeKeyAsync(compositeKey, cancellationToken);
        }

        if (delivery == null)
        {
            return new List<McpToolContent>
            {
                new McpToolContent
                {
                    Type = "text",
                    Text = "Delivery not found"
                }
            };
        }

        return new List<McpToolContent>
        {
            new McpToolContent
            {
                Type = "text",
                Text = JsonSerializer.Serialize(delivery, new JsonSerializerOptions { WriteIndented = true })
            }
        };
    }

    /// <summary>
    /// Executes the list-deliveries tool
    /// </summary>
    private async Task<List<McpToolContent>> ExecuteListDeliveriesTool(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var version = arguments?.GetValueOrDefault("version")?.ToString();
        var name = arguments?.GetValueOrDefault("name")?.ToString();
        var limitStr = arguments?.GetValueOrDefault("limit")?.ToString();
        var limit = int.TryParse(limitStr, out var l) ? l : 50;

        List<DeliveryEntityDto> deliveries;

        if (!string.IsNullOrEmpty(version))
        {
            deliveries = await _deliveryClient.GetDeliveriesByVersionAsync(version, cancellationToken);
        }
        else if (!string.IsNullOrEmpty(name))
        {
            deliveries = await _deliveryClient.GetDeliveriesByNameAsync(name, cancellationToken);
        }
        else
        {
            deliveries = await _deliveryClient.GetAllDeliveriesAsync(cancellationToken);
        }

        // Apply limit
        deliveries = deliveries.Take(limit).ToList();

        return new List<McpToolContent>
        {
            new McpToolContent
            {
                Type = "text",
                Text = JsonSerializer.Serialize(deliveries, new JsonSerializerOptions { WriteIndented = true })
            }
        };
    }

    /// <summary>
    /// Executes the validate-delivery tool
    /// </summary>
    private async Task<List<McpToolContent>> ExecuteValidateDeliveryTool(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var payload = arguments?.GetValueOrDefault("payload")?.ToString();
        var schemaIdStr = arguments?.GetValueOrDefault("schema_id")?.ToString();

        if (string.IsNullOrEmpty(payload))
        {
            throw new ArgumentException("Payload is required");
        }

        if (string.IsNullOrEmpty(schemaIdStr) || !Guid.TryParse(schemaIdStr, out var schemaId))
        {
            throw new ArgumentException("Valid schema_id is required");
        }

        var result = await _deliveryClient.ValidateDeliveryAsync(payload, schemaId, cancellationToken);

        return new List<McpToolContent>
        {
            new McpToolContent
            {
                Type = "text",
                Text = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true })
            }
        };
    }

    private async Task<List<McpToolContent>> ExecuteSearchDeliveriesTool(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var query = arguments?.GetValueOrDefault("query")?.ToString();
        var version = arguments?.GetValueOrDefault("version")?.ToString();
        var payload = arguments?.GetValueOrDefault("payload")?.ToString();

        if (string.IsNullOrEmpty(query))
        {
            throw new ArgumentException("Search query is required");
        }

        // Get all deliveries and filter based on criteria
        var allDeliveries = await _deliveryClient.GetAllDeliveriesAsync(cancellationToken);

        var filteredDeliveries = allDeliveries.Where(d =>
            (string.IsNullOrEmpty(version) || d.Version.Contains(query, StringComparison.OrdinalIgnoreCase)) &&
            (string.IsNullOrEmpty(payload) || d.Payload.Contains(payload, StringComparison.OrdinalIgnoreCase)) &&
            (d.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
             (d.Description?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false) ||
             d.Payload.Contains(query, StringComparison.OrdinalIgnoreCase))
        ).ToList();

        return new List<McpToolContent>
        {
            new McpToolContent
            {
                Type = "text",
                Text = JsonSerializer.Serialize(filteredDeliveries, new JsonSerializerOptions { WriteIndented = true })
            }
        };
    }

    private async Task<List<McpToolContent>> ExecuteGetPagedDeliveriesTool(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var pageStr = arguments?.GetValueOrDefault("page")?.ToString();
        var pageSizeStr = arguments?.GetValueOrDefault("page_size")?.ToString();
        var page = int.TryParse(pageStr, out var p) ? p : 1;
        var pageSize = int.TryParse(pageSizeStr, out var ps) ? ps : 10;

        var result = await _deliveryClient.GetPagedDeliveriesAsync(page, pageSize, cancellationToken);

        return new List<McpToolContent>
        {
            new McpToolContent
            {
                Type = "text",
                Text = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true })
            }
        };
    }

    private async Task<List<McpToolContent>> ExecuteGetDeliveriesByPayloadTool(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var payload = arguments?.GetValueOrDefault("payload")?.ToString();

        if (string.IsNullOrEmpty(payload))
        {
            throw new ArgumentException("Payload is required");
        }

        var deliveries = await _deliveryClient.GetDeliveriesByPayloadAsync(payload, cancellationToken);

        return new List<McpToolContent>
        {
            new McpToolContent
            {
                Type = "text",
                Text = JsonSerializer.Serialize(deliveries, new JsonSerializerOptions { WriteIndented = true })
            }
        };
    }

    private async Task<List<McpToolContent>> ExecuteGetDeliveriesBySchemaIdTool(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var schemaIdStr = arguments?.GetValueOrDefault("schema_id")?.ToString();

        if (string.IsNullOrEmpty(schemaIdStr) || !Guid.TryParse(schemaIdStr, out var schemaId))
        {
            throw new ArgumentException("Valid schema_id is required");
        }

        var deliveries = await _deliveryClient.GetDeliveriesBySchemaIdAsync(schemaId, cancellationToken);

        return new List<McpToolContent>
        {
            new McpToolContent
            {
                Type = "text",
                Text = JsonSerializer.Serialize(deliveries, new JsonSerializerOptions { WriteIndented = true })
            }
        };
    }

    private async Task<List<McpToolContent>> ExecuteCheckDeliveryExistsTool(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var idStr = arguments?.GetValueOrDefault("id")?.ToString();

        if (string.IsNullOrEmpty(idStr) || !Guid.TryParse(idStr, out var id))
        {
            throw new ArgumentException("Valid id is required");
        }

        var exists = await _deliveryClient.DeliveryExistsAsync(id, cancellationToken);

        return new List<McpToolContent>
        {
            new McpToolContent
            {
                Type = "text",
                Text = exists.ToString()
            }
        };
    }

    private async Task<List<McpToolContent>> ExecuteCreateDeliveryTool(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var version = arguments?.GetValueOrDefault("version")?.ToString();
        var name = arguments?.GetValueOrDefault("name")?.ToString();
        var description = arguments?.GetValueOrDefault("description")?.ToString();
        var payload = arguments?.GetValueOrDefault("payload")?.ToString();
        var schemaIdStr = arguments?.GetValueOrDefault("schema_id")?.ToString();

        if (string.IsNullOrEmpty(version) || string.IsNullOrEmpty(name) || string.IsNullOrEmpty(payload))
        {
            throw new ArgumentException("Version, name, and payload are required");
        }

        var schemaId = Guid.Empty;
        if (!string.IsNullOrEmpty(schemaIdStr) && Guid.TryParse(schemaIdStr, out var parsedSchemaId))
        {
            schemaId = parsedSchemaId;
        }

        var delivery = new DeliveryEntityDto
        {
            Version = version,
            Name = name,
            Description = description,
            Payload = payload,
            SchemaId = schemaId
        };

        var created = await _deliveryClient.CreateDeliveryAsync(delivery, cancellationToken);

        return new List<McpToolContent>
        {
            new McpToolContent
            {
                Type = "text",
                Text = JsonSerializer.Serialize(created, new JsonSerializerOptions { WriteIndented = true })
            }
        };
    }

    private async Task<List<McpToolContent>> ExecuteUpdateDeliveryTool(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var id = arguments?.GetValueOrDefault("id")?.ToString();
        var version = arguments?.GetValueOrDefault("version")?.ToString();
        var name = arguments?.GetValueOrDefault("name")?.ToString();
        var description = arguments?.GetValueOrDefault("description")?.ToString();
        var payload = arguments?.GetValueOrDefault("payload")?.ToString();
        var schemaIdStr = arguments?.GetValueOrDefault("schema_id")?.ToString();

        if (string.IsNullOrEmpty(id) || !Guid.TryParse(id, out var deliveryId))
        {
            throw new ArgumentException("Valid delivery ID (GUID) is required");
        }

        if (string.IsNullOrEmpty(version) || string.IsNullOrEmpty(name) || string.IsNullOrEmpty(payload))
        {
            throw new ArgumentException("Version, name, and payload are required");
        }

        var schemaId = Guid.Empty;
        if (!string.IsNullOrEmpty(schemaIdStr) && Guid.TryParse(schemaIdStr, out var parsedSchemaId))
        {
            schemaId = parsedSchemaId;
        }

        var delivery = new DeliveryEntityDto
        {
            Id = deliveryId,
            Version = version,
            Name = name,
            Description = description,
            Payload = payload,
            SchemaId = schemaId
        };

        var updated = await _deliveryClient.UpdateDeliveryAsync(deliveryId, delivery, cancellationToken);

        return new List<McpToolContent>
        {
            new McpToolContent
            {
                Type = "text",
                Text = JsonSerializer.Serialize(updated, new JsonSerializerOptions { WriteIndented = true })
            }
        };
    }

    private async Task<List<McpToolContent>> ExecuteDeleteDeliveryTool(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var id = arguments?.GetValueOrDefault("id")?.ToString();

        if (string.IsNullOrEmpty(id) || !Guid.TryParse(id, out var deliveryId))
        {
            throw new ArgumentException("Valid delivery ID (GUID) is required");
        }

        var success = await _deliveryClient.DeleteDeliveryAsync(deliveryId, cancellationToken);

        return new List<McpToolContent>
        {
            new McpToolContent
            {
                Type = "text",
                Text = JsonSerializer.Serialize(new { success, message = success ? "Delivery deleted successfully" : "Delivery not found or could not be deleted" }, new JsonSerializerOptions { WriteIndented = true })
            }
        };
    }
}
