using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApp.API.Services.IServices;

namespace WebApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaintenanceController : ControllerBase
    {
        private readonly IDatabaseMaintenanceService _maintenanceService;

        public MaintenanceController(IDatabaseMaintenanceService maintenanceService)
        {
            _maintenanceService = maintenanceService;
        }

        [HttpPost("reorganize-indexes")]
        public IActionResult ReorganizeIndexes()
        {
            _maintenanceService.ReorganizeIndexes();
            return Ok("Indexes reorganized successfully");
        }
    }
}
