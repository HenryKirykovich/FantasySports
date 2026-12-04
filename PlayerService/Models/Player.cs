using System.ComponentModel.DataAnnotations;

namespace PlayerService.Models;

/// <summary>Row in table player.Players (owned only by Player Service).</summary>
public class Player
{
    [Key]
    public int PlayerId { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(10)]
    public string Position { get; set; } = string.Empty;   // QB, RB, WR, TE, K

    public bool IsDrafted { get; set; }

    // Team that drafted the player; null = free agent.
    // No foreign key: Teams belongs to another service.
    public int? TeamId { get; set; }
}
