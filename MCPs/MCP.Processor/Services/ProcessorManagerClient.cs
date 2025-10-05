using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;

namespace MCP.Processor.Services;

/// <summary>
/// HTTP client for communicating with the Processor Manager
/// </summary>
public class ProcessorManagerClient : IProcessorManagerClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ProcessorManagerClient> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    public ProcessorManagerClient(IHttpClientFactory httpClientFactory, ILogger<ProcessorManagerClient> logger)
    {
        _httpClient = httpClientFactory.CreateClient("Processor");
        _logger = logger;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };
    }

    /// <summary>
    /// Gets all processors from the Processor Manager
    /// </summary>
    public async Task<List<ProcessorEntityDto>> GetAllProcessorsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching all processors from Processor Manager");
            
            var response = await _httpClient.GetAsync("/api/Processor", cancellationToken);
            response.EnsureSuccessStatusCode();
            
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var processors = JsonSerializer.Deserialize<List<ProcessorEntityDto>>(json, _jsonOptions) ?? new List<ProcessorEntityDto>();
            
            _logger.LogDebug("Retrieved {Count} processors from Processor Manager", processors.Count);
            return processors;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching all processors from Processor Manager");
            throw;
        }
    }

    /// <summary>
    /// Gets a processor by ID from the Processor Manager
    /// </summary>
    public async Task<ProcessorEntityDto?> GetProcessorByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching processor by ID {Id} from Processor Manager", id);
            
            var response = await _httpClient.GetAsync($"/api/Processor/{id}", cancellationToken);
            
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _logger.LogDebug("Processor with ID {Id} not found", id);
                return null;
            }
            
            response.EnsureSuccessStatusCode();
            
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var processor = JsonSerializer.Deserialize<ProcessorEntityDto>(json, _jsonOptions);
            
            _logger.LogDebug("Retrieved processor by ID {Id} from Processor Manager", id);
            return processor;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching processor by ID {Id} from Processor Manager", id);
            throw;
        }
    }

    /// <summary>
    /// Gets a processor by composite key from the Processor Manager
    /// </summary>
    public async Task<ProcessorEntityDto?> GetProcessorByCompositeKeyAsync(string compositeKey, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching processor by composite key {CompositeKey} from Processor Manager", compositeKey);

            if (string.IsNullOrEmpty(compositeKey) || !compositeKey.Contains('_'))
            {
                throw new ArgumentException("Invalid composite key format. Expected format: 'version_name'");
            }

            var parts = compositeKey.Split('_', 2);
            if (parts.Length != 2)
            {
                throw new ArgumentException("Invalid composite key format. Expected format: 'version_name'");
            }

            var version = parts[0];
            var name = parts[1];

            var url = $"/api/Processor/composite/{Uri.EscapeDataString(version)}/{Uri.EscapeDataString(name)}";

            var response = await _httpClient.GetAsync(url, cancellationToken);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _logger.LogDebug("Processor with composite key {CompositeKey} not found", compositeKey);
                return null;
            }

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(cancellationToken);

            var processor = JsonSerializer.Deserialize<ProcessorEntityDto>(json, _jsonOptions);

            _logger.LogDebug("Retrieved processor by composite key {CompositeKey} from Processor Manager", compositeKey);
            return processor;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching processor by composite key {CompositeKey} from Processor Manager", compositeKey);
            throw;
        }
    }

    /// <summary>
    /// Gets processors by version
    /// </summary>
    public async Task<List<ProcessorEntityDto>> GetProcessorsByVersionAsync(string version, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching processors by version {Version} from Processor Manager", version);
            
            var response = await _httpClient.GetAsync($"/api/Processor/version/{Uri.EscapeDataString(version)}", cancellationToken);
            response.EnsureSuccessStatusCode();
            
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var processors = JsonSerializer.Deserialize<List<ProcessorEntityDto>>(json, _jsonOptions) ?? new List<ProcessorEntityDto>();
            
            _logger.LogDebug("Retrieved {Count} processors by version {Version} from Processor Manager", processors.Count, version);
            return processors;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching processors by version {Version} from Processor Manager", version);
            throw;
        }
    }

    /// <summary>
    /// Gets processors by name
    /// </summary>
    public async Task<List<ProcessorEntityDto>> GetProcessorsByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching processors by name {Name} from Processor Manager", name);
            
            var response = await _httpClient.GetAsync($"/api/Processor/name/{Uri.EscapeDataString(name)}", cancellationToken);
            response.EnsureSuccessStatusCode();
            
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var processors = JsonSerializer.Deserialize<List<ProcessorEntityDto>>(json, _jsonOptions) ?? new List<ProcessorEntityDto>();
            
            _logger.LogDebug("Retrieved {Count} processors by name {Name} from Processor Manager", processors.Count, name);
            return processors;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching processors by name {Name} from Processor Manager", name);
            throw;
        }
    }

    /// <summary>
    /// Gets processors by input schema ID
    /// </summary>
    public async Task<List<ProcessorEntityDto>> GetProcessorsByInputSchemaIdAsync(Guid inputSchemaId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching processors by input schema ID {InputSchemaId} from Processor Manager", inputSchemaId);
            
            var response = await _httpClient.GetAsync($"/api/Processor/input-schema/{inputSchemaId}", cancellationToken);
            response.EnsureSuccessStatusCode();
            
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var processors = JsonSerializer.Deserialize<List<ProcessorEntityDto>>(json, _jsonOptions) ?? new List<ProcessorEntityDto>();
            
            _logger.LogDebug("Retrieved {Count} processors by input schema ID {InputSchemaId} from Processor Manager", processors.Count, inputSchemaId);
            return processors;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching processors by input schema ID {InputSchemaId} from Processor Manager", inputSchemaId);
            throw;
        }
    }

    /// <summary>
    /// Gets processors by output schema ID
    /// </summary>
    public async Task<List<ProcessorEntityDto>> GetProcessorsByOutputSchemaIdAsync(Guid outputSchemaId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching processors by output schema ID {OutputSchemaId} from Processor Manager", outputSchemaId);
            
            var response = await _httpClient.GetAsync($"/api/Processor/output-schema/{outputSchemaId}", cancellationToken);
            response.EnsureSuccessStatusCode();
            
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var processors = JsonSerializer.Deserialize<List<ProcessorEntityDto>>(json, _jsonOptions) ?? new List<ProcessorEntityDto>();
            
            _logger.LogDebug("Retrieved {Count} processors by output schema ID {OutputSchemaId} from Processor Manager", processors.Count, outputSchemaId);
            return processors;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching processors by output schema ID {OutputSchemaId} from Processor Manager", outputSchemaId);
            throw;
        }
    }

    /// <summary>
    /// Validates a processor implementation hash
    /// </summary>
    public async Task<ProcessorValidationResult> ValidateProcessorAsync(string implementationHash, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Validating processor implementation hash with Processor Manager");

            var request = new { implementationHash };
            var json = JsonSerializer.Serialize(request, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("/api/Processor/validate", content, cancellationToken);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
            var result = JsonSerializer.Deserialize<ProcessorValidationResult>(responseJson, _jsonOptions) ?? new ProcessorValidationResult();

            _logger.LogDebug("Processor validation completed. Valid: {IsValid}", result.IsValid);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating processor with Processor Manager");
            throw;
        }
    }

    /// <summary>
    /// Gets paged processors from the Processor Manager
    /// </summary>
    public async Task<PagedProcessorResult> GetPagedProcessorsAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching paged processors from Processor Manager. Page: {Page}, PageSize: {PageSize}", page, pageSize);

            var response = await _httpClient.GetAsync($"/api/Processor/paged?page={page}&pageSize={pageSize}", cancellationToken);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var result = JsonSerializer.Deserialize<PagedProcessorResult>(json, _jsonOptions) ?? new PagedProcessorResult();

            _logger.LogDebug("Retrieved paged processors from Processor Manager. Page: {Page}, PageSize: {PageSize}, TotalCount: {TotalCount}", 
                page, pageSize, result.TotalCount);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching paged processors from Processor Manager. Page: {Page}, PageSize: {PageSize}", page, pageSize);
            throw;
        }
    }

    /// <summary>
    /// Checks if a processor exists
    /// </summary>
    public async Task<bool> ProcessorExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Checking if processor exists with ID {Id} in Processor Manager", id);

            var response = await _httpClient.GetAsync($"/api/Processor/{id}/exists", cancellationToken);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var exists = JsonSerializer.Deserialize<bool>(json, _jsonOptions);

            _logger.LogDebug("Processor {Id} exists: {Exists}", id, exists);
            return exists;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if processor exists with ID {Id} in Processor Manager", id);
            throw;
        }
    }

    /// <summary>
    /// Creates a new processor
    /// </summary>
    public async Task<ProcessorEntityDto> CreateProcessorAsync(ProcessorEntityDto processor, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Creating processor in Processor Manager. Version: {Version}, Name: {Name}", processor.Version, processor.Name);

            var json = JsonSerializer.Serialize(processor, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("/api/Processor", content, cancellationToken);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
            var createdProcessor = JsonSerializer.Deserialize<ProcessorEntityDto>(responseJson, _jsonOptions);

            _logger.LogDebug("Successfully created processor in Processor Manager. Version: {Version}, Name: {Name}, ID: {Id}", 
                processor.Version, processor.Name, createdProcessor?.Id);
            return createdProcessor!;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating processor in Processor Manager. Version: {Version}, Name: {Name}", processor.Version, processor.Name);
            throw;
        }
    }

    /// <summary>
    /// Updates an existing processor
    /// </summary>
    public async Task<ProcessorEntityDto> UpdateProcessorAsync(Guid id, ProcessorEntityDto processor, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Updating processor in Processor Manager. ID: {Id}, Version: {Version}, Name: {Name}", id, processor.Version, processor.Name);

            var json = JsonSerializer.Serialize(processor, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"/api/Processor/{id}", content, cancellationToken);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
            var updatedProcessor = JsonSerializer.Deserialize<ProcessorEntityDto>(responseJson, _jsonOptions);

            _logger.LogDebug("Successfully updated processor in Processor Manager. ID: {Id}, Version: {Version}, Name: {Name}", 
                id, processor.Version, processor.Name);
            return updatedProcessor!;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating processor in Processor Manager. ID: {Id}, Version: {Version}, Name: {Name}", id, processor.Version, processor.Name);
            throw;
        }
    }

    /// <summary>
    /// Deletes a processor
    /// </summary>
    public async Task<bool> DeleteProcessorAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Deleting processor from Processor Manager. ID: {Id}", id);

            var response = await _httpClient.DeleteAsync($"/api/Processor/{id}", cancellationToken);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _logger.LogDebug("Processor with ID {Id} not found for deletion", id);
                return false;
            }

            response.EnsureSuccessStatusCode();

            _logger.LogDebug("Successfully deleted processor from Processor Manager. ID: {Id}", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting processor from Processor Manager. ID: {Id}", id);
            throw;
        }
    }
}
