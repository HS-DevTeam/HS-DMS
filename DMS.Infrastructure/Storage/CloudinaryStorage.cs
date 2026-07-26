using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using DMS.Application.Contracts;
using DMS.Domain.Documents;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DMS.Infrastructure.Storage;

public sealed class CloudinaryStorage(
    IOptions<CloudinaryStorageOptions> options,
    ILogger<CloudinaryStorage> logger) : IDocumentStorage
{
    private readonly CloudinaryStorageOptions _options = options.Value;

    public string ProviderName => "cloudinary";

    private readonly Lazy<Cloudinary> _cloudinary = new(() =>
    {
        var account = new Account(
            options.Value.CloudName,
            options.Value.ApiKey,
            options.Value.ApiSecret);

        return new Cloudinary(account);
    });

    public async Task<StorageResult> StoreAsync(
        UploadedDocument document,
        Guid tenantId,
        CancellationToken cancellationToken = default)
    {
        using var stream = new MemoryStream(document.Content);

        var uploadParams = new RawUploadParams
        {
            Folder = $"{_options.Folder}/{tenantId:N}",
            PublicId = document.Id.ToString("N"),
            File = new FileDescription(
                document.FileName,
                stream)
        };

        var uploadResult = await _cloudinary.Value
            .UploadAsync(uploadParams, cancellationToken: cancellationToken);

        if (uploadResult.Error is not null)
        {
            throw new InvalidOperationException(
                $"Cloudinary upload failed: {uploadResult.Error.Message}");
        }

        logger.LogInformation(
            "Stored document {DocumentId} in Cloudinary: {PublicId}",
            document.Id,
            uploadResult.PublicId);

        return new StorageResult(
            uploadResult.PublicId,
            uploadResult.Bytes,
            document.ContentType);
    }

    public async Task<byte[]> GetAsync(
        string storagePath,
        CancellationToken cancellationToken = default)
    {
        var getResult = await _cloudinary.Value
            .GetResourceAsync(
                new GetResourceParams(storagePath),
                cancellationToken);

        if (getResult.Error is not null)
        {
            throw new FileNotFoundException(
                $"Document not found in Cloudinary: {storagePath}");
        }

        var url = _cloudinary.Value
            .Api
            .UrlImgUp
            .BuildUrl($"{storagePath}.bin");

        using var httpClient = new HttpClient();
        return await httpClient.GetByteArrayAsync(
            url,
            cancellationToken);
    }

    public async Task RemoveAsync(
        string storagePath,
        CancellationToken cancellationToken = default)
    {
        var result = await _cloudinary.Value
            .DestroyAsync(new DeletionParams(storagePath));

        if (result.Result == "ok")
        {
            logger.LogInformation(
                "Removed document from Cloudinary: {PublicId}",
                storagePath);
        }
    }
}
