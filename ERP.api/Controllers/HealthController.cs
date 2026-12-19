using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.api.Controllers;

[ApiController]
public class HealthController : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("/")]
    public IActionResult Root() => Ok(new
    {
        service = "Honey & Crumb ERP API",
        status = "Running",
        utc = DateTime.UtcNow
    });
}