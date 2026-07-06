using DMS.Application.Exceptions;

namespace DMS.Application.Rules;

public static class KeywordRules
{
    public static void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new BusinessRuleException(
                "Keyword is required.");
        }
    }

    public static string Normalize(string value)
    {
        return value
            .Trim()
            .ToLowerInvariant();
    }
}