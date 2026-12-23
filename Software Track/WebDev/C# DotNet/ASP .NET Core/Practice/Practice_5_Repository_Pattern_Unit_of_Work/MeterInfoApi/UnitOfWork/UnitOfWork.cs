using MeterInfoApi.Data;
using MeterInfoApi.Repositories.Interfaces;

namespace MeterInfoApi.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        public IMeterInfoRepository Meters {get;}
        public ICommandLogRepository CommandLogs {get;}

        public UnitOfWork(ApplicationDbContext context, IMeterInfoRepository meterInfoRepository, ICommandLogRepository commandLogRepository)
        {
            _context = context;
            Meters = meterInfoRepository;
            CommandLogs = commandLogRepository;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}