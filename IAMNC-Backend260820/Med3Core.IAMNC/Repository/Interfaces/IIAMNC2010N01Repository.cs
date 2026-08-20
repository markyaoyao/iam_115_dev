using Med3Core.IAMNC.Business.Models.Dtos.IAMNC2010;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.IAMNC2010;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Domain.Entity.ReviewFlow;
using Oracle.ManagedDataAccess.Client;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNC2010N01Repository
    {
        Task<List<RoleEntity>> GetAuthorityRoleList(string systemId, string roleKind, string submitOuId);
        Task<List<RoleFunctionEntity>> GetCurrentRoleFunctionMapping(string systemId, string? roleKind, string roleId);
        Task<List<RoleEntity>> GetAuthorizedRoleList(string systemId, string branchCode, string userId);

        /// <summary>
        /// 取得首層目錄清單
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <returns></returns>
        Task<IEnumerable<FunctionEntity>> GetFirstFolders(string systemId);

        /// <summary>
        /// 根據父功能ID查詢子功能（使用 SQL 遞迴 CTE）
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="firstFolderId">父功能ID（起點功能代碼）</param>
        /// <returns>功能樹（包含起點及其所有子節點）</returns>
        Task<IEnumerable<FunctionEntity>> GetFunctionsByParent(string systemId, string firstFolderId);
        Task<PagedEntityResult<ApplicationListEntity>> GetCustomRoleApplication(ApplicationsQueryEntity entity);
        Task<CustomRoleAppFunEntity?> GetCustomRoleApplicationDetail(string applyNo);
        Task<IEnumerable<CustomFunctionEntity?>> GetCustomRoleApplicationFun(string applyNo);
        Task<bool> InsertCustomRolePermissionApplication(string applyNo, CustomRoleApprovalRequestDto request, ReviewFlowCtrl reviewFlow, IEnumerable<FlowUserInfoEntity>? managers);

        Task<IEnumerable<ButtonReviewDto>> GetButtonReviewInfo(ButtonReviewQuery query); //2026-05-13新增
        Task<bool> CreateButtonReviewInfo(ButtonReviewDto entity); //2026-05-13新增
        Task<bool> DeleteButtonReviewInfo(ButtonReviewDto query);//2026-05-13新增
        Task<bool> CheckButtonReviewExists(ButtonReviewDto query); //2026-05-14新增
    }
}