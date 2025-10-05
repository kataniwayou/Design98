using Microsoft.Extensions.Logging;
using Shared.MCP.Models;
using Shared.MCP.Interfaces;
using System.Text.Json;

namespace MCP.Processor.Services;

/// <summary>
/// MCP resource provider for processor-related resources
/// </summary>
public class ProcessorResourceProvider : IMcpResourceProvider
{
    private readonly IProcessorManagerClient _processorClient;
    private readonly ILogger<ProcessorResourceProvider> _logger;

    public ProcessorResourceProvider(IProcessorManagerClient processorClient, ILogger<ProcessorResourceProvider> logger)
    {
        _processorClient = processorClient;
        _logger = logger;
    }

    /// <summary>
    /// Lists all available processor resources
    /// </summary>
    public async Task<ListResourcesResponse> ListResourcesAsync(ListResourcesRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Listing processor resources");

            var processors = await _processorClient.GetAllProcessorsAsync(cancellationToken);

            var resources = new List<McpResource>
        {
            new McpResource
            {
                Uri = "processor://all",
                Name = "All Processors",
                Description = "Complete list of all processors in the system",
                MimeType = "application/json"
            },
            new McpResource
            {
                Uri = "processor://statistics",
                Name = "Processor Statistics",
                Description = "Statistical information about processors including counts by version, schema usage, and implementation metrics",
                MimeType = "application/json"
            },
            new McpResource
            {
                Uri = "processor://{compositeKey}",
                Name = "Processor by Composite Key",
                Description = "Get a specific processor by its composite key (version_name)",
                MimeType = "application/json"
            }
        };

            return new ListResourcesResponse { Resources = resources };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing processor resources");
            return new ListResourcesResponse { Resources = new List<McpResource>() };
        }
    }

    /// <summary>
    /// Reads a specific processor resource
    /// </summary>
    public async Task<ReadResourceResponse> ReadResourceAsync(ReadResourceRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Reading processor resource: {Uri}", request.Uri);

            var content = request.Uri switch
            {
                "processor://all" => await GetAllProcessors(cancellationToken),
                "processor://statistics" => await GetProcessorStatistics(cancellationToken),
                var compositeKeyUri when compositeKeyUri.StartsWith("processor://") && !compositeKeyUri.EndsWith("//all") && !compositeKeyUri.EndsWith("//statistics") =>
                    await GetProcessorByCompositeKey(compositeKeyUri.Substring("processor://".Length), cancellationToken),
                _ => throw new ArgumentException($"Unknown resource URI: {request.Uri}")
            };

            return new ReadResourceResponse { Contents = new List<McpResourceContent> { content } };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reading processor resource: {Uri}", request.Uri);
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

    /// <summary>
    /// Checks if a resource exists
    /// </summary>
    public async Task<bool> ResourceExistsAsync(string uri, CancellationToken cancellationToken = default)
    {
        try
        {
            if (!uri.StartsWith("processor://"))
                return false;

            var resourcePath = uri.Substring("processor://".Length);

            switch (resourcePath)
            {
                case "all":
                case "statistics":
                    return true;
                default:
                    // Check if it's a specific processor by composite key
                    var processor = await _processorClient.GetProcessorByCompositeKeyAsync(resourcePath, cancellationToken);
                    return processor != null;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if processor resource exists: {Uri}", uri);
            return false;
        }
    }

    private async Task<McpResourceContent> GetAllProcessors(CancellationToken cancellationToken)
    {
        try
        {
            var processors = await _processorClient.GetAllProcessorsAsync(cancellationToken);
            
            var content = new McpResourceContent
            {
                Uri = "processor://all",
                MimeType = "application/json",
                Text = JsonSerializer.Serialize(processors, new JsonSerializerOptions { WriteIndented = true })
            };

            _logger.LogDebug("Retrieved {Count} processors for all processors resource", processors.Count);
            return content;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all processors resource");
            throw;
        }
    }

    private async Task<McpResourceContent> GetProcessorStatistics(CancellationToken cancellationToken)
    {
        try
        {
            var processors = await _processorClient.GetAllProcessorsAsync(cancellationToken);
            
            var statistics = new
            {
                totalProcessors = processors.Count,
                versionDistribution = processors
                    .GroupBy(p => p.Version)
                    .ToDictionary(g => g.Key, g => g.Count()),
                nameDistribution = processors
                    .GroupBy(p => p.Name)
                    .ToDictionary(g => g.Key, g => g.Count()),
                inputSchemaUsage = processors
                    .Where(p => p.InputSchemaId != Guid.Empty)
                    .GroupBy(p => p.InputSchemaId)
                    .ToDictionary(g => g.Key.ToString(), g => g.Count()),
                outputSchemaUsage = processors
                    .Where(p => p.OutputSchemaId != Guid.Empty)
                    .GroupBy(p => p.OutputSchemaId)
                    .ToDictionary(g => g.Key.ToString(), g => g.Count()),
                implementationHashDistribution = processors
                    .Where(p => !string.IsNullOrEmpty(p.ImplementationHash))
                    .GroupBy(p => p.ImplementationHash)
                    .ToDictionary(g => g.Key, g => g.Count()),
                processorsWithDescription = processors.Count(p => !string.IsNullOrEmpty(p.Description)),
                processorsWithoutDescription = processors.Count(p => string.IsNullOrEmpty(p.Description)),
                uniqueVersions = processors.Select(p => p.Version).Distinct().Count(),
                uniqueNames = processors.Select(p => p.Name).Distinct().Count(),
                uniqueInputSchemas = processors.Where(p => p.InputSchemaId != Guid.Empty).Select(p => p.InputSchemaId).Distinct().Count(),
                uniqueOutputSchemas = processors.Where(p => p.OutputSchemaId != Guid.Empty).Select(p => p.OutputSchemaId).Distinct().Count(),
                uniqueImplementationHashes = processors.Where(p => !string.IsNullOrEmpty(p.ImplementationHash)).Select(p => p.ImplementationHash).Distinct().Count(),
                averageDescriptionLength = processors.Where(p => !string.IsNullOrEmpty(p.Description)).Select(p => p.Description!.Length).DefaultIfEmpty(0).Average(),
                creationDateRange = new
                {
                    earliest = processors.Any() ? processors.Min(p => p.CreatedAt) : (DateTime?)null,
                    latest = processors.Any() ? processors.Max(p => p.CreatedAt) : (DateTime?)null
                },
                updateDateRange = new
                {
                    earliest = processors.Any() ? processors.Min(p => p.UpdatedAt) : (DateTime?)null,
                    latest = processors.Any() ? processors.Max(p => p.UpdatedAt) : (DateTime?)null
                }
            };

            var content = new McpResourceContent
            {
                Uri = "processor://statistics",
                MimeType = "application/json",
                Text = JsonSerializer.Serialize(statistics, new JsonSerializerOptions { WriteIndented = true })
            };

            _logger.LogDebug("Generated processor statistics for {Count} processors", processors.Count);
            return content;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating processor statistics");
            throw;
        }
    }

    private async Task<McpResourceContent> GetProcessorByCompositeKey(string compositeKey, CancellationToken cancellationToken)
    {
        try
        {
            var processor = await _processorClient.GetProcessorByCompositeKeyAsync(compositeKey, cancellationToken);
            
            if (processor == null)
            {
                var notFoundContent = new McpResourceContent
                {
                    Uri = $"processor://{compositeKey}",
                    MimeType = "application/json",
                    Text = JsonSerializer.Serialize(new { error = "Processor not found", compositeKey }, new JsonSerializerOptions { WriteIndented = true })
                };
                
                _logger.LogDebug("Processor not found for composite key: {CompositeKey}", compositeKey);
                return notFoundContent;
            }

            var content = new McpResourceContent
            {
                Uri = $"processor://{compositeKey}",
                MimeType = "application/json",
                Text = JsonSerializer.Serialize(processor, new JsonSerializerOptions { WriteIndented = true })
            };

            _logger.LogDebug("Retrieved processor by composite key: {CompositeKey}", compositeKey);
            return content;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving processor by composite key: {CompositeKey}", compositeKey);
            throw;
        }
    }
}
