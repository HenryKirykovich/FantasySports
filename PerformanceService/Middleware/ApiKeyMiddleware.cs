namespace PerformanceService.Middleware;

/// <summary>
/// Simple API key check. Every API request must send the header "X-Api-Key"
/// with the value stored in configuration ("ApiKey").
/// Locally the key can be empty: then the check is skipped (development only).
/// In Azure the key is set in App Service -> Environment variables.
/// </summary>
public class ApiKeyMiddleware
{
    public const string HeaderName = "X-Api-Key";

    private readonly RequestDelegate _next;
    private readonly string? _apiKey;
    private readonly ILogger<ApiKeyMiddleware> _logger;

    public ApiKeyMiddleware(RequestDelegate next, IConfiguration config, ILogger<ApiKeyMiddleware> logger)
    {
        _next = next;
        _apiKey = config["ApiKey"];
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // No key configured: allow everything (local development)
        if (string.IsNullOrWhiteSpace(_apiKey))
        {
            await _next(context);
            return;
        }

        // CORS preflight requests never carry custom headers
        if (HttpMethods.IsOptions(context.Request.Method))
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(HeaderName, out var sentKey) || sentKey != _apiKey)
        {
            _logger.LogWarning("Rejected request to {Path}: missing or wrong API key", context.Request.Path);
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Missing or invalid API key." });
            return;
        }

        await _next(context);
    }
}
