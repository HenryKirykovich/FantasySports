using System.Net.Http.Json;
using TeamService.Models;

namespace TeamService.Clients;

// This class is how my service "talks" to Player Service.
// Microservices don't share code or memory, so the only way is an HTTP request.
// The base URL, timeout and API key are set once in Program.cs,
// so here I only write the part of the address after the base URL.
public class PlayerClient
{
    private readonly HttpClient _http;

    // HttpClient comes from dependency injection (AddHttpClient in Program.cs)
    public PlayerClient(HttpClient http)
    {
        _http = http;
    }

    // Ask Player Service: "give me all players of this team"
    // Real request: GET https://<player-service>/players?teamId=5
    public async Task<List<PlayerDto>> GetPlayersByTeamAsync(int teamId)
    {
        // GetFromJsonAsync sends GET and turns the JSON answer into a List<PlayerDto>.
        // If Player Service is down or answers with an error, this throws an exception,
        // and I catch it in the controller.
        var players = await _http.GetFromJsonAsync<List<PlayerDto>>($"players?teamId={teamId}");
        return players ?? new List<PlayerDto>();
    }
}
