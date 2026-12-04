namespace PerformanceService.Models;

// Player data as Player Service returns it (only fields we need)
public record PlayerDto(int PlayerId, string Name, string Position, bool IsDrafted, int? TeamId);
