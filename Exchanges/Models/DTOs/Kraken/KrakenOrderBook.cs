using System.Text.Json.Serialization;

namespace Exchanges.Models.DTOs.Kraken;

public class KrakenOrderBook
{
    [JsonPropertyName("asks")]
    public List<KrakenOrderBookEntry> Asks { get; set; } = [];
    
    [JsonPropertyName("bids")]
    public List<KrakenOrderBookEntry> Bids {get; set; } = [];
}