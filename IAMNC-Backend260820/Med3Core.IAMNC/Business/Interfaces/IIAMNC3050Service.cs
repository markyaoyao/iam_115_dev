using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC2050;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC3050;
using Med3Core.IAMNC.Business.ViewModel;
using static Med3Core.IAMNC.Business.Models.ApplyFlowDtos.ApplyPayloadDto;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNC3050Service
    {
        Task<ApiResponseVM<InitData2050Dto>> InitData(LoginContext loginContext);

        Task<ApiResponseVM<ApplyPayload<PermissionReviewCopyBody>>> CopyPermissionDetail(string applyNo);
        //Task<ApiResponseVM<object>> SubmitCopyPermissionsReviewDetailDecision(SubmitCopyPermissionsReviewDetailDecisionQuery query);
    }
}
