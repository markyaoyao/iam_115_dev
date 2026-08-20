using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.Common;
using Med3Core.IAMNC.Business.Queries.IAMNC1031;
using Med3Core.IAMNC.Business.Queries.IAMNC4030;
using Med3Core.IAMNC.Domain;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Domain.Entity.Common;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMCommonRepository
    {
        Task<UserPolicyEntity?> GetUserPolicList(string PolicyId);
        Task<string?> CheckUserIdExist(string userId, string branchCode);
        Task<GetUserInfoEntity?> QueryUserInfo(string userId, string branchCode);
        Task<GetUserInfoEntity?> QueryUserInfoByUserId(string userId);
        Task<bool> CheckUserFuncionPermission(string systemId, string functionId, string loginUserId, string loginBranchCode);
        Task<UserInfoEntity> GetUserInfo(string userId, string branchCode, string? ouId);
        Task<int> CheckApplyNo(string applyNo);
        Task<bool> CheckSystemIdExists(string systemId);
        Task<IEnumerable<AppEntity>> GetSystemList();
        Task<SystemEntity?> GetSystemDetail(string systemId);
        Task<IEnumerable<string>> GetRoleKinds(string systemId);
        Task<IEnumerable<RoleEntity>> GetRoles(string systemId, string? roleKind = null, string? roleId = null);

        Task<IEnumerable<RoleEntity>> GetRoleListById(string userId,string? branchCode);
        Task<IEnumerable<RoleEntity>> GetDefaultRoles(string systemId);
        Task<ApplicationLastReviewEntity?> GetApplicationLastReview(string applyNo);
        Task<IEnumerable<FunctionEntity>> GetFunctionHierarchyData(string systemId, bool includeRoot = false);
        Task<bool> CheckFunctionExists(string systemId, string functionId);
        Task<bool> CheckRoleExists(string apId, string roleId, string ouId);
        Task<bool> CheckRoleFunctionExists(string systemId, string roleId, string functionId);
        Task<bool> CheckIcmcoCodeFunctionExists(string subSys, string dataType, string code);
        Task<IEnumerable<OrganizationEntity>> GetOrganizationList(string branchCode);
        Task<List<SelectedUserListEntity>> GetSelectedUserList(string applyNo);
        Task<IEnumerable<UserInfoEntity>> GetUsersOfSameUnitByUnit(UsersOfSameUnitByQuery query);
        Task<List<OrganizationEntity>> GetSelectOuList(string branchCode, string ouId);
        Task<List<AuthorizedItemEntity>> QueryAuthorizedItems(AuthorizedRoleFunQuery query);
        Task<ApplySupervisorInfoEntity?> GetApplicantSupervisor(string userId);
        Task<List<PxxtCodeEntity>> tempPxxtCode(string p_SUB_SYS, string p_DATA_TYPE, string p_CODE = "");
        Task<List<FuntionInfoDto>> GetLoginUserFuntionInfo(LoginUserInfoQuery query, string funCategory);
        Task<List<ButtonPermissionInfoDto>> GetButtonPermissionInfo(LoginUserInfoQuery query, string funCategory);
        Task<List<ButtonPermissionInfoDto>> GetButtonPermissionInfoByRoleId(string roleId, string funCategory);
        Task<List<FuntionInfoDto>> GetFuntionInfoByRoleId(string roleId, string funCategory);

        Task<IEnumerable<string>> GetFunctionsBusCode(string systemCode);
        Task<IEnumerable<FunctionEntityDto>> GetFunctionsByPermissions(GetFunctionsQuery query, string branchCode);
        Task<IEnumerable<FunctionEntityDto>> GetButtonPermissionsByFunctionIds(List<string> authorizedFunctionIds, string systemCode);
        Task<IEnumerable<FunctionEntity>> GetSubFunction(string busCode);
        Task<List<MgrInfoEntity>> GetSupervisorList(string branchCode, string? ouId);

    }
}