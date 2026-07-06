using DMS.Application.Contracts;
using DMS.Application.Exceptions;
using DMS.Application.Rules;
using DMS.Application.Services;
using DMS.Application.UseCases.Commands.TenantCommands;
using DMS.Domain.Entities;

namespace DMS.Application.UseCases.Handlers.TenantHandlers;

public sealed class CreateTenantHandler(
    ITenantRepository repository)
{
    private readonly ITenantRepository _repository = repository;

    public async Task<Guid> HandleAsync(
        CreateTenantCommand command,
        CancellationToken cancellationToken = default)
    {
        TenantRules.ValidateName(
            command.Name);

        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = command.Name,
            ApiKey = ApiKeyGenerator.Generate(),
            Active = true
        };

        await _repository.AddAsync(
            tenant,
            cancellationToken);

        return tenant.Id;
    }
}

public sealed class UpdateTenantHandler(
    ITenantRepository repository)
{
    private readonly ITenantRepository _repository = repository;

    public async Task HandleAsync(
        UpdateTenantCommand command,
        CancellationToken cancellationToken = default)
    {
        TenantRules.ValidateName(command.Name);

        var tenant = await _repository.GetByIdAsync(
            command.TenantId,
            cancellationToken) ?? throw new BusinessRuleException(
                "Tenant not found.");
        tenant.Name = command.Name;
        tenant.Active = command.Active;

        await _repository.UpdateAsync(
            tenant,
            cancellationToken);
    }
}

public sealed class DeleteTenantHandler(
    ITenantRepository repository)
{
    private readonly ITenantRepository _repository = repository;

    public async Task HandleAsync(
        DeleteTenantCommand command,
        CancellationToken cancellationToken = default)
    {
        var tenant = await _repository.GetByIdAsync(
            command.TenantId,
            cancellationToken) ?? throw new BusinessRuleException(
                "Tenant not found.");
        await _repository.DeleteAsync(
            command.TenantId,
            cancellationToken);
    }
}

public sealed class GetTenantHandler(
    ITenantRepository repository)
{
    private readonly ITenantRepository _repository = repository;

    public async Task<Tenant> HandleAsync(
        GetTenantQuery query,
        CancellationToken cancellationToken = default)
    {
        var tenant = await _repository.GetByIdAsync(
            query.TenantId,
            cancellationToken) ?? throw new BusinessRuleException(
                "Tenant not found.");
        return tenant;
    }
}

public sealed class ListTenantsHandler(
    ITenantRepository repository)
{
    private readonly ITenantRepository _repository = repository;

    public Task<IReadOnlyCollection<Tenant>> HandleAsync(
        ListTenantsQuery query,
        CancellationToken cancellationToken = default)
    {
        return _repository.GetAllAsync(
            cancellationToken);
    }
}