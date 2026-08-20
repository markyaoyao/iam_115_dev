using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Domain.Entity.ReviewFlow;
using static Med3Core.IAMNC.Business.EF.Service.ReviewFlow.IAMNCFlowLibService;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNCFlowLibService
    {
        Task<string> GetApplNo(string formType, string applyType, string branchCode);
        Task<ReviewFlowCtrl> BuildReviewFlowParameter(IFlowSource dto, string applyNo);
        //Task<bool> InsertFlowControlData(IDbTransaction transaction, ReviewFlowCtrl reviewFlow);
        Task<int> SendReviewMail(string applyNo, ReviewFlowCtrl ctrl, string errorMsg = "");
        Task<T> GetCurrentFlowInfo<T>(string applyNo);
        Task<List<ReviewStepDto>> GetFullReviewFlowByKey(string applyNo);
        Task<FlowUserInfoEntity?> GetThisFlowUserInformation(string userId, bool isSelfQuery);
        Task<List<ReviewStepDto>> GetExmProcLOG(string applyNo);
        Task<IEnumerable<AppliedUsersEntity>> GetAppliedUsersByKey(string applyNo);
        Task<IEnumerable<AppliedRolesEntity>> GetAppliedRolesByKey(string applyNo);
        Task<ApplicationDetailEntity> GetApplicationDetailByKey(string applyNo);
        ReviewOrderStep GetNextReviewOrder(bool jointReviewMark, string thisReviewOrder, string thisReviewOrgLevelId, string nextReviewOrgLevelId);
        Task<IEnumerable<FlowUserInfoEntity>> GetJointReviewManagerData(List<string> ouIdList);
        Task<List<OptionDto>> GetReviewOrderOptions();
        Task<List<OptionDto>> GetDecideMarkOptions();
        Task<ApplicationDetailByJointEntity> GetApplicationDetailByJoint(string applyNo);

        Task<List<JonintReviewListDto>> GetJonintReviewList(string applyNo);
    }
}