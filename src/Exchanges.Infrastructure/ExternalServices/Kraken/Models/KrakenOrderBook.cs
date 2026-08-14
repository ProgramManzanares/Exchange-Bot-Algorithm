using System.Text.Json.Serialization;

namespace Exchanges.Infrastructure.ExternalServices.Kraken.Models;

public class KrakenOrderBook
{
    [JsonPropertyName("asks")]
    public List<KrakenOrderBookEntry> Asks { get; set; } = [];

    [JsonPropertyName("bids")]
    public List<KrakenOrderBookEntry> Bids { get; set; } = [];
}
