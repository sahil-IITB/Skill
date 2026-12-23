using MeterInfoApi.Data;
using MeterInfoApi.Enums;
using MeterInfoApi.Models;
using MeterInfoApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MeterInfoApi.Repositories
{
    public class CommandLogRepository : GenericRepository<CommandLog>, ICommandLogRepository
    {
        public CommandLogRepository(ApplicationDbContext context) : base(context){}

        public async Task<IEnumerable<CommandLog>> GetLogsByMeterIdAsync(int meterId)
        {
            return await _dbSet.Where(c => c.MeterInfoId == meterId).ToListAsync();
        }

        public async Task<IEnumerable<CommandLog>> GetLogByStatusAsync(CommandStatus status)
        {
            return await _dbSet.Where(c => c.Status == status).ToListAsync();
        }
    }
}