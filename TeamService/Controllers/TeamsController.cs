using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamService.Clients;
using TeamService.Data;
using TeamService.Models;

namespace TeamService.Controllers;

// All my endpoints start with /teams (same as the teacher's index.html expects).
// I don't use /api/... on purpose, so the page and docs/CONTRACT.md match.
[ApiController]
[Route("teams")]
public class TeamsController : ControllerBase
{
    private readonly TeamContext _db;          // my database (team.Teams)
    private readonly PlayerClient _players;    // HTTP client to Player Service
    private readonly ILogger<TeamsController> _logger;

    // Everything comes from dependency injection (registered in Program.cs)
    public TeamsController(TeamContext db, PlayerClient players, ILogger<TeamsController> logger)
    {
        _db = db;
        _players = players;
        _logger = logger;
    }

    // GET /teams  -> list of all teams
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Team>>> GetAll()
    {
        return await _db.Teams.OrderBy(t => t.TeamId).ToListAsync();
    }

    // GET /teams/5  -> one team
    // Player Service also calls this to check that a team exists before a draft.
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Team>> GetById(int id)
    {
        var team = await _db.Teams.FindAsync(id);
        if (team == null) return NotFound(new { error = $"Team {id} not found." });
        return team;
    }

    // POST /teams   body: { "teamName": "Eagles" }  -> create a team
    [HttpPost]
    public async Task<ActionResult<Team>> Create(TeamRequest request)
    {
        // Simple validation: empty name is not allowed
        if (string.IsNullOrWhiteSpace(request.TeamName))
            return BadRequest(new { error = "teamName is required." });

        var team = new Team { TeamName = request.TeamName.Trim() };
        _db.Teams.Add(team);
        await _db.SaveChangesAsync();   // after this line team.TeamId has its new number

        // 201 Created + link to GET /teams/{id} in the Location header
        return CreatedAtAction(nameof(GetById), new { id = team.TeamId }, team);
    }

    // PUT /teams/5   body: { "teamName": "New name" }  -> rename a team
    [HttpPut("{id:int}")]
    public async Task<ActionResult<Team>> Rename(int id, TeamRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.TeamName))
            return BadRequest(new { error = "teamName is required." });

        var team = await _db.Teams.FindAsync(id);
        if (team == null) return NotFound(new { error = $"Team {id} not found." });

        team.TeamName = request.TeamName.Trim();
        await _db.SaveChangesAsync();
        return team;
    }

    // DELETE /teams/5  -> delete a team
    // (players of this team stay in Player Service, it's their data, not mine)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var team = await _db.Teams.FindAsync(id);
        if (team == null) return NotFound(new { error = $"Team {id} not found." });

        // Don't delete a team that still has players: Player Service would keep
        // their TeamId pointing to a team that doesn't exist anymore.
        if (team.PlayerCount > 0)
            return BadRequest(new { error = $"Team {id} still has {team.PlayerCount} player(s). Release them first." });

        _db.Teams.Remove(team);
        await _db.SaveChangesAsync();
        return NoContent();   // 204 = done, nothing to return
    }

    // GET /teams/5/roster  -> team + its players
    // This is the main inter-service call: I don't have the Players table,
    // so I ask Player Service over HTTP. If it is down, I still return the team
    // with a message, so my service keeps working (this is the error handling part).
    [HttpGet("{id:int}/roster")]
    public async Task<ActionResult<RosterResponse>> GetRoster(int id)
    {
        var team = await _db.Teams.FindAsync(id);
        if (team == null) return NotFound(new { error = $"Team {id} not found." });

        try
        {
            var players = await _players.GetPlayersByTeamAsync(id);
            return new RosterResponse(team, players, true, null);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            // HttpRequestException -> Player Service is off or returned an error
            // TaskCanceledException -> it didn't answer in 5 seconds (timeout from Program.cs)
            _logger.LogWarning(ex, "Player Service did not respond for team {TeamId}", id);
            return new RosterResponse(team, Array.Empty<PlayerDto>(), false,
                "Player Service is unavailable right now. Showing team without players.");
        }
    }

    // POST /teams/notifications   body: { "playerId": 3, "teamId": 1, "action": "drafted" }
    // Player Service calls this after a draft or release, so I can update PlayerCount.
    // The page never calls it, only the other service does.
    [HttpPost("notifications")]
    public async Task<IActionResult> ReceiveNotification(PlayerNotification notification)
    {
        var team = await _db.Teams.FindAsync(notification.TeamId);
        if (team == null) return NotFound(new { error = $"Team {notification.TeamId} not found." });

        switch (notification.Action.ToLowerInvariant())
        {
            case "drafted":
                team.PlayerCount++;
                break;
            case "released":
                // Math.Max so the number never goes below 0
                team.PlayerCount = Math.Max(0, team.PlayerCount - 1);
                break;
            default:
                return BadRequest(new { error = "action must be 'drafted' or 'released'." });
        }

        await _db.SaveChangesAsync();
        _logger.LogInformation("Player {PlayerId} {Action} for team {TeamId}",
            notification.PlayerId, notification.Action, notification.TeamId);
        return Ok(team);
    }
}
