namespace Shared.Models;

/// <summary>
/// Response model for orchestration status
/// </summary>
public class OrchestrationStatusResponse
{
    public Guid OrchestratedFlowId { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? ErrorMessage { get; set; }
    public int TotalSteps { get; set; }
    public int CompletedSteps { get; set; }
    public int FailedSteps { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
}

/// <summary>
/// Model for orchestration cache data
/// </summary>
public class OrchestrationCacheData
{
    public Guid OrchestratedFlowId { get; set; }
    public DateTime CachedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public object? WorkflowData { get; set; }
    public List<object> AssignmentData { get; set; } = new();
    public Dictionary<string, object> StepData { get; set; } = new();
    public Dictionary<string, object> ProcessorData { get; set; } = new();
    public Dictionary<string, object> Metadata { get; set; } = new();
}

/// <summary>
/// Response model for scheduler status
/// </summary>
public class SchedulerStatusResponse
{
    public Guid OrchestratedFlowId { get; set; }
    public bool IsScheduled { get; set; }
    public string? CronExpression { get; set; }
    public DateTime? NextExecution { get; set; }
    public DateTime? LastExecution { get; set; }
    public string Status { get; set; } = string.Empty;
    public int ExecutionCount { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
}

/// <summary>
/// Response model for orchestration metrics
/// </summary>
public class OrchestrationMetricsResponse
{
    public int TotalOrchestrations { get; set; }
    public int ActiveOrchestrations { get; set; }
    public int ScheduledOrchestrations { get; set; }
    public int CompletedOrchestrations { get; set; }
    public int FailedOrchestrations { get; set; }
    public double AverageExecutionTime { get; set; }
    public double SuccessRate { get; set; }
    public DateTime MetricsGeneratedAt { get; set; }
    public Dictionary<string, object> AdditionalMetrics { get; set; } = new();
}

/// <summary>
/// Response model for validation results
/// </summary>
public class ValidationResponse
{
    public bool IsValid { get; set; }
    public List<string> Errors { get; set; } = new();
    public List<string> Warnings { get; set; } = new();
    public List<string> Suggestions { get; set; } = new();
    public DateTime ValidatedAt { get; set; }
    public string ValidatedBy { get; set; } = string.Empty;
    public Dictionary<string, object> ValidationDetails { get; set; } = new();
}

/// <summary>
/// Model for orchestration execution records
/// </summary>
public class OrchestrationExecutionRecord
{
    public Guid Id { get; set; }
    public Guid OrchestratedFlowId { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string Status { get; set; } = string.Empty;
    public TimeSpan? Duration { get; set; }
    public string? ErrorMessage { get; set; }
    public string? StackTrace { get; set; }
    public int TotalSteps { get; set; }
    public int CompletedSteps { get; set; }
    public int FailedSteps { get; set; }
    public string ExecutionContext { get; set; } = string.Empty;
    public Dictionary<string, object> Metadata { get; set; } = new();
    public List<OrchestrationStepRecord> StepRecords { get; set; } = new();
}

/// <summary>
/// Model for individual orchestration step records
/// </summary>
public class OrchestrationStepRecord
{
    public Guid Id { get; set; }
    public Guid StepId { get; set; }
    public string StepName { get; set; } = string.Empty;
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string Status { get; set; } = string.Empty;
    public TimeSpan? Duration { get; set; }
    public string? ErrorMessage { get; set; }
    public string? Input { get; set; }
    public string? Output { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
}

/// <summary>
/// Response model for health status
/// </summary>
public class HealthStatusResponse
{
    public string Status { get; set; } = string.Empty;
    public bool IsHealthy { get; set; }
    public DateTime CheckedAt { get; set; }
    public TimeSpan ResponseTime { get; set; }
    public string Version { get; set; } = string.Empty;
    public Dictionary<string, object> Dependencies { get; set; } = new();
    public List<string> Errors { get; set; } = new();
    public List<string> Warnings { get; set; } = new();
    public Dictionary<string, object> Metadata { get; set; } = new();
}
