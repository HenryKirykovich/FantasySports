using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlayerService.Clients;
using PlayerService.Data;
using PlayerService.Models;

namespace PlayerService.Controllers;

// Routes must match docs/CONTRACT.md exactly (the web page and other services use them).
[ApiController]
[Route("players")]
public class PlayersController : ControllerBase
{
    private readonly PlayerContext _db;
    private readonly TeamClient _teams;
    private readonly ILogger<PlayersController> _logger;

    public PlayersController(PlayerContext db, TeamClient teams, ILogger<PlayersController> logger)
    {
        _db = db;
        _teams = teams;
        _logger = logger;
    }

    // GET /players            -> all players
    // GET /players?teamId=1   -> players of one team (used by Team Service for the roster)
    // GET /players?drafted=true -> only drafted players (used by Performance Service)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Player>>> GetAll([FromQuery] int? teamId, [FromQuery] bool? drafted)
    {
        // TODO (Brooks): filter by teamId and drafted when they are given
        var query = _db.Players.AsQueryable();

        if (teamId.HasValue)
        {
            query = query.Where(p => p.TeamId == teamId.Value);
        }

        if (drafted.HasValue)
        {
            query = query.Where(p => p.IsDrafted == drafted.Value);
        }

        return await query
            .OrderBy(p => p.PlayerId)
            .ToListAsync();
    }

    // GET /players/3
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Player>> GetById(int id)
    {
        // TODO (Brooks): return 404 with { error } if not found
        var player = await _db.Players.SingleOrDefaultAsync(p => p.PlayerId == id);

        if (player == null)
        {
            return NotFound(new
            {
                error = $"The player with the id {id} could not be found. Sorry!"
            });
        }

        return Ok(player);
    }

    // POST /players   body: { "name": "Alex Green", "position": "WR" }
    // Added by Henry: lets us add new players to the pool from the web page.
    // A new player always starts as a free agent (not drafted, no team).
    [HttpPost]
    public async Task<ActionResult<Player>> Create(CreatePlayerRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Position))
            return BadRequest(new { error = "name and position are required." });

        var player = new Player
        {
            Name = request.Name.Trim(),
            Position = request.Position.Trim().ToUpperInvariant(),   // "wr" -> "WR"
            IsDrafted = false,
            TeamId = null
        };

        _db.Players.Add(player);
        await _db.SaveChangesAsync();   // SQL Server gives the new PlayerId here

        return CreatedAtAction(nameof(GetById), new { id = player.PlayerId }, player);
    }

    // DELETE /players/9
    // Added by Henry: we only delete free agents. If the player is still on a team,
    // Team Service would keep counting him, so the user has to release him first.
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var player = await _db.Players.FindAsync(id);
        if (player == null) return NotFound(new { error = $"Player {id} not found." });

        if (player.IsDrafted)
            return BadRequest(new { error = $"Player {id} is on team {player.TeamId}. Release him first." });

        _db.Players.Remove(player);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // POST /players/draft   body: { "playerId": 3, "teamId": 1 }
    [HttpPost("draft")]
    public async Task<ActionResult<Player>> Draft(DraftRequest request)
    {
        // TODO (Brooks):
        // 1. Find player -> 404 if missing; 400 if already drafted
        // 2. Ask Team Service if the team exists: await _teams.TeamExistsAsync(request.TeamId)
        //    -> 400 if not; 503 if Team Service does not respond (catch HttpRequestException / TaskCanceledException)
        // 3. Set IsDrafted = true, TeamId = request.TeamId, SaveChangesAsync
        // 4. Notify Team Service: await _teams.NotifyAsync(player.PlayerId, request.TeamId, "drafted")
        //    (wrap in try/catch: the draft is already saved, just log a warning if Team Service is down)
        // 5. Return Ok(player)
        var player = await _db.Players.SingleOrDefaultAsync(p => p.PlayerId == request.PlayerId);

        if (player == null)
        {
            return StatusCode(404, new
            {
                error = $"We could not find the player with the id {request.PlayerId}. Sorry."
            });
        }

        if (player.IsDrafted)
        {
            return StatusCode(400, new
            {
                error = $"That player has been drafted already."
            });
        }

        try
        {
            bool teamIsThere = await _teams.TeamExistsAsync(request.TeamId);

            if (!teamIsThere)
            {
                return StatusCode(400, new
                {
                    error = $"Sorry, but we could not find the team with the id {request.TeamId}"
                });
            }
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, new
            {
                error = "Team Service is unavailable at this time. Please try again later."
            });
        }
        catch (TaskCanceledException)
        {
            return StatusCode(503, new
            {
                error = "Team Service is unavailable at this moment. We apologize for the inconvenience."
            });
        }

        player.IsDrafted = true;
        player.TeamId = request.TeamId;

        await _db.SaveChangesAsync();

        try
        {
            await _teams.NotifyAsync(
                player.PlayerId,
                request.TeamId,
                "drafted");
        }
        catch  (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Failed to notify Team Service for Player {PlayerId}",
                player.PlayerId);
        }

        return Ok(player);
    }

    // POST /players/release   body: { "playerId": 3 }
    [HttpPost("release")]
    public async Task<ActionResult<Player>> Release(ReleaseRequest request)
    {
        // TODO (Brooks):
        // 1. Find player -> 404; 400 if not drafted
        // 2. Remember old TeamId, set IsDrafted = false, TeamId = null, SaveChangesAsync
        // 3. Notify Team Service with action "released" (try/catch, log warning on failure)
        // 4. Return Ok(player)
        var player = await _db.Players.SingleOrDefaultAsync(p => p.PlayerId == request.PlayerId);

        if (player == null)
        {
            return StatusCode(404, new
            {
                error = $"The Player with the id {request.PlayerId} could not be found. Sorry about that."
            });
        }

        if (!player.IsDrafted)
        {
            return StatusCode(400, new
            {
                error = "That player is not drafted as of now."
            });
        }

        int? pastTeamId = player.TeamId;

        player.IsDrafted = false;
        player.TeamId = null;

        await _db.SaveChangesAsync();

        // Note for Brooks (fixed by Henry): pastTeamId.Value crashes with an exception
        // if a player is marked drafted but has no TeamId. The method should check
        // pastTeamId.HasValue first and only notify Team Service when we know the team.
        if (pastTeamId.HasValue)
        {
            try
            {
                await _teams.NotifyAsync(
                    player.PlayerId,
                    pastTeamId.Value,
                    "released");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "We failed to notify Team Service for player {PlayerId}",
                    player.PlayerId);
            }
        }

        return Ok(player);
    }
}
