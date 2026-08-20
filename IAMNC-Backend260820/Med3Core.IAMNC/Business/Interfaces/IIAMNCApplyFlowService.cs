using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.Models.ApplyFlowDtos;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Domain.Entity.ApplyFlow;
using Med3Core.IAMNC.Repository.ApplyFlow;
using static Med3Core.IAMNC.Business.EF.Service.ApplyFlow.IAMNCApplyFlowService;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNCApplyFlowService
    {
        Task<string> GetApplNo(string formType, string applyType, string branchCode);
        Task<ApplyFlowCtrlDto> BuildReviewFlowParameter(IApplyFlowSource dto, string applyNo);
        //Task<bool> InsertFlowControlData(IDbTransaction transaction, ReviewFlowCtrl reviewFlow);
        Task<int> SendReviewMail(string applyNo, ApplyFlowCtrlDto ctrl, string errorMsg = "");
        Task<T> GetCurrentFlowInfo<T>(string applyNo);
        Task<List<ApplyStepDto>> GetFullReviewFlowByKey(string applyNo);
        Task<ApplyFlowCtrlDto?> GetApplyReviewFlowCtrl(string applyNo);
        Task<List<ApplyAppliedUsersEntity?>> GetApplyReviewUser(string applyNo);
        Task<ApplyExmUserInfoEntity?> GetThisFlowUserInformation(string userId, bool isSelfQuery);
        Task<List<ApplyFlowCtrlDto>> GetExmProcLOG(string applyNo);
        Task<IEnumerable<AppliedUsersEntity>> GetAppliedUsersByKey(string applyNo);
        Task<IEnumerable<AppliedRolesEntity>> GetAppliedRolesByKey(string applyNo);
        Task<ApplyApplicationDetailEntity> GetApplicationDetailByKey(string applyNo);
        ReviewOrderStep GetNextReviewOrder(bool jointReviewMark, string thisReviewOrder, string thisReviewOrgLevelId, string nextReviewOrgLevelId);
        Task<IEnumerable<ApplyExmUserInfoEntity>> GetJointReviewManagerData(List<string> ouIdList);
        Task<List<OptionDto>> GetReviewOrderOptions();
        Task<List<OptionDto>> GetDecideMarkOptions();
        Task<ApplyApplicationDetailEntity> GetApplicationDetailByJoint(string applyNo);

        Task<List<JonintApplyListDto>> GetJonintReviewList(string applyNo);

        Task <ApplyFlowCtrlDto> GetProcessReviewOrder(ApplyFlowCtrlDto currentForm, UserAccountReviewDecisionQuery query);

        Task<WorkflowValidateResult> ValidateApplyWorkflowPath(string agentUserId, int maxDepth = 5);
    }
}