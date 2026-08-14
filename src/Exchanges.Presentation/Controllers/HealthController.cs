using Exchanges.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace Exchanges.Presentation.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    private readonly IDateTimeProvider _dateTimeProvider;

    public HealthController(IDateTimeProvider dateTimeProvider)
    {
        _dateTimeProvider = dateTimeProvider;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "ok",
            timestampUtc = _dateTimeProvider.UtcNow
        });
    }
}
