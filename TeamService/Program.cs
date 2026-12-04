using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using TeamService.Clients;
using TeamService.Data;
using TeamService.Middleware;

var builder = WebApplication.CreateBuilder(args);

// ---------- Services (what my app needs) ----------

// 1) Database.
// Locally the connection string comes from appsettings.Development.json (LocalDB).
// In Azure it comes from App Service -> Environment variables -> Connection strings.
// All 3 services share one database, so each one keeps its own
// migrations history table in its own schema ("team" for me).
builder.Services.AddDbContext<TeamContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sql => sql.MigrationsHistoryTable("__EFMigrationsHistory", TeamContext.Schema)));

// 2) HttpClient for calling Player Service.
// The URL is NOT hardcoded: it comes from the setting "Services:PlayerService"
// (in Azure the environment variable is Services__PlayerService, with two underscores).
builder.Services.AddHttpClient<PlayerClient>(client =>
{
    var baseUrl = builder.Configuration["Services:PlayerService"]
                  ?? throw new InvalidOperationException("Missing setting Services:PlayerService");
    client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");

    // Don't wait forever if Player Service is down
    client.Timeout = TimeSpan.FromSeconds(5);

    // Send our API key with every request, otherwise Player Service answers 401
    var apiKey = builder.Configuration["ApiKey"];
    if (!string.IsNullOrWhiteSpace(apiKey))
        client.DefaultRequestHeaders.Add(ApiKeyMiddleware.HeaderName, apiKey);
});

// 3) CORS. The page is opened from my service but also calls Player and Performance
// on other addresses, so all services must allow requests from other origins.
builder.Services.AddCors(options =>
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

builder.Services.AddControllers();

var app = builder.Build();

// ---------- Startup ----------

// Create or update my table automatically when the app starts
// (locally in LocalDB, in Azure in the shared Azure SQL database)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TeamContext>();
    db.Database.Migrate();
}

// ---------- Request pipeline (order matters!) ----------
app.UseHttpsRedirection();
app.UseDefaultFiles();                 // opening "/" shows index.html
app.UseStaticFiles();                  // index.html from wwwroot, goes BEFORE the API key check, so the page opens without a key
app.UseCors("AllowAll");
app.UseMiddleware<ApiKeyMiddleware>(); // every API request after this point needs X-Api-Key (except /config.js)

// /config.js gives the web page the service URLs and the API key from settings.
// This way nothing is hardcoded in index.html or pushed to GitHub:
// locally it reads appsettings.Development.json, in Azure the App Service settings.
// (The key still ends up in the browser, which is OK only for a class demo.)
app.MapGet("/config.js", (IConfiguration config) =>
{
    var settings = new
    {
        teamUrl = "",   // empty = same site, the page is hosted by Team Service
        playerUrl = config["Services:PlayerService"] ?? "",
        performanceUrl = config["Services:PerformanceService"] ?? "",
        apiKey = config["ApiKey"] ?? ""
    };
    return Results.Content($"window.APP_CONFIG = {JsonSerializer.Serialize(settings)};", "application/javascript");
});

app.MapControllers();

app.Run();
