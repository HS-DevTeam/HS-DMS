using DMS.Application.Exceptions;

namespace DMS.Application.Rules;

public static class TenantRules
{
    public static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new BusinessRuleException(
                "Tenant name is required.");
        }
    }

    public static void EnsureActive(bool active)
    {
        if (!active)
        {
            throw new BusinessRuleException(
                "Tenant is inactive.");
        }
    }
}