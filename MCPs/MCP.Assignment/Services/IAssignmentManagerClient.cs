namespace MCP.Assignment.Services;

/// <summary>
/// Assignment entity DTO for MCP operations
/// </summary>
public class AssignmentEntityDto
{
    public Guid Id { get; set; }
    public string Version { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid StepId { get; set; } = Guid.Empty;
    public List<Guid> EntityIds { get; set; } = new List<Guid>();
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
    
    /// <summary>
    /// Gets the composite key in format "version_name"
    /// </summary>
    public string CompositeKey => $"{Version}_{Name}";
}

/// <summary>
/// Assignment validation result
/// </summary>
public class AssignmentValidationResult
{
    public bool IsValid { get; set; }
    public List<string> ValidationErrors { get; set; } = new List<string>();
    public string? Message { get; set; }
}

/// <summary>
/// Paged assignment result
/// </summary>
public class PagedAssignmentResult
{
    public List<AssignmentEntityDto> Assignments { get; set; } = new List<AssignmentEntityDto>();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
    public bool HasNextPage { get; set; }
    public bool HasPreviousPage { get; set; }
}

/// <summary>
/// Client interface for communicating with Assignment Manager
/// </summary>
public interface IAssignmentManagerClient
{
    /// <summary>
    /// Gets all assignments
    /// </summary>
    Task<List<AssignmentEntityDto>> GetAllAssignmentsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets assignment by ID
    /// </summary>
    Task<AssignmentEntityDto?> GetAssignmentByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets assignment by composite key (version_name)
    /// </summary>
    Task<AssignmentEntityDto?> GetAssignmentByCompositeKeyAsync(string version, string name, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets assignments by version
    /// </summary>
    Task<List<AssignmentEntityDto>> GetAssignmentsByVersionAsync(string version, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets assignments by name
    /// </summary>
    Task<List<AssignmentEntityDto>> GetAssignmentsByNameAsync(string name, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets assignments by step ID
    /// </summary>
    Task<List<AssignmentEntityDto>> GetAssignmentsByStepIdAsync(Guid stepId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets assignments by entity ID
    /// </summary>
    Task<List<AssignmentEntityDto>> GetAssignmentsByEntityIdAsync(Guid entityId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates assignment configuration
    /// </summary>
    Task<AssignmentValidationResult> ValidateAssignmentAsync(AssignmentEntityDto assignment, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets paged assignments
    /// </summary>
    Task<PagedAssignmentResult> GetPagedAssignmentsAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if assignment exists
    /// </summary>
    Task<bool> AssignmentExistsAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new assignment
    /// </summary>
    Task<AssignmentEntityDto> CreateAssignmentAsync(AssignmentEntityDto assignment, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing assignment
    /// </summary>
    Task<AssignmentEntityDto> UpdateAssignmentAsync(AssignmentEntityDto assignment, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes an assignment
    /// </summary>
    Task<bool> DeleteAssignmentAsync(Guid id, CancellationToken cancellationToken = default);
}
