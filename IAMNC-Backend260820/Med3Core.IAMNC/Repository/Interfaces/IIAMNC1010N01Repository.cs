using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Domain.Entity;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNC1010N01Repository
    {
        Task<PagedEntityResult<AppEntity>> GetSystemInfo(string? systemId, string? systemName, int pageIndex, int pageSize);
        Task<bool> CreateSystemAndFunction(SystemQuery query, string loginUserId, bool isFuncitonExists);
        Task<bool> UpdateSystemAndFunction(SystemQuery query, string loginUserId, bool isFuncitonExists);
        Task<bool> DeleteSystemAndFunction(string systemId, string loginUserId, bool isFuncitonExists);
        Task<bool> CheckSystemIdExists(string systemId);
        Task<bool> CheckFunctionExists(string systemId);
    }
}