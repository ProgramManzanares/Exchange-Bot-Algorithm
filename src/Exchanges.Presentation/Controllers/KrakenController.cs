using Exchanges.Infrastructure.ExternalServices.Kraken;
using Microsoft.AspNetCore.Mvc;

namespace Exchanges.Presentation.Controllers;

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
        return Ok(result);
    }
}
