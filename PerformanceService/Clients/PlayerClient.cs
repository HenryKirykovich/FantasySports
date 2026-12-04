using System.Net.Http.Json;
using PerformanceService.Models;

namespace PerformanceService.Clients;

/// <summary>Calls Player Service over HTTP. URL and API key come from configuration.</summary>
public class PlayerClient
{
    private readonly HttpClient _http;

    public PlayerClient(HttpClient http)
    {
        _http = http;
    }

    // GET {PlayerService}/players?drafted=true
    public async Task<List<PlayerDto>> GetDraftedPlayersAsync()
    {
        var players = await _http.GetFromJsonAsync<List<PlayerDto>>("players?drafted=true");
        return players ?? new List<PlayerDto>();
    }
}
