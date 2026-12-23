using MeterInfoApi.DTOs;
using MeterInfoApi.Enums;
using MeterInfoApi.Models;

namespace MeterInfoApi.Repositories.Interfaces
{
    public interface IMeterInfoRepository : IGenericRepository<MeterInfo>
    {
        Task<IEnumerable<MeterInfo>> GetByLocationAsync(string location);
        Task<IEnumerable<MeterInfo>> GetByStatusAsync(MeterStatus status);
        Task<bool> ExistsByIdAsync(int id);
        Task<bool> MeterExistsAsync(string? meterNumber);
        Task<IEnumerable<MeterSummaryDto>> GetSummariesAsync();
        Task<IEnumerable<MeterInfo>> GetAllWithLogsAsync();
        Task<MeterInfo?> GetWithExplicitLogsAsync(int id);
    }
}
