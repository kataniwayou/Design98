using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Shared.Entities;
using System.Text;

namespace MCP.OrchestratedFlow.Services;

/// <summary>
/// HTTP client for Manager.OrchestratedFlow service operations
/// </summary>
public class OrchestratedFlowManagerClient : IOrchestratedFlowManagerClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<OrchestratedFlowManagerClient> _logger;

    public OrchestratedFlowManagerClient(IHttpClientFactory httpClientFactory, ILogger<OrchestratedFlowManagerClient> logger)
    {
        _httpClient = httpClientFactory.CreateClient("OrchestratedFlow");
        _logger = logger;
    }

    public async Task<OrchestratedFlowEntity?> GetByIdAsync(Guid id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/OrchestratedFlow/{id}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<OrchestratedFlowEntity>(content);
            }
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting orchestrated flow by ID: {Id}", id);
            return null;
        }
    }

    public async Task<OrchestratedFlowEntity?> GetByCompositeKeyAsync(string version, string name)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/OrchestratedFlow/composite/{version}/{name}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<OrchestratedFlowEntity>(content);
            }
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting orchestrated flow by composite key: {Version}_{Name}", version, name);
            return null;
        }
    }

    public async Task<List<OrchestratedFlowEntity>> GetAllAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/OrchestratedFlow");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<OrchestratedFlowEntity>>(content) ?? new List<OrchestratedFlowEntity>();
            }
            return new List<OrchestratedFlowEntity>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all orchestrated flows");
            return new List<OrchestratedFlowEntity>();
        }
    }

    public async Task<List<OrchestratedFlowEntity>> GetPagedAsync(int page, int pageSize)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/OrchestratedFlow/paged?page={page}&pageSize={pageSize}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<OrchestratedFlowEntity>>(content) ?? new List<OrchestratedFlowEntity>();
            }
            return new List<OrchestratedFlowEntity>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting paged orchestrated flows: Page {Page}, PageSize {PageSize}", page, pageSize);
            return new List<OrchestratedFlowEntity>();
        }
    }

    public async Task<List<OrchestratedFlowEntity>> GetByWorkflowIdAsync(Guid workflowId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/OrchestratedFlow/workflow/{workflowId}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<OrchestratedFlowEntity>>(content) ?? new List<OrchestratedFlowEntity>();
            }
            return new List<OrchestratedFlowEntity>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting orchestrated flows by workflow ID: {WorkflowId}", workflowId);
            return new List<OrchestratedFlowEntity>();
        }
    }

    public async Task<List<OrchestratedFlowEntity>> GetByAssignmentIdsAsync(List<Guid> assignmentIds)
    {
        try
        {
            var json = JsonConvert.SerializeObject(assignmentIds);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("api/OrchestratedFlow/assignments", content);
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<OrchestratedFlowEntity>>(responseContent) ?? new List<OrchestratedFlowEntity>();
            }
            return new List<OrchestratedFlowEntity>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting orchestrated flows by assignment IDs: {AssignmentIds}", string.Join(", ", assignmentIds));
            return new List<OrchestratedFlowEntity>();
        }
    }

    public async Task<List<OrchestratedFlowEntity>> SearchAsync(string query)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/OrchestratedFlow/search?query={Uri.EscapeDataString(query)}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<OrchestratedFlowEntity>>(content) ?? new List<OrchestratedFlowEntity>();
            }
            return new List<OrchestratedFlowEntity>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching orchestrated flows with query: {Query}", query);
            return new List<OrchestratedFlowEntity>();
        }
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/OrchestratedFlow/{id}/exists");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if orchestrated flow exists: {Id}", id);
            return false;
        }
    }

    public async Task<OrchestratedFlowEntity> CreateAsync(OrchestratedFlowEntity orchestratedFlow)
    {
        try
        {
            var json = JsonConvert.SerializeObject(orchestratedFlow);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("api/OrchestratedFlow", content);
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<OrchestratedFlowEntity>(responseContent) ?? orchestratedFlow;
            }
            throw new HttpRequestException($"Failed to create orchestrated flow: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating orchestrated flow: {Name}", orchestratedFlow.Name);
            throw;
        }
    }

    public async Task<OrchestratedFlowEntity> UpdateAsync(OrchestratedFlowEntity orchestratedFlow)
    {
        try
        {
            var json = JsonConvert.SerializeObject(orchestratedFlow);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"api/OrchestratedFlow/{orchestratedFlow.Id}", content);
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<OrchestratedFlowEntity>(responseContent) ?? orchestratedFlow;
            }
            throw new HttpRequestException($"Failed to update orchestrated flow: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating orchestrated flow: {Id}", orchestratedFlow.Id);
            throw;
        }
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"api/OrchestratedFlow/{id}");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting orchestrated flow: {Id}", id);
            return false;
        }
    }

    public async Task<bool> ValidateAsync(OrchestratedFlowEntity orchestratedFlow)
    {
        try
        {
            var json = JsonConvert.SerializeObject(orchestratedFlow);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("api/OrchestratedFlow/validate", content);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating orchestrated flow: {Name}", orchestratedFlow.Name);
            return false;
        }
    }
}
