namespace DMS.Domain.Entities;

public sealed class TenantStorageConfig
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }

    /// <summary>
    /// Provider: "local", "network", "cloudinary", "onedrive", etc.
    /// </summary>
    public string Provider { get; set; } = "local";

    /// <summary>
    /// Credenciais e configuração do provider, serializadas em JSON.
    /// Exemplo local: { "basePath": "uploads" }
    /// Exemplo network: { "uncPath": "\\\\share\\docs", "username": "u", "password": "p" }
    /// Exemplo cloudinary: { "cloudName": "...", "apiKey": "...", "apiSecret": "...", "folder": "dms" }
    /// Exemplo onedrive: { "clientId": "...", "tenantId": "...", "refreshToken": "..." }
    /// </summary>
    public string ConfigurationJson { get; set; } = "{}";

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}
