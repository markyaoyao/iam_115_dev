using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.ViewModel;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNC3030Service
    {
        Task<ApiResponseVM<UserAccountReviewDetailDto>> UserAccountReviewDetailQuery(string applyNo);
        Task<ApiResponseVM<object>> UserAccountReviewDetailDecision(UserAccountReviewDecisionQuery query);
    }
}