using Microsoft.Extensions.Logging;
using Shared.MCP.Interfaces;
using Shared.MCP.Models;

namespace MCP.Delivery.Services;

/// <summary>
/// Provides MCP prompts for delivery management operations
/// </summary>
public class DeliveryPromptProvider : IMcpPromptProvider
{
    private readonly IDeliveryManagerClient _deliveryClient;
    private readonly ILogger<DeliveryPromptProvider> _logger;

    public DeliveryPromptProvider(IDeliveryManagerClient deliveryClient, ILogger<DeliveryPromptProvider> logger)
    {
        _deliveryClient = deliveryClient;
        _logger = logger;
    }

    /// <summary>
    /// Lists all available delivery prompts
    /// </summary>
    public Task<ListPromptsResponse> ListPromptsAsync(ListPromptsRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Listing delivery prompts");

        var prompts = new List<McpPrompt>
        {
            new McpPrompt
            {
                Name = "analyze-delivery",
                Description = "Analyze a delivery payload for structure, patterns, and potential issues",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "delivery_id", Description = "ID of the delivery to analyze", Required = false },
                    new McpPromptArgument { Name = "composite_key", Description = "Composite key (version_name) of the delivery to analyze", Required = false },
                    new McpPromptArgument { Name = "payload", Description = "Delivery payload to analyze directly", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "compare-deliveries",
                Description = "Compare two delivery payloads and identify differences",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "delivery1", Description = "ID or composite key of the first delivery", Required = true },
                    new McpPromptArgument { Name = "delivery2", Description = "ID or composite key of the second delivery", Required = true }
                }
            },
            new McpPrompt
            {
                Name = "validate-delivery-payload",
                Description = "Validate a delivery payload against its schema and provide detailed feedback",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "delivery_id", Description = "ID of the delivery to validate", Required = false },
                    new McpPromptArgument { Name = "payload", Description = "Payload content to validate", Required = false },
                    new McpPromptArgument { Name = "schema_id", Description = "Schema ID to validate against", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "suggest-delivery-improvements",
                Description = "Analyze a delivery and suggest improvements for payload structure and content",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "delivery_id", Description = "ID of the delivery to analyze", Required = false },
                    new McpPromptArgument { Name = "composite_key", Description = "Composite key of the delivery to analyze", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "delivery-usage-patterns",
                Description = "Analyze delivery usage patterns and identify trends across versions and schemas",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "schema_id", Description = "Focus analysis on deliveries using this schema", Required = false },
                    new McpPromptArgument { Name = "version", Description = "Focus analysis on deliveries of this version", Required = false },
                    new McpPromptArgument { Name = "time_range", Description = "Time range for analysis (e.g., 'last 30 days')", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "delivery-migration-plan",
                Description = "Create a migration plan for updating deliveries to use a new schema version",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "current_schema_id", Description = "Current schema ID being used", Required = true },
                    new McpPromptArgument { Name = "target_schema_id", Description = "Target schema ID to migrate to", Required = true },
                    new McpPromptArgument { Name = "include_validation", Description = "Include validation steps in the plan", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "delivery-quality-report",
                Description = "Generate a comprehensive quality report for deliveries in the system",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "scope", Description = "Scope of the report (all, by_schema, by_version)", Required = false },
                    new McpPromptArgument { Name = "schema_id", Description = "Schema ID to focus on (if scope is by_schema)", Required = false },
                    new McpPromptArgument { Name = "version", Description = "Version to focus on (if scope is by_version)", Required = false }
                }
            },
            new McpPrompt
            {
                Name = "delivery-troubleshooting",
                Description = "Help troubleshoot issues with a specific delivery or delivery pattern",
                Arguments = new List<McpPromptArgument>
                {
                    new McpPromptArgument { Name = "delivery_id", Description = "ID of the problematic delivery", Required = false },
                    new McpPromptArgument { Name = "error_message", Description = "Error message or issue description", Required = false },
                    new McpPromptArgument { Name = "expected_behavior", Description = "What was expected to happen", Required = false }
                }
            }
        };

        _logger.LogDebug("Listed {Count} delivery prompts", prompts.Count);

        return Task.FromResult(new ListPromptsResponse
        {
            Prompts = prompts
        });
    }

    /// <summary>
    /// Gets a specific delivery prompt
    /// </summary>
    public async Task<GetPromptResponse> GetPromptAsync(GetPromptRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Getting delivery prompt: {Name}", request.Name);

            switch (request.Name)
            {
                case "analyze-delivery":
                    return await GetAnalyzeDeliveryPrompt(request.Arguments, cancellationToken);
                case "compare-deliveries":
                    return await GetCompareDeliveriesPrompt(request.Arguments, cancellationToken);
                case "validate-delivery-payload":
                    return await GetValidateDeliveryPayloadPrompt(request.Arguments, cancellationToken);
                case "suggest-delivery-improvements":
                    return await GetSuggestDeliveryImprovementsPrompt(request.Arguments, cancellationToken);
                case "delivery-usage-patterns":
                    return await GetDeliveryUsagePatternsPrompt(request.Arguments, cancellationToken);
                case "delivery-migration-plan":
                    return await GetDeliveryMigrationPlanPrompt(request.Arguments, cancellationToken);
                case "delivery-quality-report":
                    return await GetDeliveryQualityReportPrompt(request.Arguments, cancellationToken);
                case "delivery-troubleshooting":
                    return await GetDeliveryTroubleshootingPrompt(request.Arguments, cancellationToken);
                default:
                    throw new ArgumentException($"Unknown prompt: {request.Name}");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting delivery prompt: {Name}", request.Name);
            throw;
        }
    }

    /// <summary>
    /// Checks if a prompt exists
    /// </summary>
    public Task<bool> PromptExistsAsync(string name, CancellationToken cancellationToken = default)
    {
        var validPrompts = new[] {
            "analyze-delivery", "compare-deliveries", "validate-delivery-payload", "suggest-delivery-improvements",
            "delivery-usage-patterns", "delivery-migration-plan", "delivery-quality-report", "delivery-troubleshooting"
        };
        return Task.FromResult(validPrompts.Contains(name));
    }

    private async Task<GetPromptResponse> GetAnalyzeDeliveryPrompt(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        var prompt = "Please analyze the following delivery for structure, patterns, and potential issues:\n\n";
        
        if (arguments != null)
        {
            if (arguments.TryGetValue("delivery_id", out var deliveryIdObj) && deliveryIdObj is string deliveryIdStr && Guid.TryParse(deliveryIdStr, out var deliveryId))
            {
                var delivery = await _deliveryClient.GetDeliveryByIdAsync(deliveryId, cancellationToken);
                if (delivery != null)
                {
                    prompt += $"Delivery: {delivery.Name} (v{delivery.Version})\n";
                    prompt += $"Schema ID: {delivery.SchemaId}\n";
                    prompt += $"Payload:\n{delivery.Payload}\n\n";
                }
            }
            else if (arguments.TryGetValue("composite_key", out var compositeKeyObj) && compositeKeyObj is string compositeKey)
            {
                var delivery = await _deliveryClient.GetDeliveryByCompositeKeyAsync(compositeKey, cancellationToken);
                if (delivery != null)
                {
                    prompt += $"Delivery: {delivery.Name} (v{delivery.Version})\n";
                    prompt += $"Schema ID: {delivery.SchemaId}\n";
                    prompt += $"Payload:\n{delivery.Payload}\n\n";
                }
            }
            else if (arguments.TryGetValue("payload", out var payloadObj) && payloadObj is string payload)
            {
                prompt += $"Payload:\n{payload}\n\n";
            }
        }

        prompt += "Please provide:\n";
        prompt += "1. Structure analysis of the payload\n";
        prompt += "2. Identification of any patterns or anomalies\n";
        prompt += "3. Potential issues or improvements\n";
        prompt += "4. Compliance with best practices\n";

        return new GetPromptResponse
        {
            Description = "Analyze delivery payload for structure, patterns, and potential issues",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent
                    {
                        Type = "text",
                        Text = prompt
                    }
                }
            }
        };
    }

    // Placeholder implementations for other prompts
    private Task<GetPromptResponse> GetCompareDeliveriesPrompt(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        return Task.FromResult(new GetPromptResponse
        {
            Description = "Compare two delivery payloads",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent
                    {
                        Type = "text",
                        Text = "Compare deliveries prompt not yet fully implemented"
                    }
                }
            }
        });
    }

    private Task<GetPromptResponse> GetValidateDeliveryPayloadPrompt(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        return Task.FromResult(new GetPromptResponse
        {
            Description = "Validate delivery payload against schema",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent
                    {
                        Type = "text",
                        Text = "Validate delivery payload prompt not yet fully implemented"
                    }
                }
            }
        });
    }

    private Task<GetPromptResponse> GetSuggestDeliveryImprovementsPrompt(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        return Task.FromResult(new GetPromptResponse
        {
            Description = "Suggest improvements for delivery",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent
                    {
                        Type = "text",
                        Text = "Suggest delivery improvements prompt not yet fully implemented"
                    }
                }
            }
        });
    }

    private Task<GetPromptResponse> GetDeliveryUsagePatternsPrompt(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        return Task.FromResult(new GetPromptResponse
        {
            Description = "Analyze delivery usage patterns",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent
                    {
                        Type = "text",
                        Text = "Delivery usage patterns prompt not yet fully implemented"
                    }
                }
            }
        });
    }

    private Task<GetPromptResponse> GetDeliveryMigrationPlanPrompt(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        return Task.FromResult(new GetPromptResponse
        {
            Description = "Create delivery migration plan",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent
                    {
                        Type = "text",
                        Text = "Delivery migration plan prompt not yet fully implemented"
                    }
                }
            }
        });
    }

    private Task<GetPromptResponse> GetDeliveryQualityReportPrompt(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        return Task.FromResult(new GetPromptResponse
        {
            Description = "Generate delivery quality report",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent
                    {
                        Type = "text",
                        Text = "Delivery quality report prompt not yet fully implemented"
                    }
                }
            }
        });
    }

    private Task<GetPromptResponse> GetDeliveryTroubleshootingPrompt(Dictionary<string, object>? arguments, CancellationToken cancellationToken)
    {
        return Task.FromResult(new GetPromptResponse
        {
            Description = "Help troubleshoot delivery issues",
            Messages = new List<McpPromptMessage>
            {
                new McpPromptMessage
                {
                    Role = "user",
                    Content = new McpPromptContent
                    {
                        Type = "text",
                        Text = "Delivery troubleshooting prompt not yet fully implemented"
                    }
                }
            }
        });
    }
}
