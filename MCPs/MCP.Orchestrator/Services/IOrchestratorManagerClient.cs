using Shared.Models;

namespace MCP.Orchestrator.Services;

/// <summary>
/// Interface for Orchestrator Manager HTTP client operations
/// </summary>
public interface IOrchestratorManagerClient
{
    /// <summary>
    /// Starts orchestration for the specified orchestrated flow ID
    /// </summary>
    Task<bool> StartOrchestrationAsync(Guid orchestratedFlowId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Stops orchestration for the specified orchestrated flow ID
    /// </summary>
    Task<bool> StopOrchestrationAsync(Guid orchestratedFlowId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets orchestration status for the specified orchestrated flow ID
    /// </summary>
    Task<OrchestrationStatusResponse?> GetOrchestrationStatusAsync(Guid orchestratedFlowId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets orchestration cache data for the specified orchestrated flow ID
    /// </summary>
    Task<OrchestrationCacheData?> GetOrchestrationCacheAsync(Guid orchestratedFlowId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Clears orchestration cache for the specified orchestrated flow ID
    /// </summary>
    Task<bool> ClearOrchestrationCacheAsync(Guid orchestratedFlowId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Starts scheduler for the specified orchestrated flow ID
    /// </summary>
    Task<bool> StartSchedulerAsync(Guid orchestratedFlowId, string cronExpression, CancellationToken cancellationToken = default);

    /// <summary>
    /// Stops scheduler for the specified orchestrated flow ID
    /// </summary>
    Task<bool> StopSchedulerAsync(Guid orchestratedFlowId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets scheduler status for the specified orchestrated flow ID
    /// </summary>
    Task<SchedulerStatusResponse?> GetSchedulerStatusAsync(Guid orchestratedFlowId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all active orchestrations
    /// </summary>
    Task<List<OrchestrationStatusResponse>> GetActiveOrchestrationsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all scheduled orchestrations
    /// </summary>
    Task<List<SchedulerStatusResponse>> GetScheduledOrchestrationsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets orchestration metrics
    /// </summary>
    Task<OrchestrationMetricsResponse?> GetOrchestrationMetricsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets health status of the orchestrator
    /// </summary>
    Task<HealthStatusResponse?> GetHealthStatusAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates orchestration configuration
    /// </summary>
    Task<ValidationResponse?> ValidateOrchestrationAsync(Guid orchestratedFlowId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets orchestration execution history
    /// </summary>
    Task<List<OrchestrationExecutionRecord>> GetExecutionHistoryAsync(Guid orchestratedFlowId, int? limit = null, CancellationToken cancellationToken = default);
}
