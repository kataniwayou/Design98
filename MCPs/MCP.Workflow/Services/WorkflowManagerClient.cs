using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace MCP.Workflow.Services;

/// <summary>
/// HTTP client for communicating with Workflow Manager
/// </summary>
public class WorkflowManagerClient : IWorkflowManagerClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<WorkflowManagerClient> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    public WorkflowManagerClient(IHttpClientFactory httpClientFactory, ILogger<WorkflowManagerClient> logger)
    {
        _httpClient = httpClientFactory.CreateClient("Workflow");
        _logger = logger;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };
    }

    public async Task<List<WorkflowEntityDto>> GetAllWorkflowsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/Workflow", cancellationToken);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<List<WorkflowEntityDto>>(json, _jsonOptions) ?? new List<WorkflowEntityDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all workflows");
            throw;
        }
    }

    public async Task<WorkflowEntityDto?> GetWorkflowByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/Workflow/{id}", cancellationToken);
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;
            
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<WorkflowEntityDto>(json, _jsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting workflow by ID: {Id}", id);
            throw;
        }
    }

    public async Task<WorkflowEntityDto?> GetWorkflowByCompositeKeyAsync(string version, string name, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/Workflow/composite/{version}/{name}", cancellationToken);
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;
            
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<WorkflowEntityDto>(json, _jsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting workflow by composite key: {Version}_{Name}", version, name);
            throw;
        }
    }

    public async Task<List<WorkflowEntityDto>> GetWorkflowsByVersionAsync(string version, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/Workflow/version/{version}", cancellationToken);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<List<WorkflowEntityDto>>(json, _jsonOptions) ?? new List<WorkflowEntityDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting workflows by version: {Version}", version);
            throw;
        }
    }

    public async Task<List<WorkflowEntityDto>> GetWorkflowsByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/Workflow/name/{name}", cancellationToken);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<List<WorkflowEntityDto>>(json, _jsonOptions) ?? new List<WorkflowEntityDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting workflows by name: {Name}", name);
            throw;
        }
    }

    public async Task<List<WorkflowEntityDto>> GetWorkflowsByStepIdAsync(Guid stepId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/Workflow/step/{stepId}", cancellationToken);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<List<WorkflowEntityDto>>(json, _jsonOptions) ?? new List<WorkflowEntityDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting workflows by step ID: {StepId}", stepId);
            throw;
        }
    }

    public async Task<List<WorkflowEntityDto>> GetWorkflowsByStepIdsAsync(List<Guid> stepIds, CancellationToken cancellationToken = default)
    {
        try
        {
            var stepIdsQuery = string.Join(",", stepIds);
            var response = await _httpClient.GetAsync($"/api/Workflow/steps?stepIds={stepIdsQuery}", cancellationToken);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<List<WorkflowEntityDto>>(json, _jsonOptions) ?? new List<WorkflowEntityDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting workflows by step IDs: {StepIds}", string.Join(",", stepIds));
            throw;
        }
    }

    public async Task<List<WorkflowEntityDto>> SearchWorkflowsAsync(string? query = null, string? version = null, string? name = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var queryParams = new List<string>();
            if (!string.IsNullOrEmpty(query)) queryParams.Add($"query={Uri.EscapeDataString(query)}");
            if (!string.IsNullOrEmpty(version)) queryParams.Add($"version={Uri.EscapeDataString(version)}");
            if (!string.IsNullOrEmpty(name)) queryParams.Add($"name={Uri.EscapeDataString(name)}");

            var queryString = queryParams.Count > 0 ? "?" + string.Join("&", queryParams) : "";
            var response = await _httpClient.GetAsync($"/api/Workflow/search{queryString}", cancellationToken);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<List<WorkflowEntityDto>>(json, _jsonOptions) ?? new List<WorkflowEntityDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching workflows with query: {Query}, version: {Version}, name: {Name}", query, version, name);
            throw;
        }
    }

    public async Task<(List<WorkflowEntityDto> workflows, int totalCount)> GetPagedWorkflowsAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/Workflow/paged?page={page}&pageSize={pageSize}", cancellationToken);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            
            using var document = JsonDocument.Parse(json);
            var workflows = JsonSerializer.Deserialize<List<WorkflowEntityDto>>(
                document.RootElement.GetProperty("workflows").GetRawText(), _jsonOptions) ?? new List<WorkflowEntityDto>();
            var totalCount = document.RootElement.GetProperty("totalCount").GetInt32();
            
            return (workflows, totalCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting paged workflows: page {Page}, pageSize {PageSize}", page, pageSize);
            throw;
        }
    }

    public async Task<WorkflowEntityDto> CreateWorkflowAsync(WorkflowEntityDto workflow, CancellationToken cancellationToken = default)
    {
        try
        {
            var json = JsonSerializer.Serialize(workflow, _jsonOptions);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("/api/Workflow", content, cancellationToken);
            response.EnsureSuccessStatusCode();
            var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<WorkflowEntityDto>(responseJson, _jsonOptions)!;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating workflow: {Version}_{Name}", workflow.Version, workflow.Name);
            throw;
        }
    }

    public async Task<WorkflowEntityDto> UpdateWorkflowAsync(Guid id, WorkflowEntityDto workflow, CancellationToken cancellationToken = default)
    {
        try
        {
            var json = JsonSerializer.Serialize(workflow, _jsonOptions);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"/api/Workflow/{id}", content, cancellationToken);
            response.EnsureSuccessStatusCode();
            var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<WorkflowEntityDto>(responseJson, _jsonOptions)!;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating workflow: {Id}", id);
            throw;
        }
    }

    public async Task DeleteWorkflowAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"/api/Workflow/{id}", cancellationToken);
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting workflow: {Id}", id);
            throw;
        }
    }

    public async Task<bool> WorkflowExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Head, $"api/workflow/{id}");
            var response = await _httpClient.SendAsync(request, cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking workflow existence: {Id}", id);
            return false;
        }
    }
}
