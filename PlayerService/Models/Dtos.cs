namespace PlayerService.Models;

// Body for POST /players/draft: { "playerId": 3, "teamId": 1 }
public record DraftRequest(int PlayerId, int TeamId);

// Body for POST /players: { "name": "Alex Green", "position": "WR" }  (added by Henry)
public record CreatePlayerRequest(string Name, string Position);

// Body for POST /players/release: { "playerId": 3 }
public record ReleaseRequest(int PlayerId);

// Body we send to Team Service POST /teams/notifications
public record PlayerNotification(int PlayerId, int TeamId, string Action);
