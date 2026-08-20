using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNC3020N01Repository
    {
        Task<bool> SubmitPermissionReviewDecision(ReviewFlowCtrl requestDto, string systemId, List<AppliedUsersEntity> appliedUsers, List<string> selectedRoleList);
    }
}