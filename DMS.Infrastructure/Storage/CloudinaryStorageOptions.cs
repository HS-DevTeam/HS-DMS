namespace DMS.Infrastructure.Storage;

public sealed class CloudinaryStorageOptions
{
    public const string SectionName = "Storage:Cloudinary";

    public string CloudName { get; set; } = string.Empty;

    public string ApiKey { get; set; } = string.Empty;

    public string ApiSecret { get; set; } = string.Empty;

    public string Folder { get; set; } = "dms";
}
