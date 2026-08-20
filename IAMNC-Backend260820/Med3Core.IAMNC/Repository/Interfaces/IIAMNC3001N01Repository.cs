using Med3Core.IAMNC.Business.Models.Dtos.IAMNC3001;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Business.Queries.IAMNC3001;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNC3001N01Repository
    {
        Task<bool> CheckUserRolePermission(string branchCode, string userId, string roldId);
        Task<string> ReviewDecideLevel(string branchCode, string userId);
        Task<List<SelApplyNoDto>> GetSelApplyNo();
        Task<ApplyNoDateDto> GetApplyNoDate(string branchCode);
        Task<List<SelMgrOuIdDto>> GetSelMgrOuId(SelMgrOuIdEntity query);
        Task<string> CheckRemoveMark(string applyNo);
        Task<IEnumerable<Dictionary<string, object>>> GetPermissionReviewCasesList(PermissionReviewCasesEntity query);
        Task<List<ReviewRegConfDto>> GetReviewRegConfList(string batchNo);
        Task<QueryPeriodicPermissionReviewBaseDataDto> QueryPeriodicPermissionReviewBaseData(string nextReviewOrder, string applyNo);
        Task<List<ApplyRoleDetailDto>> GetApplyRoleDetailList(string applyNo, string datatype);
        Task<IsWaitingFlowDto?> CheckIsWaitingFlow(string applyNo, string nextrevieworder);
        Task<bool> SubmitOK(List<Submit30001FlowEntity> query);
        Task<bool> SubmitDecide(ReviewFlowCtrl requestDto, SubmitDecideEntity query);
    }
}
