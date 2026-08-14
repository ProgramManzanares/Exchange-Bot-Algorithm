using System.Text.Json;
using Exchanges.Infrastructure.ExternalServices.Binance.Models;

namespace Exchanges.Infrastructure.ExternalServices.Binance;

public class BinanceClient
{
    private readonly HttpClient _httpClient;

    public BinanceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ExchangeInfoResponse?> GetExchangeInfoAsync()
    {
        var response = await _httpClient.GetAsync("/api/v3/exchangeInfo");

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<ExchangeInfoResponse>(
            json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }
}
