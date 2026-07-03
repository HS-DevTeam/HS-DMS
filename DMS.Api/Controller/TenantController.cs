using DMS.Api.DTOs;
using DMS.Application.Contracts;
using DMS.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[ApiController]
[Route("api/tenants")]
public sealed class TenantsController : ControllerBase
{
    private readonly ITenantRepository _repository;

    public TenantsController(
        ITenantRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var tenants =
            await _repository.GetAllAsync(
                cancellationToken);

        return Ok(tenants);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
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
            Active = true
        };

        await _repository.AddAsync(
            tenant,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = tenant.Id },
            tenant);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateTenantRequest request,
        CancellationToken cancellationToken)
    {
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