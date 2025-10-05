using System.ComponentModel.DataAnnotations;
using MongoDB.Bson.Serialization.Attributes;

namespace MCP.Plugin.Services;

/// <summary>
/// Plugin entity DTO for MCP operations
/// </summary>
public class PluginEntityDto
{
    public Guid Id { get; set; }
    public string Version { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid InputSchemaId { get; set; } = Guid.Empty;
    public Guid OutputSchemaId { get; set; } = Guid.Empty;
    public bool EnableInputValidation { get; set; } = false;
    public bool EnableOutputValidation { get; set; } = false;
    public string AssemblyBasePath { get; set; } = string.Empty;
    public string AssemblyName { get; set; } = string.Empty;
    public string AssemblyVersion { get; set; } = "1.0.0.0";
    public string TypeName { get; set; } = string.Empty;
    public int ExecutionTimeoutMs { get; set; } = 30000;
    public bool IsStateless { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
    public string CompositeKey => $"{Version}_{Name}";
}

/// <summary>
/// Client interface for communicating with Plugin Manager service
/// </summary>
public interface IPluginManagerClient
{
    Task<List<PluginEntityDto>> GetAllPluginsAsync(CancellationToken cancellationToken = default);
    Task<PluginEntityDto?> GetPluginByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PluginEntityDto?> GetPluginByCompositeKeyAsync(string version, string name, CancellationToken cancellationToken = default);
    Task<List<PluginEntityDto>> GetPluginsByVersionAsync(string version, CancellationToken cancellationToken = default);
    Task<List<PluginEntityDto>> GetPluginsByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<List<PluginEntityDto>> GetPluginsByInputSchemaAsync(Guid inputSchemaId, CancellationToken cancellationToken = default);
    Task<List<PluginEntityDto>> GetPluginsByOutputSchemaAsync(Guid outputSchemaId, CancellationToken cancellationToken = default);
    Task<bool> ValidatePluginAsync(PluginEntityDto plugin, CancellationToken cancellationToken = default);
    Task<(List<PluginEntityDto> Items, int TotalCount)> GetPagedPluginsAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<bool> PluginExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PluginEntityDto> CreatePluginAsync(PluginEntityDto plugin, CancellationToken cancellationToken = default);
    Task<PluginEntityDto> UpdatePluginAsync(PluginEntityDto plugin, CancellationToken cancellationToken = default);
    Task<bool> DeletePluginAsync(Guid id, CancellationToken cancellationToken = default);
}
