using Microsoft.Extensions.Logging;
using Shared.MCP.Interfaces;
using Shared.MCP.Models;
using System.Text.Json;

namespace MCP.Plugin.Services;

/// <summary>
/// Prompt provider for Plugin MCP operations
/// </summary>
public class PluginPromptProvider : IMcpPromptProvider
{
    private readonly IPluginManagerClient _pluginClient;
    private readonly ILogger<PluginPromptProvider> _logger;

    public PluginPromptProvider(IPluginManagerClient pluginClient, ILogger<PluginPromptProvider> logger)
    {
        _pluginClient = pluginClient;
        _logger = logger;
    }

    public Task<ListPromptsResponse> ListPromptsAsync(ListPromptsRequest request, CancellationToken cancellationToken = default)
    {
        var prompts = new List<McpPrompt>
        {
            new McpPrompt
            {
                Name = "analyze-plugin-distribution",
                Description = "Analyze plugin distribution across assemblies, versions, and validation patterns",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "focus", Description = "Focus area: assemblies, versions, validation, or all", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "compare-plugins",
                Description = "Compare multiple plugins for differences and similarities",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "pluginIds", Description = "Comma-separated plugin IDs or composite keys", Required = true },
                    new McpPromptArgument { Name = "criteria", Description = "Comparison criteria: configuration, performance, validation, or all", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "validate-plugin-integrity",
                Description = "Validate plugin configuration and assembly integrity",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "pluginId", Description = "Plugin ID or composite key to validate", Required = false },
                    new McpPromptArgument { Name = "checkLevel", Description = "Validation level: basic, detailed, or comprehensive", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "suggest-plugin-optimization",
                Description = "Suggest optimizations for plugin configuration and performance",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "optimizationGoal", Description = "Goal: performance, validation, maintainability, or all", Required = false },
                    new McpPromptArgument { Name = "scope", Description = "Scope: single plugin, assembly, or global", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "plugin-dependency-analysis",
                Description = "Analyze plugin dependencies and schema relationships",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "pluginId", Description = "Plugin ID or composite key for dependency analysis", Required = false },
                    new McpPromptArgument { Name = "analysisDepth", Description = "Analysis depth: direct, extended, or complete", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "plugin-migration-plan",
                Description = "Create migration plan for plugin version updates",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "sourceVersion", Description = "Source version to migrate from", Required = false },
                    new McpPromptArgument { Name = "targetVersion", Description = "Target version to migrate to", Required = false },
                    new McpPromptArgument { Name = "migrationStrategy", Description = "Strategy: conservative, balanced, or aggressive", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "plugin-performance-analysis",
                Description = "Analyze plugin performance characteristics and bottlenecks",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "timeframe", Description = "Analysis timeframe: recent, historical, or all", Required = false },
                    new McpPromptArgument { Name = "metrics", Description = "Metrics focus: timeout, validation, assembly, or all", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "plugin-troubleshooting",
                Description = "Troubleshoot plugin issues and provide solutions",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "issueType", Description = "Issue type: loading, validation, execution, or all", Required = false },
                    new McpPromptArgument { Name = "pluginId", Description = "Plugin ID or composite key with issues", Required = false }
                }
            }
        };

        return Task.FromResult(new ListPromptsResponse { Prompts = prompts });
    }

    public async Task<GetPromptResponse> GetPromptAsync(GetPromptRequest request, CancellationToken cancellationToken = default)
    {
        return request.Name switch
        {
            "analyze-plugin-distribution" => await GetAnalyzeDistributionPromptAsync(request.Arguments, cancellationToken),
            "compare-plugins" => await GetComparePluginsPromptAsync(request.Arguments, cancellationToken),
            "validate-plugin-integrity" => await GetValidateIntegrityPromptAsync(request.Arguments, cancellationToken),
            "suggest-plugin-optimization" => await GetOptimizationPromptAsync(request.Arguments, cancellationToken),
            "plugin-dependency-analysis" => await GetDependencyAnalysisPromptAsync(request.Arguments, cancellationToken),
            "plugin-migration-plan" => await GetMigrationPlanPromptAsync(request.Arguments, cancellationToken),
            "plugin-performance-analysis" => await GetPerformanceAnalysisPromptAsync(request.Arguments, cancellationToken),
            "plugin-troubleshooting" => await GetTroubleshootingPromptAsync(request.Arguments, cancellationToken),
            _ => new GetPromptResponse
            {
                Description = "Unknown prompt",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent { Type = "text", Text = $"Unknown prompt: {request.Name}" }
                    }
                }
            }
        };
    }

    /// <summary>
    /// Checks if a prompt exists
    /// </summary>
    public Task<bool> PromptExistsAsync(string name, CancellationToken cancellationToken = default)
    {
        var validPrompts = new[] {
            "analyze-plugin-distribution", "compare-plugins", "validate-plugin-integrity", "suggest-plugin-optimization",
            "plugin-dependency-analysis", "plugin-migration-plan", "plugin-performance-analysis", "plugin-troubleshooting"
        };
        return Task.FromResult(validPrompts.Contains(name));
    }

    private async Task<GetPromptResponse> GetAnalyzeDistributionPromptAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var focus = arguments?.GetValueOrDefault("focus")?.ToString() ?? "all";
        var plugins = await _pluginClient.GetAllPluginsAsync(cancellationToken);
        var pluginsJson = JsonSerializer.Serialize(plugins, new JsonSerializerOptions { WriteIndented = true });

        var prompt = $@"Analyze the plugin distribution with focus on '{focus}'. Here's the current plugin data:

{pluginsJson}

Please provide:
1. Distribution patterns across {(focus == "all" ? "assemblies, versions, and validation settings" : focus)}
2. Identification of potential imbalances or inconsistencies
3. Recommendations for better organization
4. Risk assessment for current distribution
5. Suggested improvements for maintainability and performance

Focus your analysis on {focus} aspects and provide actionable insights.";

        return new GetPromptResponse
        {
            Description = "Analyze plugin distribution",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent { Type = "text", Text = prompt }
                }
            }
        };
    }

    private async Task<GetPromptResponse> GetComparePluginsPromptAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var pluginIds = arguments?.GetValueOrDefault("pluginIds")?.ToString() ?? "";
        var criteria = arguments?.GetValueOrDefault("criteria")?.ToString() ?? "all";

        if (string.IsNullOrEmpty(pluginIds))
        {
            return new GetPromptResponse
            {
                Description = "Compare plugins",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent { Type = "text", Text = "Please provide plugin IDs or composite keys to compare." }
                    }
                }
            };
        }

        var ids = pluginIds.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(id => id.Trim()).ToList();
        var plugins = new List<PluginEntityDto>();

        foreach (var id in ids)
        {
            PluginEntityDto? plugin = null;
            
            if (Guid.TryParse(id, out var guid))
            {
                plugin = await _pluginClient.GetPluginByIdAsync(guid, cancellationToken);
            }
            else if (id.Contains('_'))
            {
                var parts = id.Split('_', 2);
                if (parts.Length == 2)
                {
                    plugin = await _pluginClient.GetPluginByCompositeKeyAsync(parts[0], parts[1], cancellationToken);
                }
            }

            if (plugin != null)
            {
                plugins.Add(plugin);
            }
        }

        if (plugins.Count == 0)
        {
            return new GetPromptResponse
            {
                Description = "Compare plugins",
                Messages = new List<McpPromptMessage>
                {
                    new McpPromptMessage
                    {
                        Role = "user",
                        Content = new McpPromptContent { Type = "text", Text = "No valid plugins found for the provided IDs." }
                    }
                }
            };
        }

        var pluginsJson = JsonSerializer.Serialize(plugins, new JsonSerializerOptions { WriteIndented = true });

        var prompt = $@"Compare these plugins based on '{criteria}' criteria:

{pluginsJson}

Please provide:
1. Key similarities and differences
2. Configuration comparison {(criteria == "all" || criteria == "configuration" ? "(detailed)" : "(summary)")}
3. Performance characteristics {(criteria == "all" || criteria == "performance" ? "(detailed)" : "(summary)")}
4. Validation settings comparison {(criteria == "all" || criteria == "validation" ? "(detailed)" : "(summary)")}
5. Recommendations for standardization
6. Potential compatibility issues

Focus on {criteria} aspects and highlight actionable insights.";

        return new GetPromptResponse
        {
            Description = "Compare plugins",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent { Type = "text", Text = prompt }
                }
            }
        };
    }

    private async Task<GetPromptResponse> GetValidateIntegrityPromptAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var pluginId = arguments?.GetValueOrDefault("pluginId")?.ToString();
        var checkLevel = arguments?.GetValueOrDefault("checkLevel")?.ToString() ?? "detailed";

        List<PluginEntityDto> plugins;
        string scope;

        if (!string.IsNullOrEmpty(pluginId))
        {
            PluginEntityDto? plugin = null;

            if (Guid.TryParse(pluginId, out var guid))
            {
                plugin = await _pluginClient.GetPluginByIdAsync(guid, cancellationToken);
            }
            else if (pluginId.Contains('_'))
            {
                var parts = pluginId.Split('_', 2);
                if (parts.Length == 2)
                {
                    plugin = await _pluginClient.GetPluginByCompositeKeyAsync(parts[0], parts[1], cancellationToken);
                }
            }

            plugins = plugin != null ? new List<PluginEntityDto> { plugin } : new List<PluginEntityDto>();
            scope = "specific plugin";
        }
        else
        {
            plugins = await _pluginClient.GetAllPluginsAsync(cancellationToken);
            scope = "all plugins";
        }

        var pluginsJson = JsonSerializer.Serialize(plugins, new JsonSerializerOptions { WriteIndented = true });

        var prompt = $@"Validate plugin integrity for {scope} at '{checkLevel}' level:

{pluginsJson}

Please provide:
1. Configuration validation results
2. Assembly path and type validation
3. Schema reference integrity
4. Validation setting consistency
5. Timeout configuration assessment
6. Potential runtime issues
7. Security considerations
8. Recommendations for fixes

Perform {checkLevel} validation and highlight critical issues.";

        return new GetPromptResponse
        {
            Description = "Validate plugin integrity",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent { Type = "text", Text = prompt }
                }
            }
        };
    }

    private async Task<GetPromptResponse> GetOptimizationPromptAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var optimizationGoal = arguments?.GetValueOrDefault("optimizationGoal")?.ToString() ?? "all";
        var scope = arguments?.GetValueOrDefault("scope")?.ToString() ?? "global";

        var plugins = await _pluginClient.GetAllPluginsAsync(cancellationToken);
        var pluginsJson = JsonSerializer.Serialize(plugins, new JsonSerializerOptions { WriteIndented = true });

        var prompt = $@"Suggest plugin optimizations for '{optimizationGoal}' goal with '{scope}' scope:

{pluginsJson}

Please provide:
1. Performance optimization opportunities {(optimizationGoal == "all" || optimizationGoal == "performance" ? "(detailed)" : "(summary)")}
2. Validation efficiency improvements {(optimizationGoal == "all" || optimizationGoal == "validation" ? "(detailed)" : "(summary)")}
3. Maintainability enhancements {(optimizationGoal == "all" || optimizationGoal == "maintainability" ? "(detailed)" : "(summary)")}
4. Configuration standardization suggestions
5. Assembly organization recommendations
6. Resource utilization improvements
7. Implementation roadmap
8. Risk assessment for changes

Focus on {optimizationGoal} aspects with {scope} scope and provide actionable recommendations.";

        return new GetPromptResponse
        {
            Description = "Suggest plugin optimization",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent { Type = "text", Text = prompt }
                }
            }
        };
    }

    private async Task<GetPromptResponse> GetDependencyAnalysisPromptAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var pluginId = arguments?.GetValueOrDefault("pluginId")?.ToString();
        var analysisDepth = arguments?.GetValueOrDefault("analysisDepth")?.ToString() ?? "extended";

        var plugins = await _pluginClient.GetAllPluginsAsync(cancellationToken);

        List<PluginEntityDto> targetPlugins;
        string analysisScope;

        if (!string.IsNullOrEmpty(pluginId))
        {
            PluginEntityDto? plugin = null;

            if (Guid.TryParse(pluginId, out var guid))
            {
                plugin = await _pluginClient.GetPluginByIdAsync(guid, cancellationToken);
            }
            else if (pluginId.Contains('_'))
            {
                var parts = pluginId.Split('_', 2);
                if (parts.Length == 2)
                {
                    plugin = await _pluginClient.GetPluginByCompositeKeyAsync(parts[0], parts[1], cancellationToken);
                }
            }

            targetPlugins = plugin != null ? new List<PluginEntityDto> { plugin } : new List<PluginEntityDto>();
            analysisScope = "specific plugin";
        }
        else
        {
            targetPlugins = plugins;
            analysisScope = "all plugins";
        }

        var allPluginsJson = JsonSerializer.Serialize(plugins, new JsonSerializerOptions { WriteIndented = true });
        var targetPluginsJson = JsonSerializer.Serialize(targetPlugins, new JsonSerializerOptions { WriteIndented = true });

        var prompt = $@"Analyze plugin dependencies for {analysisScope} at '{analysisDepth}' depth:

Target plugins:
{targetPluginsJson}

All plugins context:
{allPluginsJson}

Please provide:
1. Schema dependency mapping
2. Assembly relationship analysis
3. Version compatibility assessment
4. Circular dependency detection
5. Impact analysis for changes
6. Dependency optimization opportunities
7. Risk assessment for dependency changes
8. Recommendations for dependency management

Perform {analysisDepth} analysis and highlight critical dependencies.";

        return new GetPromptResponse
        {
            Description = "Plugin dependency analysis",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent { Type = "text", Text = prompt }
                }
            }
        };
    }

    private async Task<GetPromptResponse> GetMigrationPlanPromptAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var sourceVersion = arguments?.GetValueOrDefault("sourceVersion")?.ToString();
        var targetVersion = arguments?.GetValueOrDefault("targetVersion")?.ToString();
        var migrationStrategy = arguments?.GetValueOrDefault("migrationStrategy")?.ToString() ?? "balanced";

        var plugins = await _pluginClient.GetAllPluginsAsync(cancellationToken);
        var pluginsJson = JsonSerializer.Serialize(plugins, new JsonSerializerOptions { WriteIndented = true });

        var versionFilter = "";
        if (!string.IsNullOrEmpty(sourceVersion))
        {
            versionFilter = $" focusing on migration from version '{sourceVersion}'";
            if (!string.IsNullOrEmpty(targetVersion))
            {
                versionFilter += $" to version '{targetVersion}'";
            }
        }

        var prompt = $@"Create plugin migration plan{versionFilter} using '{migrationStrategy}' strategy:

{pluginsJson}

Please provide:
1. Migration scope and affected plugins
2. Version compatibility analysis
3. Breaking changes assessment
4. Migration sequence and dependencies
5. Risk mitigation strategies
6. Rollback procedures
7. Testing recommendations
8. Timeline and resource estimates

Use {migrationStrategy} migration strategy and provide detailed implementation steps.";

        return new GetPromptResponse
        {
            Description = "Plugin migration plan",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent { Type = "text", Text = prompt }
                }
            }
        };
    }

    private async Task<GetPromptResponse> GetPerformanceAnalysisPromptAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var timeframe = arguments?.GetValueOrDefault("timeframe")?.ToString() ?? "recent";
        var metrics = arguments?.GetValueOrDefault("metrics")?.ToString() ?? "all";

        var plugins = await _pluginClient.GetAllPluginsAsync(cancellationToken);
        var pluginsJson = JsonSerializer.Serialize(plugins, new JsonSerializerOptions { WriteIndented = true });

        var prompt = $@"Analyze plugin performance for '{timeframe}' timeframe focusing on '{metrics}' metrics:

{pluginsJson}

Please provide:
1. Timeout configuration analysis {(metrics == "all" || metrics == "timeout" ? "(detailed)" : "(summary)")}
2. Validation performance impact {(metrics == "all" || metrics == "validation" ? "(detailed)" : "(summary)")}
3. Assembly loading characteristics {(metrics == "all" || metrics == "assembly" ? "(detailed)" : "(summary)")}
4. Resource utilization patterns
5. Performance bottleneck identification
6. Optimization opportunities
7. Monitoring recommendations
8. Performance improvement roadmap

Focus on {metrics} metrics for {timeframe} timeframe and provide actionable insights.";

        return new GetPromptResponse
        {
            Description = "Plugin performance analysis",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent { Type = "text", Text = prompt }
                }
            }
        };
    }

    private async Task<GetPromptResponse> GetTroubleshootingPromptAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var issueType = arguments?.GetValueOrDefault("issueType")?.ToString() ?? "all";
        var pluginId = arguments?.GetValueOrDefault("pluginId")?.ToString();

        List<PluginEntityDto> plugins;
        string troubleshootingScope;

        if (!string.IsNullOrEmpty(pluginId))
        {
            PluginEntityDto? plugin = null;

            if (Guid.TryParse(pluginId, out var guid))
            {
                plugin = await _pluginClient.GetPluginByIdAsync(guid, cancellationToken);
            }
            else if (pluginId.Contains('_'))
            {
                var parts = pluginId.Split('_', 2);
                if (parts.Length == 2)
                {
                    plugin = await _pluginClient.GetPluginByCompositeKeyAsync(parts[0], parts[1], cancellationToken);
                }
            }

            plugins = plugin != null ? new List<PluginEntityDto> { plugin } : new List<PluginEntityDto>();
            troubleshootingScope = "specific plugin";
        }
        else
        {
            plugins = await _pluginClient.GetAllPluginsAsync(cancellationToken);
            troubleshootingScope = "all plugins";
        }

        var pluginsJson = JsonSerializer.Serialize(plugins, new JsonSerializerOptions { WriteIndented = true });

        var prompt = $@"Troubleshoot plugin issues for {troubleshootingScope} focusing on '{issueType}' issues:

{pluginsJson}

Please provide:
1. Issue identification and classification {(issueType == "all" ? "(all types)" : $"({issueType} focus)")}
2. Root cause analysis
3. Common problem patterns
4. Step-by-step troubleshooting procedures
5. Quick fixes and workarounds
6. Long-term solutions
7. Prevention strategies
8. Monitoring and alerting recommendations

Focus on {issueType} issues and provide practical troubleshooting guidance.";

        return new GetPromptResponse
        {
            Description = "Plugin troubleshooting",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent { Type = "text", Text = prompt }
                }
            }
        };
    }
}
