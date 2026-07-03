using DMS.Application.Contracts;
using DMS.Domain.Entities;
using DMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DMS.Infrastructure.Repositories;

public sealed class DocumentTypeRepository
    : IDocumentTypeRepository
{
    private readonly DmsDbContext _context;

    public DocumentTypeRepository(
        DmsDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyCollection<DocumentType>>
        GetAvailableTypesAsync(
            Guid tenantId,
            CancellationToken cancellationToken = default)
    {
        return await _context.DocumentTypes
            .Include(x => x.Keywords)
            .Where(x =>
                x.TenantId == null ||
                x.TenantId == tenantId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<DocumentType>>
        GetAllAsync(
            CancellationToken cancellationToken = default)
    {
        return await _context.DocumentTypes
            .Include(x => x.Keywords)
            .ToListAsync(cancellationToken);
    }

    public async Task<DocumentType?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.DocumentTypes
            .Include(x => x.Keywords)
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);
    }

    public async Task AddAsync(
        DocumentType documentType,
        CancellationToken cancellationToken = default)
    {
        await _context.DocumentTypes.AddAsync(
            documentType,
            cancellationToken);

        await _context.SaveChangesAsync(
            cancellationToken);
    }

    public async Task UpdateAsync(
        DocumentType documentType,
        CancellationToken cancellationToken = default)
    {
        _context.DocumentTypes.Update(documentType);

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

        _context.DocumentTypes.Remove(entity);

        await _context.SaveChangesAsync(
            cancellationToken);
    }

    public async Task AddKeywordAsync(
        Guid documentTypeId,
        DocumentKeyword keyword,
        CancellationToken cancellationToken = default)
    {
        await _context.DocumentKeywords.AddAsync(
            keyword,
            cancellationToken);

        await _context.SaveChangesAsync(
            cancellationToken);
    }

    public async Task UpdateKeywordAsync(
        Guid documentTypeId,
        DocumentKeyword keyword,
        CancellationToken cancellationToken = default)
    {
        _context.DocumentKeywords.Update(keyword);

        await _context.SaveChangesAsync(
            cancellationToken);
    }

    public async Task RemoveKeywordAsync(
        Guid documentTypeId,
        Guid keywordId,
        CancellationToken cancellationToken = default)
    {
        var keyword =
            await _context.DocumentKeywords
                .FirstOrDefaultAsync(
                    x => x.Id == keywordId,
                    cancellationToken);

        if (keyword is null)
            return;

        _context.DocumentKeywords.Remove(keyword);

        await _context.SaveChangesAsync(
            cancellationToken);
    }
}