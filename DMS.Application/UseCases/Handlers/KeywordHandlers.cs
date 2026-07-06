using DMS.Application.Exceptions;
using DMS.Application.Rules;
using DMS.Application.UseCases.Commands.KeywordCommands;
using DMS.Domain.Entities;

namespace DMS.Application.UseCases.Handlers.KeywordHandlers;

public sealed class AddKeywordHandler(
    IDocumentTypeRepository repository)
{
    private readonly IDocumentTypeRepository _repository = repository;

    public async Task<Guid> HandleAsync(
        AddKeywordCommand command,
        CancellationToken cancellationToken = default)
    {
        KeywordRules.Validate(
            command.Value);

        var keyword = new DocumentKeyword
        {
            Id = Guid.NewGuid(),
            DocumentTypeId = command.DocumentTypeId,
            Value = KeywordRules.Normalize(
                command.Value)
        };

        await _repository.AddKeywordAsync(
            command.DocumentTypeId,
            keyword,
            cancellationToken);

        return keyword.Id;
    }
}

public sealed class UpdateKeywordHandler
{
    private readonly IDocumentTypeRepository _repository;

    public UpdateKeywordHandler(
        IDocumentTypeRepository repository)
    {
        _repository = repository;
    }

    public async Task HandleAsync(
        UpdateKeywordCommand command,
        CancellationToken cancellationToken = default)
    {
        KeywordRules.Validate(command.Value);

        var documentType = await _repository.GetByIdAsync(
            command.DocumentTypeId,
            cancellationToken) ?? throw new BusinessRuleException(
                "Document type not found.");

        var keyword = documentType.Keywords
            .FirstOrDefault(x => x.Id == command.KeywordId) ?? throw new BusinessRuleException(
                "Keyword not found.");
        keyword.Value =
            KeywordRules.Normalize(command.Value);

        await _repository.UpdateKeywordAsync(
            command.DocumentTypeId,
            keyword,
            cancellationToken);
    }
}
public sealed class RemoveKeywordHandler
{
    private readonly IDocumentTypeRepository _repository;

    public RemoveKeywordHandler(
        IDocumentTypeRepository repository)
    {
        _repository = repository;
    }

    public async Task HandleAsync(
        RemoveKeywordCommand command,
        CancellationToken cancellationToken = default)
    {
        await _repository.RemoveKeywordAsync(
            command.DocumentTypeId,
            command.KeywordId,
            cancellationToken);
    }
}

public sealed class GetKeywordsHandler
{
    private readonly IDocumentTypeRepository _repository;

    public GetKeywordsHandler(
        IDocumentTypeRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyCollection<DocumentKeyword>> HandleAsync(
        GetKeywordsQuery query,
        CancellationToken cancellationToken = default)
    {
        var documentType = await _repository.GetByIdAsync(
            query.DocumentTypeId,
            cancellationToken);

        if (documentType is null)
        {
            throw new BusinessRuleException(
                "Document type not found.");
        }

        return documentType.Keywords.ToList();
    }
}

