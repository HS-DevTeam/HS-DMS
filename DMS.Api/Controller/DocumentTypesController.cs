using DMS.Api.Contracts;
using DMS.Api.DTOs;
using DMS.Application.Contracts;
using DMS.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[ApiController]
[Route("api/document-types")]
public sealed class DocumentTypesController(
    IDocumentTypeRepository repository) : ControllerBase
{
    private readonly IDocumentTypeRepository _repository = repository;

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var tenantIdClaim = User.FindFirst("TenantId");
        if (tenantIdClaim is null || !Guid.TryParse(tenantIdClaim.Value, out var authenticatedTenantId))
        {
            return Unauthorized("Invalid API Key");
        }

        var result =
            await _repository.GetAvailableTypesAsync(
                authenticatedTenantId,
                cancellationToken);

        return Ok(result);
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

        var documentType =
            await _repository.GetByIdAsync(
                id,
                cancellationToken);

        if (documentType is null || (documentType.TenantId is not null && documentType.TenantId != authenticatedTenantId))
        {
            return NotFound();
        }

        return Ok(documentType);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateDocumentTypeRequest request,
        CancellationToken cancellationToken)
    {
        var tenantIdClaim = User.FindFirst("TenantId");
        if (tenantIdClaim is null || !Guid.TryParse(tenantIdClaim.Value, out var authenticatedTenantId))
        {
            return Unauthorized("Invalid API Key");
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest("Name is required.");
        }

        var documentType = new DocumentType
        {
            Id = Guid.NewGuid(),
            TenantId = authenticatedTenantId,
            Name = request.Name
        };

        await _repository.AddAsync(
            documentType,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = documentType.Id },
            documentType);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateDocumentTypeRequest request,
        CancellationToken cancellationToken)
    {
        var tenantIdClaim = User.FindFirst("TenantId");
        if (tenantIdClaim is null || !Guid.TryParse(tenantIdClaim.Value, out var authenticatedTenantId))
        {
            return Unauthorized("Invalid API Key");
        }

        var documentType =
            await _repository.GetByIdAsync(
                id,
                cancellationToken);

        if (documentType is null || documentType.TenantId != authenticatedTenantId)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest("Name is required.");
        }

        documentType.Name = request.Name;

        await _repository.UpdateAsync(
            documentType,
            cancellationToken);

        return Ok(documentType);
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

        var documentType =
            await _repository.GetByIdAsync(
                id,
                cancellationToken);

        if (documentType is null || documentType.TenantId != authenticatedTenantId)
        {
            return NotFound();
        }

        await _repository.DeleteAsync(
            id,
            cancellationToken);

        return NoContent();
    }

    [HttpPost("{id:guid}/keywords")]
    public async Task<IActionResult> AddKeyword(
        Guid id,
        [FromBody] CreateDocumentKeywordRequest request,
        CancellationToken cancellationToken)
    {
        var tenantIdClaim = User.FindFirst("TenantId");
        if (tenantIdClaim is null || !Guid.TryParse(tenantIdClaim.Value, out var authenticatedTenantId))
        {
            return Unauthorized("Invalid API Key");
        }

        if (string.IsNullOrWhiteSpace(request.Value))
        {
            return BadRequest("Keyword value is required.");
        }

        var documentType =
            await _repository.GetByIdAsync(
                id,
                cancellationToken);

        if (documentType is null || documentType.TenantId != authenticatedTenantId)
        {
            return NotFound();
        }

        var keyword = new DocumentKeyword
        {
            Id = Guid.NewGuid(),
            DocumentTypeId = id,
            Value = request.Value
        };

        await _repository.AddKeywordAsync(
            id,
            keyword,
            cancellationToken);

        return Ok(keyword);
    }

    [HttpDelete("{documentTypeId:guid}/keywords/{keywordId:guid}")]
    public async Task<IActionResult> RemoveKeyword(
        Guid documentTypeId,
        Guid keywordId,
        CancellationToken cancellationToken)
    {
        var tenantIdClaim = User.FindFirst("TenantId");
        if (tenantIdClaim is null || !Guid.TryParse(tenantIdClaim.Value, out var authenticatedTenantId))
        {
            return Unauthorized("Invalid API Key");
        }

        var documentType =
            await _repository.GetByIdAsync(
                documentTypeId,
                cancellationToken);

        if (documentType is null || documentType.TenantId != authenticatedTenantId)
        {
            return NotFound();
        }

        await _repository.RemoveKeywordAsync(
            documentTypeId,
            keywordId,
            cancellationToken);

        return NoContent();
    }

    [HttpPut("{documentTypeId:guid}/keywords/{keywordId:guid}")]
    public async Task<IActionResult> UpdateKeyword(
        Guid documentTypeId,
        Guid keywordId,
        [FromBody] UpdateDocumentKeywordRequest request,
        CancellationToken cancellationToken)
    {
        var tenantIdClaim = User.FindFirst("TenantId");
        if (tenantIdClaim is null || !Guid.TryParse(tenantIdClaim.Value, out var authenticatedTenantId))
        {
            return Unauthorized("Invalid API Key");
        }

        if (string.IsNullOrWhiteSpace(request.Value))
        {
            return BadRequest("Keyword value is required.");
        }

        var documentType =
            await _repository.GetByIdAsync(
                documentTypeId,
                cancellationToken);

        if (documentType is null || documentType.TenantId != authenticatedTenantId)
        {
            return NotFound();
        }

        var keyword =
            documentType.Keywords.FirstOrDefault(
                x => x.Id == keywordId);

        if (keyword is null)
        {
            return NotFound();
        }

        keyword.Value = request.Value;

        await _repository.UpdateKeywordAsync(
            documentTypeId,
            keyword,
            cancellationToken);

        return Ok(keyword);
    }

    [HttpGet("{id:guid}/keywords")]
    public async Task<IActionResult> GetKeywords(
        Guid id,
        CancellationToken cancellationToken)
    {
        var tenantIdClaim = User.FindFirst("TenantId");
        if (tenantIdClaim is null || !Guid.TryParse(tenantIdClaim.Value, out var authenticatedTenantId))
        {
            return Unauthorized("Invalid API Key");
        }

        var documentType =
            await _repository.GetByIdAsync(
                id,
                cancellationToken);

        if (documentType is null || (documentType.TenantId is not null && documentType.TenantId != authenticatedTenantId))
        {
            return NotFound();
        }

        return Ok(documentType.Keywords);
    }
}
