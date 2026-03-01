using Microsoft.AspNetCore.Mvc;

namespace PruebaProyecto.Api.Controllers
{
    /// <summary>
    /// Controlador de ejemplo para la API.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        /// <summary>
        /// Obtiene el estado de salud de la API.
        /// </summary>
        [HttpGet("status")]
        public IActionResult GetStatus()
        {
            return Ok(new
            {
                status = "healthy",
                timestamp = DateTime.UtcNow
            });
        }
    }
}
