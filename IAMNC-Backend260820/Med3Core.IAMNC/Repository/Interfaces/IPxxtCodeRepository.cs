using Med3Core.IAMNC.Domain.Entity;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IPxxtCodeRepository
    {
        Task<List<PxxtCodeEntity>> GetPxxtCodesAsync(string subSys, string dataType);
        Task<Dictionary<string, List<PxxtCodeEntity>>> GetAllPxxtCodesInSubSysAsync(string subSys);
    }
}