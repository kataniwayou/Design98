using Shared.Entities.Enums;

namespace MCP.Step.Services;

/// <summary>
/// Data transfer object for Step entity operations
/// </summary>
public class StepEntityDto
{
    public Guid Id { get; set; }
    public string Version { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid ProcessorId { get; set; } = Guid.Empty;
    public List<Guid> NextStepIds { get; set; } = new List<Guid>();
    public StepEntryCondition EntryCondition { get; set; } = StepEntryCondition.PreviousCompleted;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
    public string CompositeKey => $"{Version}_{Name}";
}

/// <summary>
/// Result object for step validation operations
/// </summary>
public class StepValidationResult
{
    public bool IsValid { get; set; }
    public List<string> ValidationErrors { get; set; } = new List<string>();
    public string? ProcessorName { get; set; }
    public bool ProcessorExists { get; set; }
    public List<string> NextStepNames { get; set; } = new List<string>();
    public List<string> InvalidNextStepIds { get; set; } = new List<string>();
}

/// <summary>
/// Paged result for step queries
/// </summary>
public class PagedStepResult
{
    public List<StepEntityDto> Items { get; set; } = new List<StepEntityDto>();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public bool HasNextPage => PageNumber < TotalPages;
    public bool HasPreviousPage => PageNumber > 1;
}

/// <summary>
/// Client interface for communicating with Step Manager service
/// </summary>
public interface IStepManagerClient
{
    /// <summary>
    /// Get all steps
    /// </summary>
    Task<List<StepEntityDto>> GetAllStepsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Get step by ID
    /// </summary>
    Task<StepEntityDto?> GetStepByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get step by composite key (version_name)
    /// </summary>
    Task<StepEntityDto?> GetStepByCompositeKeyAsync(string version, string name, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get steps by version
    /// </summary>
    Task<List<StepEntityDto>> GetStepsByVersionAsync(string version, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get steps by name
    /// </summary>
    Task<List<StepEntityDto>> GetStepsByNameAsync(string name, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get steps by processor ID
    /// </summary>
    Task<List<StepEntityDto>> GetStepsByProcessorIdAsync(Guid processorId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get steps by next step ID
    /// </summary>
    Task<List<StepEntityDto>> GetStepsByNextStepIdAsync(Guid nextStepId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get steps by entry condition
    /// </summary>
    Task<List<StepEntityDto>> GetStepsByEntryConditionAsync(StepEntryCondition entryCondition, CancellationToken cancellationToken = default);

    /// <summary>
    /// Validate step configuration
    /// </summary>
    Task<StepValidationResult> ValidateStepAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get paged steps
    /// </summary>
    Task<PagedStepResult> GetPagedStepsAsync(int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if step exists
    /// </summary>
    Task<bool> StepExistsAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Create new step
    /// </summary>
    Task<StepEntityDto> CreateStepAsync(StepEntityDto step, CancellationToken cancellationToken = default);

    /// <summary>
    /// Update existing step
    /// </summary>
    Task<StepEntityDto> UpdateStepAsync(Guid id, StepEntityDto step, CancellationToken cancellationToken = default);

    /// <summary>
    /// Delete step
    /// </summary>
    Task<bool> DeleteStepAsync(Guid id, CancellationToken cancellationToken = default);
}
