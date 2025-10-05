namespace MCP.Processor.Services;

/// <summary>
/// Interface for communicating with the Processor Manager
/// </summary>
public interface IProcessorManagerClient
{
    /// <summary>
    /// Gets all processors from the Processor Manager
    /// </summary>
    Task<List<ProcessorEntityDto>> GetAllProcessorsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a processor by ID from the Processor Manager
    /// </summary>
    Task<ProcessorEntityDto?> GetProcessorByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a processor by composite key from the Processor Manager
    /// </summary>
    Task<ProcessorEntityDto?> GetProcessorByCompositeKeyAsync(string compositeKey, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets processors by version from the Processor Manager
    /// </summary>
    Task<List<ProcessorEntityDto>> GetProcessorsByVersionAsync(string version, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets processors by name from the Processor Manager
    /// </summary>
    Task<List<ProcessorEntityDto>> GetProcessorsByNameAsync(string name, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets processors by input schema ID from the Processor Manager
    /// </summary>
    Task<List<ProcessorEntityDto>> GetProcessorsByInputSchemaIdAsync(Guid inputSchemaId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets processors by output schema ID from the Processor Manager
    /// </summary>
    Task<List<ProcessorEntityDto>> GetProcessorsByOutputSchemaIdAsync(Guid outputSchemaId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates a processor implementation hash
    /// </summary>
    Task<ProcessorValidationResult> ValidateProcessorAsync(string implementationHash, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets paged processors from the Processor Manager
    /// </summary>
    Task<PagedProcessorResult> GetPagedProcessorsAsync(int page, int pageSize, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a processor exists
    /// </summary>
    Task<bool> ProcessorExistsAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new processor
    /// </summary>
    Task<ProcessorEntityDto> CreateProcessorAsync(ProcessorEntityDto processor, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing processor
    /// </summary>
    Task<ProcessorEntityDto> UpdateProcessorAsync(Guid id, ProcessorEntityDto processor, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a processor
    /// </summary>
    Task<bool> DeleteProcessorAsync(Guid id, CancellationToken cancellationToken = default);
}

/// <summary>
/// Data transfer object for Processor entities
/// </summary>
public class ProcessorEntityDto
{
    public Guid Id { get; set; }
    public string Version { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid InputSchemaId { get; set; } = Guid.Empty;
    public Guid OutputSchemaId { get; set; } = Guid.Empty;
    public string ImplementationHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
    public string CompositeKey => $"{Version}_{Name}";
}

/// <summary>
/// Result of processor validation
/// </summary>
public class ProcessorValidationResult
{
    public bool IsValid { get; set; }
    public List<string> Errors { get; set; } = new();
    public string? Message { get; set; }
}

/// <summary>
/// Paged result for processor queries
/// </summary>
public class PagedProcessorResult
{
    public List<ProcessorEntityDto> Processors { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}
