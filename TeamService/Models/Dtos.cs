namespace TeamService.Models;

// DTO = small classes only for sending/receiving JSON.
// I use records because they are short and I don't need to change them.

// What the page sends when it creates or renames a team:
// { "teamName": "Eagles" }
public record TeamRequest(string TeamName);

// What Player Service sends me after a draft or release:
// { "playerId": 3, "teamId": 1, "action": "drafted" }   (or "released")
public record PlayerNotification(int PlayerId, int TeamId, string Action);

// A player the way Player Service returns it.
// I don't have the Players table, so this is just a copy of the fields I need.
public record PlayerDto(int PlayerId, string Name, string Position, bool IsDrafted, int? TeamId);

// What I return for GET /teams/{id}/roster.
// PlayerServiceAvailable + Message tell the page if Player Service was down.
public record RosterResponse(
    Team Team,
    IEnumerable<PlayerDto> Players,
    bool PlayerServiceAvailable,
    string? Message);
