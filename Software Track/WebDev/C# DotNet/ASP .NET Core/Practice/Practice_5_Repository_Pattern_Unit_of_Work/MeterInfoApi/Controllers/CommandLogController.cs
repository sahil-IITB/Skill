using MeterInfoApi.UnitOfWork;
using MeterInfoApi.DTOs;
using MeterInfoApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace MeterInfoApi.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class CommandLogController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        public CommandLogController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllLogs()
        {
            var logs = await _unitOfWork.CommandLogs.GetAllAsync();
            return Ok(logs);
        }

        [HttpGet("{commandId:int}")]
        public async Task<IActionResult> GetLogById(int commandId)
        {
            var log = await _unitOfWork.CommandLogs.GetByIdAsync(commandId);
            if(log == null) return NotFound($"Log with ID {commandId} not found");
            return Ok(log);
        }

        [HttpGet("logs/{meterId:int}")]
        public async Task<IActionResult> GetMeterLogs(int meterId)
        {
            if (!await _unitOfWork.Meters.ExistsByIdAsync(meterId)) return NotFound($"Meter with Id {meterId} doesn't exist");
            
            var logs = await _unitOfWork.CommandLogs.GetLogsByMeterIdAsync(meterId);
            return Ok(logs);
        }

        [HttpPost("logs")]
        public async Task<IActionResult> AddLogs([FromBody]AddLogDto log)
        {
            if (!await _unitOfWork.Meters.ExistsByIdAsync(log.MeterInfoId))
                return NotFound($"Meter with ID : {log.MeterInfoId} does not exist");

            var newLog = new CommandLog
            {
                MeterInfoId = log.MeterInfoId,
                Command = log.Command,
                Status = log.Status,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.CommandLogs.AddAsync(newLog);
            await _unitOfWork.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetLogById),
                new {commandId = newLog.ID},
                newLog
            );
        }
    }
}