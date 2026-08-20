using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC3001;
using Med3Core.IAMNC.Business.Queries.IAMNC3001;
using Med3Core.IAMNC.Business.Queries.IAMNC4020;
using Med3Core.IAMNC.Business.ViewModel;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNC3001Service
    {
        Task<ApiResponseVM<IAMNC3001InitDataDto>> InitData(LoginContext loginContext);
        Task<ApiResponseVM<List<OptionDto>>> GetMgrOuIDList(SelMgrOuIdEntity query);
        Task<ApiResponseVM<ApplyNoDateDto>> GetApplyNoDate(string branchCode);
        Task<ApiResponseVM<object>> GetPermissionReviewCasesList(PermissionReviewCasesEntity query);
        Task<ApiResponseVM<object>> GetPermissionReviewCasesForOne(GetPermissionReviewCasesForOneEntity query);
        Task<ApiResponseVM<string>> SubmitOK(List<SubmitOKEntity> query);
        Task<ApiResponseVM<object>> SubmitDecide(SubmitDecideEntity query);

    }
}
