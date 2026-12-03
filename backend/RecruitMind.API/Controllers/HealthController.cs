using Microsoft.AspNetCore.Mvc;

namespace RecruitMind.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Verificar()
    {
        return Ok(new
        {
            status = "online",
            sistema = "RecruitMind API",
            dataHora = DateTime.UtcNow
        });
    }
}