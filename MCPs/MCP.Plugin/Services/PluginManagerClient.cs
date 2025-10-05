using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace MCP.Plugin.Services;

/// <summary>
/// HTTP client for communicating with Plugin Manager service
/// </summary>
public class PluginManagerClient : IPluginManagerClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<PluginManagerClient> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    public PluginManagerClient(IHttpClientFactory httpClientFactory, ILogger<PluginManagerClient> logger)
    {
        _httpClient = httpClientFactory.CreateClient("Plugin");
        _logger = logger;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };
    }

    public async Task<List<PluginEntityDto>> GetAllPluginsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync("api/plugin", cancellationToken);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<List<PluginEntityDto>>(json, _jsonOptions) ?? new List<PluginEntityDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all plugins");
            return new List<PluginEntityDto>();
        }
    }

    public async Task<PluginEntityDto?> GetPluginByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/plugin/{id}", cancellationToken);
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;
            
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<PluginEntityDto>(json, _jsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting plugin by ID: {Id}", id);
            return null;
        }
    }

    public async Task<PluginEntityDto?> GetPluginByCompositeKeyAsync(string version, string name, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/plugin/composite/{version}/{name}", cancellationToken);
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;
            
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<PluginEntityDto>(json, _jsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting plugin by composite key: {Version}_{Name}", version, name);
            return null;
        }
    }

    public async Task<List<PluginEntityDto>> GetPluginsByVersionAsync(string version, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/plugin/version/{version}", cancellationToken);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<List<PluginEntityDto>>(json, _jsonOptions) ?? new List<PluginEntityDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting plugins by version: {Version}", version);
            return new List<PluginEntityDto>();
        }
    }

    public async Task<List<PluginEntityDto>> GetPluginsByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/plugin/name/{name}", cancellationToken);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<List<PluginEntityDto>>(json, _jsonOptions) ?? new List<PluginEntityDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting plugins by name: {Name}", name);
            return new List<PluginEntityDto>();
        }
    }

    public async Task<List<PluginEntityDto>> GetPluginsByInputSchemaAsync(Guid inputSchemaId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/plugin/input-schema/{inputSchemaId}", cancellationToken);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<List<PluginEntityDto>>(json, _jsonOptions) ?? new List<PluginEntityDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting plugins by input schema: {InputSchemaId}", inputSchemaId);
            return new List<PluginEntityDto>();
        }
    }

    public async Task<List<PluginEntityDto>> GetPluginsByOutputSchemaAsync(Guid outputSchemaId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/plugin/output-schema/{outputSchemaId}", cancellationToken);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<List<PluginEntityDto>>(json, _jsonOptions) ?? new List<PluginEntityDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting plugins by output schema: {OutputSchemaId}", outputSchemaId);
            return new List<PluginEntityDto>();
        }
    }

    public async Task<bool> ValidatePluginAsync(PluginEntityDto plugin, CancellationToken cancellationToken = default)
    {
        try
        {
            var json = JsonSerializer.Serialize(plugin, _jsonOptions);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("api/plugin/validate", content, cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating plugin: {CompositeKey}", plugin.CompositeKey);
            return false;
        }
    }

    public async Task<(List<PluginEntityDto> Items, int TotalCount)> GetPagedPluginsAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/plugin/paged?page={page}&pageSize={pageSize}", cancellationToken);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;
            
            var items = JsonSerializer.Deserialize<List<PluginEntityDto>>(root.GetProperty("items").GetRawText(), _jsonOptions) ?? new List<PluginEntityDto>();
            var totalCount = root.GetProperty("totalCount").GetInt32();
            
            return (items, totalCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting paged plugins: Page={Page}, PageSize={PageSize}", page, pageSize);
            return (new List<PluginEntityDto>(), 0);
        }
    }

    public async Task<bool> PluginExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Head, $"api/plugin/{id}");
            var response = await _httpClient.SendAsync(request, cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking plugin existence: {Id}", id);
            return false;
        }
    }

    public async Task<PluginEntityDto> CreatePluginAsync(PluginEntityDto plugin, CancellationToken cancellationToken = default)
    {
        try
        {
            var json = JsonSerializer.Serialize(plugin, _jsonOptions);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("api/plugin", content, cancellationToken);
            response.EnsureSuccessStatusCode();
            var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<PluginEntityDto>(responseJson, _jsonOptions) ?? plugin;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating plugin: {CompositeKey}", plugin.CompositeKey);
            throw;
        }
    }

    public async Task<PluginEntityDto> UpdatePluginAsync(PluginEntityDto plugin, CancellationToken cancellationToken = default)
    {
        try
        {
            var json = JsonSerializer.Serialize(plugin, _jsonOptions);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"api/plugin/{plugin.Id}", content, cancellationToken);
            response.EnsureSuccessStatusCode();
            var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<PluginEntityDto>(responseJson, _jsonOptions) ?? plugin;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating plugin: {Id}", plugin.Id);
            throw;
        }
    }

    public async Task<bool> DeletePluginAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"api/plugin/{id}", cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting plugin: {Id}", id);
            return false;
        }
    }
}
