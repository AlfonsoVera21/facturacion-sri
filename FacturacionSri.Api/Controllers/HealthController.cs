using Microsoft.AspNetCore.Mvc;

namespace FacturacionSri.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new
    {
        status = "OK",
        service = "Facturacion Electronica SRI",
        framework = "net10.0"
    });
}
