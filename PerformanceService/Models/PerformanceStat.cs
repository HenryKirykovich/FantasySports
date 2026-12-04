using System.ComponentModel.DataAnnotations;

namespace PerformanceService.Models;

/// <summary>Row in table perf.PerformanceStats (owned only by Performance Service).</summary>
public class PerformanceStat
{
    [Key]
    public int StatId { get; set; }

    // Player from Player Service. No foreign key: Players belongs to another service.
    public int PlayerId { get; set; }

    // Copied from Player Service at simulation time, so stats can be shown without extra calls
    public int? TeamId { get; set; }

    public DateTime CompetitionDate { get; set; } = DateTime.UtcNow;

    public int Points { get; set; }
}
