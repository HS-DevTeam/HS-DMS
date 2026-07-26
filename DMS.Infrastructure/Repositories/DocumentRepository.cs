using DMS.Application.Contracts;
using DMS.Domain.Entities;
using DMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DMS.Infrastructure.Repositories;

public sealed class DocumentRepository(
    DmsDbContext context) : IDocumentRepository
{
    private readonly DmsDbContext _context = context;

    public async Task<StoredDocument?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Documents
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);
    }

    public async Task<IReadOnlyCollection<StoredDocument>> GetByTenantAsync(
        Guid tenantId,
        int skip,
        int take,
        CancellationToken cancellationToken = default)
    {
        return await _context.Documents
            .Where(x => x.TenantId == tenantId)
            .OrderByDescending(x => x.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> CountByTenantAsync(
        Guid tenantId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Documents
            .CountAsync(
                x => x.TenantId == tenantId,
                cancellationToken);
    }

    public async Task AddAsync(
        StoredDocument document,
        CancellationToken cancellationToken = default)
    {
        await _context.Documents.AddAsync(
            document,
            cancellationToken);

        await _context.SaveChangesAsync(
            cancellationToken);
    }

    public async Task UpdateAsync(
        StoredDocument document,
        CancellationToken cancellationToken = default)
    {
        _context.Documents.Update(document);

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

        _context.Documents.Remove(entity);

        await _context.SaveChangesAsync(
            cancellationToken);
    }
}
