using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNC3030N01Repository
    {
        Task<bool> UserAccountReviewDetailDecision(ReviewFlowCtrl requestDto, ApplicationDetailEntity entity, string loginUserId);
    }
}