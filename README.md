# Fantasy Sports Team Management System (DEV 422 Final Project)

Three independent ASP.NET Core (.NET 10) microservices, one shared Azure SQL Database.

| Project | Owner | Local URL |
|---|---|---|
| `TeamService` (+ web page in `wwwroot/index.html`) | Henry | https://localhost:7001 |
| `PlayerService` | Brooks | https://localhost:7002 |
| `PerformanceService` | Teammate 3 | https://localhost:7003 |

API details: [`docs/CONTRACT.md`](docs/CONTRACT.md). Deployed URLs: [`docs/ENDPOINTS.md`](docs/ENDPOINTS.md).

## Requirements (read first, saves time!)

| What | Version | Notes |
|---|---|---|
| .NET SDK | **10** (LTS) | Projects target `net10.0`. Do NOT switch to .NET 8 (support ended) or 11 |
| Visual Studio | 2026 (latest) | Workload **ASP.NET and web development** |
| SQL Server Express **LocalDB** | any | Visual Studio Installer → Modify → Individual components → *SQL Server Express LocalDB*. Check: `sqllocaldb info` |
| EF Core packages | **10.0.x** | Already in the `.csproj`. In NuGet Manager do NOT click "Latest stable 11.0.0" |
| System.Security.Cryptography.Pkcs | **10.0.13** | Already in the `.csproj`. Fixes warning NU1902 (old vulnerable version pulled by EF Core) |
| HTTPS dev certificate | trusted | If the browser says "connection is not private": `dotnet dev-certs https --trust` |

Rule: every `Microsoft.*` / `System.*` package stays on **10.0.x**.

### Known problems and fixes

| Symptom | Fix |
|---|---|
| `Add-Migration` stops with *warning NU1902 ... ErrorActionPreference is set to Stop* | Pkcs 10.0.13 must be in your `.csproj` (it is in the repo). Rebuild Solution, then run `Add-Migration` again |
| `Invalid object name 'player.Players'` (or `perf.PerformanceStats`) | Migration not created. Stop debugging, run `Add-Migration InitialCreate` for your project, F5 |
| Log says *No migrations were found in assembly* | Same as above |
| Page shows "Service is not reachable" | Service is not running, or the page was opened as a file. Run with F5 and open https://localhost:7001 |
| Requests are slow (2-5 s) | Another service is not running, so calls wait for the timeout. Normal when testing one service alone |

## First run (each developer)

1. Open `FantasySports.sln` in Visual Studio. NuGet packages restore automatically.
2. Local database = SQL Server **LocalDB** (comes with Visual Studio). Connection string is in
   `appsettings.Development.json`, database `FantasySportsDb`. No Azure access needed.
3. Create the migration for **your** project (once):
   *Tools → NuGet Package Manager → Package Manager Console*, set **Default project** to your service, run:
   ```
   Add-Migration InitialCreate
   ```
4. Run all three services together: right-click the solution → *Configure Startup Projects* →
   *Multiple startup projects* → set all three to **Start** → F5.
   The tables are created automatically on startup (`Database.Migrate()`).
5. Open https://localhost:7001 for the web page, or use the `.http` file in each project to test the API.

## Git workflow

1. Create your branch: `player-service` or `performance-service`.
2. Change only your own project folder (shared files: ask first).
3. Commit, push your branch, open a **Pull Request** to `main`. Henry reviews and merges.
4. Never commit passwords or connection strings. `appsettings.json` stays with empty values;
   Azure settings live in App Service → Environment variables.

## Security

- API key: header `X-Api-Key`, value from setting `ApiKey` (empty locally = check skipped).
- Azure SQL firewall: only "Allow Azure services" (no public IPs after development).
