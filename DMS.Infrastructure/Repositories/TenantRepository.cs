using DMS.Application.Contracts;
using DMS.Domain.Entities;

namespace DMS.Infrastructure.Repositories;

public sealed class TenantRepository : ITenantRepository
{
    private static readonly List<Tenant> _tenants =
    [
        new()
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Name = "Default Tenant",
            Active = true
        }
    ];

    public Task<IReadOnlyCollection<Tenant>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult<IReadOnlyCollection<Tenant>>(
            _tenants.AsReadOnly());
    }

    public Task<Tenant?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(
            _tenants.FirstOrDefault(x => x.Id == id));
    }

    public Task AddAsync(
        Tenant tenant,
        CancellationToken cancellationToken = default)
    {
        _tenants.Add(tenant);

        return Task.CompletedTask;
    }

    public Task UpdateAsync(
        Tenant tenant,
        CancellationToken cancellationToken = default)
    {
        var existing =
            _tenants.FirstOrDefault(x => x.Id == tenant.Id);

        if (existing is null)
        {
            throw new InvalidOperationException(
                "Tenant not found.");
        }

        existing.Name = tenant.Name;
        existing.Active = tenant.Active;

        return Task.CompletedTask;
    }

    public Task DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var tenant =
            _tenants.FirstOrDefault(x => x.Id == id);

        if (tenant is not null)
        {
            _tenants.Remove(tenant);
        }

        return Task.CompletedTask;
    }
}
