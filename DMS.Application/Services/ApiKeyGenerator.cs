using System.Security.Cryptography;
using System.Text;

namespace DMS.Application.Services;

public static class ApiKeyGenerator
{
    public static string Generate()
    {
        using var randomNumberGenerator = RandomNumberGenerator.Create();
        var randomBytes = new byte[32];
        randomNumberGenerator.GetBytes(randomBytes);
        return Convert.ToBase64String(randomBytes);
    }
}
