using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1031;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.IAMNC1031;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain.Entity;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNC1031Service
    {
        Task<ApiResponseVM<IAMNC1031InitDataDto>> InitData(string systemId);
        Task<ApiResponseVM<IEnumerable<OptionDto>>> GetAvailableFunctions(AvailableFunctionsQuery query, LoginContext loginContext);
        Task<ApiResponseVM<IEnumerable<FunctionDto>>> GetSelectedFunctions(string systemId, string roleId);
        // 【停用】見 IAMNC1031N01Repository.UpdateRoleFunctions 的停用說明
        // Task<ApiResponseVM<bool>> UpdateRoleFunctions(RoleFunctionQuery query, LoginContext loginContext);
        Task<ApiResponseVM<IEnumerable<BaseFunctionDateDto>>> GetImportInitData(string systemId);
        Task<ApiResponseVM<ImportResultWithDataDto>> ImportRoleFunctions(ImportRoleFunctionQuery query, LoginContext loginContext);
        Task<ApiResponseVM<FunctionExclusiveResultDto>> ValidateFunctionExclusive(List<string> selectedFunctions);
        Task<ApiResponseVM<object>> GetFunctionsByPermissions(GetFunctionsQuery query, string branchCode);
        Task<ApiResponseVM<IEnumerable<FunctionsPermissionsDto>>> GetSelectedFunctionsByPermissions(GetFunctionsQuery query);
        Task<ApiResponseVM<bool>> UpdateRoleFunctionsByPermissions(RoleFunctionByPermissionsQuery query, LoginContext loginContext);
        Task<ApiResponseVM<IEnumerable<string>>> GetFunctionsBusCode(string systemCode);

        /// <summary>
        /// 查詢角色已授權功能的按鈕權限狀態（含勾選狀態）
        /// </summary>
        Task<ApiResponseVM<object>> GetRoleDataPermissions(DataPermissionQuery query);

        /// <summary>取得系統別清單（ICMCO_CODE 的 PXX/986 代碼組）</summary>
        // 【停用】見 IAMNC1031N01Repository.GetDataSubSystems 的停用說明
        // Task<ApiResponseVM<object>> GetDataSubSystems();

        /// <summary>匯入角色權限（按鈕功能／資料權限兩種格式，全有全無）</summary>
        Task<ApiResponseVM<RolePermissionImportResultDto>> ImportRolePermissions(
            ImportRoleFunctionQuery query, string loginUserId);

        Task<ApiResponseVM<object>> UpdateFunctionDataPermissions(DataPermissionQuery query, string loginUserId);

        Task<ApiResponseVM<object>> QueryRoleAuthorizedFunctionsWithButtonState(GetFunctionsQuery query, string loginBranchCode);
    }
}