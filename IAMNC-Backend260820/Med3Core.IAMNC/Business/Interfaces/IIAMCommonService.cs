using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.Common;
using Med3Core.IAMNC.Business.Queries.IAMNC4030;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IEACC1101.Common;
using Med3Core.IEACC1101.Common.Business.Models;
using Med3Core.IEACC1101.Common.Business.Queries;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMCommonService
    {
        Task<UserPolicyEntity?> GetUserPolicList(string policyId);
        Task<bool> CheckFunctionPermission(string functionId, string loginUserId, string loginBranchCode, string? systemId = null);
        Task<bool> CheckApplyNo(string applyNo);
        Task<string?> CheckUserAndManager(string userId);
        Task<List<OptionDto>> GetSystemList();
        Task<bool> CheckSystemIdExists(string systemId);
        Task<List<OptionDto>> GetBranchCodeList();
        Task<List<OptionDto>> GetUserKindList();
        Task<List<OptionDto>> GetOrganizationTypeList(string? systemId = null);
        Task<List<OptionDto>> GetOrganizationList(string branchCode);
        Task<(bool CanDelete, string ErrorMsg)> CheckApplicationDeletable(string applyNo);
        Task<SystemEntity?> GetSystemDetail(string systemId);
        Task<List<string>> GetRoleKindList(string systemId);
        Task<List<RoleOptionDto>?> GetDefaultRoles(string systemId);
        Task<List<RoleDetailOptionDto>?> GetRoleDetail(string systemId, string roleKind, string roleId, string branchCode);
        Task<OptionDto> GetPhrase(string applyType);
        Task<List<OptionDto>?> GetPhraseList(string applyType);
        Task<IEnumerable<FunctionEntity?>> GetFunctionHierarchyData(string systemId, bool includeRoot = false);
        Task<bool> CheckFunctionExists(string systemId, string functionId);
        Task<bool> CheckRoleExists(string apId, string roleId, string ouId);
        Task<bool> CheckRoleFunctionExists(string systemId, string roleId, string functionId);
        Task<string?> CheckUserIdExist(string userId, string branchCode);
        Task<List<SelectedUserListEntity>> GetSelectedUserList(string applyNo);
        Task<ApiResponseVM<GetFileResponse>> GetFiles(FileDownloadQuery query);
        Task<ApiResponseVM<CreateFileResponse>> UploadFiles(CreateFileQuery query);
        Task<List<OptionDto>> GetSelectOuList(string branchCode, string ouId);
        Task<List<UserWithOrgIdDto>> GetUsersOfSameUnitByUnit(UsersOfSameUnitByQuery query);
        Task<List<OptionDto>> GetSystemCodeList();
        Task<List<OptionDto>> GetProcCodeList(string syscode);
        Task<List<OptionDto>> GetExmLevelDropdown();
        Task<List<OptionDto>> GetFormTypeDropdown();
        Task<ApiResponseVM<List<ReviewStepDto>>> GetFullReviewFlowByKey(string applyNo);
        Task<GetUserInfoEntity?> QueryUserInfo(string userId, string branchCode);
        Task<GetUserInfoEntity?> QueryUserInfoByUserId(string userId);
        Task<List<OptionDto>?> tempPxxtCode(string subSys, string dataType, string? code = null);
        Task<List<OptionDto>?> GetPxxtCode(string subSys, string dataType, string? code = null);
        Task<AuthorizedRoleFunUserDto> GetAuthorizedRoleFunUser(AuthorizedRoleFunQuery query);
        Task<UserWithOrgIdDto> GetUserInfo(string userId, string? branchCode = null, string? ouId = null);
        Task<ApiResponseVM<List<MgrInfoEntity>>> GetSupervisorList(string branchCode, string? ouId=null);

        Task<ApiResponseVM<List<RoleOptionDto>>> GetRoleListById(string userId, string branchCode);
        Task<List<RoleOptionDto>> GetRoleList(string systemId);
        Task<ApplySupervisorInfoEntity?> GetApplicantSupervisor(string userId);
        Task<ApiResponseVM<List<RouterInfoByChildrenDto>>> GetRouterInfo(LoginUserInfoQuery query);
        Task<ApiResponseVM<List<RouterInfoByChildrenDto>>> GetRoleFunctionInfo(LoginUserInfoQuery query);
        Task<List<OptionDto>> GetPrinterGroupList(string branchCode);
        Task<ApiResponseVM<IEnumerable<string>>> GetFunctionsBusCode(string systemCode);
        Task<ApiResponseVM<List<RoleFunBtnInfoDto>>> GetRoleInfoByRoleId(string roleId);

       
    }
}