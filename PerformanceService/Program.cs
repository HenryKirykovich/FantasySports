using Microsoft.EntityFrameworkCore;
using PerformanceService.Clients;
using PerformanceService.Data;
using PerformanceService.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Shared Azure SQL DB, our tables live in schema "perf"
builder.Services.AddDbContext<PerformanceContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sql => sql.MigrationsHistoryTable("__EFMigrationsHistory", PerformanceContext.Schema)));

// HttpClient for Player Service (config "Services:PlayerService", Azure: Services__PlayerService)
builder.Services.AddHttpClient<PlayerClient>(client =>
{
    var baseUrl = builder.Configuration["Services:PlayerService"]
                  ?? throw new InvalidOperationException("Missing setting Services:PlayerService");
    client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromSeconds(5);

    var apiKey = builder.Configuration["ApiKey"];
    if (!string.IsNullOrWhiteSpace(apiKey))
        client.DefaultRequestHeaders.Add(ApiKeyMiddleware.HeaderName, apiKey);
});

builder.Services.AddCors(options =>
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

builder.Services.AddControllers();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PerformanceContext>();
    db.Database.Migrate();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseMiddleware<ApiKeyMiddleware>();
app.MapControllers();

app.Run();
