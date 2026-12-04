namespace TeamService.Middleware;

// My simple security: every API request must have the header
//   X-Api-Key: <our key>
// The key is stored in settings ("ApiKey"), never in the code.
// Locally the key is empty, so the check is skipped and testing is easy.
// In Azure I set ApiKey in App Service -> Environment variables, and then the check is ON.
public class ApiKeyMiddleware
{
    public const string HeaderName = "X-Api-Key";

    private readonly RequestDelegate _next;   // the next step in the pipeline
    private readonly string? _apiKey;
    private readonly ILogger<ApiKeyMiddleware> _logger;

    public ApiKeyMiddleware(RequestDelegate next, IConfiguration config, ILogger<ApiKeyMiddleware> logger)
    {
        _next = next;
        _apiKey = config["ApiKey"];
        _logger = logger;
    }

    // Runs for every request that reaches this point
    public async Task InvokeAsync(HttpContext context)
    {
        // No key configured -> local development, let everything through
        if (string.IsNullOrWhiteSpace(_apiKey))
        {
            await _next(context);
            return;
        }

        // The page loads /config.js before it knows the key, so this one file is open
        if (context.Request.Path.Equals("/config.js", StringComparison.OrdinalIgnoreCase))
        {
            await _next(context);
            return;
        }

        // The browser sends OPTIONS (CORS "preflight") before some requests,
        // and that request never has our header, so I let it pass
        if (HttpMethods.IsOptions(context.Request.Method))
        {
            await _next(context);
            return;
        }

        // Header missing or wrong -> 401 Unauthorized, the controller is never called
        if (!context.Request.Headers.TryGetValue(HeaderName, out var sentKey) || sentKey != _apiKey)
        {
            _logger.LogWarning("Rejected request to {Path}: missing or wrong API key", context.Request.Path);
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Missing or invalid API key." });
            return;
        }

        // Key is OK -> continue to the controller
        await _next(context);
    }
}
