using Med3Core.IAMNC.Business.Models.ApplyFlowDtos;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC3031;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.ViewModel;
using static Med3Core.IAMNC.Business.Models.ApplyFlowDtos.ApplyPayloadDto;
using static Med3Core.IAMNC.Infrastructure.Models.BatchApprovalModels;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNC3031Service
    {
        Task<ApiResponseVM<ApplyPayload<UserAccountApplyBody>>> UserAccountReviewDetailQuery(string applyNo);
        Task<ApiResponseVM<object>> UserAccountReviewDetailDecision(UserAccountReviewDecisionQuery query);
        Task<BatchOperationResult> BatchUserAccountReviewDetailDecision(UserAccountReviewDecisionQuery query, LoginContext loginContext);
    }
}