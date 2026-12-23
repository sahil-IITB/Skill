using Meter.Data;
using Meter.Models;
using Microsoft.AspNetCore.Mvc;

namespace Meter.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class ConnectionController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public ConnectionController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> TestConnection()
        {
            bool isConnected = await _context.Database.CanConnectAsync();

            if (isConnected)
            {
                return Ok("Database Connected Successfully");
            }
            else
            {
                return StatusCode(503, "Database Connection Failed");
            }
        }    
    }
}