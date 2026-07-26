using DMS.Application.Contracts;
using DMS.Application.Request;
using DMS.Domain.Documents;
using DMS.Domain.Validation;

namespace DMS.Application.Services;

public sealed class DocumentValidationService(
    IDocumentProcessingPipeline pipeline,
    IDocumentTypeRepository documentTypeRepository)
    : IDocumentValidationService
{
    private readonly IDocumentProcessingPipeline _pipeline = pipeline;
    private readonly IDocumentTypeRepository _documentTypeRepository = documentTypeRepository;

    private const decimal DefaultMinimumConfidence = 0.7m;

    public async Task<ValidationResult> ValidateAsync(
        DocumentValidationRequest request,
        CancellationToken cancellationToken = default)
    {
        var analysis = await _pipeline.ProcessAsync(
            request.TenantId,
            request.Document,
            cancellationToken);

        var isSameType =
            analysis.DocumentTypeId ==
            request.ExpectedDocumentTypeId;

        var minimumConfidence = DefaultMinimumConfidence;

        if (request.ExpectedDocumentTypeId.HasValue)
        {
            var documentType = await _documentTypeRepository
                .GetByIdAsync(
                    request.ExpectedDocumentTypeId.Value,
                    cancellationToken);

            if (documentType is not null)
            {
                minimumConfidence = documentType.MinimumConfidence;
            }
        }

        var accepted =
            isSameType &&
            analysis.Confidence >= minimumConfidence;

        var reasons = new List<string>();

        if (!isSameType)
        {
            reasons.Add("O documento não corresponde ao tipo esperado.");
        }
        else if (analysis.Confidence < minimumConfidence)
        {
            reasons.Add(
                $"Confiança insuficiente ({analysis.Confidence:P0}). " +
                $"Mínimo requerido: {minimumConfidence:P0}.");
        }

        return new ValidationResult(
            request.ExpectedDocumentTypeId,
            analysis,
            accepted,
            reasons);
    }
}