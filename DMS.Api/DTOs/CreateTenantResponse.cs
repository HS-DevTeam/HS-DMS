namespace DMS.Api.DTOs;

public sealed class CreateTenantResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public bool Active { get; set; }
}
