namespace DMS.Api.DTOs;

public sealed class UpdateTenantRequest
{
    public string Name { get; set; } = string.Empty;

    public bool Active { get; set; }
}