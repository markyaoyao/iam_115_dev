using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Business.Queries.IAMNC2030;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Domain.Entity.IAMNC2030;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNC2030N01Repository
    {
        Task<List<UserAccountChangeApplicationEntity>> GetUserAccountChangeApplication(UserAccountChangeApplicationQuery data);
        Task<List<UserAccounInfoEntity>> GetUserAccounInfo(string branchcode, string userid);
        Task<bool> InserUserAccountChangeApplication(string applyNo, UserAccountChangeApplicationInsertDto request, ReviewFlowCtrl reviewFlow);
    }
}
