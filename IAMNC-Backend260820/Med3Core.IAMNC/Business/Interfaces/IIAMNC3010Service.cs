using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.ViewModel;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNC3010Service
    {
        Task<ApiResponseVM<UserAccountReviewDetailByJointDto>> CustomRoleFunPermissionDetail(string applyNo);
        Task<ApiResponseVM<object>> SubmitCustomRoleFunPermissionDecision(UserAccountReviewDecisionQuery query);
    }
}
