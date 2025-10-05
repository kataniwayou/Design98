using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Shared.Models;
using System.Text;

namespace MCP.Orchestrator.Services;

/// <summary>
/// HTTP client implementation for Manager.Orchestrator service
/// </summary>
public class OrchestratorManagerClient : IOrchestratorManagerClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<OrchestratorManagerClient> _logger;
    private readonly string _baseUrl;

    public OrchestratorManagerClient(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        ILogger<OrchestratorManagerClient> logger)
    {
        _httpClient = httpClientFactory.CreateClient("Orchestrator");
        _logger = logger;
        _baseUrl = configuration["ManagerUrls:Orchestrator"] ?? "http://localhost:5100";
        
        if (!_baseUrl.EndsWith('/'))
            _baseUrl += '/';
    }

    /// <summary>
    /// Starts orchestration for the specified orchestrated flow ID
    /// </summary>
    public async Task<bool> StartOrchestrationAsync(Guid orchestratedFlowId, CancellationToken cancellationToken = default)
    {
        try
        {
            var url = $"{_baseUrl}api/orchestration/start/{orchestratedFlowId}";
            var response = await _httpClient.PostAsync(url, null, cancellationToken);
            
            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Successfully started orchestration for flow {OrchestratedFlowId}", orchestratedFlowId);
                return true;
            }
            
            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogWarning("Failed to start orchestration for flow {OrchestratedFlowId}. Status: {StatusCode}, Error: {Error}", 
                orchestratedFlowId, response.StatusCode, errorContent);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error starting orchestration for flow {OrchestratedFlowId}", orchestratedFlowId);
            return false;
        }
    }

    /// <summary>
    /// Stops orchestration for the specified orchestrated flow ID
    /// </summary>
    public async Task<bool> StopOrchestrationAsync(Guid orchestratedFlowId, CancellationToken cancellationToken = default)
    {
        try
        {
            var url = $"{_baseUrl}api/orchestration/stop/{orchestratedFlowId}";
            var response = await _httpClient.PostAsync(url, null, cancellationToken);
            
            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Successfully stopped orchestration for flow {OrchestratedFlowId}", orchestratedFlowId);
                return true;
            }
            
            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogWarning("Failed to stop orchestration for flow {OrchestratedFlowId}. Status: {StatusCode}, Error: {Error}", 
                orchestratedFlowId, response.StatusCode, errorContent);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error stopping orchestration for flow {OrchestratedFlowId}", orchestratedFlowId);
            return false;
        }
    }

    /// <summary>
    /// Gets orchestration status for the specified orchestrated flow ID
    /// </summary>
    public async Task<OrchestrationStatusResponse?> GetOrchestrationStatusAsync(Guid orchestratedFlowId, CancellationToken cancellationToken = default)
    {
        try
        {
            var url = $"{_baseUrl}api/orchestration/status/{orchestratedFlowId}";
            var response = await _httpClient.GetAsync(url, cancellationToken);
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var status = JsonConvert.DeserializeObject<OrchestrationStatusResponse>(content);
                _logger.LogDebug("Retrieved orchestration status for flow {OrchestratedFlowId}", orchestratedFlowId);
                return status;
            }
            
            _logger.LogWarning("Failed to get orchestration status for flow {OrchestratedFlowId}. Status: {StatusCode}", 
                orchestratedFlowId, response.StatusCode);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting orchestration status for flow {OrchestratedFlowId}", orchestratedFlowId);
            return null;
        }
    }

    /// <summary>
    /// Gets orchestration cache data for the specified orchestrated flow ID
    /// </summary>
    public async Task<OrchestrationCacheData?> GetOrchestrationCacheAsync(Guid orchestratedFlowId, CancellationToken cancellationToken = default)
    {
        try
        {
            var url = $"{_baseUrl}api/orchestration/cache/{orchestratedFlowId}";
            var response = await _httpClient.GetAsync(url, cancellationToken);
            
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var cacheData = JsonConvert.DeserializeObject<OrchestrationCacheData>(content);
                _logger.LogDebug("Retrieved orchestration cache for flow {OrchestratedFlowId}", orchestratedFlowId);
                return cacheData;
            }
            
            _logger.LogWarning("Failed to get orchestration cache for flow {OrchestratedFlowId}. Status: {StatusCode}", 
                orchestratedFlowId, response.StatusCode);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting orchestration cache for flow {OrchestratedFlowId}", orchestratedFlowId);
            return null;
        }
    }

    /// <summary>
    /// Clears orchestration cache for the specified orchestrated flow ID
    /// </summary>
    public async Task<bool> ClearOrchestrationCacheAsync(Guid orchestratedFlowId, CancellationToken cancellationToken = default)
    {
        try
        {
            var url = $"{_baseUrl}api/orchestration/cache/{orchestratedFlowId}";
            var response = await _httpClient.DeleteAsync(url, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Successfully cleared orchestration cache for flow {OrchestratedFlowId}", orchestratedFlowId);
                return true;
            }

            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogWarning("Failed to clear orchestration cache for flow {OrchestratedFlowId}. Status: {StatusCode}, Error: {Error}",
                orchestratedFlowId, response.StatusCode, errorContent);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error clearing orchestration cache for flow {OrchestratedFlowId}", orchestratedFlowId);
            return false;
        }
    }

    /// <summary>
    /// Starts scheduler for the specified orchestrated flow ID
    /// </summary>
    public async Task<bool> StartSchedulerAsync(Guid orchestratedFlowId, string cronExpression, CancellationToken cancellationToken = default)
    {
        try
        {
            var url = $"{_baseUrl}api/orchestration/scheduler/start/{orchestratedFlowId}";
            var requestBody = JsonConvert.SerializeObject(new { cronExpression });
            var content = new StringContent(requestBody, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url, content, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Successfully started scheduler for flow {OrchestratedFlowId} with cron {CronExpression}",
                    orchestratedFlowId, cronExpression);
                return true;
            }

            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogWarning("Failed to start scheduler for flow {OrchestratedFlowId}. Status: {StatusCode}, Error: {Error}",
                orchestratedFlowId, response.StatusCode, errorContent);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error starting scheduler for flow {OrchestratedFlowId}", orchestratedFlowId);
            return false;
        }
    }

    /// <summary>
    /// Stops scheduler for the specified orchestrated flow ID
    /// </summary>
    public async Task<bool> StopSchedulerAsync(Guid orchestratedFlowId, CancellationToken cancellationToken = default)
    {
        try
        {
            var url = $"{_baseUrl}api/orchestration/scheduler/stop/{orchestratedFlowId}";
            var response = await _httpClient.PostAsync(url, null, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Successfully stopped scheduler for flow {OrchestratedFlowId}", orchestratedFlowId);
                return true;
            }

            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogWarning("Failed to stop scheduler for flow {OrchestratedFlowId}. Status: {StatusCode}, Error: {Error}",
                orchestratedFlowId, response.StatusCode, errorContent);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error stopping scheduler for flow {OrchestratedFlowId}", orchestratedFlowId);
            return false;
        }
    }

    /// <summary>
    /// Gets scheduler status for the specified orchestrated flow ID
    /// </summary>
    public async Task<SchedulerStatusResponse?> GetSchedulerStatusAsync(Guid orchestratedFlowId, CancellationToken cancellationToken = default)
    {
        try
        {
            var url = $"{_baseUrl}api/orchestration/scheduler/status/{orchestratedFlowId}";
            var response = await _httpClient.GetAsync(url, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var status = JsonConvert.DeserializeObject<SchedulerStatusResponse>(content);
                _logger.LogDebug("Retrieved scheduler status for flow {OrchestratedFlowId}", orchestratedFlowId);
                return status;
            }

            _logger.LogWarning("Failed to get scheduler status for flow {OrchestratedFlowId}. Status: {StatusCode}",
                orchestratedFlowId, response.StatusCode);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting scheduler status for flow {OrchestratedFlowId}", orchestratedFlowId);
            return null;
        }
    }

    /// <summary>
    /// Gets all active orchestrations
    /// </summary>
    public async Task<List<OrchestrationStatusResponse>> GetActiveOrchestrationsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var url = $"{_baseUrl}api/orchestration/active";
            var response = await _httpClient.GetAsync(url, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var orchestrations = JsonConvert.DeserializeObject<List<OrchestrationStatusResponse>>(content) ?? new List<OrchestrationStatusResponse>();
                _logger.LogDebug("Retrieved {Count} active orchestrations", orchestrations.Count);
                return orchestrations;
            }

            _logger.LogWarning("Failed to get active orchestrations. Status: {StatusCode}", response.StatusCode);
            return new List<OrchestrationStatusResponse>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting active orchestrations");
            return new List<OrchestrationStatusResponse>();
        }
    }

    /// <summary>
    /// Gets all scheduled orchestrations
    /// </summary>
    public async Task<List<SchedulerStatusResponse>> GetScheduledOrchestrationsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var url = $"{_baseUrl}api/orchestration/scheduled";
            var response = await _httpClient.GetAsync(url, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var orchestrations = JsonConvert.DeserializeObject<List<SchedulerStatusResponse>>(content) ?? new List<SchedulerStatusResponse>();
                _logger.LogDebug("Retrieved {Count} scheduled orchestrations", orchestrations.Count);
                return orchestrations;
            }

            _logger.LogWarning("Failed to get scheduled orchestrations. Status: {StatusCode}", response.StatusCode);
            return new List<SchedulerStatusResponse>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting scheduled orchestrations");
            return new List<SchedulerStatusResponse>();
        }
    }

    /// <summary>
    /// Gets orchestration metrics
    /// </summary>
    public async Task<OrchestrationMetricsResponse?> GetOrchestrationMetricsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var url = $"{_baseUrl}api/orchestration/metrics";
            var response = await _httpClient.GetAsync(url, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var metrics = JsonConvert.DeserializeObject<OrchestrationMetricsResponse>(content);
                _logger.LogDebug("Retrieved orchestration metrics");
                return metrics;
            }

            _logger.LogWarning("Failed to get orchestration metrics. Status: {StatusCode}", response.StatusCode);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting orchestration metrics");
            return null;
        }
    }

    /// <summary>
    /// Gets health status of the orchestrator
    /// </summary>
    public async Task<HealthStatusResponse?> GetHealthStatusAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var url = $"{_baseUrl}health";
            var response = await _httpClient.GetAsync(url, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var health = JsonConvert.DeserializeObject<HealthStatusResponse>(content);
                _logger.LogDebug("Retrieved health status");
                return health;
            }

            _logger.LogWarning("Failed to get health status. Status: {StatusCode}", response.StatusCode);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting health status");
            return null;
        }
    }

    /// <summary>
    /// Validates orchestration configuration
    /// </summary>
    public async Task<ValidationResponse?> ValidateOrchestrationAsync(Guid orchestratedFlowId, CancellationToken cancellationToken = default)
    {
        try
        {
            var url = $"{_baseUrl}api/orchestration/validate/{orchestratedFlowId}";
            var response = await _httpClient.GetAsync(url, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var validation = JsonConvert.DeserializeObject<ValidationResponse>(content);
                _logger.LogDebug("Retrieved validation result for flow {OrchestratedFlowId}", orchestratedFlowId);
                return validation;
            }

            _logger.LogWarning("Failed to validate orchestration for flow {OrchestratedFlowId}. Status: {StatusCode}",
                orchestratedFlowId, response.StatusCode);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating orchestration for flow {OrchestratedFlowId}", orchestratedFlowId);
            return null;
        }
    }

    /// <summary>
    /// Gets orchestration execution history
    /// </summary>
    public async Task<List<OrchestrationExecutionRecord>> GetExecutionHistoryAsync(Guid orchestratedFlowId, int? limit = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var url = $"{_baseUrl}api/orchestration/history/{orchestratedFlowId}";
            if (limit.HasValue)
                url += $"?limit={limit.Value}";

            var response = await _httpClient.GetAsync(url, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var history = JsonConvert.DeserializeObject<List<OrchestrationExecutionRecord>>(content) ?? new List<OrchestrationExecutionRecord>();
                _logger.LogDebug("Retrieved {Count} execution records for flow {OrchestratedFlowId}", history.Count, orchestratedFlowId);
                return history;
            }

            _logger.LogWarning("Failed to get execution history for flow {OrchestratedFlowId}. Status: {StatusCode}",
                orchestratedFlowId, response.StatusCode);
            return new List<OrchestrationExecutionRecord>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting execution history for flow {OrchestratedFlowId}", orchestratedFlowId);
            return new List<OrchestrationExecutionRecord>();
        }
    }
}
