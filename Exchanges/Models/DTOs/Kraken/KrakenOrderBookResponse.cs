using System.Text.Json.Serialization;

namespace Exchanges.Models.DTOs.Kraken;

public class KrakenOrderBookResponse
{
    [JsonPropertyName("error")]
    public List<string> Error { get; set; } = [];
    [JsonPropertyName("result")]
    public Dictionary<string, KrakenOrderBook> Result { get; set; } = [];
}