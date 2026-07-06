using DMS.Domain.Entities;

namespace DMS.Application.Contracts;

public interface ITenantRepository
{
    Task<IReadOnlyCollection<Tenant>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<Tenant?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<Tenant?> GetByApiKeyAsync(
        string apiKey,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Tenant tenant,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        Tenant tenant,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}