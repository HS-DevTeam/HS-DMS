using DMS.Domain.Entities;

public interface IDocumentTypeRepository
{
    Task<IReadOnlyCollection<DocumentType>> GetAvailableTypesAsync(
        Guid tenantId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<DocumentType>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<DocumentType?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        DocumentType documentType,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        DocumentType documentType,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task AddKeywordAsync(
        Guid documentTypeId,
        DocumentKeyword keyword,
        CancellationToken cancellationToken = default);

    Task RemoveKeywordAsync(
        Guid documentTypeId,
        Guid keywordId,
        CancellationToken cancellationToken = default);

    Task UpdateKeywordAsync(
    Guid documentTypeId,
    DocumentKeyword keyword,
    CancellationToken cancellationToken = default);
}