using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.ViewModel;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNC3020Service
    {
        Task<ApiResponseVM<PermissionReviewDetailDto>> GetPermissionReviewDetail(string applyNo, LoginContext loginContext);
        Task<ApiResponseVM<object>> SubmitPermissionReviewDecision(SubmitReviewDecisionQuery query, LoginContext loginContext);
    }
}