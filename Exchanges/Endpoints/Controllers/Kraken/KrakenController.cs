using Exchanges.Data.Clients.Kraken;
using Microsoft.AspNetCore.Mvc;

namespace Exchanges.Endpoints.Controllers.Kraken;

[ApiController]
[Route("api/kraken")]
public class KrakenController : ControllerBase
{
    private readonly KrakenClient _krakenClient;

    public KrakenController(KrakenClient krakenClient)
    {
        _krakenClient = krakenClient;
    }

    [HttpGet("OrderBook")]
    public async Task<IActionResult> GetOrderBook()
    {
        var result = await _krakenClient.GetKrakenOrderBook("XXBTZUSD");
        return  Ok(result);
    }
}