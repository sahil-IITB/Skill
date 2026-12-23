using MeterInfoApi.Repositories.Interfaces;

namespace MeterInfoApi.UnitOfWork
{
    public interface IUnitOfWork
    {
        IMeterInfoRepository Meters {get;}
        ICommandLogRepository CommandLogs {get;}

        Task<int> SaveChangesAsync();
    }
}