using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;

namespace MCP.Delivery.Services;

/// <summary>
/// HTTP client for communicating with the Delivery Manager
/// </summary>
public class DeliveryManagerClient : IDeliveryManagerClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<DeliveryManagerClient> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    public DeliveryManagerClient(IHttpClientFactory httpClientFactory, ILogger<DeliveryManagerClient> logger)
    {
        _httpClient = httpClientFactory.CreateClient("Delivery");
        _logger = logger;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };
    }

    /// <summary>
    /// Gets all deliveries from the Delivery Manager
    /// </summary>
    public async Task<List<DeliveryEntityDto>> GetAllDeliveriesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching all deliveries from Delivery Manager");
            
            var response = await _httpClient.GetAsync("/api/Delivery", cancellationToken);
            response.EnsureSuccessStatusCode();
            
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var deliveries = JsonSerializer.Deserialize<List<DeliveryEntityDto>>(json, _jsonOptions) ?? new List<DeliveryEntityDto>();
            
            _logger.LogDebug("Retrieved {Count} deliveries from Delivery Manager", deliveries.Count);
            return deliveries;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching all deliveries from Delivery Manager");
            throw;
        }
    }

    /// <summary>
    /// Gets a specific delivery by ID
    /// </summary>
    public async Task<DeliveryEntityDto?> GetDeliveryByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching delivery {Id} from Delivery Manager", id);
            
            var response = await _httpClient.GetAsync($"/api/Delivery/{id}", cancellationToken);
            
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _logger.LogDebug("Delivery {Id} not found", id);
                return null;
            }
            
            response.EnsureSuccessStatusCode();
            
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var delivery = JsonSerializer.Deserialize<DeliveryEntityDto>(json, _jsonOptions);
            
            _logger.LogDebug("Retrieved delivery {Id} from Delivery Manager", id);
            return delivery;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching delivery {Id} from Delivery Manager", id);
            throw;
        }
    }

    /// <summary>
    /// Gets a delivery by composite key (version + name)
    /// </summary>
    public async Task<DeliveryEntityDto?> GetDeliveryByCompositeKeyAsync(string compositeKey, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching delivery by composite key {CompositeKey} from Delivery Manager", compositeKey);

            // Split composite key into version and name
            // Format: "version_name"
            var parts = compositeKey.Split('_', 2);
            if (parts.Length != 2)
            {
                _logger.LogWarning("Invalid composite key format: {CompositeKey}. Expected format: 'version_name'", compositeKey);
                return null;
            }

            var version = parts[0];
            var name = parts[1];

            var url = $"/api/Delivery/composite/{Uri.EscapeDataString(version)}/{Uri.EscapeDataString(name)}";

            var response = await _httpClient.GetAsync(url, cancellationToken);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _logger.LogDebug("Delivery with composite key {CompositeKey} not found", compositeKey);
                return null;
            }

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(cancellationToken);

            var delivery = JsonSerializer.Deserialize<DeliveryEntityDto>(json, _jsonOptions);

            _logger.LogDebug("Retrieved delivery by composite key {CompositeKey} from Delivery Manager", compositeKey);
            return delivery;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching delivery by composite key {CompositeKey} from Delivery Manager", compositeKey);
            throw;
        }
    }

    /// <summary>
    /// Gets deliveries by version
    /// </summary>
    public async Task<List<DeliveryEntityDto>> GetDeliveriesByVersionAsync(string version, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching deliveries by version {Version} from Delivery Manager", version);
            
            var response = await _httpClient.GetAsync($"/api/Delivery/version/{Uri.EscapeDataString(version)}", cancellationToken);
            response.EnsureSuccessStatusCode();
            
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var deliveries = JsonSerializer.Deserialize<List<DeliveryEntityDto>>(json, _jsonOptions) ?? new List<DeliveryEntityDto>();
            
            _logger.LogDebug("Retrieved {Count} deliveries by version {Version} from Delivery Manager", deliveries.Count, version);
            return deliveries;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching deliveries by version {Version} from Delivery Manager", version);
            throw;
        }
    }

    /// <summary>
    /// Gets deliveries by name
    /// </summary>
    public async Task<List<DeliveryEntityDto>> GetDeliveriesByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching deliveries by name {Name} from Delivery Manager", name);
            
            var response = await _httpClient.GetAsync($"/api/Delivery/name/{Uri.EscapeDataString(name)}", cancellationToken);
            response.EnsureSuccessStatusCode();
            
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var deliveries = JsonSerializer.Deserialize<List<DeliveryEntityDto>>(json, _jsonOptions) ?? new List<DeliveryEntityDto>();
            
            _logger.LogDebug("Retrieved {Count} deliveries by name {Name} from Delivery Manager", deliveries.Count, name);
            return deliveries;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching deliveries by name {Name} from Delivery Manager", name);
            throw;
        }
    }

    /// <summary>
    /// Gets deliveries by payload
    /// </summary>
    public async Task<List<DeliveryEntityDto>> GetDeliveriesByPayloadAsync(string payload, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching deliveries by payload from Delivery Manager");
            
            var response = await _httpClient.GetAsync($"/api/Delivery/payload/{Uri.EscapeDataString(payload)}", cancellationToken);
            response.EnsureSuccessStatusCode();
            
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var deliveries = JsonSerializer.Deserialize<List<DeliveryEntityDto>>(json, _jsonOptions) ?? new List<DeliveryEntityDto>();
            
            _logger.LogDebug("Retrieved {Count} deliveries by payload from Delivery Manager", deliveries.Count);
            return deliveries;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching deliveries by payload from Delivery Manager");
            throw;
        }
    }

    /// <summary>
    /// Gets deliveries by schema ID
    /// </summary>
    public async Task<List<DeliveryEntityDto>> GetDeliveriesBySchemaIdAsync(Guid schemaId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching deliveries by schema ID {SchemaId} from Delivery Manager", schemaId);
            
            var response = await _httpClient.GetAsync($"/api/Delivery/schema/{schemaId}", cancellationToken);
            response.EnsureSuccessStatusCode();
            
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var deliveries = JsonSerializer.Deserialize<List<DeliveryEntityDto>>(json, _jsonOptions) ?? new List<DeliveryEntityDto>();
            
            _logger.LogDebug("Retrieved {Count} deliveries by schema ID {SchemaId} from Delivery Manager", deliveries.Count, schemaId);
            return deliveries;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching deliveries by schema ID {SchemaId} from Delivery Manager", schemaId);
            throw;
        }
    }

    /// <summary>
    /// Validates a delivery payload against its schema
    /// </summary>
    public async Task<DeliveryValidationResult> ValidateDeliveryAsync(string payload, Guid schemaId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Validating delivery payload against schema {SchemaId} with Delivery Manager", schemaId);

            var request = new { payload, schemaId };
            var json = JsonSerializer.Serialize(request, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("/api/Delivery/validate", content, cancellationToken);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
            var result = JsonSerializer.Deserialize<DeliveryValidationResult>(responseJson, _jsonOptions) ?? new DeliveryValidationResult();

            _logger.LogDebug("Delivery validation completed. Valid: {IsValid}", result.IsValid);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating delivery payload with Delivery Manager");
            throw;
        }
    }

    /// <summary>
    /// Gets paged deliveries from the Delivery Manager
    /// </summary>
    public async Task<PagedDeliveryResult> GetPagedDeliveriesAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching paged deliveries from Delivery Manager. Page: {Page}, PageSize: {PageSize}", page, pageSize);

            var response = await _httpClient.GetAsync($"/api/Delivery/paged?page={page}&pageSize={pageSize}", cancellationToken);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var result = JsonSerializer.Deserialize<PagedDeliveryResult>(json, _jsonOptions) ?? new PagedDeliveryResult();

            _logger.LogDebug("Retrieved {Count} deliveries (Page {Page}/{TotalPages})", result.Data.Count, result.Page, result.TotalPages);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching paged deliveries from Delivery Manager. Page: {Page}, PageSize: {PageSize}", page, pageSize);
            throw;
        }
    }

    /// <summary>
    /// Checks if a delivery exists by ID
    /// </summary>
    public async Task<bool> DeliveryExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Checking if delivery {Id} exists in Delivery Manager", id);

            var response = await _httpClient.GetAsync($"/api/Delivery/{id}/exists", cancellationToken);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var exists = JsonSerializer.Deserialize<bool>(json, _jsonOptions);

            _logger.LogDebug("Delivery {Id} exists: {Exists}", id, exists);
            return exists;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if delivery {Id} exists in Delivery Manager", id);
            throw;
        }
    }

    /// <summary>
    /// Creates a new delivery
    /// </summary>
    public async Task<DeliveryEntityDto> CreateDeliveryAsync(DeliveryEntityDto delivery, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Creating delivery in Delivery Manager. Version: {Version}, Name: {Name}", delivery.Version, delivery.Name);

            var json = JsonSerializer.Serialize(delivery, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("/api/Delivery", content, cancellationToken);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
            var created = JsonSerializer.Deserialize<DeliveryEntityDto>(responseJson, _jsonOptions) ?? throw new InvalidOperationException("Failed to deserialize created delivery");

            _logger.LogDebug("Successfully created delivery {Id} in Delivery Manager", created.Id);
            return created;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating delivery in Delivery Manager. Version: {Version}, Name: {Name}", delivery.Version, delivery.Name);
            throw;
        }
    }

    /// <summary>
    /// Updates an existing delivery
    /// </summary>
    public async Task<DeliveryEntityDto> UpdateDeliveryAsync(Guid id, DeliveryEntityDto delivery, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Updating delivery {Id} in Delivery Manager. Version: {Version}, Name: {Name}", id, delivery.Version, delivery.Name);

            var json = JsonSerializer.Serialize(delivery, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"/api/Delivery/{id}", content, cancellationToken);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
            var updated = JsonSerializer.Deserialize<DeliveryEntityDto>(responseJson, _jsonOptions) ?? throw new InvalidOperationException("Failed to deserialize updated delivery");

            _logger.LogDebug("Successfully updated delivery {Id} in Delivery Manager", updated.Id);
            return updated;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating delivery {Id} in Delivery Manager", id);
            throw;
        }
    }

    /// <summary>
    /// Deletes a delivery
    /// </summary>
    public async Task<bool> DeleteDeliveryAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Deleting delivery {Id} from Delivery Manager", id);

            var response = await _httpClient.DeleteAsync($"/api/Delivery/{id}", cancellationToken);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _logger.LogDebug("Delivery {Id} not found for deletion", id);
                return false;
            }

            response.EnsureSuccessStatusCode();

            _logger.LogDebug("Successfully deleted delivery {Id} from Delivery Manager", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting delivery {Id} from Delivery Manager", id);
            throw;
        }
    }
}
