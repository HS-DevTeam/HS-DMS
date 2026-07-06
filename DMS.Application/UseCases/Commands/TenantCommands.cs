namespace DMS.Application.UseCases.Commands.TenantCommands;

public sealed record CreateTenantCommand(
    string Name);

public sealed record UpdateTenantCommand(
    Guid TenantId,
    string Name,
    bool Active);

public sealed record DeleteTenantCommand(
    Guid TenantId);

public sealed record GetTenantQuery(
    Guid TenantId);

public sealed record ListTenantsQuery();