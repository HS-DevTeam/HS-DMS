using DMS.Api.Contracts;
using DMS.Api.DTOs;
using DMS.Application.Contracts;
using DMS.Application.Exceptions;
using DMS.Application.UseCases.Commands.DocumentTypeCommands;
using DMS.Application.UseCases.Handlers.DocumentTypeHandlers;
using DMS.Application.UseCases.Commands.KeywordCommands;
using DMS.Application.UseCases.Handlers.KeywordHandlers;
using DMS.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[ApiController]
[Route("api/document-types")]
public sealed class DocumentTypesController(
    CreateDocumentTypeHandler createHandler,
    UpdateDocumentTypeHandler updateHandler,
    DeleteDocumentTypeHandler deleteHandler,
    GetDocumentTypeHandler getHandler,
    ListDocumentTypesHandler listHandler,
    AddKeywordHandler addKeywordHandler,
    UpdateKeywordHandler updateKeywordHandler,
    RemoveKeywordHandler removeKeywordHandler,
    GetKeywordsHandler getKeywordsHandler) : ControllerBase
{
    private readonly CreateDocumentTypeHandler _createHandler = createHandler;
    private readonly UpdateDocumentTypeHandler _updateHandler = updateHandler;
    private readonly DeleteDocumentTypeHandler _deleteHandler = deleteHandler;
    private readonly GetDocumentTypeHandler _getHandler = getHandler;
    private readonly ListDocumentTypesHandler _listHandler = listHandler;
    private readonly AddKeywordHandler _addKeywordHandler = addKeywordHandler;
    private readonly UpdateKeywordHandler _updateKeywordHandler = updateKeywordHandler;
    private readonly RemoveKeywordHandler _removeKeywordHandler = removeKeywordHandler;
    private readonly GetKeywordsHandler _getKeywordsHandler = getKeywordsHandler;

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

        var query = new ListDocumentTypesQuery(authenticatedTenantId);
        var result = await _listHandler.HandleAsync(
            query,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var authenticatedTenantId = GetAuthenticatedTenantId();

        var query = new GetDocumentTypeQuery(id);
        var documentType = await _getHandler.HandleAsync(
            query,
            cancellationToken);

        if (documentType.TenantId is not null && documentType.TenantId != authenticatedTenantId)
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
        var authenticatedTenantId = GetAuthenticatedTenantId();

        var command = new CreateDocumentTypeCommand(
            authenticatedTenantId,
            request.Name,
            request.MinimumConfidence);

        var id = await _createHandler.HandleAsync(
            command,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id },
            new { id, name = request.Name, minimumConfidence = request.MinimumConfidence, tenantId = authenticatedTenantId });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateDocumentTypeRequest request,
        CancellationToken cancellationToken)
    {
        var authenticatedTenantId = GetAuthenticatedTenantId();

        var existing = await _getHandler.HandleAsync(
            new GetDocumentTypeQuery(id),
            cancellationToken);

        if (existing.TenantId != authenticatedTenantId)
        {
            return NotFound();
        }

        var command = new UpdateDocumentTypeCommand(
            id,
            request.Name,
            request.MinimumConfidence);

        await _updateHandler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new { id, request.Name, request.MinimumConfidence });
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var authenticatedTenantId = GetAuthenticatedTenantId();

        var existing = await _getHandler.HandleAsync(
            new GetDocumentTypeQuery(id),
            cancellationToken);

        if (existing.TenantId != authenticatedTenantId)
        {
            return NotFound();
        }

        await _deleteHandler.HandleAsync(
            new DeleteDocumentTypeCommand(id),
            cancellationToken);

        return NoContent();
    }

    [HttpPost("{id:guid}/keywords")]
    public async Task<IActionResult> AddKeyword(
        Guid id,
        [FromBody] CreateDocumentKeywordRequest request,
        CancellationToken cancellationToken)
    {
        var authenticatedTenantId = GetAuthenticatedTenantId();

        var existing = await _getHandler.HandleAsync(
            new GetDocumentTypeQuery(id),
            cancellationToken);

        if (existing.TenantId != authenticatedTenantId)
        {
            return NotFound();
        }

        var command = new DMS.Application.UseCases.Commands.KeywordCommands.AddKeywordCommand(
            id,
            request.Value);

        var keywordId = await _addKeywordHandler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new { id = keywordId, request.Value });
    }

    [HttpDelete("{documentTypeId:guid}/keywords/{keywordId:guid}")]
    public async Task<IActionResult> RemoveKeyword(
        Guid documentTypeId,
        Guid keywordId,
        CancellationToken cancellationToken)
    {
        var authenticatedTenantId = GetAuthenticatedTenantId();

        var existing = await _getHandler.HandleAsync(
            new GetDocumentTypeQuery(documentTypeId),
            cancellationToken);

        if (existing.TenantId != authenticatedTenantId)
        {
            return NotFound();
        }

        await _removeKeywordHandler.HandleAsync(
            new DMS.Application.UseCases.Commands.KeywordCommands.RemoveKeywordCommand(
                documentTypeId,
                keywordId),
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
        var authenticatedTenantId = GetAuthenticatedTenantId();

        var existing = await _getHandler.HandleAsync(
            new GetDocumentTypeQuery(documentTypeId),
            cancellationToken);

        if (existing.TenantId != authenticatedTenantId)
        {
            return NotFound();
        }

        await _updateKeywordHandler.HandleAsync(
            new DMS.Application.UseCases.Commands.KeywordCommands.UpdateKeywordCommand(
                documentTypeId,
                keywordId,
                request.Value),
            cancellationToken);

        return Ok(new { id = keywordId, request.Value });
    }

    [HttpGet("{id:guid}/keywords")]
    public async Task<IActionResult> GetKeywords(
        Guid id,
        CancellationToken cancellationToken)
    {
        var authenticatedTenantId = GetAuthenticatedTenantId();

        var existing = await _getHandler.HandleAsync(
            new GetDocumentTypeQuery(id),
            cancellationToken);

        if (existing.TenantId is not null && existing.TenantId != authenticatedTenantId)
        {
            return NotFound();
        }

        var keywords = await _getKeywordsHandler.HandleAsync(
            new DMS.Application.UseCases.Commands.KeywordCommands.GetKeywordsQuery(id),
            cancellationToken);

        return Ok(keywords);
    }
}
