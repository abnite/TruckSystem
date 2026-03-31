using Microsoft.AspNetCore.Mvc;

namespace TruckSystem.Controllers
{
    [Route("health")]
    public class HealthController : Controller
    {
        // GET
        [HttpGet]
        public IActionResult Index()
        {
            return Ok("Healthy");
        }
    }
}