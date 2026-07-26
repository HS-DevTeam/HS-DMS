using DMS.Domain.Documents;

namespace DMS.Domain.Validation;

public sealed class ValidationResult(
    Guid? expectedDocumentTypeId,
    DocAnalysis analysis,
    bool accepted,
    IReadOnlyCollection<string>? reasons = null)
{
    public Guid? ExpectedDocumentTypeId { get; } = expectedDocumentTypeId;

    public DocAnalysis Analysis { get; } = analysis;

    public bool Accepted { get; } = accepted;

    public IReadOnlyCollection<string> Reasons { get; } = reasons ?? [];
}