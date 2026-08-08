using System.Text.Json.Serialization;
using Exchanges.Data.Clients.Kraken;

namespace Exchanges.Models.DTOs.Kraken;

[JsonConverter(typeof(KrakenConverter))]
public class KrakenOrderBookEntry
{
    public decimal Price { get; set; }
    public decimal Volume { get; set; }
    public long Timestamp { get; set; }
}