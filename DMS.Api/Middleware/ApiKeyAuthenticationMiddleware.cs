using DMS.Application.Contracts;
using System.Security.Claims;

namespace DMS.Api.Middleware;

public sealed class ApiKeyAuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private const string ApiKeyHeader = "X-API-Key";

    public ApiKeyAuthenticationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IServiceProvider serviceProvider)
    {
        // Skip validation for swagger, health, and POST /api/tenants (creating a tenant)
        if (context.Request.Path.StartsWithSegments("/swagger", StringComparison.OrdinalIgnoreCase) ||
            context.Request.Path.StartsWithSegments("/health", StringComparison.OrdinalIgnoreCase) ||
            (context.Request.Path.StartsWithSegments("/api/tenants", StringComparison.OrdinalIgnoreCase) &&
             string.Equals(context.Request.Method, "POST", StringComparison.OrdinalIgnoreCase)))
        {
            await _next(context);
            return;
        }

        try
        {
            if (context.Request.Headers.TryGetValue(ApiKeyHeader, out var apiKey))
            {
                var tenantRepository = serviceProvider.GetRequiredService<ITenantRepository>();
                var tenant = await tenantRepository.GetByApiKeyAsync(apiKey.ToString());
                
                if (tenant is not null && tenant.Active)
                {
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, tenant.Id.ToString()),
                        new Claim("TenantId", tenant.Id.ToString()),
                        new Claim(ClaimTypes.Name, tenant.Name)
                    };

                    var identity = new ClaimsIdentity(claims, "ApiKey");
                    var principal = new ClaimsPrincipal(identity);
                    context.User = principal;

                    await _next(context);
                    return;
                }
            }

            // Missing or invalid API Key
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new { error = "Invalid or missing API Key" });
        }
        catch (Exception ex)
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new { error = "Authentication error", message = ex.Message });
        }
    }
}
