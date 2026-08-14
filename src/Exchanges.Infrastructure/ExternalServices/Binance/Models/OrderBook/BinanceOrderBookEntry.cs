using System.Text.Json.Serialization;

namespace Exchanges.Infrastructure.ExternalServices.Binance.Models.OrderBook;

[JsonConverter(typeof(BinanceConverter))]
public class BinanceOrderBookEntry
{
    public decimal Price { get; set; }
    public decimal Quantity { get; set; }
}
