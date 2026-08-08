using System.Text.Json;
using Exchanges.Models.DTOs.Binance.OrderBook;

namespace Exchanges.Data.Clients.Binance;

public class BinanceOrderBookClient
{
    private readonly HttpClient _httpClient;

    public BinanceOrderBookClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<BinanceOrderBook?> GetOrderBookBinance(string symbol)
    {
        var response =  await _httpClient.GetAsync($"/api/v3/depth?symbol={symbol}");
        response.EnsureSuccessStatusCode();
        
        var json = await response.Content.ReadAsStringAsync();
        
        return JsonSerializer.Deserialize<BinanceOrderBook>(json,  new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }
}