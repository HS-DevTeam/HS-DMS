using DMS.Application.Exceptions;
using DMS.Application.Rules;
using DMS.Application.UseCases.Commands.DocumentTypeCommands;
using DMS.Domain.Entities;

namespace DMS.Application.UseCases.Handlers.DocumentTypeHandlers;

public sealed class CreateDocumentTypeHandler(
    IDocumentTypeRepository repository)
{
    private readonly IDocumentTypeRepository _repository = repository;

    public async Task<Guid> HandleAsync(
        CreateDocumentTypeCommand command,
        CancellationToken cancellationToken = default)
    {
        DocumentTypeRules.ValidateName(
            command.Name);

        DocumentTypeRules.ValidateMinimumConfidence(
            command.MinimumConfidence);

        var documentType = new DocumentType
        {
            Id = Guid.NewGuid(),
            TenantId = command.TenantId,
            Name = command.Name,
            MinimumConfidence = command.MinimumConfidence
        };

        await _repository.AddAsync(
            documentType,
            cancellationToken);

        return documentType.Id;
    }
}
public sealed class UpdateDocumentTypeHandler
{
    private readonly IDocumentTypeRepository _repository;

    public UpdateDocumentTypeHandler(
        IDocumentTypeRepository repository)
    {
        _repository = repository;
    }

    public async Task HandleAsync(
        UpdateDocumentTypeCommand command,
        CancellationToken cancellationToken = default)
    {
        DocumentTypeRules.ValidateName(
            command.Name);

        DocumentTypeRules.ValidateMinimumConfidence(
            command.MinimumConfidence);

        var documentType = await _repository.GetByIdAsync(
            command.DocumentTypeId,
            cancellationToken) ?? throw new BusinessRuleException(
                "Document type not found.");
        documentType.Name = command.Name;
        documentType.MinimumConfidence =
            command.MinimumConfidence;

        await _repository.UpdateAsync(
            documentType,
            cancellationToken);
    }
}
public sealed class DeleteDocumentTypeHandler
{
    private readonly IDocumentTypeRepository _repository;

    public DeleteDocumentTypeHandler(
        IDocumentTypeRepository repository)
    {
        _repository = repository;
    }

    public async Task HandleAsync(
        DeleteDocumentTypeCommand command,
        CancellationToken cancellationToken = default)
    {
        var documentType = await _repository.GetByIdAsync(
            command.DocumentTypeId,
            cancellationToken) ?? throw new BusinessRuleException(
                "Document type not found.");
        await _repository.DeleteAsync(
            command.DocumentTypeId,
            cancellationToken);
    }
}
public sealed class GetDocumentTypeHandler
{
    private readonly IDocumentTypeRepository _repository;

    public GetDocumentTypeHandler(
        IDocumentTypeRepository repository)
    {
        _repository = repository;
    }

    public async Task<DocumentType> HandleAsync(
        GetDocumentTypeQuery query,
        CancellationToken cancellationToken = default)
    {
        var documentType = await _repository.GetByIdAsync(
            query.DocumentTypeId,
            cancellationToken) ?? throw new BusinessRuleException(
                "Document type not found.");
        return documentType;
    }
}
public sealed class ListDocumentTypesHandler
{
    private readonly IDocumentTypeRepository _repository;

    public ListDocumentTypesHandler(
        IDocumentTypeRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyCollection<DocumentType>> HandleAsync(
        ListDocumentTypesQuery query,
        CancellationToken cancellationToken = default)
    {
        return query.TenantId.HasValue
            ? _repository.GetAvailableTypesAsync(
                query.TenantId.Value,
                cancellationToken)
            : _repository.GetAllAsync(
                cancellationToken);
    }
}