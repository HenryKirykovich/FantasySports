using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PerformanceService.Data;
using PerformanceService.Models;

namespace PerformanceService.Controllers;

[ApiController]
[Route("stats")]
public class StatsController : ControllerBase
{
    private readonly PerformanceContext _db;

    public StatsController(PerformanceContext db)
    {
        _db = db;
    }

    // GET /stats -> all stats, newest first
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PerformanceStat>>> GetAll()
    {
        return await _db.PerformanceStats.OrderByDescending(s => s.CompetitionDate).ToListAsync();
    }

    // GET /stats/player/3 -> stats of one player
    [HttpGet("player/{playerId:int}")]
    public async Task<ActionResult<IEnumerable<PerformanceStat>>> GetByPlayer(int playerId)
    {
        // Note for Breshna (done by Henry): this TODO was still open, so the endpoint
        // returned 501. It should work like GetAll above, just filtered by playerId
        // with .Where(...), newest first.
        return await _db.PerformanceStats
            .Where(s => s.PlayerId == playerId)
            .OrderByDescending(s => s.CompetitionDate)
            .ToListAsync();
    }
}
