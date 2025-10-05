using Microsoft.Extensions.Logging;
using Shared.MCP.Models;
using Shared.MCP.Interfaces;
using System.Text.Json;

namespace MCP.Processor.Services;

/// <summary>
/// MCP tool provider for processor management operations
/// </summary>
public class ProcessorToolProvider : IMcpToolProvider
{
    private readonly IProcessorManagerClient _processorClient;
    private readonly ILogger<ProcessorToolProvider> _logger;

    public ProcessorToolProvider(IProcessorManagerClient processorClient, ILogger<ProcessorToolProvider> logger)
    {
        _processorClient = processorClient;
        _logger = logger;
    }

    /// <summary>
    /// Lists all available processor tools
    /// </summary>
    public Task<ListToolsResponse> ListToolsAsync(ListToolsRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Listing processor tools");

        var tools = new List<McpTool>
        {
            new McpTool
            {
                Name = "get-processor",
                Description = "Get a processor by ID or composite key (version_name)",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        id = new { type = "string", description = "Processor ID (GUID)" },
                        composite_key = new { type = "string", description = "Composite key in format 'version_name'" }
                    }
                }
            },
            new McpTool
            {
                Name = "list-processors",
                Description = "List all processors with optional filtering",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        version = new { type = "string", description = "Filter by version" },
                        name = new { type = "string", description = "Filter by name" }
                    }
                }
            },
            new McpTool
            {
                Name = "validate-processor",
                Description = "Validate a processor implementation hash",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        implementation_hash = new { type = "string", description = "Implementation hash to validate" }
                    },
                    required = new[] { "implementation_hash" }
                }
            },
            new McpTool
            {
                Name = "search-processors",
                Description = "Search processors by query string",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        query = new { type = "string", description = "Search query" },
                        version = new { type = "string", description = "Filter by version" },
                        implementation_hash = new { type = "string", description = "Filter by implementation hash" }
                    },
                    required = new[] { "query" }
                }
            },
            new McpTool
            {
                Name = "get-paged-processors",
                Description = "Get processors with pagination",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        page = new { type = "integer", description = "Page number (1-based)" },
                        page_size = new { type = "integer", description = "Number of items per page" }
                    },
                    required = new[] { "page", "page_size" }
                }
            },
            new McpTool
            {
                Name = "get-processors-by-input-schema",
                Description = "Get processors by input schema ID",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        input_schema_id = new { type = "string", description = "Input schema ID (GUID)" }
                    },
                    required = new[] { "input_schema_id" }
                }
            },
            new McpTool
            {
                Name = "get-processors-by-output-schema",
                Description = "Get processors by output schema ID",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        output_schema_id = new { type = "string", description = "Output schema ID (GUID)" }
                    },
                    required = new[] { "output_schema_id" }
                }
            },
            new McpTool
            {
                Name = "check-processor-exists",
                Description = "Check if a processor exists by ID",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        id = new { type = "string", description = "Processor ID (GUID)" }
                    },
                    required = new[] { "id" }
                }
            },
            new McpTool
            {
                Name = "create-processor",
                Description = "Create a new processor",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        version = new { type = "string", description = "Processor version" },
                        name = new { type = "string", description = "Processor name" },
                        description = new { type = "string", description = "Processor description" },
                        input_schema_id = new { type = "string", description = "Input schema ID (GUID)" },
                        output_schema_id = new { type = "string", description = "Output schema ID (GUID)" },
                        implementation_hash = new { type = "string", description = "Implementation hash" }
                    },
                    required = new[] { "version", "name", "input_schema_id", "output_schema_id", "implementation_hash" }
                }
            },
            new McpTool
            {
                Name = "update-processor",
                Description = "Update an existing processor",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        id = new { type = "string", description = "Processor ID (GUID)" },
                        version = new { type = "string", description = "Processor version" },
                        name = new { type = "string", description = "Processor name" },
                        description = new { type = "string", description = "Processor description" },
                        input_schema_id = new { type = "string", description = "Input schema ID (GUID)" },
                        output_schema_id = new { type = "string", description = "Output schema ID (GUID)" },
                        implementation_hash = new { type = "string", description = "Implementation hash" }
                    },
                    required = new[] { "id", "version", "name", "input_schema_id", "output_schema_id", "implementation_hash" }
                }
            },
            new McpTool
            {
                Name = "delete-processor",
                Description = "Delete a processor by ID",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        id = new { type = "string", description = "Processor ID (GUID)" }
                    },
                    required = new[] { "id" }
                }
            }
        };

        return Task.FromResult(new ListToolsResponse { Tools = tools });
    }

    /// <summary>
    /// Calls a specific processor tool
    /// </summary>
    public async Task<CallToolResponse> CallToolAsync(CallToolRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Calling processor tool: {Name}", request.Name);

            var content = request.Name switch
            {
                "get-processor" => await ExecuteGetProcessorTool(request.Arguments, cancellationToken),
                "list-processors" => await ExecuteListProcessorsTool(request.Arguments, cancellationToken),
                "validate-processor" => await ExecuteValidateProcessorTool(request.Arguments, cancellationToken),
                "search-processors" => await ExecuteSearchProcessorsTool(request.Arguments, cancellationToken),
                "get-paged-processors" => await ExecuteGetPagedProcessorsTool(request.Arguments, cancellationToken),
                "get-processors-by-input-schema" => await ExecuteGetProcessorsByInputSchemaTool(request.Arguments, cancellationToken),
                "get-processors-by-output-schema" => await ExecuteGetProcessorsByOutputSchemaTool(request.Arguments, cancellationToken),
                "check-processor-exists" => await ExecuteCheckProcessorExistsTool(request.Arguments, cancellationToken),
                "create-processor" => await ExecuteCreateProcessorTool(request.Arguments, cancellationToken),
                "update-processor" => await ExecuteUpdateProcessorTool(request.Arguments, cancellationToken),
                "delete-processor" => await ExecuteDeleteProcessorTool(request.Arguments, cancellationToken),
                _ => throw new ArgumentException($"Unknown tool: {request.Name}")
            };

            return new CallToolResponse { Content = content };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling processor tool: {Name}", request.Name);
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
            "get-processor", "list-processors", "validate-processor", "search-processors",
            "get-paged-processors", "get-processors-by-input-schema", "get-processors-by-output-schema", "check-processor-exists",
            "create-processor", "update-processor", "delete-processor"
        };
        return Task.FromResult(validTools.Contains(name));
    }

    /// <summary>
    /// Executes the get-processor tool
    /// </summary>
    private async Task<List<McpToolContent>> ExecuteGetProcessorTool(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var id = arguments?.GetValueOrDefault("id")?.ToString();
        var compositeKey = arguments?.GetValueOrDefault("composite_key")?.ToString();

        ProcessorEntityDto? processor = null;

        if (!string.IsNullOrEmpty(id) && Guid.TryParse(id, out var processorId))
        {
            processor = await _processorClient.GetProcessorByIdAsync(processorId, cancellationToken);
        }
        else if (!string.IsNullOrEmpty(compositeKey))
        {
            processor = await _processorClient.GetProcessorByCompositeKeyAsync(compositeKey, cancellationToken);
        }

        if (processor == null)
        {
            return new List<McpToolContent>
            {
                new McpToolContent { Type = "text", Text = "Processor not found" }
            };
        }

        return new List<McpToolContent>
        {
            new McpToolContent
            {
                Type = "text",
                Text = JsonSerializer.Serialize(processor, new JsonSerializerOptions { WriteIndented = true })
            }
        };
    }

    private async Task<List<McpToolContent>> ExecuteListProcessorsTool(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var version = arguments?.GetValueOrDefault("version")?.ToString();
        var name = arguments?.GetValueOrDefault("name")?.ToString();

        List<ProcessorEntityDto> processors;

        if (!string.IsNullOrEmpty(version))
        {
            processors = await _processorClient.GetProcessorsByVersionAsync(version, cancellationToken);
        }
        else if (!string.IsNullOrEmpty(name))
        {
            processors = await _processorClient.GetProcessorsByNameAsync(name, cancellationToken);
        }
        else
        {
            processors = await _processorClient.GetAllProcessorsAsync(cancellationToken);
        }

        return new List<McpToolContent>
        {
            new McpToolContent
            {
                Type = "text",
                Text = JsonSerializer.Serialize(processors, new JsonSerializerOptions { WriteIndented = true })
            }
        };
    }

    private async Task<List<McpToolContent>> ExecuteValidateProcessorTool(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var implementationHash = arguments?.GetValueOrDefault("implementation_hash")?.ToString();

        if (string.IsNullOrEmpty(implementationHash))
        {
            throw new ArgumentException("Implementation hash is required");
        }

        var result = await _processorClient.ValidateProcessorAsync(implementationHash, cancellationToken);

        return new List<McpToolContent>
        {
            new McpToolContent
            {
                Type = "text",
                Text = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true })
            }
        };
    }

    private async Task<List<McpToolContent>> ExecuteSearchProcessorsTool(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var query = arguments?.GetValueOrDefault("query")?.ToString();
        var version = arguments?.GetValueOrDefault("version")?.ToString();
        var implementationHash = arguments?.GetValueOrDefault("implementation_hash")?.ToString();

        if (string.IsNullOrEmpty(query))
        {
            throw new ArgumentException("Search query is required");
        }

        var allProcessors = await _processorClient.GetAllProcessorsAsync(cancellationToken);

        var filteredProcessors = allProcessors.Where(p =>
            (string.IsNullOrEmpty(version) || p.Version.Contains(version, StringComparison.OrdinalIgnoreCase)) &&
            (string.IsNullOrEmpty(implementationHash) || p.ImplementationHash.Contains(implementationHash, StringComparison.OrdinalIgnoreCase)) &&
            (p.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
             (p.Description?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false) ||
             p.ImplementationHash.Contains(query, StringComparison.OrdinalIgnoreCase))
        ).ToList();

        return new List<McpToolContent>
        {
            new McpToolContent
            {
                Type = "text",
                Text = JsonSerializer.Serialize(filteredProcessors, new JsonSerializerOptions { WriteIndented = true })
            }
        };
    }

    private async Task<List<McpToolContent>> ExecuteGetPagedProcessorsTool(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var pageStr = arguments?.GetValueOrDefault("page")?.ToString();
        var pageSizeStr = arguments?.GetValueOrDefault("page_size")?.ToString();

        if (!int.TryParse(pageStr, out var page) || page < 1)
        {
            throw new ArgumentException("Valid page number is required (1 or greater)");
        }

        if (!int.TryParse(pageSizeStr, out var pageSize) || pageSize < 1)
        {
            throw new ArgumentException("Valid page size is required (1 or greater)");
        }

        var result = await _processorClient.GetPagedProcessorsAsync(page, pageSize, cancellationToken);

        return new List<McpToolContent>
        {
            new McpToolContent
            {
                Type = "text",
                Text = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true })
            }
        };
    }

    private async Task<List<McpToolContent>> ExecuteGetProcessorsByInputSchemaTool(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var inputSchemaIdStr = arguments?.GetValueOrDefault("input_schema_id")?.ToString();

        if (string.IsNullOrEmpty(inputSchemaIdStr) || !Guid.TryParse(inputSchemaIdStr, out var inputSchemaId))
        {
            throw new ArgumentException("Valid input schema ID is required");
        }

        var processors = await _processorClient.GetProcessorsByInputSchemaIdAsync(inputSchemaId, cancellationToken);

        return new List<McpToolContent>
        {
            new McpToolContent
            {
                Type = "text",
                Text = JsonSerializer.Serialize(processors, new JsonSerializerOptions { WriteIndented = true })
            }
        };
    }

    private async Task<List<McpToolContent>> ExecuteGetProcessorsByOutputSchemaTool(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var outputSchemaIdStr = arguments?.GetValueOrDefault("output_schema_id")?.ToString();

        if (string.IsNullOrEmpty(outputSchemaIdStr) || !Guid.TryParse(outputSchemaIdStr, out var outputSchemaId))
        {
            throw new ArgumentException("Valid output schema ID is required");
        }

        var processors = await _processorClient.GetProcessorsByOutputSchemaIdAsync(outputSchemaId, cancellationToken);

        return new List<McpToolContent>
        {
            new McpToolContent
            {
                Type = "text",
                Text = JsonSerializer.Serialize(processors, new JsonSerializerOptions { WriteIndented = true })
            }
        };
    }

    private async Task<List<McpToolContent>> ExecuteCheckProcessorExistsTool(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var idStr = arguments?.GetValueOrDefault("id")?.ToString();

        if (string.IsNullOrEmpty(idStr) || !Guid.TryParse(idStr, out var id))
        {
            throw new ArgumentException("Valid processor ID is required");
        }

        var exists = await _processorClient.ProcessorExistsAsync(id, cancellationToken);

        return new List<McpToolContent>
        {
            new McpToolContent
            {
                Type = "text",
                Text = JsonSerializer.Serialize(new { exists }, new JsonSerializerOptions { WriteIndented = true })
            }
        };
    }

    private async Task<List<McpToolContent>> ExecuteCreateProcessorTool(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var version = arguments?.GetValueOrDefault("version")?.ToString();
        var name = arguments?.GetValueOrDefault("name")?.ToString();
        var description = arguments?.GetValueOrDefault("description")?.ToString();
        var inputSchemaIdStr = arguments?.GetValueOrDefault("input_schema_id")?.ToString();
        var outputSchemaIdStr = arguments?.GetValueOrDefault("output_schema_id")?.ToString();
        var implementationHash = arguments?.GetValueOrDefault("implementation_hash")?.ToString();

        if (string.IsNullOrEmpty(version))
        {
            throw new ArgumentException("Version is required");
        }

        if (string.IsNullOrEmpty(name))
        {
            throw new ArgumentException("Name is required");
        }

        if (string.IsNullOrEmpty(implementationHash))
        {
            throw new ArgumentException("Implementation hash is required");
        }

        var inputSchemaId = Guid.Empty;
        if (!string.IsNullOrEmpty(inputSchemaIdStr) && Guid.TryParse(inputSchemaIdStr, out var parsedInputSchemaId))
        {
            inputSchemaId = parsedInputSchemaId;
        }

        var outputSchemaId = Guid.Empty;
        if (!string.IsNullOrEmpty(outputSchemaIdStr) && Guid.TryParse(outputSchemaIdStr, out var parsedOutputSchemaId))
        {
            outputSchemaId = parsedOutputSchemaId;
        }

        var processor = new ProcessorEntityDto
        {
            Version = version,
            Name = name,
            Description = description,
            InputSchemaId = inputSchemaId,
            OutputSchemaId = outputSchemaId,
            ImplementationHash = implementationHash
        };

        var createdProcessor = await _processorClient.CreateProcessorAsync(processor, cancellationToken);

        return new List<McpToolContent>
        {
            new McpToolContent
            {
                Type = "text",
                Text = JsonSerializer.Serialize(createdProcessor, new JsonSerializerOptions { WriteIndented = true })
            }
        };
    }

    private async Task<List<McpToolContent>> ExecuteUpdateProcessorTool(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var idStr = arguments?.GetValueOrDefault("id")?.ToString();
        var version = arguments?.GetValueOrDefault("version")?.ToString();
        var name = arguments?.GetValueOrDefault("name")?.ToString();
        var description = arguments?.GetValueOrDefault("description")?.ToString();
        var inputSchemaIdStr = arguments?.GetValueOrDefault("input_schema_id")?.ToString();
        var outputSchemaIdStr = arguments?.GetValueOrDefault("output_schema_id")?.ToString();
        var implementationHash = arguments?.GetValueOrDefault("implementation_hash")?.ToString();

        if (string.IsNullOrEmpty(idStr) || !Guid.TryParse(idStr, out var id))
        {
            throw new ArgumentException("Valid processor ID is required");
        }

        if (string.IsNullOrEmpty(version))
        {
            throw new ArgumentException("Version is required");
        }

        if (string.IsNullOrEmpty(name))
        {
            throw new ArgumentException("Name is required");
        }

        if (string.IsNullOrEmpty(implementationHash))
        {
            throw new ArgumentException("Implementation hash is required");
        }

        var inputSchemaId = Guid.Empty;
        if (!string.IsNullOrEmpty(inputSchemaIdStr) && Guid.TryParse(inputSchemaIdStr, out var parsedInputSchemaId))
        {
            inputSchemaId = parsedInputSchemaId;
        }

        var outputSchemaId = Guid.Empty;
        if (!string.IsNullOrEmpty(outputSchemaIdStr) && Guid.TryParse(outputSchemaIdStr, out var parsedOutputSchemaId))
        {
            outputSchemaId = parsedOutputSchemaId;
        }

        var processor = new ProcessorEntityDto
        {
            Id = id,
            Version = version,
            Name = name,
            Description = description,
            InputSchemaId = inputSchemaId,
            OutputSchemaId = outputSchemaId,
            ImplementationHash = implementationHash
        };

        var updatedProcessor = await _processorClient.UpdateProcessorAsync(id, processor, cancellationToken);

        return new List<McpToolContent>
        {
            new McpToolContent
            {
                Type = "text",
                Text = JsonSerializer.Serialize(updatedProcessor, new JsonSerializerOptions { WriteIndented = true })
            }
        };
    }

    private async Task<List<McpToolContent>> ExecuteDeleteProcessorTool(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var idStr = arguments?.GetValueOrDefault("id")?.ToString();

        if (string.IsNullOrEmpty(idStr) || !Guid.TryParse(idStr, out var id))
        {
            throw new ArgumentException("Valid processor ID is required");
        }

        var deleted = await _processorClient.DeleteProcessorAsync(id, cancellationToken);

        return new List<McpToolContent>
        {
            new McpToolContent
            {
                Type = "text",
                Text = JsonSerializer.Serialize(new { deleted }, new JsonSerializerOptions { WriteIndented = true })
            }
        };
    }
}
