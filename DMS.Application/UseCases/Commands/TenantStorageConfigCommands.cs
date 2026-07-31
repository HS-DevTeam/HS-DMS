namespace DMS.Application.UseCases.Commands.TenantStorageConfigCommands;

public sealed record CreateTenantStorageConfigCommand(
    Guid TenantId,
    string Provider,
    string ConfigurationJson,
    bool IsActive);

public sealed record UpdateTenantStorageConfigCommand(
    Guid Id,
    string Provider,
    string ConfigurationJson,
    bool IsActive);

public sealed record DeleteTenantStorageConfigCommand(
    Guid Id);

public sealed record GetTenantStorageConfigQuery(
    Guid Id);

public sealed record GetActiveStorageConfigByTenantQuery(
    Guid TenantId);

public sealed record ListStorageConfigsByTenantQuery(
    Guid TenantId);
