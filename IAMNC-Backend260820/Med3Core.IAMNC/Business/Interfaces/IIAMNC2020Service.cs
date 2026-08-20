using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC2020;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.Common;
using Med3Core.IAMNC.Business.ViewModel;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNC2020Service
    {
        Task<ApiResponseVM<UserPermissionApply>> InitData(LoginContext loginContext);
        Task<ApiResponseVM<RadioBtnApplyTypeA>> RadioButtonActionTypeA(ButtonActionQuery query);
        Task<ApiResponseVM<RadioBtnApplyTypeD>> RadioButtonActionTypeD(ButtonActionQuery query);
        Task<ApiResponseVM<List<UserWithOrgIdDto>>> GetUsersOfSameUnitByUnit(UsersOfSameUnitQuery query);
        Task<ApiResponseVM<List<OptionDto>>> GetPhraseList(string applyType);
        Task<ApiResponseVM<List<AuthorizedRolesDto>>> GetAuthorizedRoles(string systemId, string branchCode, string userId);
        Task<ApiResponseVM<ApprovalSuccessResponse>> SummitRolePermissionReqest(ApprovalRequestDto query);
        Task<ApiResponseVM<List<ReviewStepDto>>> GetFullReviewFlowByKey(string applyNo);
        Task<ApiResponseVM<List<RoleFunMappingDto>>> GetRoleFunctionMapping(RoleFunMappingQuery query);
        Task<ApiResponseVM<List<FunctionPermissionDto>>> GetFunctionPermission(RoleFunMappingQuery query);
        Task<ApiResponseVM<object>> GetApplicationRecords(ApplicationRecordQuery query, LoginContext loginContext);
        Task<(bool CanDelete, string ErrorMsg)> CheckApplicationDeletable(string applyNo);
        Task<ApiResponseVM<int>> DeleteApplicationByKey(string applyNo);
        Task<ApiResponseVM<ApplicationRecordDetailDto>> GetApplicationDetail(string applyNo);
        Task<ApiResponseVM<List<OptionDto>>> GetSelectOuList(LoginContext loginContext, string ouId);
        Task<ApiResponseVM<AuthorizedRoleFunUserDto>> GetAuthorizedRoleFunUser(AuthorizedRoleFunQuery query);
    }
}