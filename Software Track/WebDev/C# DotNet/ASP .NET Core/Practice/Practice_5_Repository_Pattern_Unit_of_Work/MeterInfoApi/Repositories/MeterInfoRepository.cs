using MeterInfoApi.DTOs;
using MeterInfoApi.Data;
using MeterInfoApi.Enums;
using MeterInfoApi.Models;
using MeterInfoApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MeterInfoApi.Repositories
{
    public class MeterInfoRepository : GenericRepository<MeterInfo>, IMeterInfoRepository
    {
        public MeterInfoRepository(ApplicationDbContext context) : base(context){}

        public async Task<IEnumerable<MeterInfo>> GetByLocationAsync(string location)
        {
            return await _dbSet.Where(m => m.Location == location).ToListAsync();
        }

        public async Task<IEnumerable<MeterInfo>> GetByStatusAsync(MeterStatus status)
        {
            return await _dbSet.Where(m => m.Status == status).ToListAsync();
        }

        public Task<bool> ExistsByIdAsync(int id)
        {
            return _dbSet.AnyAsync(m => m.ID == id);
        }

        public Task<bool> MeterExistsAsync(string? meterNumber)
        {
            return _dbSet.AnyAsync(m => m.MeterNumber == meterNumber);
        }

        public async Task<IEnumerable<MeterSummaryDto>> GetSummariesAsync()
        {
            return await _dbSet.Select(m => new MeterSummaryDto
            {
                MeterInfoId = m.ID,
                MeterNumber = m.MeterNumber,
                Location = m.Location,

                TotalCommandCount = m.CommandLogs.Count(),

                CompletedCommandCount = m.CommandLogs.Count(c => c.Status == Enums.CommandStatus.Completed),
                FailedCommandCount = m.CommandLogs.Count(c => c.Status == Enums.CommandStatus.Failed),

                LastCommandDate = m.CommandLogs.Max(c => (DateTime?)c.CreatedAt)
            }).ToListAsync();
        }

        public async Task<IEnumerable<MeterInfo>> GetAllWithLogsAsync()
        {
            var query = _dbSet.Include(m => m.CommandLogs);
            Console.WriteLine(query.ToQueryString());
            return await query.ToListAsync();
        }

        public async Task<MeterInfo?> GetWithExplicitLogsAsync(int id)
        {
            var meter = await GetByIdAsync(id);
            if (meter == null) return null;

            var collection = _context.Entry(meter).Collection(m => m.CommandLogs);

            Console.WriteLine($"Before Loading : {collection.IsLoaded}");

            await collection.LoadAsync();

            Console.WriteLine($"After Loading : {collection.IsLoaded}");
            Console.WriteLine($"Total logs : {meter.CommandLogs.Count}");
            return meter;
        }
    }
}
