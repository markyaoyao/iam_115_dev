using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Domain.Entity.ReviewFlow;
using Oracle.ManagedDataAccess.Client;
using Med3Core.IAMNC.Business.Models.ApplyFlowDtos;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNCFlowLibRepository
    {
        Task<string> GetApplNo(string formType, string applyType, string branchCode);
        Task<CurrentReviewFlowEntity?> GetCurrentReviewOrderFlow(string applyNo);
        Task<ReviewDataDto?> GetApplicationData(string applyNo);
        Task<ReviewResult?> GetReviewResult(string applyNo);
        Task<IEnumerable<string>> GetReviewRoleUsers(string reviewOrder, string branchCode, string submitBranchCode, string roleId, string ouId);
        Task<IEnumerable<ExmProLogEntity>> GetExmProcLOG(string applyNo);
        Task<IEnumerable<PxxtCodeEntity?>> GetReviewOrderName();
        Task<FlowUserInfoEntity?> GetThisFlowUserInformation(string userId, bool isSelfQuery);
        Task<IEnumerable<AppliedUsersEntity>> GetAppliedUsersByKey(string applyNo);
        Task<IEnumerable<AppliedRolesEntity>> GetAppliedRolesByKey(string applyNo);
        Task<ApplicationDetailEntity?> GetApplicationDetailByKey(string applyNo);
        Task<IEnumerable<OrganizationEntity>> GetJointReviewListByKey(string applyNo);
        Task<int> InsertReviewFlowCrtl(OracleConnection connection, OracleTransaction transaction, ReviewFlowCtrl dto);
        Task<int> InsertReviewFlowRecord(OracleConnection connection, OracleTransaction transaction, ReviewFlowCtrl dto);
        Task InserReviewRgtMst(OracleConnection connection, OracleTransaction transaction, string applyNo, IFlowSource request);
        Task InsertReviewUser(OracleConnection connection, OracleTransaction transaction, string applyNo, IFlowSource request);
        Task InsertReviewUserList(OracleConnection connection, OracleTransaction transaction, string applyNo, ApprovalRequestDto request);
        Task InsertAppliedRoles(OracleConnection connection, OracleTransaction transaction, string applyNo, ApprovalRequestDto request);
        Task InsertRoleDetail(OracleConnection connection, OracleTransaction transaction, string applyNo, CustomRoleApprovalRequestDto request);
        Task InsertJointReviewList(OracleConnection connection, OracleTransaction transaction, string applyNo, string formType, string loginUserId, IEnumerable<FlowUserInfoEntity> manegers);
        Task UpdateJointReview(OracleConnection connection, OracleTransaction transaction, JonintReviewListDto requestDto, string applyNo, string ReviewComment);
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
        Task<int> UpdateReviewFlowCrtl(OracleConnection connection, OracleTransaction transaction, ReviewFlowCtrl dto);
        Task UpdateReviewRgtMst(OracleConnection connection, OracleTransaction transaction, string applyNo, string loginUserId, string decideMark);
        Task UpdateReviewUser(OracleConnection connection, OracleTransaction transaction, string applyNo, string loginUserId, string decideMark);
        //Task DeleteRelUserRole(OracleConnection connection, OracleTransaction transaction, string applyNo, string loginUserId, string decideMark, List<string> selectedRoleList);
        Task DeleteRelUserRole(OracleConnection connection, OracleTransaction transaction, string systemId, string branchCode, List<AppliedUsersEntity> appliedUsers, List<string> selectedRoleList);
        //Task InsertRelUserRole(OracleConnection connection, OracleTransaction transaction, string systemId, string branchCode, string loginUserId, List<string> selectedRoleList);
        Task InsertRelUserRole(OracleConnection connection, OracleTransaction transaction, string systemId, string branchCode, string SubmitterId, List<AppliedUsersEntity> appliedUsers, List<string> selectedRoleList);
        Task<int> DeleteApplicationByKey(string applyNo);
        Task<IEnumerable<FlowUserInfoEntity>> GetJointReviewManagerData(List<string> ouIdList);
        Task<IEnumerable<FlowUserInfoEntity>> GetJointReviewManagerBranchCode(List<FlowUserInfoEntity> userList);
        Task<int> InsertUser(OracleConnection connection, OracleTransaction transaction, ApplicationDetailEntity entity, string loginUserId);
        Task<int> UpdateUser(OracleConnection connection, OracleTransaction transaction, ApplicationDetailEntity entity, string loginUserId);
        Task<ReviewApplicationDataForEmailDto?> GetReviewApplicationDataForEmail(string flowprocno);
        Task<List<ReviewLevelUserDto>?> GetExmLevelUserList(string reviewrole, string reviewlevel, string submitbranchcode, string applybranchcode, string submitouid);

        Task<ApplicationDetailByJointEntity?> GetApplicationDetailByJoint(string applyNo);
        Task<List<JonintReviewListDto>> GetJonintReviewList(string applyNo);
        Task<List<string>> GetApplyNoBtnId(string applyNo, string roleId, string funId);
    }
}