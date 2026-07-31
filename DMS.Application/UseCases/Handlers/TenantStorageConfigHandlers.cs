using DMS.Application.Contracts;
using DMS.Application.Exceptions;
using DMS.Application.UseCases.Commands.TenantStorageConfigCommands;
using DMS.Domain.Entities;

namespace DMS.Application.UseCases.Handlers.TenantStorageConfigHandlers;

public sealed class CreateTenantStorageConfigHandler(
    ITenantStorageConfigRepository repository,
    ITenantRepository tenantRepository)
{
    private readonly ITenantStorageConfigRepository _repository = repository;
    private readonly ITenantRepository _tenantRepository = tenantRepository;

    public async Task<Guid> HandleAsync(
        CreateTenantStorageConfigCommand command,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.Provider))
            throw new BusinessRuleException("Provider is required.");

        var validProviders = new[] { "local", "network", "cloudinary" };
        if (!validProviders.Contains(command.Provider.ToLowerInvariant()))
            throw new BusinessRuleException(
                $"Invalid provider '{command.Provider}'. Valid options: {string.Join(", ", validProviders)}.");

        var tenant = await _tenantRepository.GetByIdAsync(command.TenantId, cancellationToken)
            ?? throw new BusinessRuleException("Tenant not found.");

        var existing = await _repository.GetActiveByTenantAsync(
            command.TenantId, cancellationToken);

        if (existing is not null)
            throw new BusinessRuleException(
                "This tenant already has an active storage configuration. Update or delete it first.");

        var config = new TenantStorageConfig
        {
            Id = Guid.NewGuid(),
            TenantId = command.TenantId,
            Provider = command.Provider.ToLowerInvariant(),
            ConfigurationJson = command.ConfigurationJson,
            IsActive = command.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(config, cancellationToken);
        return config.Id;
    }
}

public sealed class UpdateTenantStorageConfigHandler(
    ITenantStorageConfigRepository repository)
{
    private readonly ITenantStorageConfigRepository _repository = repository;

    public async Task HandleAsync(
        UpdateTenantStorageConfigCommand command,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.Provider))
            throw new BusinessRuleException("Provider is required.");

        var config = await _repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new BusinessRuleException("Storage configuration not found.");

        config.Provider = command.Provider.ToLowerInvariant();
        config.ConfigurationJson = command.ConfigurationJson;
        config.IsActive = command.IsActive;

        await _repository.UpdateAsync(config, cancellationToken);
    }
}

public sealed class DeleteTenantStorageConfigHandler(
    ITenantStorageConfigRepository repository)
{
    private readonly ITenantStorageConfigRepository _repository = repository;

    public async Task HandleAsync(
        DeleteTenantStorageConfigCommand command,
        CancellationToken cancellationToken = default)
    {
        var config = await _repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new BusinessRuleException("Storage configuration not found.");

        await _repository.DeleteAsync(command.Id, cancellationToken);
    }
}

public sealed class GetTenantStorageConfigHandler(
    ITenantStorageConfigRepository repository)
{
    private readonly ITenantStorageConfigRepository _repository = repository;

    public async Task<TenantStorageConfig> HandleAsync(
        GetTenantStorageConfigQuery query,
        CancellationToken cancellationToken = default)
    {
        return await _repository.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new BusinessRuleException("Storage configuration not found.");
    }
}

public sealed class GetActiveStorageConfigByTenantHandler(
    ITenantStorageConfigRepository repository)
{
    private readonly ITenantStorageConfigRepository _repository = repository;

    public async Task<TenantStorageConfig?> HandleAsync(
        GetActiveStorageConfigByTenantQuery query,
        CancellationToken cancellationToken = default)
    {
        return await _repository.GetActiveByTenantAsync(query.TenantId, cancellationToken);
    }
}

public sealed class ListStorageConfigsByTenantHandler(
    ITenantStorageConfigRepository repository)
{
    private readonly ITenantStorageConfigRepository _repository = repository;

    public Task<IReadOnlyCollection<TenantStorageConfig>> HandleAsync(
        ListStorageConfigsByTenantQuery query,
        CancellationToken cancellationToken = default)
    {
        return _repository.GetAllByTenantAsync(query.TenantId, cancellationToken);
    }
}
