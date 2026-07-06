namespace DMS.Application.UseCases.Commands.KeywordCommands;

public sealed record UpdateKeywordCommand(
    Guid DocumentTypeId,
    Guid KeywordId,
    string Value);

public sealed record AddKeywordCommand(
    Guid DocumentTypeId,
    string Value);

public sealed record RemoveKeywordCommand(
    Guid DocumentTypeId,
    Guid KeywordId);

public sealed record GetKeywordsQuery(
    Guid DocumentTypeId);

