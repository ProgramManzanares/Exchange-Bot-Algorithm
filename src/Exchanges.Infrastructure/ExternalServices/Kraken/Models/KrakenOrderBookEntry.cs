using System.Text.Json.Serialization;

namespace Exchanges.Infrastructure.ExternalServices.Kraken.Models;

[JsonConverter(typeof(KrakenConverter))]
public class KrakenOrderBookEntry
{
    public decimal Price { get; set; }
    public decimal Volume { get; set; }
    public long Timestamp { get; set; }
}
