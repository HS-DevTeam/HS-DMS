using DMS.Api.DTOs;
using DMS.Application.UseCases.Commands.TenantStorageConfigCommands;
using DMS.Application.UseCases.Handlers.TenantStorageConfigHandlers;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[ApiController]
[Route("api/storage-configs")]
public sealed class TenantStorageConfigController(
    CreateTenantStorageConfigHandler createHandler,
    UpdateTenantStorageConfigHandler updateHandler,
    DeleteTenantStorageConfigHandler deleteHandler,
    GetTenantStorageConfigHandler getHandler,
    GetActiveStorageConfigByTenantHandler getActiveHandler,
    ListStorageConfigsByTenantHandler listHandler) : ControllerBase
{
    private readonly CreateTenantStorageConfigHandler _createHandler = createHandler;
    private readonly UpdateTenantStorageConfigHandler _updateHandler = updateHandler;
    private readonly DeleteTenantStorageConfigHandler _deleteHandler = deleteHandler;
    private readonly GetTenantStorageConfigHandler _getHandler = getHandler;
    private readonly GetActiveStorageConfigByTenantHandler _getActiveHandler = getActiveHandler;
    private readonly ListStorageConfigsByTenantHandler _listHandler = listHandler;

    private Guid GetAuthenticatedTenantId()
    {
        var tenantIdClaim = User.FindFirst("TenantId");
        if (tenantIdClaim is null || !Guid.TryParse(tenantIdClaim.Value, out var authenticatedTenantId))
            throw new UnauthorizedAccessException("Invalid API Key");
        return authenticatedTenantId;
    }

    [HttpGet("active")]
    public async Task<IActionResult> GetActive(CancellationToken cancellationToken)
    {
        var tenantId = GetAuthenticatedTenantId();
        var config = await _getActiveHandler.HandleAsync(
            new GetActiveStorageConfigByTenantQuery(tenantId), cancellationToken);

        if (config is null)
            return Ok(new { provider = "local", configurationJson = "{}", isActive = true, message = "Using default (local) storage." });

        return Ok(MapToResponse(config));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var tenantId = GetAuthenticatedTenantId();
        var configs = await _listHandler.HandleAsync(
            new ListStorageConfigsByTenantQuery(tenantId), cancellationToken);

        return Ok(configs.Select(MapToResponse).ToArray());
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var tenantId = GetAuthenticatedTenantId();
        var config = await _getHandler.HandleAsync(
            new GetTenantStorageConfigQuery(id), cancellationToken);

        if (config.TenantId != tenantId) return NotFound();

        return Ok(MapToResponse(config));
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateTenantStorageConfigRequest request,
        CancellationToken cancellationToken)
    {
        var tenantId = GetAuthenticatedTenantId();
        var command = new CreateTenantStorageConfigCommand(
            tenantId, request.Provider, request.ConfigurationJson, request.IsActive);

        var id = await _createHandler.HandleAsync(command, cancellationToken);

        var config = await _getHandler.HandleAsync(
            new GetTenantStorageConfigQuery(id), cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id }, MapToResponse(config));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id, [FromBody] UpdateTenantStorageConfigRequest request,
        CancellationToken cancellationToken)
    {
        var tenantId = GetAuthenticatedTenantId();
        var existing = await _getHandler.HandleAsync(
            new GetTenantStorageConfigQuery(id), cancellationToken);

        if (existing.TenantId != tenantId) return NotFound();

        var command = new UpdateTenantStorageConfigCommand(
            id, request.Provider, request.ConfigurationJson, request.IsActive);

        await _updateHandler.HandleAsync(command, cancellationToken);

        var updated = await _getHandler.HandleAsync(
            new GetTenantStorageConfigQuery(id), cancellationToken);

        return Ok(MapToResponse(updated));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var tenantId = GetAuthenticatedTenantId();
        var existing = await _getHandler.HandleAsync(
            new GetTenantStorageConfigQuery(id), cancellationToken);

        if (existing.TenantId != tenantId) return NotFound();

        await _deleteHandler.HandleAsync(
            new DeleteTenantStorageConfigCommand(id), cancellationToken);

        return NoContent();
    }

    private static TenantStorageConfigResponse MapToResponse(
        Domain.Entities.TenantStorageConfig config) => new()
    {
        Id = config.Id,
        TenantId = config.TenantId,
        Provider = config.Provider,
        ConfigurationJson = config.ConfigurationJson,
        IsActive = config.IsActive,
        CreatedAt = config.CreatedAt,
        UpdatedAt = config.UpdatedAt
    };
}
