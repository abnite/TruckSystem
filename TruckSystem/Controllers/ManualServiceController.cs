using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TruckSystem.Interfaces;

namespace TruckSystem.Controllers
{
    [Authorize(Roles = "Admin,Supervisor")]
    public class ManualServiceController : Controller
    {
        private readonly ITruckExitProcessor _processor;
        private readonly ILogger<ManualServiceController> _logger;

        public ManualServiceController(ITruckExitProcessor processor, ILogger<ManualServiceController> logger)
        {
            _processor = processor;
            _logger = logger;
        }
        // GET
        public IActionResult Index()
        {
            return View();
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RunExitProcessor()
        {
            var res = await _processor.RunAsync(HttpContext.RequestAborted);
            if (res.Completed)
            {
                TempData["Status"] = res.Message;
            }
            else
            {
                TempData["Status"] = res.Message; // includes error message
            }
            return RedirectToAction(nameof(Index));
        }
    }
}