using DMS.Domain.Entities;

namespace DMS.Application.Contracts;

public interface ITenantStorageConfigRepository
{
    Task<TenantStorageConfig?> GetActiveByTenantAsync(
        Guid tenantId,
        CancellationToken cancellationToken = default);

    Task<TenantStorageConfig?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<TenantStorageConfig>> GetAllByTenantAsync(
        Guid tenantId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        TenantStorageConfig config,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        TenantStorageConfig config,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
