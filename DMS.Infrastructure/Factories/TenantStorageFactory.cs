using System.Text.Json;
using DMS.Application.Contracts;
using DMS.Domain.Entities;
using DMS.Infrastructure.Storage;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DMS.Infrastructure.Factories;

public sealed class TenantStorageFactory(
    ITenantStorageConfigRepository configRepository,
    IOptions<StorageOptions> defaultStorageOptions,
    IOptions<LocalStorageOptions> defaultLocalOptions,
    IOptions<NetworkStorageOptions> defaultNetworkOptions,
    IOptions<CloudinaryStorageOptions> defaultCloudinaryOptions,
    ILoggerFactory loggerFactory) : ITenantStorageFactory
{
    private readonly ITenantStorageConfigRepository _configRepository = configRepository;
    private readonly IOptions<StorageOptions> _defaultStorageOptions = defaultStorageOptions;
    private readonly IOptions<LocalStorageOptions> _defaultLocalOptions = defaultLocalOptions;
    private readonly IOptions<NetworkStorageOptions> _defaultNetworkOptions = defaultNetworkOptions;
    private readonly IOptions<CloudinaryStorageOptions> _defaultCloudinaryOptions = defaultCloudinaryOptions;
    private readonly ILoggerFactory _loggerFactory = loggerFactory;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<IDocumentStorage> GetStorageAsync(
        Guid tenantId,
        CancellationToken cancellationToken = default)
    {
        var config = await _configRepository.GetActiveByTenantAsync(
            tenantId,
            cancellationToken);

        if (config is not null)
        {
            return CreateFromConfig(config);
        }

        var logger = _loggerFactory.CreateLogger<TenantStorageFactory>();

        logger.LogDebug(
            "No storage config for tenant {TenantId}, using default provider '{Provider}'",
            tenantId,
            _defaultStorageOptions.Value.DefaultProvider);

        return CreateDefault();
    }

    public async Task<string> GetProviderNameAsync(
        Guid tenantId,
        CancellationToken cancellationToken = default)
    {
        var config = await _configRepository.GetActiveByTenantAsync(
            tenantId,
            cancellationToken);

        return config?.Provider ?? _defaultStorageOptions.Value.DefaultProvider;
    }

    private IDocumentStorage CreateFromConfig(TenantStorageConfig config)
    {
        var dict = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(
            config.ConfigurationJson,
            JsonOptions) ?? [];

        return config.Provider.ToLowerInvariant() switch
        {
            "network" => CreateNetworkStorage(dict),
            "cloudinary" => CreateCloudinaryStorage(dict),
            _ => CreateLocalStorage(dict)
        };
    }

    private IDocumentStorage CreateDefault()
    {
        var provider = _defaultStorageOptions.Value.DefaultProvider.ToLowerInvariant();

        return provider switch
        {
            "network" => new NetworkFileStorage(
                _defaultNetworkOptions,
                _loggerFactory.CreateLogger<NetworkFileStorage>()),
            "cloudinary" => new CloudinaryStorage(
                _defaultCloudinaryOptions,
                _loggerFactory.CreateLogger<CloudinaryStorage>()),
            _ => new LocalFileStorage(
                _defaultLocalOptions,
                _loggerFactory.CreateLogger<LocalFileStorage>())
        };
    }

    private LocalFileStorage CreateLocalStorage(Dictionary<string, JsonElement> dict)
    {
        var basePath = dict.TryGetValue("basePath", out var bp)
            ? bp.GetString()
            : _defaultLocalOptions.Value.BasePath;

        var options = Options.Create(new LocalStorageOptions { BasePath = basePath! });
        return new LocalFileStorage(options, _loggerFactory.CreateLogger<LocalFileStorage>());
    }

    private NetworkFileStorage CreateNetworkStorage(Dictionary<string, JsonElement> dict)
    {
        var uncPath = dict.TryGetValue("uncPath", out var unc) ? unc.GetString() : _defaultNetworkOptions.Value.UncPath;
        var username = dict.TryGetValue("username", out var user) ? user.GetString() : _defaultNetworkOptions.Value.Username;
        var password = dict.TryGetValue("password", out var pass) ? pass.GetString() : _defaultNetworkOptions.Value.Password;

        var options = Options.Create(new NetworkStorageOptions
        {
            UncPath = uncPath!,
            Username = username,
            Password = password
        });

        return new NetworkFileStorage(options, _loggerFactory.CreateLogger<NetworkFileStorage>());
    }

    private CloudinaryStorage CreateCloudinaryStorage(Dictionary<string, JsonElement> dict)
    {
        var cloudName = dict.TryGetValue("cloudName", out var cn) ? cn.GetString() : _defaultCloudinaryOptions.Value.CloudName;
        var apiKey = dict.TryGetValue("apiKey", out var ak) ? ak.GetString() : _defaultCloudinaryOptions.Value.ApiKey;
        var apiSecret = dict.TryGetValue("apiSecret", out var asecret) ? asecret.GetString() : _defaultCloudinaryOptions.Value.ApiSecret;
        var folder = dict.TryGetValue("folder", out var f) ? f.GetString() : _defaultCloudinaryOptions.Value.Folder;

        var options = Options.Create(new CloudinaryStorageOptions
        {
            CloudName = cloudName!,
            ApiKey = apiKey!,
            ApiSecret = apiSecret!,
            Folder = folder!
        });

        return new CloudinaryStorage(options, _loggerFactory.CreateLogger<CloudinaryStorage>());
    }
}
