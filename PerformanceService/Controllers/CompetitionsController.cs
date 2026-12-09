using Microsoft.AspNetCore.Mvc;
using PerformanceService.Clients;
using PerformanceService.Data;
using PerformanceService.Models;

namespace PerformanceService.Controllers;

// Routes must match docs/CONTRACT.md exactly (the web page calls POST /competitions/simulate).
[ApiController]
[Route("competitions")]
public class CompetitionsController : ControllerBase
{
    private readonly PerformanceContext _db;
    private readonly PlayerClient _players;
    private readonly ILogger<CompetitionsController> _logger;

    public CompetitionsController(
        PerformanceContext db,
        PlayerClient players,
        ILogger<CompetitionsController> logger)
    {
        _db = db;
        _players = players;
        _logger = logger;
    }

    // POST /competitions/simulate  (no body)
    [HttpPost("simulate")]
    public async Task<IActionResult> Simulate()
    {
        try
        {
            // Get drafted players from PlayerService
            var players = await _players.GetDraftedPlayersAsync();

            // Check if there are drafted players
            if (players == null || !players.Any())
            {
                return BadRequest(new
                {
                    error = "No drafted players. Draft players first."
                });
            }

            var competitionDate = DateTime.UtcNow;

            // Create a list of performance statistics
            var stats = new List<PerformanceStat>();

            foreach (var player in players)
            {
                var stat = new PerformanceStat
                {
                    PlayerId = player.PlayerId,
                    TeamId = player.TeamId,
                    CompetitionDate = competitionDate,
                    Points = Random.Shared.Next(0, 41)
                };

                stats.Add(stat);
            }

            // Save performance statistics to database
            _db.PerformanceStats.AddRange(stats);

            await _db.SaveChangesAsync();

            // Return competition results
            return Ok(new
            {
                competitionDate,
                results = stats
            });
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Player Service is unavailable.");

            return StatusCode(503, new
            {
                error = "Player Service is unavailable."
            });
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex, "Player Service request timed out.");

            return StatusCode(503, new
            {
                error = "Player Service request timed out."
            });
        }
    }
}
