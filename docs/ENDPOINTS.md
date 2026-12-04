# Deployed Service Endpoints (service discovery)

Region: Sweden Central. Resource group: FantasySportsRG.

| Service | Public URL | Azure App Service |
|---|---|---|
| Team Service + web page | https://fantasy-team-henry-bkhneagzd7cgc5h4.swedencentral-01.azurewebsites.net (page: /index.html) | `fantasy-team-henry` |
| Player Service | https://fantasy-player-henry-frckcucsb4ascaeb.swedencentral-01.azurewebsites.net | `fantasy-player-henry` |
| Performance Service | https://fantasy-perf-henry-hahchgbfavd4dwfm.swedencentral-01.azurewebsites.net | `fantasy-perf-henry` |

## App Service settings (Environment variables), no secrets in code

| Setting | Team | Player | Performance |
|---|---|---|---|
| Connection string `DefaultConnection` (type SQLAzure) | yes | yes | yes |
| `ApiKey` | same value in all three | | |
| `Services__PlayerService` | Player URL | — | Player URL |
| `Services__PerformanceService` | Performance URL (for the web page) | — | — |
| `Services__TeamService` | — | Team URL | — |

Database: Azure SQL Database `FantasySportsDb` on server `fantasy-sql-henry` (Basic tier).
The web page reads service URLs and the API key from Team Service `/config.js` (built from these settings).
