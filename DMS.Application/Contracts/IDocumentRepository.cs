using DMS.Domain.Entities;

namespace DMS.Application.Contracts;

public interface IDocumentRepository
{
    Task<StoredDocument?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<StoredDocument>> GetByTenantAsync(
        Guid tenantId,
        int skip,
        int take,
        CancellationToken cancellationToken = default);

    Task<int> CountByTenantAsync(
        Guid tenantId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        StoredDocument document,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        StoredDocument document,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
