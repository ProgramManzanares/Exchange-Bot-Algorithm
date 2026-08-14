using System.Text.Json;
using System.Text.Json.Serialization;
using Exchanges.Infrastructure.ExternalServices.Binance.Models.OrderBook;

namespace Exchanges.Infrastructure.ExternalServices.Binance.Models;

public class BinanceConverter : JsonConverter<BinanceOrderBookEntry>
{
    public override BinanceOrderBookEntry Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartArray)
            throw new JsonException();

        reader.Read();
        var price = decimal.Parse(reader.GetString()!);
        reader.Read();
        var quantity = decimal.Parse(reader.GetString()!);
        reader.Read();

        return new BinanceOrderBookEntry()
        {
            Price = price,
            Quantity = quantity
        };
    }

    public override void Write(Utf8JsonWriter writer, BinanceOrderBookEntry value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        writer.WriteStringValue(value.Price.ToString());
        writer.WriteStringValue(value.Quantity.ToString());
        writer.WriteEndArray();
    }
}
