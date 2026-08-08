using System.Text.Json.Serialization;
using Exchanges.Models.DTOs.Kraken;

namespace Exchanges.Models.DTOs.Binance.OrderBook;

public class BinanceOrderBook
{
    public long LastUpdateId { get; set; }
    
    [JsonPropertyName("bids")]
    public List<BinanceOrderBookEntry> Bids { get; set; } = [];
    
    [JsonPropertyName("asks")]
    public List<BinanceOrderBookEntry> Asks { get; set; } = [];
}