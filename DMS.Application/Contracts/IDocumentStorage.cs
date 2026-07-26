using DMS.Domain.Documents;

namespace DMS.Application.Contracts;

public interface IDocumentStorage
{
    string ProviderName { get; }

    Task<StorageResult> StoreAsync(
        UploadedDocument document,
        Guid tenantId,
        CancellationToken cancellationToken = default);

    Task<byte[]> GetAsync(
        string storagePath,
        CancellationToken cancellationToken = default);

    Task RemoveAsync(
        string storagePath,
        CancellationToken cancellationToken = default);
}
