using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.ViewModel;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNC3060Service
    {
        Task<ApiResponseVM<PermissionReviewDetailDto>> UserAccountRecoveryDetail(string applyNo);
        Task<ApiResponseVM<object>> SubmitUserAccountRecoveryDetailDecision(SubmitCopyPermissionsReviewDetailDecisionQuery query);
    }
}
