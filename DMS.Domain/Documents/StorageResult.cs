namespace DMS.Domain.Documents;

public sealed record StorageResult(
    string StoragePath,
    long SizeBytes,
    string ContentType);
