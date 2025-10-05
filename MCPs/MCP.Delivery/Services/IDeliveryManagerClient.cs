namespace MCP.Delivery.Services;

/// <summary>
/// Interface for communicating with the Delivery Manager via HTTP
/// </summary>
public interface IDeliveryManagerClient
{
    /// <summary>
    /// Gets all deliveries from the Delivery Manager
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of delivery entities</returns>
    Task<List<DeliveryEntityDto>> GetAllDeliveriesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a specific delivery by ID
    /// </summary>
    /// <param name="id">Delivery ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Delivery entity or null if not found</returns>
    Task<DeliveryEntityDto?> GetDeliveryByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a delivery by composite key (version + name)
    /// </summary>
    /// <param name="compositeKey">Composite key</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Delivery entity or null if not found</returns>
    Task<DeliveryEntityDto?> GetDeliveryByCompositeKeyAsync(string compositeKey, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets deliveries by version
    /// </summary>
    /// <param name="version">Version</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of delivery entities</returns>
    Task<List<DeliveryEntityDto>> GetDeliveriesByVersionAsync(string version, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets deliveries by name
    /// </summary>
    /// <param name="name">Delivery name</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of delivery entities</returns>
    Task<List<DeliveryEntityDto>> GetDeliveriesByNameAsync(string name, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets deliveries by payload
    /// </summary>
    /// <param name="payload">Payload content</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of delivery entities</returns>
    Task<List<DeliveryEntityDto>> GetDeliveriesByPayloadAsync(string payload, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets deliveries by schema ID
    /// </summary>
    /// <param name="schemaId">Schema ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of delivery entities</returns>
    Task<List<DeliveryEntityDto>> GetDeliveriesBySchemaIdAsync(Guid schemaId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates a delivery payload against its schema
    /// </summary>
    /// <param name="payload">Payload to validate</param>
    /// <param name="schemaId">Schema ID to validate against</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Validation result</returns>
    Task<DeliveryValidationResult> ValidateDeliveryAsync(string payload, Guid schemaId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets paged deliveries from the Delivery Manager
    /// </summary>
    /// <param name="page">Page number (1-based)</param>
    /// <param name="pageSize">Page size (1-100)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Paged delivery result</returns>
    Task<PagedDeliveryResult> GetPagedDeliveriesAsync(int page, int pageSize, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a delivery exists by ID
    /// </summary>
    /// <param name="id">Delivery ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if delivery exists</returns>
    Task<bool> DeliveryExistsAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new delivery
    /// </summary>
    /// <param name="delivery">Delivery entity to create</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created delivery entity</returns>
    Task<DeliveryEntityDto> CreateDeliveryAsync(DeliveryEntityDto delivery, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing delivery
    /// </summary>
    /// <param name="id">Delivery ID</param>
    /// <param name="delivery">Delivery entity with updated data</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated delivery entity</returns>
    Task<DeliveryEntityDto> UpdateDeliveryAsync(Guid id, DeliveryEntityDto delivery, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a delivery
    /// </summary>
    /// <param name="id">Delivery ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if deleted successfully</returns>
    Task<bool> DeleteDeliveryAsync(Guid id, CancellationToken cancellationToken = default);
}

/// <summary>
/// DTO for delivery entity data
/// </summary>
public class DeliveryEntityDto
{
    public Guid Id { get; set; }
    public string Version { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Payload { get; set; } = string.Empty;
    public Guid SchemaId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
    public string CompositeKey => $"{Version}_{Name}";
}

/// <summary>
/// Delivery validation result
/// </summary>
public class DeliveryValidationResult
{
    public bool IsValid { get; set; }
    public List<string> Errors { get; set; } = new();
    public List<string> Warnings { get; set; } = new();
    public string? SchemaVersion { get; set; }
}

/// <summary>
/// Paged delivery result
/// </summary>
public class PagedDeliveryResult
{
    public List<DeliveryEntityDto> Data { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
}
