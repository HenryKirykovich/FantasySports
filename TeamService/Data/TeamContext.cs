using Microsoft.EntityFrameworkCore;
using TeamService.Models;

namespace TeamService.Data;

// DbContext = my connection to the database through EF Core.
public class TeamContext : DbContext
{
    // All three services use ONE database, so every service has its own schema.
    // Mine is "team", so my table is team.Teams and it never mixes with the others.
    public const string Schema = "team";

    // Options (connection string etc.) come from Program.cs
    public TeamContext(DbContextOptions<TeamContext> options) : base(options) { }

    // My only table
    public DbSet<Team> Teams => Set<Team>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Put everything from this context into my "team" schema
        modelBuilder.HasDefaultSchema(Schema);

        // No seed data here: teams are created from the web page
    }
}
