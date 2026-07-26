namespace DMS.Infrastructure.Storage;

public sealed class NetworkStorageOptions
{
    public const string SectionName = "Storage:Network";

    public string UncPath { get; set; } = string.Empty;

    public string? Username { get; set; }

    public string? Password { get; set; }
}
