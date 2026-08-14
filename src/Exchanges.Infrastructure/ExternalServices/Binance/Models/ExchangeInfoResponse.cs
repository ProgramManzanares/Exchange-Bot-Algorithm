namespace Exchanges.Infrastructure.ExternalServices.Binance.Models;

public class ExchangeInfoResponse
{
    public string TimeZone { get; set; } = string.Empty;
    public long ServerTime { get; set; }
    public List<SymbolDto> Symbols { get; set; } = [];
}
