using DMS.Api.DTOs;
using DMS.Application.Contracts;
using DMS.Application.Exceptions;
using DMS.Application.UseCases.Commands.TenantCommands;
using DMS.Application.UseCases.Handlers.TenantHandlers;
using DMS.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[ApiController]
[Route("api/tenants")]
public sealed class TenantsController(
    CreateTenantHandler createHandler,
    UpdateTenantHandler updateHandler,
    DeleteTenantHandler deleteHandler,
    GetTenantHandler getHandler,
    ListTenantsHandler listHandler) : ControllerBase
{
    private readonly CreateTenantHandler _createHandler = createHandler;
    private readonly UpdateTenantHandler _updateHandler = updateHandler;
    private readonly DeleteTenantHandler _deleteHandler = deleteHandler;
    private readonly GetTenantHandler _getHandler = getHandler;
    private readonly ListTenantsHandler _listHandler = listHandler;

    private Guid GetAuthenticatedTenantId()
    {
        var tenantIdClaim = User.FindFirst("TenantId");
        if (tenantIdClaim is null || !Guid.TryParse(tenantIdClaim.Value, out var authenticatedTenantId))
        {
            throw new UnauthorizedAccessException("Invalid API Key");
        }
        return authenticatedTenantId;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var authenticatedTenantId = GetAuthenticatedTenantId();

        var query = new GetTenantQuery(authenticatedTenantId);
        var tenant = await _getHandler.HandleAsync(
            query,
            cancellationToken);

        return Ok(new[] { tenant });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var authenticatedTenantId = GetAuthenticatedTenantId();

        if (id != authenticatedTenantId)
        {
            return NotFound();
        }

        var query = new GetTenantQuery(id);
        var tenant = await _getHandler.HandleAsync(
            query,
            cancellationToken);

        return Ok(tenant);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateTenantRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateTenantCommand(request.Name);
        var tenantId = await _createHandler.HandleAsync(
            command,
            cancellationToken);

        var tenant = await _getHandler.HandleAsync(
            new GetTenantQuery(tenantId),
            cancellationToken);

        var response = new CreateTenantResponse
        {
            Id = tenant.Id,
            Name = tenant.Name,
            ApiKey = tenant.ApiKey,
            Active = tenant.Active
        };

        return CreatedAtAction(
            nameof(GetById),
            new { id = tenant.Id },
            response);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateTenantRequest request,
        CancellationToken cancellationToken)
    {
        var authenticatedTenantId = GetAuthenticatedTenantId();

        if (id != authenticatedTenantId)
        {
            return NotFound();
        }

        var command = new UpdateTenantCommand(
            id,
            request.Name,
            request.Active);

        await _updateHandler.HandleAsync(
            command,
            cancellationToken);

        var tenant = await _getHandler.HandleAsync(
            new GetTenantQuery(id),
            cancellationToken);

        return Ok(tenant);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var authenticatedTenantId = GetAuthenticatedTenantId();

        if (id != authenticatedTenantId)
        {
            return NotFound();
        }

        await _deleteHandler.HandleAsync(
            new DeleteTenantCommand(id),
            cancellationToken);

        return NoContent();
    }
}
