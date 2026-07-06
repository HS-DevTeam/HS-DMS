using DMS.Domain.Documents;

namespace DMS.Application.UseCases.Commands;

public sealed record ValidateDocumentCommand(
    Guid TenantId,
    Guid ExpectedDocumentTypeId,
    UploadedDocument Document);