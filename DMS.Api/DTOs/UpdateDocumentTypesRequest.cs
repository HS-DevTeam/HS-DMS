namespace DMS.Api.DTOs;

public sealed class UpdateDocumentTypeRequest
{
    public Guid? TenantId { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal MinimumConfidence { get; set; } = 0.7m;
}