using Microsoft.EntityFrameworkCore;
using PlayerService.Models;

namespace PlayerService.Data;

public class PlayerContext : DbContext
{
    public const string Schema = "player";

    public PlayerContext(DbContextOptions<PlayerContext> options) : base(options) { }

    public DbSet<Player> Players => Set<Player>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        // Starting player pool (fictional players)
        modelBuilder.Entity<Player>().HasData(
            new Player { PlayerId = 1, Name = "Jake Carter",   Position = "QB" },
            new Player { PlayerId = 2, Name = "Marcus Hill",   Position = "RB" },
            new Player { PlayerId = 3, Name = "Leo Brooks",    Position = "WR" },
            new Player { PlayerId = 4, Name = "Sam Ortiz",     Position = "WR" },
            new Player { PlayerId = 5, Name = "Ty Walker",     Position = "TE" },
            new Player { PlayerId = 6, Name = "Nick Rivera",   Position = "K"  },
            new Player { PlayerId = 7, Name = "Owen Price",    Position = "QB" },
            new Player { PlayerId = 8, Name = "Dante Moore",   Position = "RB" }
        );
    }
}
