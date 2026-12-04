using System.ComponentModel.DataAnnotations;

namespace TeamService.Models;

// This is my main model. EF Core turns it into the table team.Teams.
// Only Team Service touches this table, other services ask me through the API.
public class Team
{
    // Primary key, SQL Server gives it a number automatically (1, 2, 3...)
    [Key]
    public int TeamId { get; set; }

    // Name is required and I limit it to 100 characters
    [Required, MaxLength(100)]
    public string TeamName { get; set; } = string.Empty;

    // How many players the team has right now.
    // I don't count it myself: Player Service sends me a notification
    // every time a player is drafted or released, and I update this number.
    public int PlayerCount { get; set; }

    // When the team was created (UTC so the time is the same on my PC and in Azure)
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
