using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.Models.ApplyFlowDtos;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNC3031N01Repository
    {
        Task<bool> UserAccountReviewDetailDecision(ApplyFlowCtrlDto requestDto, ApplyFlowCtrlDto entity, string loginUserId);
    }
}