using Microsoft.EntityFrameworkCore;
using PerformanceService.Models;

namespace PerformanceService.Data;

public class PerformanceContext : DbContext
{
    public const string Schema = "perf";

    public PerformanceContext(DbContextOptions<PerformanceContext> options) : base(options) { }

    public DbSet<PerformanceStat> PerformanceStats => Set<PerformanceStat>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
    }
}
