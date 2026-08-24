using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1031;
using Med3Core.IAMNC.Business.Queries.IAMNC1031;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Business.Models.Dtos;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNC1031N01Repository
    {
        //Task<IEnumerable<RoleEntity>> GetRoles(string systemId);

        #region Function Management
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

        /// <summary>
        /// 取得已選程式功能清單（含功能詳細資料）
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="roleId">角色代碼</param>
        /// <returns>已選功能清單（包含 FUN_ID, FUN_NAME, TARGET_USER_MARK）</returns>
        Task<IEnumerable<FunctionEntity>> GetSelectedFunctions(string systemId, string roleId);
        #endregion

        #region Role Function Operations
        /// <summary>
        /// 更新角色程式功能對照
        /// </summary>
        /// <param name="query">角色功能對照查詢物件</param>
        /// <returns></returns>
        // 【停用】見 IAMNC1031N01Repository.UpdateRoleFunctions 的停用說明
        // Task<bool> UpdateRoleFunctions(RoleFunctionQuery query, string loginUserId);

        #endregion

        #region Import Functions
        /// <summary>
        /// 取得匯入初始資料
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <returns></returns>
        Task<IEnumerable<FunctionEntity>> GetAllFunctionsForImport(string systemId);

        /// <summary>
        /// 批次匯入角色功能對照
        /// </summary>
        /// <param name="importList">已解析的匯入資料清單</param>
        /// <param name="systemId">系統代碼</param>
        /// <param name="userId">操作使用者代碼</param>
        /// <returns></returns>
        Task<int> ImportRoleFunctions(List<ImportRowDto> importList, string systemId, string userId);
        #endregion

        #region 新-Import Functions(含按鈕權限)
        /// <summary>一次取回該角色所有需要資料控管功能的設定（取代逐支功能查詢）</summary>
        Task<RoleDataPermissionDto> GetRoleDataPermissions(
            string apId, string roleType, string ouId, string roleId);

        /// <summary>取該角色已授予的系統別，可排除某一支功能（用於「一個角色只能一種系統別」的檢查）</summary>
        Task<IEnumerable<string>> GetRoleGrantedSubSys(
            string apId, string roleType, string ouId, string roleId, string? excludeFunId);

        /// <summary>取得系統別清單（ICMCO_CODE 的 PXX/986 代碼組）</summary>
        // 【停用】見 IAMNC1031N01Repository.GetDataSubSystems 的停用說明
        // Task<IEnumerable<DataSubSystemDto>> GetDataSubSystems();

        #region IAMNC1031 匯入（IAMCO_* 資料模型）

        Task<IEnumerable<(string RoleType, string OuId, string RoleId)>> GetRolesForImport(string apId, string roleType);

        Task<IEnumerable<(string FunId, string MgrData, string DataSource)>> GetFunctionsForImport(string apId);

        Task<IEnumerable<(string FunId, string BtnId)>> GetFunctionButtonsForImport(string apId);

        Task<IEnumerable<(string RoleType, string OuId, string RoleId, string FunId)>> GetRoleFunctionsForImport(string apId);

        Task<IEnumerable<(string RoleType, string OuId, string RoleId, string FunId, string SubSys, string DataType)>>
            GetRoleFunctionDataForImport(string apId);

        /// <summary>解析功能的資料來源，回傳可選的 SUB_SYS|DATA_TYPE 組合；來源無法解析時回 null</summary>
        Task<HashSet<string>?> GetDataSourcePairsForImport(string dataSource);

        /// <summary>三個工作表整批寫入，同一交易，任一筆失敗即全部回滾</summary>
        Task<int> ImportRolePermissions(
            string apId, string roleType,
            List<RolePermissionImportRowDto> funRows,
            List<RolePermissionImportRowDto> btnRows,
            List<RolePermissionImportRowDto> dataRows,
            string loginUserId);

        #endregion

        Task<bool> UpdateFunctionDataPermissions(
            string apId, string roleType, string ouId, string roleId, string funId,
            List<DataPermissionKeyDto> selected, string loginUserId);

        Task<IEnumerable<RolePermissionOptionDto>> GetPermissionRoles(string apId, string? roleType);

        Task<IEnumerable<string>> GetFunctionsBusCode(string systemCode);
        Task<IEnumerable<FunctionEntityDto>> GetFunctionsByPermissions(GetFunctionsQuery query, string branchCode);
        Task<IEnumerable<FunctionsPermissionsDto>> GetSelectedFunctionsByPermissions(GetFunctionsQuery query);
        
        /// <summary>
        /// 根據已授權的功能ID清單，查詢這些功能在ICMCO_CODE中的所有按鈕權限定義
        /// </summary>
        /// <param name="authorizedFunctionIds">已授權的功能ID清單</param>
        /// <param name="systemCode">系統代碼</param>
        /// <returns>功能與按鈕權限定義清單</returns>
        Task<IEnumerable<FunctionEntityDto>> GetButtonPermissionsByFunctionIds(List<string> authorizedFunctionIds, string systemCode);
        
        Task<bool> UpdateRoleFunctionsButton(RoleFunctionByPermissionsQuery query, string LoginUserId);
        #endregion
    }
}
