namespace DMS.Infrastructure.Storage;

public sealed class StorageOptions
{
    public const string SectionName = "Storage";

    /// <summary>
    /// Provider de storage ativo: "local", "network" ou "cloudinary".
    /// </summary>
    public string DefaultProvider { get; set; } = "local";
}
