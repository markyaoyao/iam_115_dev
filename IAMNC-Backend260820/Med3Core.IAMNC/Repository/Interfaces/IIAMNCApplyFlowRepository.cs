using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.ApplyFlowDtos;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Domain.Entity.ApplyFlow;
using Med3Core.IAMNC.Business.Models.ApplyFlowDtos;

    using Oracle.ManagedDataAccess.Client;
using static Med3Core.IAMNC.Infrastructure.Models.BatchProcessLogModels;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNCApplyFlowRepository
    {
        Task<string> GetApplNo(string formType, string applyType, string branchCode);
        Task<ApplyCurrentReviewFlowEntity?> GetCurrentReviewOrderFlow(string applyNo);

        Task<ApplyFlowCtrlDto?> GetApplyReviewFlowCtrl(string applyNo);
        Task<List<ApplyAppliedUsersEntity?>> GetApplyReviewUser(string applyNo);
        Task<ApplyDataDto?> GetApplicationData(string applyNo);
        Task<ReviewResult?> GetReviewResult(string applyNo);
        Task<IEnumerable<string>> GetReviewRoleUsers(string reviewOrder, string branchCode, string submitBranchCode, string roleId, string ouId);
        Task<IEnumerable<ApplyFlowCtrlDto>> GetExmProcLOG(string applyNo);
        Task<IEnumerable<ApplyPxxtCodeEntity?>> GetReviewOrderName();
        Task<ApplyExmUserInfoEntity?> GetThisFlowUserInformation(string userId, bool isSelfQuery);
        Task<IEnumerable<AppliedUsersEntity>> GetAppliedUsersByKey(string applyNo);
        Task<IEnumerable<AppliedRolesEntity>> GetAppliedRolesByKey(string applyNo);
        Task<ApplyApplicationDetailEntity?> GetApplicationDetailByKey(string applyNo);
        Task<IEnumerable<OrganizationEntity>> GetJointReviewListByKey(string applyNo);
        Task<int> InsertReviewFlowCrtl(OracleConnection connection, OracleTransaction transaction, ApplyFlowCtrlDto dto);
        Task<int> InsertReviewFlowRecord(OracleConnection connection, OracleTransaction transaction, ApplyFlowCtrlDto dto);
        Task InserReviewRgtMst(OracleConnection connection, OracleTransaction transaction, string applyNo, IFlowSource request);
        Task InsertReviewUser(OracleConnection connection, OracleTransaction transaction, string applyNo, IFlowSource request);
        Task InsertReviewUserList(OracleConnection connection, OracleTransaction transaction, string applyNo, ApprovalRequestDto request);
        Task InsertAppliedRoles(OracleConnection connection, OracleTransaction transaction, string applyNo, ApprovalRequestDto request);
        Task InsertRoleDetail(OracleConnection connection, OracleTransaction transaction, string applyNo, CustomRoleApprovalRequestDto request);
        Task InsertJointReviewList(OracleConnection connection, OracleTransaction transaction, string applyNo, string formType, string loginUserId, IEnumerable<ApplyExmUserInfoEntity> manegers);
        Task UpdateJointReview(OracleConnection connection, OracleTransaction transaction, JonintApplyListDto requestDto, string applyNo, string ReviewComment);
        Task InsertReviewFunctionDetail(OracleConnection connection, OracleTransaction transaction, string applyNo, CustomRoleApprovalRequestDto request);

        /// <summary>
        /// 2026-05-15 新增按鈕權限審批流程方法
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="applyNo"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        Task InsertReviewButtonDetail(OracleConnection connection, OracleTransaction transaction, string applyNo, CustomRoleApprovalRequestDto request);
        Task<int> UpdateReviewFlowCrtl(OracleConnection connection, OracleTransaction transaction, ApplyFlowCtrlDto dto);
        Task UpdateReviewRgtMst(OracleConnection connection, OracleTransaction transaction, string applyNo, string loginUserId, string decideMark);
        Task UpdateReviewUser(OracleConnection connection, OracleTransaction transaction, string applyNo, string loginUserId, string decideMark);
        //Task DeleteRelUserRole(OracleConnection connection, OracleTransaction transaction, string applyNo, string loginUserId, string decideMark, List<string> selectedRoleList);
        Task DeleteRelUserRole(OracleConnection connection, OracleTransaction transaction, string systemId, string branchCode, List<AppliedUsersEntity> appliedUsers, List<string> selectedRoleList);
        //Task InsertRelUserRole(OracleConnection connection, OracleTransaction transaction, string systemId, string branchCode, string loginUserId, List<string> selectedRoleList);
        Task InsertRelUserRole(OracleConnection connection, OracleTransaction transaction, string systemId, string branchCode, string SubmitterId, List<AppliedUsersEntity> appliedUsers, List<string> selectedRoleList);
        Task<int> DeleteApplicationByKey(string applyNo);
        Task<IEnumerable<ApplyExmUserInfoEntity>> GetJointReviewManagerData(List<string> ouIdList);
        Task<IEnumerable<ApplyExmUserInfoEntity>> GetJointReviewManagerBranchCode(List<ApplyExmUserInfoEntity> userList);
        Task<int> InsertUser(OracleConnection connection, OracleTransaction transaction, ApplyAppliedUsersEntity entity, string loginUserId);
        Task<int> UpdateUser(OracleConnection connection, OracleTransaction transaction, ApplyApplicationDetailEntity entity, string loginUserId);
        Task<ApplyApplicationDataForEmailDto?> GetReviewApplicationDataForEmail(string flowprocno);
        Task<List<ApplyLevelUserDto>?> GetExmLevelUserList(string reviewrole, string reviewlevel, string submitbranchcode, string applybranchcode, string submitouid);

        Task<ApplyApplicationDetailEntity?> GetApplicationDetailByJoint(string applyNo);
        Task<List<JonintApplyListDto>> GetJonintReviewList(string applyNo);
        Task<List<string>> GetApplyNoBtnId(string applyNo, string roleId, string funId);

        Task<bool> InsertBatchProcessLog(List<BatchProcessLog> request);
    }
}