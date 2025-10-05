using Shared.Entities;

namespace MCP.OrchestratedFlow.Services;

/// <summary>
/// Interface for OrchestratedFlow Manager HTTP client operations
/// </summary>
public interface IOrchestratedFlowManagerClient
{
    /// <summary>
    /// Gets an orchestrated flow by ID
    /// </summary>
    Task<OrchestratedFlowEntity?> GetByIdAsync(Guid id);

    /// <summary>
    /// Gets an orchestrated flow by composite key (version_name)
    /// </summary>
    Task<OrchestratedFlowEntity?> GetByCompositeKeyAsync(string version, string name);

    /// <summary>
    /// Gets all orchestrated flows
    /// </summary>
    Task<List<OrchestratedFlowEntity>> GetAllAsync();

    /// <summary>
    /// Gets orchestrated flows with pagination
    /// </summary>
    Task<List<OrchestratedFlowEntity>> GetPagedAsync(int page, int pageSize);

    /// <summary>
    /// Gets orchestrated flows by workflow ID
    /// </summary>
    Task<List<OrchestratedFlowEntity>> GetByWorkflowIdAsync(Guid workflowId);

    /// <summary>
    /// Gets orchestrated flows by assignment IDs
    /// </summary>
    Task<List<OrchestratedFlowEntity>> GetByAssignmentIdsAsync(List<Guid> assignmentIds);

    /// <summary>
    /// Searches orchestrated flows by query
    /// </summary>
    Task<List<OrchestratedFlowEntity>> SearchAsync(string query);

    /// <summary>
    /// Checks if an orchestrated flow exists by ID
    /// </summary>
    Task<bool> ExistsAsync(Guid id);

    /// <summary>
    /// Creates a new orchestrated flow
    /// </summary>
    Task<OrchestratedFlowEntity> CreateAsync(OrchestratedFlowEntity orchestratedFlow);

    /// <summary>
    /// Updates an existing orchestrated flow
    /// </summary>
    Task<OrchestratedFlowEntity> UpdateAsync(OrchestratedFlowEntity orchestratedFlow);

    /// <summary>
    /// Deletes an orchestrated flow by ID
    /// </summary>
    Task<bool> DeleteAsync(Guid id);

    /// <summary>
    /// Validates an orchestrated flow
    /// </summary>
    Task<bool> ValidateAsync(OrchestratedFlowEntity orchestratedFlow);
}
