using Microsoft.Extensions.Logging;
using Shared.MCP.Interfaces;
using Shared.MCP.Models;
using System.Text.Json;

namespace MCP.Plugin.Services;

/// <summary>
/// Tool provider for Plugin MCP operations
/// </summary>
public class PluginToolProvider : IMcpToolProvider
{
    private readonly IPluginManagerClient _pluginClient;
    private readonly ILogger<PluginToolProvider> _logger;

    public PluginToolProvider(IPluginManagerClient pluginClient, ILogger<PluginToolProvider> logger)
    {
        _pluginClient = pluginClient;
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
                    Name = "get-plugin",
                    Description = "Get a plugin by ID or composite key (version_name)",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            id = new { type = "string", description = "Plugin ID (GUID)" },
                            compositeKey = new { type = "string", description = "Composite key in format 'version_name'" }
                        }
                    }
                },
                new McpTool
                {
                    Name = "list-plugins",
                    Description = "List plugins with optional filtering",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            version = new { type = "string", description = "Filter by version" },
                            name = new { type = "string", description = "Filter by name" },
                            inputSchemaId = new { type = "string", description = "Filter by input schema ID" },
                            outputSchemaId = new { type = "string", description = "Filter by output schema ID" },
                            isStateless = new { type = "boolean", description = "Filter by stateless flag" }
                        }
                    }
                },
                new McpTool
                {
                    Name = "validate-plugin",
                    Description = "Validate a plugin configuration",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            plugin = new { type = "object", description = "Plugin object to validate" }
                        },
                        required = new[] { "plugin" }
                    }
                },
                new McpTool
                {
                    Name = "search-plugins",
                    Description = "Search plugins with advanced filtering",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            query = new { type = "string", description = "Search query" },
                            version = new { type = "string", description = "Filter by version" },
                            assemblyName = new { type = "string", description = "Filter by assembly name" },
                            typeName = new { type = "string", description = "Filter by type name" },
                            enableInputValidation = new { type = "boolean", description = "Filter by input validation enabled" },
                            enableOutputValidation = new { type = "boolean", description = "Filter by output validation enabled" }
                        }
                    }
                },
                new McpTool
                {
                    Name = "get-paged-plugins",
                    Description = "Get plugins with pagination",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            page = new { type = "integer", description = "Page number (1-based)", minimum = 1 },
                            pageSize = new { type = "integer", description = "Items per page", minimum = 1, maximum = 100 }
                        },
                        required = new[] { "page", "pageSize" }
                    }
                },
                new McpTool
                {
                    Name = "get-plugins-by-input-schema",
                    Description = "Get plugins by input schema ID",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            inputSchemaId = new { type = "string", description = "Input schema ID (GUID)" }
                        },
                        required = new[] { "inputSchemaId" }
                    }
                },
                new McpTool
                {
                    Name = "get-plugins-by-output-schema",
                    Description = "Get plugins by output schema ID",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            outputSchemaId = new { type = "string", description = "Output schema ID (GUID)" }
                        },
                        required = new[] { "outputSchemaId" }
                    }
                },
                new McpTool
                {
                    Name = "check-plugin-exists",
                    Description = "Check if a plugin exists by ID",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            id = new { type = "string", description = "Plugin ID (GUID)" }
                        },
                        required = new[] { "id" }
                    }
                },
                new McpTool
                {
                    Name = "create-plugin",
                    Description = "Create a new plugin",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            plugin = new { type = "object", description = "Plugin object to create" }
                        },
                        required = new[] { "plugin" }
                    }
                },
                new McpTool
                {
                    Name = "update-plugin",
                    Description = "Update an existing plugin",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            plugin = new { type = "object", description = "Plugin object to update" }
                        },
                        required = new[] { "plugin" }
                    }
                },
                new McpTool
                {
                    Name = "delete-plugin",
                    Description = "Delete a plugin by ID",
                    InputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            id = new { type = "string", description = "Plugin ID (GUID)" }
                        },
                        required = new[] { "id" }
                    }
                }
            }
        });
    }

    public async Task<CallToolResponse> CallToolAsync(CallToolRequest request, CancellationToken cancellationToken = default)
    {
        return request.Name switch
        {
            "get-plugin" => await GetPluginAsync(request.Arguments, cancellationToken),
            "list-plugins" => await ListPluginsAsync(request.Arguments, cancellationToken),
            "validate-plugin" => await ValidatePluginAsync(request.Arguments, cancellationToken),
            "search-plugins" => await SearchPluginsAsync(request.Arguments, cancellationToken),
            "get-paged-plugins" => await GetPagedPluginsAsync(request.Arguments, cancellationToken),
            "get-plugins-by-input-schema" => await GetPluginsByInputSchemaAsync(request.Arguments, cancellationToken),
            "get-plugins-by-output-schema" => await GetPluginsByOutputSchemaAsync(request.Arguments, cancellationToken),
            "check-plugin-exists" => await CheckPluginExistsAsync(request.Arguments, cancellationToken),
            "create-plugin" => await CreatePluginAsync(request.Arguments, cancellationToken),
            "update-plugin" => await UpdatePluginAsync(request.Arguments, cancellationToken),
            "delete-plugin" => await DeletePluginAsync(request.Arguments, cancellationToken),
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

    private async Task<CallToolResponse> GetPluginAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        try
        {
            var id = arguments?.GetValueOrDefault("id")?.ToString();
            var compositeKey = arguments?.GetValueOrDefault("compositeKey")?.ToString();

            PluginEntityDto? plugin = null;

            if (!string.IsNullOrEmpty(id) && Guid.TryParse(id, out var pluginId))
            {
                plugin = await _pluginClient.GetPluginByIdAsync(pluginId, cancellationToken);
            }
            else if (!string.IsNullOrEmpty(compositeKey))
            {
                var parts = compositeKey.Split('_', 2);
                if (parts.Length == 2)
                {
                    plugin = await _pluginClient.GetPluginByCompositeKeyAsync(parts[0], parts[1], cancellationToken);
                }
            }

            if (plugin == null)
            {
                return new CallToolResponse
                {
                    Content = new List<McpToolContent>
                    {
                        new McpToolContent { Type = "text", Text = "Plugin not found" }
                    }
                };
            }

            var pluginJson = JsonSerializer.Serialize(plugin, new JsonSerializerOptions { WriteIndented = true });
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = pluginJson }
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting plugin");
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = $"Error: {ex.Message}" }
                },
                IsError = true
            };
        }
    }

    private async Task<CallToolResponse> ListPluginsAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        try
        {
            var version = arguments?.GetValueOrDefault("version")?.ToString();
            var name = arguments?.GetValueOrDefault("name")?.ToString();
            var inputSchemaIdStr = arguments?.GetValueOrDefault("inputSchemaId")?.ToString();
            var outputSchemaIdStr = arguments?.GetValueOrDefault("outputSchemaId")?.ToString();
            var isStatelessStr = arguments?.GetValueOrDefault("isStateless")?.ToString();

            List<PluginEntityDto> plugins;

            if (!string.IsNullOrEmpty(version))
            {
                plugins = await _pluginClient.GetPluginsByVersionAsync(version, cancellationToken);
            }
            else if (!string.IsNullOrEmpty(name))
            {
                plugins = await _pluginClient.GetPluginsByNameAsync(name, cancellationToken);
            }
            else if (!string.IsNullOrEmpty(inputSchemaIdStr) && Guid.TryParse(inputSchemaIdStr, out var inputSchemaId))
            {
                plugins = await _pluginClient.GetPluginsByInputSchemaAsync(inputSchemaId, cancellationToken);
            }
            else if (!string.IsNullOrEmpty(outputSchemaIdStr) && Guid.TryParse(outputSchemaIdStr, out var outputSchemaId))
            {
                plugins = await _pluginClient.GetPluginsByOutputSchemaAsync(outputSchemaId, cancellationToken);
            }
            else
            {
                plugins = await _pluginClient.GetAllPluginsAsync(cancellationToken);
            }

            // Apply stateless filter if specified
            if (!string.IsNullOrEmpty(isStatelessStr) && bool.TryParse(isStatelessStr, out var isStateless))
            {
                plugins = plugins.Where(p => p.IsStateless == isStateless).ToList();
            }

            var pluginsJson = JsonSerializer.Serialize(plugins, new JsonSerializerOptions { WriteIndented = true });
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = pluginsJson }
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing plugins");
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = $"Error: {ex.Message}" }
                },
                IsError = true
            };
        }
    }

    private async Task<CallToolResponse> ValidatePluginAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        try
        {
            var pluginObj = arguments?.GetValueOrDefault("plugin");
            if (pluginObj == null)
            {
                return new CallToolResponse
                {
                    Content = new List<McpToolContent>
                    {
                        new McpToolContent { Type = "text", Text = "Plugin object is required" }
                    },
                    IsError = true
                };
            }

            var pluginJson = JsonSerializer.Serialize(pluginObj);
            var plugin = JsonSerializer.Deserialize<PluginEntityDto>(pluginJson);

            if (plugin == null)
            {
                return new CallToolResponse
                {
                    Content = new List<McpToolContent>
                    {
                        new McpToolContent { Type = "text", Text = "Invalid plugin object" }
                    },
                    IsError = true
                };
            }

            var isValid = await _pluginClient.ValidatePluginAsync(plugin, cancellationToken);

            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = $"Plugin validation result: {(isValid ? "Valid" : "Invalid")}" }
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating plugin");
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = $"Error: {ex.Message}" }
                },
                IsError = true
            };
        }
    }

    private async Task<CallToolResponse> SearchPluginsAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        try
        {
            var query = arguments?.GetValueOrDefault("query")?.ToString() ?? "";
            var version = arguments?.GetValueOrDefault("version")?.ToString();
            var assemblyName = arguments?.GetValueOrDefault("assemblyName")?.ToString();
            var typeName = arguments?.GetValueOrDefault("typeName")?.ToString();
            var enableInputValidationStr = arguments?.GetValueOrDefault("enableInputValidation")?.ToString();
            var enableOutputValidationStr = arguments?.GetValueOrDefault("enableOutputValidation")?.ToString();

            var plugins = await _pluginClient.GetAllPluginsAsync(cancellationToken);

            // Apply filters
            if (!string.IsNullOrEmpty(query))
            {
                plugins = plugins.Where(p =>
                    p.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    p.Description?.Contains(query, StringComparison.OrdinalIgnoreCase) == true ||
                    p.TypeName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    p.AssemblyName.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (!string.IsNullOrEmpty(version))
            {
                plugins = plugins.Where(p => p.Version.Equals(version, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (!string.IsNullOrEmpty(assemblyName))
            {
                plugins = plugins.Where(p => p.AssemblyName.Contains(assemblyName, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (!string.IsNullOrEmpty(typeName))
            {
                plugins = plugins.Where(p => p.TypeName.Contains(typeName, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (!string.IsNullOrEmpty(enableInputValidationStr) && bool.TryParse(enableInputValidationStr, out var enableInputValidation))
            {
                plugins = plugins.Where(p => p.EnableInputValidation == enableInputValidation).ToList();
            }

            if (!string.IsNullOrEmpty(enableOutputValidationStr) && bool.TryParse(enableOutputValidationStr, out var enableOutputValidation))
            {
                plugins = plugins.Where(p => p.EnableOutputValidation == enableOutputValidation).ToList();
            }

            var pluginsJson = JsonSerializer.Serialize(plugins, new JsonSerializerOptions { WriteIndented = true });
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = pluginsJson }
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching plugins");
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = $"Error: {ex.Message}" }
                },
                IsError = true
            };
        }
    }

    private async Task<CallToolResponse> GetPagedPluginsAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        try
        {
            var pageStr = arguments?.GetValueOrDefault("page")?.ToString();
            var pageSizeStr = arguments?.GetValueOrDefault("pageSize")?.ToString();

            if (!int.TryParse(pageStr, out var page) || page < 1)
            {
                return new CallToolResponse
                {
                    Content = new List<McpToolContent>
                    {
                        new McpToolContent { Type = "text", Text = "Invalid page number. Must be >= 1." }
                    },
                    IsError = true
                };
            }

            if (!int.TryParse(pageSizeStr, out var pageSize) || pageSize < 1 || pageSize > 100)
            {
                return new CallToolResponse
                {
                    Content = new List<McpToolContent>
                    {
                        new McpToolContent { Type = "text", Text = "Invalid page size. Must be between 1 and 100." }
                    },
                    IsError = true
                };
            }

            var (plugins, totalCount) = await _pluginClient.GetPagedPluginsAsync(page, pageSize, cancellationToken);

            var result = new
            {
                Items = plugins,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
            };

            var resultJson = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = resultJson }
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting paged plugins");
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = $"Error: {ex.Message}" }
                },
                IsError = true
            };
        }
    }

    private async Task<CallToolResponse> GetPluginsByInputSchemaAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        try
        {
            var inputSchemaIdStr = arguments?.GetValueOrDefault("inputSchemaId")?.ToString();

            if (!Guid.TryParse(inputSchemaIdStr, out var inputSchemaId))
            {
                return new CallToolResponse
                {
                    Content = new List<McpToolContent>
                    {
                        new McpToolContent { Type = "text", Text = "Invalid input schema ID format" }
                    },
                    IsError = true
                };
            }

            var plugins = await _pluginClient.GetPluginsByInputSchemaAsync(inputSchemaId, cancellationToken);
            var pluginsJson = JsonSerializer.Serialize(plugins, new JsonSerializerOptions { WriteIndented = true });

            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = pluginsJson }
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting plugins by input schema");
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = $"Error: {ex.Message}" }
                },
                IsError = true
            };
        }
    }

    private async Task<CallToolResponse> GetPluginsByOutputSchemaAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        try
        {
            var outputSchemaIdStr = arguments?.GetValueOrDefault("outputSchemaId")?.ToString();

            if (!Guid.TryParse(outputSchemaIdStr, out var outputSchemaId))
            {
                return new CallToolResponse
                {
                    Content = new List<McpToolContent>
                    {
                        new McpToolContent { Type = "text", Text = "Invalid output schema ID format" }
                    },
                    IsError = true
                };
            }

            var plugins = await _pluginClient.GetPluginsByOutputSchemaAsync(outputSchemaId, cancellationToken);
            var pluginsJson = JsonSerializer.Serialize(plugins, new JsonSerializerOptions { WriteIndented = true });

            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = pluginsJson }
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting plugins by output schema");
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = $"Error: {ex.Message}" }
                },
                IsError = true
            };
        }
    }

    private async Task<CallToolResponse> CheckPluginExistsAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        try
        {
            var idStr = arguments?.GetValueOrDefault("id")?.ToString();

            if (!Guid.TryParse(idStr, out var id))
            {
                return new CallToolResponse
                {
                    Content = new List<McpToolContent>
                    {
                        new McpToolContent { Type = "text", Text = "Invalid plugin ID format" }
                    },
                    IsError = true
                };
            }

            var exists = await _pluginClient.PluginExistsAsync(id, cancellationToken);

            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = $"Plugin exists: {exists}" }
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking plugin existence");
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = $"Error: {ex.Message}" }
                },
                IsError = true
            };
        }
    }

    private async Task<CallToolResponse> CreatePluginAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        try
        {
            var pluginObj = arguments?.GetValueOrDefault("plugin");
            if (pluginObj == null)
            {
                return new CallToolResponse
                {
                    Content = new List<McpToolContent>
                    {
                        new McpToolContent { Type = "text", Text = "Plugin object is required" }
                    },
                    IsError = true
                };
            }

            var pluginJson = JsonSerializer.Serialize(pluginObj);
            var plugin = JsonSerializer.Deserialize<PluginEntityDto>(pluginJson);

            if (plugin == null)
            {
                return new CallToolResponse
                {
                    Content = new List<McpToolContent>
                    {
                        new McpToolContent { Type = "text", Text = "Invalid plugin object" }
                    },
                    IsError = true
                };
            }

            var created = await _pluginClient.CreatePluginAsync(plugin, cancellationToken);
            var createdJson = JsonSerializer.Serialize(created, new JsonSerializerOptions { WriteIndented = true });

            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = $"Plugin created successfully:\n{createdJson}" }
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating plugin");
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = $"Error: {ex.Message}" }
                },
                IsError = true
            };
        }
    }

    private async Task<CallToolResponse> UpdatePluginAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        try
        {
            var pluginObj = arguments?.GetValueOrDefault("plugin");
            if (pluginObj == null)
            {
                return new CallToolResponse
                {
                    Content = new List<McpToolContent>
                    {
                        new McpToolContent { Type = "text", Text = "Plugin object is required" }
                    },
                    IsError = true
                };
            }

            var pluginJson = JsonSerializer.Serialize(pluginObj);
            var plugin = JsonSerializer.Deserialize<PluginEntityDto>(pluginJson);

            if (plugin == null)
            {
                return new CallToolResponse
                {
                    Content = new List<McpToolContent>
                    {
                        new McpToolContent { Type = "text", Text = "Invalid plugin object" }
                    },
                    IsError = true
                };
            }

            var updated = await _pluginClient.UpdatePluginAsync(plugin, cancellationToken);
            var updatedJson = JsonSerializer.Serialize(updated, new JsonSerializerOptions { WriteIndented = true });

            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = $"Plugin updated successfully:\n{updatedJson}" }
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating plugin");
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = $"Error: {ex.Message}" }
                },
                IsError = true
            };
        }
    }

    private async Task<CallToolResponse> DeletePluginAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        try
        {
            var idStr = arguments?.GetValueOrDefault("id")?.ToString();

            if (!Guid.TryParse(idStr, out var id))
            {
                return new CallToolResponse
                {
                    Content = new List<McpToolContent>
                    {
                        new McpToolContent { Type = "text", Text = "Invalid plugin ID format" }
                    },
                    IsError = true
                };
            }

            var deleted = await _pluginClient.DeletePluginAsync(id, cancellationToken);

            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = $"Plugin deletion result: {(deleted ? "Success" : "Failed")}" }
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting plugin");
            return new CallToolResponse
            {
                Content = new List<McpToolContent>
                {
                    new McpToolContent { Type = "text", Text = $"Error: {ex.Message}" }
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
            "get-plugin", "list-plugins", "validate-plugin", "search-plugins",
            "get-paged-plugins", "get-plugins-by-input-schema", "get-plugins-by-output-schema", "check-plugin-exists",
            "create-plugin", "update-plugin", "delete-plugin"
        };
        return Task.FromResult(validTools.Contains(name));
    }
}
