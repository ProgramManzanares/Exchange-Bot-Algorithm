using System.Text.Json;
using System.Text.Json.Serialization;

namespace Exchanges.Infrastructure.ExternalServices.Kraken.Models;

public class KrakenConverter : JsonConverter<KrakenOrderBookEntry>
{
    public override KrakenOrderBookEntry Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        reader.Read();
        decimal price = decimal.Parse(reader.GetString()!);
        reader.Read();
        decimal volume = decimal.Parse(reader.GetString()!);
        reader.Read();
        long timestamp = reader.GetInt64();
        reader.Read();

        return new KrakenOrderBookEntry()
        {
            Price = price,
            Volume = volume,
            Timestamp = timestamp
        };
    }

    public override void Write(Utf8JsonWriter writer, KrakenOrderBookEntry value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        writer.WriteStringValue(value.Price.ToString());
        writer.WriteStringValue(value.Volume.ToString());
        writer.WriteNumberValue(value.Timestamp);
        writer.WriteEndArray();
    }
}
