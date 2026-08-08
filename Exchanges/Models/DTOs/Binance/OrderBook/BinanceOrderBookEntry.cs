using System.Text.Json.Serialization;

namespace Exchanges.Models.DTOs.Binance.OrderBook;

[JsonConverter(typeof(BinanceConverter))]
public class BinanceOrderBookEntry
{
    public decimal Price { get; set; }
    public decimal Quantity { get; set; } 
}