namespace DMS.Domain.Entities;

public sealed class StoredDocument
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string OriginalFileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public long SizeBytes { get; set; }

    public string StoragePath { get; set; } = string.Empty;

    public string StorageProvider { get; set; } = string.Empty;

    public Guid? DetectedDocumentTypeId { get; set; }

    public decimal? Confidence { get; set; }

    public bool Accepted { get; set; }

    public string Status { get; set; } = "Uploaded";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ValidatedAt { get; set; }

    public List<string> MatchedKeywords { get; set; } = [];
}
