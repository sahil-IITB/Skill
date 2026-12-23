using MeterInfoApi.Enums;
using MeterInfoApi.Models;

namespace MeterInfoApi.Repositories.Interfaces
{
    public interface ICommandLogRepository : IGenericRepository<CommandLog>
    {
        Task<IEnumerable<CommandLog>> GetLogsByMeterIdAsync(int meterId);
        Task<IEnumerable<CommandLog>> GetLogByStatusAsync(CommandStatus status);
    }
}