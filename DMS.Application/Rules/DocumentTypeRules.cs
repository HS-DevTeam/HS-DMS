using DMS.Application.Exceptions;

namespace DMS.Application.Rules;

public static class DocumentTypeRules
{
    public static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new BusinessRuleException(
                "Document type name is required.");
        }
    }

    public static void ValidateMinimumConfidence(
        decimal minimumConfidence)
    {
        if (minimumConfidence < 0 ||
            minimumConfidence > 1)
        {
            throw new BusinessRuleException(
                "Minimum confidence must be between 0 and 1.");
        }
    }
}