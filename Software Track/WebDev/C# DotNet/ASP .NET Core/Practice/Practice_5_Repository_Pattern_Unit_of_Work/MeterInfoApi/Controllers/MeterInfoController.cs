using MeterInfoApi.DTOs;
using MeterInfoApi.Models;
using MeterInfoApi.UnitOfWork;
using Microsoft.AspNetCore.Mvc;

namespace MeterInfoApi.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class MeterInfoController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        public MeterInfoController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMeters()
        {
            var meters = await _unitOfWork.Meters.GetAllAsync();

            if(!meters.Any()) return NotFound("No Meters Available");

            return Ok(meters);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetMeterById(int id)
        {
            var meter = await _unitOfWork.Meters.GetByIdAsync(id);
            if(meter == null) return NotFound($"Meter with ID : {id} not found");
            return Ok(meter);
        }

        [HttpPost]
        public async Task<IActionResult> AddMeter([FromBody] AddMeterDto meter)
        {
            if(await _unitOfWork.Meters.MeterExistsAsync(meter.MeterNumber)) return Conflict($"Meter with MeterNumber {meter.MeterNumber} already exists");
            if(!Enum.IsDefined(meter.Status)) return BadRequest("Invalid Meter Status");

            var newMeter = new MeterInfo
            {
                MeterNumber = meter.MeterNumber,
                Location = meter.Location,
                Status = meter.Status
            };

            await _unitOfWork.Meters.AddAsync(newMeter);
            await _unitOfWork.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetMeterById),
                new {id = newMeter.ID},
                newMeter
            );
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateMeter([FromRoute]int id, [FromBody]UpdateMeterLocationDto location)
        {
            var meter = await _unitOfWork.Meters.GetByIdAsync(id);
            if(meter == null) return NotFound($"Meter with ID : {id} not found");
            
            meter.Location = location.Location;
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteMeter(int id)
        {
            var meter = await _unitOfWork.Meters.GetByIdAsync(id);
            if(meter == null) return NotFound($"Meter with ID : {id} not found");
            
            _unitOfWork.Meters.Delete(meter);

            await _unitOfWork.SaveChangesAsync();
            return NoContent();
        }
    
        [HttpGet("summary")]
        public async Task<IActionResult> MeterSummary()
        {
            return Ok(await _unitOfWork.Meters.GetSummariesAsync());
        }
    
        [HttpGet("eager-loading")]
        public async Task<IActionResult> GetMetersWithLogs()
        {
            var meters = await _unitOfWork.Meters.GetAllWithLogsAsync();

            foreach(var meter in meters)
            {
                Console.WriteLine($"Meter : {meter.MeterNumber}");
                Console.WriteLine($"Total Logs : {meter.CommandLogs.Count()}");

                foreach(var log in meter.CommandLogs)
                {
                    Console.WriteLine($"Command: {log.Command}");
                }
            }

            return Ok(meters.Select(m => new
            {
                m.ID,
                m.MeterNumber,
                m.Location,
                CommandLogs = m.CommandLogs.Select(c => new
                {
                    c.ID,
                    c.Command,
                    c.Status,
                    c.CreatedAt
                })
            }));
        }

        [HttpGet("explicit-loading/{id:int}")]
        public async Task<IActionResult> GetMeterExplicitLoading(int id)
        {
            var meter = await _unitOfWork.Meters.GetWithExplicitLogsAsync(id);
            if (meter == null) return NotFound($"Meter with ID {id} not found");

            return Ok(new
            {
                meter.ID,
                meter.MeterNumber,
                meter.Location,
                CommandLogs = meter.CommandLogs.Select(c => new
                {
                    c.ID,
                    c.Command,
                    c.Status,
                    c.CreatedAt
                })
            });
        }


    }
}