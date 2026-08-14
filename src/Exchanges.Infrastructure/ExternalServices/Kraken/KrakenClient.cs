using System.Text.Json;
using Exchanges.Infrastructure.ExternalServices.Kraken.Models;

namespace Exchanges.Infrastructure.ExternalServices.Kraken;

public class KrakenClient
{
    private readonly HttpClient _httpClient;

    public KrakenClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<KrakenOrderBookResponse?> GetKrakenOrderBook(string pair)
    {
        var response = await _httpClient.GetAsync($"/0/public/Depth?pair={pair}");

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<KrakenOrderBookResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = false });
    }
}
