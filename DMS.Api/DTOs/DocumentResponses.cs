namespace DMS.Api.Contracts;

/// <summary>
/// Resposta paginada de documentos.
/// </summary>
public sealed class PagedDocumentsResponse
{
    /// <summary>
    /// Lista de documentos.
    /// </summary>
    public IReadOnlyCollection<DocumentSummaryResponse> Items { get; init; }
        = Array.Empty<DocumentSummaryResponse>();

    /// <summary>
    /// Total de documentos no tenant.
    /// </summary>
    public int Total { get; init; }

    /// <summary>
    /// Offset aplicado.
    /// </summary>
    public int Skip { get; init; }

    /// <summary>
    /// Limite aplicado.
    /// </summary>
    public int Take { get; init; }
}

/// <summary>
/// Resumo de um documento armazenado.
/// </summary>
public sealed class DocumentSummaryResponse
{
    public Guid Id { get; init; }

    public string FileName { get; init; } = string.Empty;

    public string ContentType { get; init; } = string.Empty;

    public long SizeBytes { get; init; }

    public string StorageProvider { get; init; } = string.Empty;

    public Guid? DetectedDocumentTypeId { get; init; }

    public decimal? Confidence { get; init; }

    public bool Accepted { get; init; }

    public string Status { get; init; } = string.Empty;

    public DateTime CreatedAt { get; init; }

    public DateTime? ValidatedAt { get; init; }

    public IReadOnlyCollection<string> MatchedKeywords { get; init; }
        = Array.Empty<string>();
}

/// <summary>
/// Detalhe completo de um documento armazenado.
/// </summary>
public sealed class DocumentDetailResponse
{
    public Guid Id { get; init; }

    public string FileName { get; init; } = string.Empty;

    public string OriginalFileName { get; init; } = string.Empty;

    public string ContentType { get; init; } = string.Empty;

    public long SizeBytes { get; init; }

    public string StoragePath { get; init; } = string.Empty;

    public string StorageProvider { get; init; } = string.Empty;

    public Guid? DetectedDocumentTypeId { get; init; }

    public decimal? Confidence { get; init; }

    public bool Accepted { get; init; }

    public string Status { get; init; } = string.Empty;

    public DateTime CreatedAt { get; init; }

    public DateTime? ValidatedAt { get; init; }

    public IReadOnlyCollection<string> MatchedKeywords { get; init; }
        = Array.Empty<string>();
}
