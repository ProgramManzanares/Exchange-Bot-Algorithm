using System.Text.Json;
using System.Text.Json.Serialization;
using Exchanges.Models.DTOs.Kraken;

namespace Exchanges.Data.Clients.Kraken;

public class KrakenConverter : JsonConverter<KrakenOrderBook>
{
    public override KrakenOrderBook Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        reader.Read();
        decimal price = decimal.Parse(reader.GetString()!);
        reader.Read();
        decimal volume = decimal.Parse(reader.GetString()!);
        reader.Read();
        long timestamp = reader.GetInt64();

        return new KrakenOrderBook
        {
            Price = price,
            Volume = volume,
            Timestamp = timestamp
        };
    }

    public override void Write(Utf8JsonWriter writer, KrakenOrderBook value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        writer.WriteStringValue(value.Price.ToString());
        writer.WriteStringValue(value.Volume.ToString());
        writer.WriteNumberValue(value.Timestamp);
        writer.WriteEndArray();
    }
}