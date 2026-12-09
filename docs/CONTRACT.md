# API Contract — Fantasy Sports Team Management System

This file is the agreement between our three services and the web page.
**Do not change routes or JSON field names without telling the team.**

- JSON uses camelCase (`teamId`, `teamName`), ASP.NET Core does this automatically.
- Every API request must send the header `X-Api-Key: <key>` (empty/ignored locally, required in Azure).
- Errors are returned as `{ "error": "message" }` with a proper status code (400, 404, 503...).

## Database

One shared Azure SQL Database. Each service owns **only its own schema/table** and reads
other services' data **only through their APIs** (never directly from their tables).
There are no foreign keys between services: `TeamId` / `PlayerId` are plain numbers.

| Schema.Table | Owner | Columns |
|---|---|---|
| `team.Teams` | Team Service | `TeamId` int PK, `TeamName` nvarchar(100), `PlayerCount` int, `CreatedAt` datetime2 |
| `player.Players` | Player Service | `PlayerId` int PK, `Name` nvarchar(100), `Position` nvarchar(10), `IsDrafted` bit, `TeamId` int null |
| `perf.PerformanceStats` | Performance Service | `StatId` int PK, `PlayerId` int, `TeamId` int null, `CompetitionDate` datetime2, `Points` int |

Each service creates its table with EF Core migrations on startup (`Database.Migrate()`),
and keeps its own migrations history table in its own schema.

## Team Service (Henry) — port 7001 locally

| Method | Route | Body | Response |
|---|---|---|---|
| GET | `/teams` | — | `[Team]` |
| GET | `/teams/{id}` | — | `Team` or 404 |
| POST | `/teams` | `{ "teamName": "Eagles" }` | 201 `Team` |
| PUT | `/teams/{id}` | `{ "teamName": "Hawks" }` | `Team` |
| DELETE | `/teams/{id}` | — | 204 (400 if the team still has players) |
| GET | `/teams/{id}/roster` | — | `{ team, players: [Player], playerServiceAvailable, message }` |
| POST | `/teams/notifications` | `{ "playerId": 3, "teamId": 1, "action": "drafted" \| "released" }` | `Team` |

`Team` = `{ "teamId": 1, "teamName": "Eagles", "playerCount": 2, "createdAt": "..." }`

Calls: **Player Service** `GET /players?teamId={id}` for the roster.

## Player Service (Brooks) — port 7002 locally

| Method | Route | Body | Response |
|---|---|---|---|
| GET | `/players` | — | `[Player]` |
| GET | `/players?teamId=1` | — | players of team 1 |
| GET | `/players?drafted=true` | — | drafted players only |
| GET | `/players/{id}` | — | `Player` or 404 |
| POST | `/players` | `{ "name": "Alex Green", "position": "WR" }` | 201 `Player` (new free agent) |
| DELETE | `/players/{id}` | — | 204 (400 if the player is still on a team) |
| POST | `/players/draft` | `{ "playerId": 3, "teamId": 1 }` | `Player` (400 if already drafted or team not found) |
| POST | `/players/release` | `{ "playerId": 3 }` | `Player` (400 if not drafted) |

`Player` = `{ "playerId": 3, "name": "Leo Brooks", "position": "WR", "isDrafted": true, "teamId": 1 }`

Calls: **Team Service** `GET /teams/{id}` (check team exists) and `POST /teams/notifications` (after draft/release).

## Performance Service (teammate 3) — port 7003 locally

| Method | Route | Body | Response |
|---|---|---|---|
| POST | `/competitions/simulate` | — | `{ "competitionDate": "...", "results": [PerformanceStat] }` (400 if nobody is drafted) |
| GET | `/stats` | — | `[PerformanceStat]` newest first |
| GET | `/stats/player/{playerId}` | — | `[PerformanceStat]` for one player |

`PerformanceStat` = `{ "statId": 1, "playerId": 3, "teamId": 1, "competitionDate": "...", "points": 27 }`

Calls: **Player Service** `GET /players?drafted=true`.

## Error handling rule for service-to-service calls

Use a 5 second timeout (already set in `Program.cs`). Catch `HttpRequestException` and
`TaskCanceledException`. If the other service is down, return a clear message (503 or a
partial result) instead of crashing.
