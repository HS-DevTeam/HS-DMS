using DMS.Application.Contracts;
using DMS.Domain.Entities;
using DMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DMS.Infrastructure.Repositories;

public sealed class TenantStorageConfigRepository(
    DmsDbContext context) : ITenantStorageConfigRepository
{
    private readonly DmsDbContext _context = context;

    public async Task<TenantStorageConfig?> GetActiveByTenantAsync(
        Guid tenantId,
        CancellationToken cancellationToken = default)
    {
        return await _context.TenantStorageConfigs
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId && x.IsActive,
                cancellationToken);
    }

    public async Task<TenantStorageConfig?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.TenantStorageConfigs
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);
    }

    public async Task<IReadOnlyCollection<TenantStorageConfig>> GetAllByTenantAsync(
        Guid tenantId,
        CancellationToken cancellationToken = default)
    {
        return await _context.TenantStorageConfigs
            .Where(x => x.TenantId == tenantId)
            .OrderByDescending(x => x.IsActive)
            .ThenByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        TenantStorageConfig config,
        CancellationToken cancellationToken = default)
    {
        await _context.TenantStorageConfigs.AddAsync(
            config,
            cancellationToken);

        await _context.SaveChangesAsync(
            cancellationToken);
    }

    public async Task UpdateAsync(
        TenantStorageConfig config,
        CancellationToken cancellationToken = default)
    {
        config.UpdatedAt = DateTime.UtcNow;

        _context.TenantStorageConfigs.Update(config);

        await _context.SaveChangesAsync(
            cancellationToken);
    }

    public async Task DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var entity = await GetByIdAsync(
            id,
            cancellationToken);

        if (entity is null)
            return;

        _context.TenantStorageConfigs.Remove(entity);

        await _context.SaveChangesAsync(
            cancellationToken);
    }
}
