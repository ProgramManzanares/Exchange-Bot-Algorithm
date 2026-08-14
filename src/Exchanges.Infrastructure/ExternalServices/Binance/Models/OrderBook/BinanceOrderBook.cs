using System.Text.Json.Serialization;

namespace Exchanges.Infrastructure.ExternalServices.Binance.Models.OrderBook;

public class BinanceOrderBook
{
    public long LastUpdateId { get; set; }

    [JsonPropertyName("bids")]
    public List<BinanceOrderBookEntry> Bids { get; set; } = [];

    [JsonPropertyName("asks")]
    public List<BinanceOrderBookEntry> Asks { get; set; } = [];
}
