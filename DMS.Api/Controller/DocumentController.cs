using DMS.Api.Contracts;
using DMS.Application.Contracts;
using DMS.Application.Request;
using DMS.Domain.Documents;
using DMS.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

/// <summary>
/// Operações de validação e gestão documental.
/// </summary>
[ApiController]
[Route("api/documents")]
public sealed class DocumentsController(
    IDocumentValidationService validationService,
    ITenantStorageFactory storageFactory,
    IDocumentRepository documentRepository,
    IDocumentTypeRepository documentTypeRepository) : ControllerBase
{
    private readonly IDocumentValidationService _validationService = validationService;
    private readonly ITenantStorageFactory _storageFactory = storageFactory;
    private readonly IDocumentRepository _documentRepository = documentRepository;
    private readonly IDocumentTypeRepository _documentTypeRepository = documentTypeRepository;

    private Guid GetAuthenticatedTenantId()
    {
        var tenantIdClaim = User.FindFirst("TenantId");
        if (tenantIdClaim is null || !Guid.TryParse(tenantIdClaim.Value, out var authenticatedTenantId))
        {
            throw new UnauthorizedAccessException("Invalid API Key");
        }
        return authenticatedTenantId;
    }

    /// <summary>
    /// Lista documentos armazenados do tenant autenticado.
    /// </summary>
    [HttpGet]
    [Produces("application/json")]
    [ProducesResponseType(
        typeof(PagedDocumentsResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int skip = 0,
        [FromQuery] int take = 20,
        CancellationToken cancellationToken = default)
    {
        var authenticatedTenantId = GetAuthenticatedTenantId();

        if (take > 100) take = 100;

        var documents = await _documentRepository.GetByTenantAsync(
            authenticatedTenantId,
            skip,
            take,
            cancellationToken);

        var total = await _documentRepository.CountByTenantAsync(
            authenticatedTenantId,
            cancellationToken);

        var response = new PagedDocumentsResponse
        {
            Items = documents.Select(d => new DocumentSummaryResponse
            {
                Id = d.Id,
                FileName = d.FileName,
                ContentType = d.ContentType,
                SizeBytes = d.SizeBytes,
                StorageProvider = d.StorageProvider,
                DetectedDocumentTypeId = d.DetectedDocumentTypeId,
                Confidence = d.Confidence,
                Accepted = d.Accepted,
                Status = d.Status,
                CreatedAt = d.CreatedAt,
                ValidatedAt = d.ValidatedAt,
                MatchedKeywords = d.MatchedKeywords
            }).ToList(),
            Total = total,
            Skip = skip,
            Take = take
        };

        return Ok(response);
    }

    /// <summary>
    /// Obtém um documento pelo seu identificador.
    /// </summary>
    [HttpGet("{id:guid}")]
    [Produces("application/json")]
    [ProducesResponseType(
        typeof(DocumentDetailResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var authenticatedTenantId = GetAuthenticatedTenantId();

        var document = await _documentRepository.GetByIdAsync(
            id,
            cancellationToken);

        if (document is null || document.TenantId != authenticatedTenantId)
        {
            return NotFound();
        }

        var response = new DocumentDetailResponse
        {
            Id = document.Id,
            FileName = document.FileName,
            OriginalFileName = document.OriginalFileName,
            ContentType = document.ContentType,
            SizeBytes = document.SizeBytes,
            StoragePath = document.StoragePath,
            StorageProvider = document.StorageProvider,
            DetectedDocumentTypeId = document.DetectedDocumentTypeId,
            Confidence = document.Confidence,
            Accepted = document.Accepted,
            Status = document.Status,
            CreatedAt = document.CreatedAt,
            ValidatedAt = document.ValidatedAt,
            MatchedKeywords = document.MatchedKeywords
        };

        return Ok(response);
    }

    /// <summary>
    /// Visualiza o conteúdo de um documento armazenado (inline).
    /// </summary>
    [HttpGet("{id:guid}/view")]
    [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> View(
        Guid id,
        CancellationToken cancellationToken)
    {
        var authenticatedTenantId = GetAuthenticatedTenantId();

        var document = await _documentRepository.GetByIdAsync(
            id,
            cancellationToken);

        if (document is null || document.TenantId != authenticatedTenantId)
        {
            return NotFound();
        }

        var storage = await _storageFactory.GetStorageAsync(
            authenticatedTenantId,
            cancellationToken);

        var content = await storage.GetAsync(
            document.StoragePath,
            cancellationToken);

        return File(content, document.ContentType);
    }

    /// <summary>
    /// Descarrega o conteúdo de um documento armazenado.
    /// </summary>
    [HttpGet("{id:guid}/download")]
    [Produces("application/octet-stream")]
    [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Download(
        Guid id,
        CancellationToken cancellationToken)
    {
        var authenticatedTenantId = GetAuthenticatedTenantId();

        var document = await _documentRepository.GetByIdAsync(
            id,
            cancellationToken);

        if (document is null || document.TenantId != authenticatedTenantId)
        {
            return NotFound();
        }

        var storage = await _storageFactory.GetStorageAsync(
            authenticatedTenantId,
            cancellationToken);

        var content = await storage.GetAsync(
            document.StoragePath,
            cancellationToken);

        return File(content, document.ContentType, document.OriginalFileName);
    }

    /// <summary>
    /// Remove um documento armazenado.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var authenticatedTenantId = GetAuthenticatedTenantId();

        var document = await _documentRepository.GetByIdAsync(
            id,
            cancellationToken);

        if (document is null || document.TenantId != authenticatedTenantId)
        {
            return NotFound();
        }

        var storage = await _storageFactory.GetStorageAsync(
            authenticatedTenantId,
            cancellationToken);

        await storage.RemoveAsync(
            document.StoragePath,
            cancellationToken);

        await _documentRepository.DeleteAsync(
            id,
            cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Valida um documento submetido pelo utilizador.
    /// </summary>
    [HttpPost("validate")]
    [Consumes("multipart/form-data")]
    [Produces("application/json")]
    [ProducesResponseType(
        typeof(ValidateDocumentResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Validate(
        [FromForm] ValidateDocumentRequest request,
        CancellationToken cancellationToken)
    {
        var authenticatedTenantId = GetAuthenticatedTenantId();

        if (request.File is null || request.File.Length == 0)
        {
            return BadRequest("File is required.");
        }

        var storage = await _storageFactory.GetStorageAsync(
            authenticatedTenantId,
            cancellationToken);

        byte[] content;

        await using (var stream = request.File.OpenReadStream())
        await using (var memoryStream = new MemoryStream())
        {
            await stream.CopyToAsync(
                memoryStream,
                cancellationToken);

            content = memoryStream.ToArray();
        }

        var document = new UploadedDocument(
            Guid.NewGuid(),
            request.File.FileName,
            request.File.ContentType,
            content);

        var validationRequest =
            new DocumentValidationRequest(
                authenticatedTenantId,
                document,
                request.ExpectedDocumentTypeId);

        var result = await _validationService.ValidateAsync(
            validationRequest,
            cancellationToken);

        var expectedTypeName = string.Empty;
        if (request.ExpectedDocumentTypeId.HasValue)
        {
            var expectedType = await _documentTypeRepository
                .GetByIdAsync(request.ExpectedDocumentTypeId.Value, cancellationToken);
            expectedTypeName = expectedType?.Name ?? string.Empty;
        }

        var response = new ValidateDocumentResponse
        {
            ExpectedDocumentTypeId =
                result.ExpectedDocumentTypeId,

            ExpectedDocumentTypeName =
                expectedTypeName,

            DetectedDocumentTypeId =
                result.Analysis.DocumentTypeId,

            DetectedDocumentTypeName =
                result.Analysis.DocumentTypeName,

            Confidence =
                result.Analysis.Confidence,

            Accepted =
                result.Accepted,

            MatchedKeywords =
                result.Analysis.MatchedKeywords,

            Reasons =
                result.Reasons
        };

        if (!result.Accepted)
        {
            return Ok(response);
        }

        var storageResult = await storage.StoreAsync(
            document,
            authenticatedTenantId,
            cancellationToken);

        var storedDocument = new StoredDocument
        {
            Id = document.Id,
            TenantId = authenticatedTenantId,
            FileName = !string.IsNullOrWhiteSpace(result.Analysis.DocumentTypeName)
                ? result.Analysis.DocumentTypeName
                : document.FileName,
            OriginalFileName = document.FileName,
            ContentType = document.ContentType,
            SizeBytes = storageResult.SizeBytes,
            StoragePath = storageResult.StoragePath,
            StorageProvider = storage.ProviderName,
            DetectedDocumentTypeId = result.Analysis.DocumentTypeId,
            Confidence = result.Analysis.Confidence,
            Accepted = true,
            Status = "Accepted",
            CreatedAt = DateTime.UtcNow,
            ValidatedAt = DateTime.UtcNow,
            MatchedKeywords = result.Analysis.MatchedKeywords.ToList()
        };

        await _documentRepository.AddAsync(
            storedDocument,
            cancellationToken);

        return Ok(response);
    }
}