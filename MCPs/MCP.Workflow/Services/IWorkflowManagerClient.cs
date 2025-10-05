namespace MCP.Workflow.Services;

/// <summary>
/// DTO for Workflow entity communication
/// </summary>
public class WorkflowEntityDto
{
    public Guid Id { get; set; }
    public string Version { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<Guid> StepIds { get; set; } = new List<Guid>();
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public string UpdatedBy { get; set; } = string.Empty;
    public string CompositeKey => $"{Version}_{Name}";
}

/// <summary>
/// Interface for communicating with Workflow Manager service
/// </summary>
public interface IWorkflowManagerClient
{
    Task<List<WorkflowEntityDto>> GetAllWorkflowsAsync(CancellationToken cancellationToken = default);
    Task<WorkflowEntityDto?> GetWorkflowByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<WorkflowEntityDto?> GetWorkflowByCompositeKeyAsync(string version, string name, CancellationToken cancellationToken = default);
    Task<List<WorkflowEntityDto>> GetWorkflowsByVersionAsync(string version, CancellationToken cancellationToken = default);
    Task<List<WorkflowEntityDto>> GetWorkflowsByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<List<WorkflowEntityDto>> GetWorkflowsByStepIdAsync(Guid stepId, CancellationToken cancellationToken = default);
    Task<List<WorkflowEntityDto>> GetWorkflowsByStepIdsAsync(List<Guid> stepIds, CancellationToken cancellationToken = default);
    Task<List<WorkflowEntityDto>> SearchWorkflowsAsync(string? query = null, string? version = null, string? name = null, CancellationToken cancellationToken = default);
    Task<(List<WorkflowEntityDto> workflows, int totalCount)> GetPagedWorkflowsAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<WorkflowEntityDto> CreateWorkflowAsync(WorkflowEntityDto workflow, CancellationToken cancellationToken = default);
    Task<WorkflowEntityDto> UpdateWorkflowAsync(Guid id, WorkflowEntityDto workflow, CancellationToken cancellationToken = default);
    Task DeleteWorkflowAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> WorkflowExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
