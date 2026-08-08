using System.Text.Json;
using Exchanges.Models.DTOs.Binance;

namespace Exchanges.Data.Clients;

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
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
    }
}