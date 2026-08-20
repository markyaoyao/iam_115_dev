using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos.IAMI1030;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1030;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.IAMNC1030;
using Med3Core.IAMNC.Domain.Entity;
using Oracle.ManagedDataAccess.Client;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNC1030N01Repository
    {
        Task<IEnumerable<BaseRoleDto>> GetRoleUsersMapping(RoleSearchQuery query, LoginContext loginContext);

        Task<PagedEntityResult<QyeryResult1030Dto>> QueryRoles(RoleSearchQuery query, LoginContext loginContext);
        Task<QyeryResult1030Dto> GetRoleById(string apId, string roleId, string ouId, string roleType);

        Task<bool> CheckRoleExists(string apId, string roleId, string ouId, string roleType);

        Task<int> CreateRole(IAMNC1030AddDto AddDto, LoginContext loginContext);

        Task<int> UpdateRole(IAMNC1030AddDto EditDto, IAMNC1030AddDto OldDto, LoginContext loginContext);


        Task<bool> InsertRole(OracleConnection connection, OracleTransaction transaction, IAMNC1030AddDto role, LoginContext loginContext);

        Task<bool> UpdateRole(OracleConnection connection, OracleTransaction transaction, IAMNC1030AddDto EditDto, LoginContext loginContext);

        Task<bool> DeleteRelatedRoleData(string apId, string roleId, string ouId, string roleType, LoginContext loginContext);

        /// <summary>
        /// 查詢角色功能對照數量
        /// SQL-007: 查詢角色功能對照數量
        /// </summary>
        //Task<int> GetRoleFunctionCount(string apId, string rolId);

        /// <summary>
        /// 查詢使用者角色對照數量
        /// </summary>
        Task<int> GetUserRoleCount(string apId, string rolId);

        /// <summary>
        /// 批次匯入角色
        /// SQL-017: 批次新增角色
        /// </summary>
        Task<bool> ImportRoles(List<ImportRoleRowDto> importList, ImportRoleQuery query, LoginContext loginContext);

        /// <summary>
        /// 批次新增角色
        /// </summary>
        Task<bool> InsertRoleList(OracleConnection connection, OracleTransaction transaction, List<IAMNC1030AddDto> role, LoginContext loginContext);

        /// <summary>
        /// 批次新增角色紀錄表
        /// </summary>
        Task<bool> InsertRoleLogList(OracleConnection connection, OracleTransaction transaction, List<IAMNC1030AddDto> AddDto, LoginContext loginContext, string Acton);
        
        //// <summary>
        ///// 查詢角色權屬設定
        ///// SQL-021: 查詢角色權屬設定
        ///// </summary>
        //Task<IEnumerable<RoleOwnerEntity>> GetRoleOwners(string systemId, string rolId);

        ///// <summary>
        ///// 新增權屬設定
        ///// SQL-025: 新增權屬設定
        ///// </summary>
        //Task<int> InsertRoleOwner(RoleOwnerEntity owner);

        ///// <summary>
        ///// 更新權屬設定
        ///// SQL-024: 更新權屬設定
        ///// </summary>
        //Task<int> UpdateRoleOwner(RoleOwnerEntity owner);

        /// <summary>
        /// 檢查角色代號是否存在 (用於匯入驗證)
        /// SQL-026: 檢查角色代號是否存在
        /// </summary>
        Task<bool> ValidateRoleExists(string systemId, string rolId);

        /// <summary>
        /// 檢查權屬單位是否存在 (用於匯入驗證)
        /// SQL-027: 檢查權屬單位是否存在
        /// </summary>
        Task<bool> ValidateUnitExists(string branchCode, string mgrOuId);
    }
}
