using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC2010;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC2020;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.IAMNC1031;
using Med3Core.IAMNC.Business.Queries.IAMNC2010;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain.Entity;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNC2010Service
    {
        Task<ApiResponseVM<IAMNC2010InitDataDto>> InitData(LoginContext loginContext);
        Task<ApiResponseVM<List<OptionDto>>> RoleKindGet(string systemId);
        Task<ApiResponseVM<RadioBtnApplyTypeU>> RadioButtonRemoveAction(string systemId, string applyType, string roleKind, string submitOuId);
        Task<ApiResponseVM<RadioBtnApplyTypeU>> RadioButtonAddAction(string systemId, string applyType);
        Task<ApiResponseVM<RoleFunMappingDetailDto>> GetCurrentRoleFunctionMapping(string systemId, string? roleKind, string roleId, LoginContext loginContext);
        Task<ApiResponseVM<object>> GetCustomRoleApplication(CustomRoleFunPermissionQuery query, LoginContext loginContext);
        Task<ApiResponseVM<(byte[] Content, string FileName)?>> DownloadCustomRoleApplication(CustomRoleFunPermissionQuery query, LoginContext loginContext);  //2026.5.29 add
        Task<ApiResponseVM<CustomRoleApplicationDetailDto>> GetCustomRoleApplicationDetail(string applyNo);
        Task<ApiResponseVM<(byte[] Content, string FileName)?>> DownloadCustomRoleApplicationDetail(string applyNo); //2026.5.29 add
        Task<ApiResponseVM<ApprovalSuccessResponse>> SummitCustomRolePermissionRequest(CustomRoleApprovalRequestDto dto);
        Task<ApiResponseVM<int>> DeleteCustomRolePermissionByKey(string applyNo);
        Task<ApiResponseVM<List<OptionDto>>> GetFirstFolders(string systemId);
        Task<ApiResponseVM<List<FunctionDto>>> GetFunctionsByParent(AvailableFunctionsQuery query, LoginContext loginContext);
        Task<ApiResponseVM<List<GetFunctionsByPermissionsDto>>> GetSelectedFunBtn(SelectedFunBtnQuery query);
        Task<CustomRoleApplicationDetailDto?> GetCustomRoleApplicationCore(string applyNo);

        Task<ApiResponseVM<IEnumerable<ButtonReviewDto>>> GetButtonReviewInfo(ButtonReviewQuery query); //2026.5.13 add
        Task<ApiResponseVM<bool>> CreateButtonReviewInfo(ButtonReviewDto query, LoginContext loginContext); //2026.5.14 add
        Task<ApiResponseVM<bool>> DeleteButtonReviewInfo(ButtonReviewDto query); //2026.5.14 add
    }
}