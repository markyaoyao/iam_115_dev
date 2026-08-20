using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMI1030;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1030;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.IAMNC1030;
using Med3Core.IAMNC.Business.ViewModel;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNC1030Service
    {
        /// <summary>
        /// 1030 初始化資料
        /// </summary>
        Task<ApiResponseVM<UserPermissionApply>> InitData(LoginContext loginContext);

        /// <summary>
        /// 1030 角色列表
        /// </summary>
        Task<ApiResponseVM<object>> QueryRoles(RoleSearchQuery request, LoginContext loginContext);

        /// <summary>
        /// 1030 單筆角色
        /// </summary>
        Task<ApiResponseVM<object>> GetRoleDetail(string apId, string roleId, string ouId, string roleType);

        /// <summary>
        /// 新增角色
        /// </summary>
        Task<ApiResponseVM<object>> InsertRole(IAMNC1030AddDto AddDto, LoginContext loginContext);

        /// <summary>
        /// 更正角色
        /// </summary>
        Task<ApiResponseVM<object>> UpdateRole(IAMNC1030AddDto EditDto, LoginContext loginContext);

        /// <summary>
        /// 刪除角色 (含關聯資料)
        /// </summary>
        Task<ApiResponseVM<object>> DeleteRole(IAMNC1030AddDto deleteDto, LoginContext loginContext);

        Task<ApiResponseVM<ImportRoleResultWithDataDto>> ImportRoles(ImportRoleQuery query, LoginContext loginContext);

        /// <summary>
        /// 批次匯入角色（統一 API，含驗證和匯入）
        /// </summary>
        //Task<ApiResponseVM<ImportRoleResultWithDataDto>> ImportRoles(ImportRoleQuery query, LoginContext loginContext);

        Task<ApiResponseVM<object>> GetRoleUsersMapping(RoleSearchQuery query, LoginContext loginContext);
        
        ///// <summary>
        ///// 初始化角色權屬設定資料
        ///// </summary>
        //Task<ApiResponseVM<RoleOwnerInitDataDto>> InitRoleOwnerData(string systemId, string roleId);

        ///// <summary>
        ///// 更正角色權屬設定
        ///// </summary>
        //Task<ApiResponseVM<bool>> UpdateRoleOwners(UpdateRoleOwnerRequest request);

        ///// <summary>
        ///// 批次匯入角色權屬
        ///// </summary>
        //Task<ApiResponseVM<ImportResultDto>> ImportRoleOwners(ImportRoleOwnersRequest request);

        /// <summary>
        /// 匯出角色範本 CSV
        /// </summary>
        Task<ExportFileDto> ExportRolesCsv();

        Task<ApiResponseVM<List<OptionDto>>> GetOrganization(string branchCode);
    }
}