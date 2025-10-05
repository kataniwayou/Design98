using Microsoft.Extensions.Logging;
using Shared.MCP.Interfaces;
using Shared.MCP.Models;

namespace MCP.Delivery.Services;

/// <summary>
/// Provides MCP resources for delivery management
/// </summary>
public class DeliveryResourceProvider : IMcpResourceProvider
{
    private readonly IDeliveryManagerClient _deliveryClient;
    private readonly ILogger<DeliveryResourceProvider> _logger;

    public DeliveryResourceProvider(IDeliveryManagerClient deliveryClient, ILogger<DeliveryResourceProvider> logger)
    {
        _deliveryClient = deliveryClient;
        _logger = logger;
    }

    /// <summary>
    /// Lists all available delivery resources
    /// </summary>
    public async Task<ListResourcesResponse> ListResourcesAsync(ListResourcesRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Listing delivery resources");

            var deliveries = await _deliveryClient.GetAllDeliveriesAsync(cancellationToken);
            var resources = new List<McpResource>();

            // Add individual delivery resources
            foreach (var delivery in deliveries)
            {
                resources.Add(new McpResource
                {
                    Uri = $"delivery://{delivery.CompositeKey}",
                    Name = $"Delivery: {delivery.Name} (v{delivery.Version})",
                    Description = delivery.Description ?? $"Delivery payload for {delivery.Name}",
                    MimeType = "application/json",
                    Annotations = new Dictionary<string, object>
                    {
                        ["id"] = delivery.Id,
                        ["version"] = delivery.Version,
                        ["name"] = delivery.Name,
                        ["schemaId"] = delivery.SchemaId,
                        ["createdAt"] = delivery.CreatedAt,
                        ["updatedAt"] = delivery.UpdatedAt,
                        ["createdBy"] = delivery.CreatedBy ?? "unknown",
                        ["updatedBy"] = delivery.UpdatedBy ?? "unknown"
                    }
                });
            }

            // Add aggregate resources
            resources.Add(new McpResource
            {
                Uri = "delivery://all",
                Name = "All Deliveries",
                Description = "Complete list of all delivery entities in the system",
                MimeType = "application/json",
                Annotations = new Dictionary<string, object>
                {
                    ["count"] = deliveries.Count,
                    ["type"] = "aggregate"
                }
            });

            // Add delivery statistics resource
            resources.Add(new McpResource
            {
                Uri = "delivery://statistics",
                Name = "Delivery Statistics",
                Description = "Statistical information about deliveries in the system",
                MimeType = "application/json",
                Annotations = new Dictionary<string, object>
                {
                    ["type"] = "statistics",
                    ["totalCount"] = deliveries.Count,
                    ["uniqueVersions"] = deliveries.Select(d => d.Version).Distinct().Count(),
                    ["uniqueNames"] = deliveries.Select(d => d.Name).Distinct().Count(),
                    ["uniqueSchemas"] = deliveries.Select(d => d.SchemaId).Distinct().Count()
                }
            });

            _logger.LogDebug("Listed {Count} delivery resources", resources.Count);

            return new ListResourcesResponse
            {
                Resources = resources
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing delivery resources");
            throw;
        }
    }

    /// <summary>
    /// Reads a specific delivery resource
    /// </summary>
    public async Task<ReadResourceResponse> ReadResourceAsync(ReadResourceRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Reading delivery resource: {Uri}", request.Uri);

            if (!request.Uri.StartsWith("delivery://"))
            {
                throw new ArgumentException($"Invalid delivery resource URI: {request.Uri}");
            }

            var resourcePath = request.Uri.Substring("delivery://".Length);

            switch (resourcePath)
            {
                case "all":
                    return await ReadAllDeliveriesResource(cancellationToken);
                case "statistics":
                    return await ReadDeliveryStatisticsResource(cancellationToken);
                default:
                    return await ReadSpecificDeliveryResource(resourcePath, cancellationToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reading delivery resource: {Uri}", request.Uri);
            throw;
        }
    }

    /// <summary>
    /// Checks if a resource exists
    /// </summary>
    public async Task<bool> ResourceExistsAsync(string uri, CancellationToken cancellationToken = default)
    {
        try
        {
            if (!uri.StartsWith("delivery://"))
                return false;

            var resourcePath = uri.Substring("delivery://".Length);

            switch (resourcePath)
            {
                case "all":
                case "statistics":
                    return true;
                default:
                    // Check if it's a specific delivery by composite key
                    var delivery = await _deliveryClient.GetDeliveryByCompositeKeyAsync(resourcePath, cancellationToken);
                    return delivery != null;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if delivery resource exists: {Uri}", uri);
            return false;
        }
    }

    private async Task<ReadResourceResponse> ReadAllDeliveriesResource(CancellationToken cancellationToken)
    {
        var deliveries = await _deliveryClient.GetAllDeliveriesAsync(cancellationToken);
        
        return new ReadResourceResponse
        {
            Contents = new List<McpResourceContent>
            {
                new McpResourceContent
                {
                    Uri = "delivery://all",
                    MimeType = "application/json",
                    Text = System.Text.Json.JsonSerializer.Serialize(deliveries, new System.Text.Json.JsonSerializerOptions { WriteIndented = true })
                }
            }
        };
    }

    private async Task<ReadResourceResponse> ReadDeliveryStatisticsResource(CancellationToken cancellationToken)
    {
        var deliveries = await _deliveryClient.GetAllDeliveriesAsync(cancellationToken);
        
        var statistics = new
        {
            TotalCount = deliveries.Count,
            UniqueVersions = deliveries.Select(d => d.Version).Distinct().Count(),
            UniqueNames = deliveries.Select(d => d.Name).Distinct().Count(),
            UniqueSchemas = deliveries.Select(d => d.SchemaId).Distinct().Count(),
            VersionDistribution = deliveries.GroupBy(d => d.Version)
                .ToDictionary(g => g.Key, g => g.Count()),
            SchemaDistribution = deliveries.GroupBy(d => d.SchemaId)
                .ToDictionary(g => g.Key.ToString(), g => g.Count()),
            CreatedByDistribution = deliveries.Where(d => !string.IsNullOrEmpty(d.CreatedBy))
                .GroupBy(d => d.CreatedBy)
                .ToDictionary(g => g.Key!, g => g.Count()),
            RecentDeliveries = deliveries.OrderByDescending(d => d.CreatedAt)
                .Take(10)
                .Select(d => new { d.Id, d.Name, d.Version, d.CreatedAt })
                .ToList()
        };

        return new ReadResourceResponse
        {
            Contents = new List<McpResourceContent>
            {
                new McpResourceContent
                {
                    Uri = "delivery://statistics",
                    MimeType = "application/json",
                    Text = System.Text.Json.JsonSerializer.Serialize(statistics, new System.Text.Json.JsonSerializerOptions { WriteIndented = true })
                }
            }
        };
    }

    private async Task<ReadResourceResponse> ReadSpecificDeliveryResource(string compositeKey, CancellationToken cancellationToken)
    {
        var delivery = await _deliveryClient.GetDeliveryByCompositeKeyAsync(compositeKey, cancellationToken);
        
        if (delivery == null)
        {
            throw new ArgumentException($"Delivery with composite key '{compositeKey}' not found");
        }

        return new ReadResourceResponse
        {
            Contents = new List<McpResourceContent>
            {
                new McpResourceContent
                {
                    Uri = $"delivery://{compositeKey}",
                    MimeType = "application/json",
                    Text = System.Text.Json.JsonSerializer.Serialize(delivery, new System.Text.Json.JsonSerializerOptions { WriteIndented = true })
                }
            }
        };
    }
}
