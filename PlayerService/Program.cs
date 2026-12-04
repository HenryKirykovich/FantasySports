using Microsoft.EntityFrameworkCore;
using PlayerService.Clients;
using PlayerService.Data;
using PlayerService.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Shared Azure SQL DB, our tables live in schema "player"
builder.Services.AddDbContext<PlayerContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sql => sql.MigrationsHistoryTable("__EFMigrationsHistory", PlayerContext.Schema)));

// HttpClient for Team Service (config "Services:TeamService", Azure: Services__TeamService)
builder.Services.AddHttpClient<TeamClient>(client =>
{
    var baseUrl = builder.Configuration["Services:TeamService"]
                  ?? throw new InvalidOperationException("Missing setting Services:TeamService");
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
    var db = scope.ServiceProvider.GetRequiredService<PlayerContext>();
    db.Database.Migrate();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseMiddleware<ApiKeyMiddleware>();
app.MapControllers();

app.Run();
