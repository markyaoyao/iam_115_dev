using Med3Core.IAMNC.Business.Queries.IAMNC4020;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNC4020N01Repository
    {
        Task<List<ProcDescListEntity>> GetProcDescList(string systemCode, string? proccode);
        Task<bool> InsertProcDesciInfo(ProcDescQuery query);
        Task<bool> UpdateProcDesciInfo(ProcDescQuery query);
        Task<bool> DeleteProcDesciInfo(string SysyemCode, string ProcCode);
    }
}
