using System.Runtime.InteropServices;
using System.Security.Principal;
using DMS.Application.Contracts;
using DMS.Domain.Documents;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DMS.Infrastructure.Storage;

public sealed class NetworkFileStorage(
    IOptions<NetworkStorageOptions> options,
    ILogger<NetworkFileStorage> logger) : IDocumentStorage
{
    private readonly NetworkStorageOptions _options = options.Value;

    public string ProviderName => "network";

    public async Task<StorageResult> StoreAsync(
        UploadedDocument document,
        Guid tenantId,
        CancellationToken cancellationToken = default)
    {
        var tenantFolder = Path.Combine(
            _options.UncPath,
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
            "Stored document {DocumentId} at network path {Path}",
            document.Id,
            filePath);

        var relativePath = Path.GetRelativePath(
            _options.UncPath,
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
            _options.UncPath,
            storagePath);

        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException(
                $"Document not found at network path: {storagePath}");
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
            _options.UncPath,
            storagePath);

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);

            logger.LogInformation(
                "Removed document at network path {Path}",
                fullPath);
        }

        return Task.CompletedTask;
    }
}
