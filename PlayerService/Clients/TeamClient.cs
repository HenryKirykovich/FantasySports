using System.Net.Http.Json;
using PlayerService.Models;

namespace PlayerService.Clients;

/// <summary>Calls Team Service over HTTP. URL and API key come from configuration.</summary>
public class TeamClient
{
    private readonly HttpClient _http;

    public TeamClient(HttpClient http)
    {
        _http = http;
    }

    // GET {TeamService}/teams/{id} -> true if the team exists
    public async Task<bool> TeamExistsAsync(int teamId)
    {
        var response = await _http.GetAsync($"teams/{teamId}");
        return response.IsSuccessStatusCode;
    }

    // POST {TeamService}/teams/notifications
    public async Task NotifyAsync(int playerId, int teamId, string action)
    {
        var response = await _http.PostAsJsonAsync("teams/notifications",
            new PlayerNotification(playerId, teamId, action));
        response.EnsureSuccessStatusCode();
    }
}
