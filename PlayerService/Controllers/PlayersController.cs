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
        return await _db.Players.OrderBy(p => p.PlayerId).ToListAsync();
    }

    // GET /players/3
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Player>> GetById(int id)
    {
        // TODO (Brooks): return 404 with { error } if not found
        return StatusCode(501, new { error = "Not implemented yet" });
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
        return StatusCode(501, new { error = "Not implemented yet" });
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
        return StatusCode(501, new { error = "Not implemented yet" });
    }
}
