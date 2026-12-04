# Deployed Service Endpoints (service discovery)

Fill in after publishing to Azure.

| Service | Public URL | Azure App Service |
|---|---|---|
| Team Service + web page | https://<team-app>.azurewebsites.net (page: /index.html) | `<team-app>` |
| Player Service | https://<player-app>.azurewebsites.net | `<player-app>` |
| Performance Service | https://<perf-app>.azurewebsites.net | `<perf-app>` |

## App Service settings (Environment variables), no secrets in code

| Setting | Team | Player | Performance |
|---|---|---|---|
| Connection string `DefaultConnection` (type SQLAzure) | yes | yes | yes |
| `ApiKey` | same value in all three | | |
| `Services__PlayerService` | Player URL | — | Player URL |
| `Services__TeamService` | — | Team URL | — |
