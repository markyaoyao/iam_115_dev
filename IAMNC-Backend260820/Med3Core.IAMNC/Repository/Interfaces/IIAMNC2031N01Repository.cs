using Med3Core.IAMNC.Business.Models.ApplyFlowDtos;
using Med3Core.IAMNC.Business.Queries.IAMNC2031;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Domain.Entity.IAMNC2031;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNC2031N01Repository
    {
        Task<List<UserAccountChangeApplyEntity>> GetUserAccountChangeApplication(UserAccountChangeApplyQuery data);
        Task<List<UserAccounInfoApplyEntity>> GetUserAccounInfo(string branchcode, string userid);
        Task<string?> CheckApplyUserIdExist(string userId);
        Task<bool> InserUserAccountChangeApplication(string applyNo, UserAccountChangeApplyInsertDto request, ApplyFlowCtrlDto reviewFlow);
    }
}
