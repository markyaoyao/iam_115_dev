using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Domain.Entity.IAMNC3010;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNC3010N01Repository
    {
        Task<bool> UserAccountReviewDetailDecision(ReviewFlowCtrl requestDto, ApplicationDetailByJointEntity entity, UserAccountReviewDecisionQuery query, CustomRoleApplicationDetailDto customRole, string loginUserId);
    }
}
