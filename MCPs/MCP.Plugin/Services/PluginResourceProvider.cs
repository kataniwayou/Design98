using Microsoft.Extensions.Logging;
using Shared.MCP.Interfaces;
using Shared.MCP.Models;
using System.Text.Json;

namespace MCP.Plugin.Services;

/// <summary>
/// Resource provider for Plugin MCP operations
/// </summary>
public class PluginResourceProvider : IMcpResourceProvider
{
    private readonly IPluginManagerClient _pluginClient;
    private readonly ILogger<PluginResourceProvider> _logger;

    public PluginResourceProvider(IPluginManagerClient pluginClient, ILogger<PluginResourceProvider> logger)
    {
        _pluginClient = pluginClient;
        _logger = logger;
    }

    public Task<ListResourcesResponse> ListResourcesAsync(ListResourcesRequest request, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new ListResourcesResponse
        {
            Resources = new List<McpResource>
            {
                new McpResource
                {
                    Uri = "plugin://all",
                    Name = "All Plugins",
                    Description = "Complete list of all plugins in the system",
                    MimeType = "application/json"
                },
                new McpResource
                {
                    Uri = "plugin://statistics",
                    Name = "Plugin Statistics",
                    Description = "Statistical information about plugins",
                    MimeType = "application/json"
                },
                new McpResource
                {
                    Uri = "plugin://schema-analysis",
                    Name = "Schema Analysis",
                    Description = "Analysis of plugin schema usage and validation patterns",
                    MimeType = "application/json"
                },
                new McpResource
                {
                    Uri = "plugin://assembly-mapping",
                    Name = "Assembly Mapping",
                    Description = "Mapping of plugins to their assemblies and types",
                    MimeType = "application/json"
                }
            }
        });
    }

    public async Task<ReadResourceResponse> ReadResourceAsync(ReadResourceRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            if (!request.Uri.StartsWith("plugin://"))
            {
                return new ReadResourceResponse
                {
                    Contents = new List<McpResourceContent>
                    {
                        new McpResourceContent
                        {
                            Uri = request.Uri,
                            MimeType = "text/plain",
                            Text = "Invalid resource URI. Must start with 'plugin://'"
                        }
                    }
                };
            }

            var resourcePath = request.Uri.Substring("plugin://".Length);

            return resourcePath switch
            {
                "all" => await GetAllPluginsResourceAsync(cancellationToken),
                "statistics" => await GetPluginStatisticsResourceAsync(cancellationToken),
                "schema-analysis" => await GetSchemaAnalysisResourceAsync(cancellationToken),
                "assembly-mapping" => await GetAssemblyMappingResourceAsync(cancellationToken),
                _ => await GetSpecificPluginResourceAsync(resourcePath, request.Uri, cancellationToken)
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reading plugin resource: {Uri}", request.Uri);
            return new ReadResourceResponse
            {
                Contents = new List<McpResourceContent>
                {
                    new McpResourceContent
                    {
                        Uri = request.Uri,
                        MimeType = "text/plain",
                        Text = $"Error reading resource: {ex.Message}"
                    }
                }
            };
        }
    }

    private async Task<ReadResourceResponse> GetAllPluginsResourceAsync(CancellationToken cancellationToken)
    {
        var plugins = await _pluginClient.GetAllPluginsAsync(cancellationToken);
        var pluginsJson = JsonSerializer.Serialize(plugins, new JsonSerializerOptions { WriteIndented = true });

        return new ReadResourceResponse
        {
            Contents = new List<McpResourceContent>
            {
                new McpResourceContent
                {
                    Uri = "plugin://all",
                    MimeType = "application/json",
                    Text = pluginsJson
                }
            }
        };
    }

    private async Task<ReadResourceResponse> GetPluginStatisticsResourceAsync(CancellationToken cancellationToken)
    {
        var plugins = await _pluginClient.GetAllPluginsAsync(cancellationToken);

        var statistics = new
        {
            TotalPlugins = plugins.Count,
            StatelessPlugins = plugins.Count(p => p.IsStateless),
            StatefulPlugins = plugins.Count(p => !p.IsStateless),
            InputValidationEnabled = plugins.Count(p => p.EnableInputValidation),
            OutputValidationEnabled = plugins.Count(p => p.EnableOutputValidation),
            UniqueAssemblies = plugins.Select(p => p.AssemblyName).Distinct().Count(),
            UniqueVersions = plugins.Select(p => p.Version).Distinct().Count(),
            AverageExecutionTimeout = plugins.Average(p => p.ExecutionTimeoutMs),
            VersionDistribution = plugins.GroupBy(p => p.Version)
                .Select(g => new { Version = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count),
            AssemblyDistribution = plugins.GroupBy(p => p.AssemblyName)
                .Select(g => new { Assembly = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
        };

        var statisticsJson = JsonSerializer.Serialize(statistics, new JsonSerializerOptions { WriteIndented = true });

        return new ReadResourceResponse
        {
            Contents = new List<McpResourceContent>
            {
                new McpResourceContent
                {
                    Uri = "plugin://statistics",
                    MimeType = "application/json",
                    Text = statisticsJson
                }
            }
        };
    }

    private async Task<ReadResourceResponse> GetSchemaAnalysisResourceAsync(CancellationToken cancellationToken)
    {
        var plugins = await _pluginClient.GetAllPluginsAsync(cancellationToken);

        var schemaAnalysis = new
        {
            InputSchemaUsage = plugins.GroupBy(p => p.InputSchemaId)
                .Where(g => g.Key != Guid.Empty)
                .Select(g => new { SchemaId = g.Key, PluginCount = g.Count(), Plugins = g.Select(p => p.CompositeKey) })
                .OrderByDescending(x => x.PluginCount),
            OutputSchemaUsage = plugins.GroupBy(p => p.OutputSchemaId)
                .Where(g => g.Key != Guid.Empty)
                .Select(g => new { SchemaId = g.Key, PluginCount = g.Count(), Plugins = g.Select(p => p.CompositeKey) })
                .OrderByDescending(x => x.PluginCount),
            ValidationPatterns = new
            {
                BothValidationEnabled = plugins.Count(p => p.EnableInputValidation && p.EnableOutputValidation),
                OnlyInputValidation = plugins.Count(p => p.EnableInputValidation && !p.EnableOutputValidation),
                OnlyOutputValidation = plugins.Count(p => !p.EnableInputValidation && p.EnableOutputValidation),
                NoValidation = plugins.Count(p => !p.EnableInputValidation && !p.EnableOutputValidation)
            },
            OrphanedPlugins = plugins.Where(p => p.InputSchemaId == Guid.Empty && p.OutputSchemaId == Guid.Empty)
                .Select(p => p.CompositeKey)
        };

        var analysisJson = JsonSerializer.Serialize(schemaAnalysis, new JsonSerializerOptions { WriteIndented = true });

        return new ReadResourceResponse
        {
            Contents = new List<McpResourceContent>
            {
                new McpResourceContent
                {
                    Uri = "plugin://schema-analysis",
                    MimeType = "application/json",
                    Text = analysisJson
                }
            }
        };
    }

    private async Task<ReadResourceResponse> GetAssemblyMappingResourceAsync(CancellationToken cancellationToken)
    {
        var plugins = await _pluginClient.GetAllPluginsAsync(cancellationToken);

        var assemblyMapping = plugins.GroupBy(p => new { p.AssemblyBasePath, p.AssemblyName, p.AssemblyVersion })
            .Select(g => new
            {
                AssemblyBasePath = g.Key.AssemblyBasePath,
                AssemblyName = g.Key.AssemblyName,
                AssemblyVersion = g.Key.AssemblyVersion,
                PluginCount = g.Count(),
                Plugins = g.Select(p => new
                {
                    CompositeKey = p.CompositeKey,
                    TypeName = p.TypeName,
                    IsStateless = p.IsStateless,
                    ExecutionTimeoutMs = p.ExecutionTimeoutMs
                }).OrderBy(p => p.CompositeKey)
            })
            .OrderBy(x => x.AssemblyName)
            .ThenBy(x => x.AssemblyVersion);

        var mappingJson = JsonSerializer.Serialize(assemblyMapping, new JsonSerializerOptions { WriteIndented = true });

        return new ReadResourceResponse
        {
            Contents = new List<McpResourceContent>
            {
                new McpResourceContent
                {
                    Uri = "plugin://assembly-mapping",
                    MimeType = "application/json",
                    Text = mappingJson
                }
            }
        };
    }

    private async Task<ReadResourceResponse> GetSpecificPluginResourceAsync(string resourcePath, string uri, CancellationToken cancellationToken)
    {
        // Check if it's a specific plugin by composite key
        var parts = resourcePath.Split('_', 2);
        if (parts.Length == 2)
        {
            var plugin = await _pluginClient.GetPluginByCompositeKeyAsync(parts[0], parts[1], cancellationToken);
            if (plugin != null)
            {
                var pluginJson = JsonSerializer.Serialize(plugin, new JsonSerializerOptions { WriteIndented = true });
                return new ReadResourceResponse
                {
                    Contents = new List<McpResourceContent>
                    {
                        new McpResourceContent
                        {
                            Uri = uri,
                            MimeType = "application/json",
                            Text = pluginJson
                        }
                    }
                };
            }
        }

        return new ReadResourceResponse
        {
            Contents = new List<McpResourceContent>
            {
                new McpResourceContent
                {
                    Uri = uri,
                    MimeType = "text/plain",
                    Text = "Plugin resource not found"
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
            if (!uri.StartsWith("plugin://"))
                return false;

            var resourcePath = uri.Substring("plugin://".Length);

            switch (resourcePath)
            {
                case "all":
                case "statistics":
                case "schema-analysis":
                case "assembly-mapping":
                    return true;
                default:
                    // Check if it's a specific plugin by composite key
                    var parts = resourcePath.Split('_', 2);
                    if (parts.Length == 2)
                    {
                        var plugin = await _pluginClient.GetPluginByCompositeKeyAsync(parts[0], parts[1], cancellationToken);
                        return plugin != null;
                    }
                    return false;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if plugin resource exists: {Uri}", uri);
            return false;
        }
    }
}
