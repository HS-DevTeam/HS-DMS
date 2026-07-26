using DMS.Application.Contracts;
using DMS.Domain.Documents;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DMS.Infrastructure.Storage;

public sealed class LocalFileStorage(
    IOptions<LocalStorageOptions> options,
    ILogger<LocalFileStorage> logger) : IDocumentStorage
{
    private readonly LocalStorageOptions _options = options.Value;

    public string ProviderName => "local";

    public async Task<StorageResult> StoreAsync(
        UploadedDocument document,
        Guid tenantId,
        CancellationToken cancellationToken = default)
    {
        var tenantFolder = Path.Combine(
            _options.BasePath,
            tenantId.ToString("N"));

        Directory.CreateDirectory(tenantFolder);

        var extension = Path.GetExtension(document.FileName);
        var fileName = $"{document.Id}{extension}";
        var filePath = Path.Combine(tenantFolder, fileName);

        await File.WriteAllBytesAsync(
            filePath,
            document.Content,
            cancellationToken);

        logger.LogInformation(
            "Stored document {DocumentId} at {Path}",
            document.Id,
            filePath);

        var relativePath = Path.GetRelativePath(
            _options.BasePath,
            filePath);

        return new StorageResult(
            relativePath,
            document.Content.Length,
            document.ContentType);
    }

    public async Task<byte[]> GetAsync(
        string storagePath,
        CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(
            _options.BasePath,
            storagePath);

        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException(
                $"Document not found: {storagePath}");
        }

        return await File.ReadAllBytesAsync(
            fullPath,
            cancellationToken);
    }

    public Task RemoveAsync(
        string storagePath,
        CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(
            _options.BasePath,
            storagePath);

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);

            logger.LogInformation(
                "Removed document at {Path}",
                fullPath);
        }

        return Task.CompletedTask;
    }
}
