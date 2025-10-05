using System.Text;
using System.Text.Json;
using Shared.Entities.Enums;

namespace MCP.Step.Services;

/// <summary>
/// HTTP client implementation for communicating with Step Manager service
/// </summary>
public class StepManagerClient : IStepManagerClient
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public StepManagerClient(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("Step");
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };
    }

    public async Task<List<StepEntityDto>> GetAllStepsAsync(CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync("/api/Step", cancellationToken);
        response.EnsureSuccessStatusCode();
        
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        return JsonSerializer.Deserialize<List<StepEntityDto>>(json, _jsonOptions) ?? new List<StepEntityDto>();
    }

    public async Task<StepEntityDto?> GetStepByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync($"/api/Step/{id}", cancellationToken);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;
            
        response.EnsureSuccessStatusCode();
        
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        return JsonSerializer.Deserialize<StepEntityDto>(json, _jsonOptions);
    }

    public async Task<StepEntityDto?> GetStepByCompositeKeyAsync(string version, string name, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync($"/api/Step/composite/{version}/{name}", cancellationToken);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;
            
        response.EnsureSuccessStatusCode();
        
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        return JsonSerializer.Deserialize<StepEntityDto>(json, _jsonOptions);
    }

    public async Task<List<StepEntityDto>> GetStepsByVersionAsync(string version, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync($"/api/Step/version/{version}", cancellationToken);
        response.EnsureSuccessStatusCode();
        
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        return JsonSerializer.Deserialize<List<StepEntityDto>>(json, _jsonOptions) ?? new List<StepEntityDto>();
    }

    public async Task<List<StepEntityDto>> GetStepsByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync($"/api/Step/name/{name}", cancellationToken);
        response.EnsureSuccessStatusCode();
        
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        return JsonSerializer.Deserialize<List<StepEntityDto>>(json, _jsonOptions) ?? new List<StepEntityDto>();
    }

    public async Task<List<StepEntityDto>> GetStepsByProcessorIdAsync(Guid processorId, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync($"/api/Step/processor/{processorId}", cancellationToken);
        response.EnsureSuccessStatusCode();
        
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        return JsonSerializer.Deserialize<List<StepEntityDto>>(json, _jsonOptions) ?? new List<StepEntityDto>();
    }

    public async Task<List<StepEntityDto>> GetStepsByNextStepIdAsync(Guid nextStepId, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync($"/api/Step/nextstep/{nextStepId}", cancellationToken);
        response.EnsureSuccessStatusCode();
        
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        return JsonSerializer.Deserialize<List<StepEntityDto>>(json, _jsonOptions) ?? new List<StepEntityDto>();
    }

    public async Task<List<StepEntityDto>> GetStepsByEntryConditionAsync(StepEntryCondition entryCondition, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync($"/api/Step/entrycondition/{entryCondition}", cancellationToken);
        response.EnsureSuccessStatusCode();
        
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        return JsonSerializer.Deserialize<List<StepEntityDto>>(json, _jsonOptions) ?? new List<StepEntityDto>();
    }

    public async Task<StepValidationResult> ValidateStepAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync($"/api/Step/{id}/validate", cancellationToken);
        response.EnsureSuccessStatusCode();
        
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        return JsonSerializer.Deserialize<StepValidationResult>(json, _jsonOptions) ?? new StepValidationResult();
    }

    public async Task<PagedStepResult> GetPagedStepsAsync(int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync($"/api/Step/paged?pageNumber={pageNumber}&pageSize={pageSize}", cancellationToken);
        response.EnsureSuccessStatusCode();
        
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        return JsonSerializer.Deserialize<PagedStepResult>(json, _jsonOptions) ?? new PagedStepResult();
    }

    public async Task<bool> StepExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync($"/api/Step/{id}/exists", cancellationToken);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return false;
            
        response.EnsureSuccessStatusCode();
        
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        return JsonSerializer.Deserialize<bool>(json, _jsonOptions);
    }

    public async Task<StepEntityDto> CreateStepAsync(StepEntityDto step, CancellationToken cancellationToken = default)
    {
        var json = JsonSerializer.Serialize(step, _jsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        var response = await _httpClient.PostAsync("/api/Step", content, cancellationToken);
        response.EnsureSuccessStatusCode();
        
        var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
        return JsonSerializer.Deserialize<StepEntityDto>(responseJson, _jsonOptions) ?? throw new InvalidOperationException("Failed to deserialize created step");
    }

    public async Task<StepEntityDto> UpdateStepAsync(Guid id, StepEntityDto step, CancellationToken cancellationToken = default)
    {
        var json = JsonSerializer.Serialize(step, _jsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        var response = await _httpClient.PutAsync($"/api/Step/{id}", content, cancellationToken);
        response.EnsureSuccessStatusCode();
        
        var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
        return JsonSerializer.Deserialize<StepEntityDto>(responseJson, _jsonOptions) ?? throw new InvalidOperationException("Failed to deserialize updated step");
    }

    public async Task<bool> DeleteStepAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.DeleteAsync($"/api/Step/{id}", cancellationToken);
        return response.IsSuccessStatusCode;
    }
}
