using DMS.Api.DTOs;
using DMS.Application.Contracts;
using DMS.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[ApiController]
[Route("api/tenants")]
public sealed class TenantsController(
    ITenantRepository repository) : ControllerBase
{
    private readonly ITenantRepository _repository = repository;

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var tenantIdClaim = User.FindFirst("TenantId");
        if (tenantIdClaim is null || !Guid.TryParse(tenantIdClaim.Value, out var authenticatedTenantId))
        {
            return Unauthorized("Invalid API Key");
        }

        var tenant =
            await _repository.GetByIdAsync(
                authenticatedTenantId,
                cancellationToken);

        if (tenant is null)
        {
            return Ok(Array.Empty<Tenant>());
        }

        return Ok(new[] { tenant });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var tenantIdClaim = User.FindFirst("TenantId");
        if (tenantIdClaim is null || !Guid.TryParse(tenantIdClaim.Value, out var authenticatedTenantId))
        {
            return Unauthorized("Invalid API Key");
        }

        if (id != authenticatedTenantId)
        {
            return NotFound();
        }

        var tenant =
            await _repository.GetByIdAsync(
                id,
                cancellationToken);

        if (tenant is null)
        {
            return NotFound();
        }

        return Ok(tenant);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateTenantRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest("Name is required.");
        }

        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            ApiKey = DMS.Application.Services.ApiKeyGenerator.Generate(),
            Active = true
        };

        await _repository.AddAsync(
            tenant,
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
        var tenantIdClaim = User.FindFirst("TenantId");
        if (tenantIdClaim is null || !Guid.TryParse(tenantIdClaim.Value, out var authenticatedTenantId))
        {
            return Unauthorized("Invalid API Key");
        }

        if (id != authenticatedTenantId)
        {
            return NotFound();
        }

        var tenant =
            await _repository.GetByIdAsync(
                id,
                cancellationToken);

        if (tenant is null)
        {
            return NotFound();
        }

        tenant.Name = request.Name;
        tenant.Active = request.Active;

        await _repository.UpdateAsync(
            tenant,
            cancellationToken);

        return Ok(tenant);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var tenantIdClaim = User.FindFirst("TenantId");
        if (tenantIdClaim is null || !Guid.TryParse(tenantIdClaim.Value, out var authenticatedTenantId))
        {
            return Unauthorized("Invalid API Key");
        }

        if (id != authenticatedTenantId)
        {
            return NotFound();
        }

        var tenant =
            await _repository.GetByIdAsync(
                id,
                cancellationToken);

        if (tenant is null)
        {
            return NotFound();
        }

        await _repository.DeleteAsync(
            id,
            cancellationToken);

        return NoContent();
    }
}
