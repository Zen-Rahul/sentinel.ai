using System.Security.Cryptography;
using System.Text;

namespace FraudSentinel.AI.API.Middleware;

public sealed class ApiKeyMiddleware
{
    private const string ApiKeyHeaderName = "X-API-Key";
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;

    public ApiKeyMiddleware(RequestDelegate next, IConfiguration configuration)
    {
        _next = next;
        _configuration = configuration;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path;

        // Allow local UI, swagger and health checks without API key for easier local dev.
        if (path.StartsWithSegments("/swagger") ||
            path.StartsWithSegments("/index.html") ||
            path == "/" ||
            path.StartsWithSegments("/api/fraud/health"))
        {
            await _next(context);
            return;
        }

        var configuredApiKey = _configuration["FraudSentinel:ApiKey"];
        if (string.IsNullOrWhiteSpace(configuredApiKey))
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new { error = "API key is not configured. Set FraudSentinel:ApiKey (user-secrets recommended)." });
            return;
        }

        if (!context.Request.Headers.TryGetValue(ApiKeyHeaderName, out var providedApiKey) ||
            !IsApiKeyValid(providedApiKey.ToString(), configuredApiKey))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Unauthorized. Provide a valid X-API-Key header." });
            return;
        }

        await _next(context);
    }

    private static bool IsApiKeyValid(string providedApiKey, string configuredApiKey)
    {
        var providedBytes = Encoding.UTF8.GetBytes(providedApiKey);
        var configuredBytes = Encoding.UTF8.GetBytes(configuredApiKey);
        if (providedBytes.Length != configuredBytes.Length)
        {
            return false;
        }

        return CryptographicOperations.FixedTimeEquals(providedBytes, configuredBytes);
    }
}
