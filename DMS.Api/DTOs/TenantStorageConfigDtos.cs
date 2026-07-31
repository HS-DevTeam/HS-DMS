namespace DMS.Api.DTOs;

public sealed class CreateTenantStorageConfigRequest
{
    public Guid TenantId { get; set; }
    public string Provider { get; set; } = "local";
    public string ConfigurationJson { get; set; } = "{}";
    public bool IsActive { get; set; } = true;
}

public sealed class UpdateTenantStorageConfigRequest
{
    public string Provider { get; set; } = "local";
    public string ConfigurationJson { get; set; } = "{}";
    public bool IsActive { get; set; } = true;
}

public sealed class TenantStorageConfigResponse
{
    public Guid Id { get; init; }
    public Guid TenantId { get; init; }
    public string Provider { get; init; } = string.Empty;
    public string ConfigurationJson { get; init; } = "{}";
    public bool IsActive { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}
