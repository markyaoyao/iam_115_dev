using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNC3060N01Repository
    {
        Task<bool> UserAccountRecoveryDetailDecision(ReviewFlowCtrl requestDto, ApplicationDetailEntity entity, List<string> selectedUserList);
    }
}
