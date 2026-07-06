

namespace DMS.Application.UseCases.Commands.DocumentTypeCommands;
public sealed record CreateDocumentTypeCommand(
    Guid? TenantId,
    string Name,
    decimal MinimumConfidence);

public sealed record UpdateDocumentTypeCommand(
    Guid DocumentTypeId,
    string Name,
    decimal MinimumConfidence);

public sealed record DeleteDocumentTypeCommand(
    Guid DocumentTypeId);

public sealed record GetDocumentTypeQuery(
    Guid DocumentTypeId);

public sealed record ListDocumentTypesQuery(
    Guid? TenantId);