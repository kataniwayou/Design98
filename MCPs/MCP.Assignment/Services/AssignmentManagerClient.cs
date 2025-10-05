using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace MCP.Assignment.Services;

/// <summary>
/// HTTP client for communicating with Assignment Manager
/// </summary>
public class AssignmentManagerClient : IAssignmentManagerClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<AssignmentManagerClient> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    public AssignmentManagerClient(IHttpClientFactory httpClientFactory, ILogger<AssignmentManagerClient> logger)
    {
        _httpClient = httpClientFactory.CreateClient("Assignment");
        _logger = logger;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };
    }

    public async Task<List<AssignmentEntityDto>> GetAllAssignmentsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/Assignment", cancellationToken);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<List<AssignmentEntityDto>>(json, _jsonOptions) ?? new List<AssignmentEntityDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all assignments");
            return new List<AssignmentEntityDto>();
        }
    }

    public async Task<AssignmentEntityDto?> GetAssignmentByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/Assignment/{id}", cancellationToken);
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<AssignmentEntityDto>(json, _jsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting assignment by ID: {Id}", id);
            return null;
        }
    }

    public async Task<AssignmentEntityDto?> GetAssignmentByCompositeKeyAsync(string version, string name, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/Assignment/composite/{version}/{name}", cancellationToken);
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<AssignmentEntityDto>(json, _jsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting assignment by composite key: {Version}_{Name}", version, name);
            return null;
        }
    }

    public async Task<List<AssignmentEntityDto>> GetAssignmentsByVersionAsync(string version, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/Assignment/version/{version}", cancellationToken);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<List<AssignmentEntityDto>>(json, _jsonOptions) ?? new List<AssignmentEntityDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting assignments by version: {Version}", version);
            return new List<AssignmentEntityDto>();
        }
    }

    public async Task<List<AssignmentEntityDto>> GetAssignmentsByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/Assignment/name/{name}", cancellationToken);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<List<AssignmentEntityDto>>(json, _jsonOptions) ?? new List<AssignmentEntityDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting assignments by name: {Name}", name);
            return new List<AssignmentEntityDto>();
        }
    }

    public async Task<List<AssignmentEntityDto>> GetAssignmentsByStepIdAsync(Guid stepId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/Assignment/step/{stepId}", cancellationToken);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<List<AssignmentEntityDto>>(json, _jsonOptions) ?? new List<AssignmentEntityDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting assignments by step ID: {StepId}", stepId);
            return new List<AssignmentEntityDto>();
        }
    }

    public async Task<List<AssignmentEntityDto>> GetAssignmentsByEntityIdAsync(Guid entityId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/Assignment/entity/{entityId}", cancellationToken);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<List<AssignmentEntityDto>>(json, _jsonOptions) ?? new List<AssignmentEntityDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting assignments by entity ID: {EntityId}", entityId);
            return new List<AssignmentEntityDto>();
        }
    }

    public async Task<AssignmentValidationResult> ValidateAssignmentAsync(AssignmentEntityDto assignment, CancellationToken cancellationToken = default)
    {
        try
        {
            var json = JsonSerializer.Serialize(assignment, _jsonOptions);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("/api/Assignment/validate", content, cancellationToken);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<AssignmentValidationResult>(responseJson, _jsonOptions) ?? new AssignmentValidationResult { IsValid = false };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating assignment");
            return new AssignmentValidationResult { IsValid = false, ValidationErrors = new List<string> { ex.Message } };
        }
    }

    public async Task<PagedAssignmentResult> GetPagedAssignmentsAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/Assignment/paged?pageNumber={pageNumber}&pageSize={pageSize}", cancellationToken);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<PagedAssignmentResult>(json, _jsonOptions) ?? new PagedAssignmentResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting paged assignments");
            return new PagedAssignmentResult();
        }
    }

    public async Task<bool> AssignmentExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/Assignment/{id}/exists", cancellationToken);
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return false;

            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<bool>(json, _jsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if assignment exists: {Id}", id);
            return false;
        }
    }

    public async Task<AssignmentEntityDto> CreateAssignmentAsync(AssignmentEntityDto assignment, CancellationToken cancellationToken = default)
    {
        try
        {
            var json = JsonSerializer.Serialize(assignment, _jsonOptions);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("/api/Assignment", content, cancellationToken);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<AssignmentEntityDto>(responseJson, _jsonOptions) ?? assignment;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating assignment");
            throw;
        }
    }

    public async Task<AssignmentEntityDto> UpdateAssignmentAsync(AssignmentEntityDto assignment, CancellationToken cancellationToken = default)
    {
        try
        {
            var json = JsonSerializer.Serialize(assignment, _jsonOptions);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"/api/Assignment/{assignment.Id}", content, cancellationToken);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<AssignmentEntityDto>(responseJson, _jsonOptions) ?? assignment;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating assignment: {Id}", assignment.Id);
            throw;
        }
    }

    public async Task<bool> DeleteAssignmentAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"/api/Assignment/{id}", cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting assignment: {Id}", id);
            return false;
        }
    }
}
