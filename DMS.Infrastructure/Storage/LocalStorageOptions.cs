namespace DMS.Infrastructure.Storage;

public sealed class LocalStorageOptions
{
    public const string SectionName = "Storage:Local";

    public string BasePath { get; set; } = Path.Combine(
        AppContext.BaseDirectory,
        "uploads");
}
