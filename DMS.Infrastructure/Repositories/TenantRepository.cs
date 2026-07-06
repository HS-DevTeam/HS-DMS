using DMS.Application.Contracts;
using DMS.Domain.Entities;
using DMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DMS.Infrastructure.Repositories;

public sealed class TenantRepository(
    DmsDbContext context) : ITenantRepository
{
    private readonly DmsDbContext _context = context;

    public async Task<IReadOnlyCollection<Tenant>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Tenants
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Tenant?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Tenants
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);
    }

    public async Task<Tenant?> GetByApiKeyAsync(
        string apiKey,
        CancellationToken cancellationToken = default)
    {
        return await _context.Tenants
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.ApiKey == apiKey,
                cancellationToken);
    }

    public async Task AddAsync(
        Tenant tenant,
        CancellationToken cancellationToken = default)
    {
        await _context.Tenants.AddAsync(
            tenant,
            cancellationToken);

        await _context.SaveChangesAsync(
            cancellationToken);
    }

    public async Task UpdateAsync(
        Tenant tenant,
        CancellationToken cancellationToken = default)
    {
        _context.Tenants.Update(tenant);

        await _context.SaveChangesAsync(
            cancellationToken);
    }

    public async Task DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var tenant = await _context.Tenants
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (tenant is null)
        {
            return;
        }

        _context.Tenants.Remove(tenant);

        await _context.SaveChangesAsync(
            cancellationToken);
    }
}