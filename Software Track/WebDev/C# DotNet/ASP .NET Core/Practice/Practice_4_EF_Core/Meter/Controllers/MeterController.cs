using Meter.Data;
using Meter.DTOs;
using Meter.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Meter.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MeterController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public MeterController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> AddMeter([FromBody]MeterInfo meter)
        {
            await _context.Meters.AddAsync(meter);
            await _context.SaveChangesAsync();
            return Created();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMeters()
        {
            var meters = await _context.Meters.Select(m => m).ToListAsync();

            if(meters.Count() == 0) return NotFound("No Meters Available");

            return Ok(meters);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetMeterById(int id)
        {
            var meter = await _context.Meters.FirstOrDefaultAsync(m => m.ID == id);
            if(meter == null) return NotFound($"Meter with ID {id} not available");

            return Ok(meter);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateMeter([FromRoute]int id, [FromBody] UpdateMeterLocationDto location)
        {
            var meter = await _context.Meters.FirstOrDefaultAsync(m => m.ID == id);
            if(meter == null) return NotFound($"Meter with ID {id} not available");

            meter.Location = location.Location;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteMeter(int id)
        {
            var meter = await _context.Meters.FirstOrDefaultAsync(m => m.ID == id);
            if(meter == null) return NotFound($"Meter with ID {id} not available");

            _context.Meters.Remove(meter);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}