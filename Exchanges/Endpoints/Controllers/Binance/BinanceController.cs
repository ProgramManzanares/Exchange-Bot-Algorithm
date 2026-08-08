using Exchanges.Data.Clients;
using Exchanges.Data.Clients.Binance;
using Microsoft.AspNetCore.Mvc;

namespace Exchanges.Endpoints.Controllers.Binance;

[ApiController]
[Route("api/Binance")]
public class BinanceController : ControllerBase
{
    private readonly BinanceClient _binanceClient;
    private readonly BinanceOrderBookClient _binanceOrderBookClient;

    public BinanceController(BinanceClient binanceClient,  BinanceOrderBookClient binanceOrderBookClient)
    {
        _binanceClient = binanceClient;
        _binanceOrderBookClient = binanceOrderBookClient;
    }

    [HttpGet("exchange-info")]
    public async Task<IActionResult> GetExchangeInfo()
    {
        var exchangeInfo = await _binanceClient.GetExchangeInfoAsync();

        return Ok(exchangeInfo);
    }

    [HttpGet("BinanceOrderBook")]
    public async Task<IActionResult> GetBinanceOrderBook([FromQuery] string symbol)
    {
        var result = await _binanceOrderBookClient.GetOrderBookBinance(symbol);
        return Ok(result);
    }
}