using Microsoft.AspNetCore.Mvc;
using PerformanceService.Clients;
using PerformanceService.Data;

namespace PerformanceService.Controllers;

// Routes must match docs/CONTRACT.md exactly.
[ApiController]
[Route("competitions")]
public class CompetitionsController : ControllerBase
{
    private readonly PerformanceContext _db;
    private readonly PlayerClient _players;
    private readonly ILogger<CompetitionsController> _logger;

    public CompetitionsController(PerformanceContext db, PlayerClient players, ILogger<CompetitionsController> logger)
    {
        _db = db;
        _players = players;
        _logger = logger;
    }

    // POST /competitions/simulate  (no body)
    [HttpPost("simulate")]
    public async Task<IActionResult> Simulate()
    {
        // TODO (teammate 3):
        // 1. Get drafted players: await _players.GetDraftedPlayersAsync()
        //    -> 503 with { error } if Player Service does not respond
        //       (catch HttpRequestException / TaskCanceledException)
        // 2. If no drafted players -> 400 { error = "No drafted players. Draft players first." }
        // 3. For each player create PerformanceStat { PlayerId, TeamId, Points = Random.Shared.Next(0, 41) }
        // 4. Save all, return Ok(new { competitionDate, results = stats })
        return StatusCode(501, new { error = "Not implemented yet" });
    }
}
