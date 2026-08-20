using Dapper;
using Med3Core.IAMNC.Business.EF.Helper;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1031;
using Med3Core.IAMNC.Business.Queries.IAMNC1031;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using Oracle.ManagedDataAccess.Client;
using System.Diagnostics;
using System.Text;

namespace Med3Core.IAMNC.Repository
{
    /// <summary>
    /// IAMNC1031N01 角色功能權限配發資料庫存取層
    /// </summary>
    /// <remarks>
    /// 此Repository負責處理角色功能權限配發相關的資料庫操作，包含：
    /// 1. 角色資料查詢
    /// 2. 功能權限查詢
    /// 3. 角色功能關聯的查詢、新增、刪除
    /// 4. 權限配發相關驗證
    /// </remarks>
    public class IAMNC1031N01Repository : IIAMNC1031N01Repository
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<IAMNC1031N01Repository> _logger;
        private readonly IOracleTracingHelper _oracleTraceHelper;
        private readonly IDictionaryToEntityHelper _entityHelper;
        private readonly ActivitySource OracleDBActivitySource = new ActivitySource("OrcaleDbService");

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="logger">日誌記錄器</param>
        /// <param name="oracleTraceHelper">Oracle追蹤輔助工具</param>
        /// <param name="entityHelper">字典轉實體輔助工具</param>
        public IAMNC1031N01Repository(
            ILogger<IAMNC1031N01Repository> logger,
            IOracleTracingHelper oracleTraceHelper,
            IDictionaryToEntityHelper entityHelper)
        {
            _logger = logger;
            _oracleTraceHelper = oracleTraceHelper;
            _entityHelper = entityHelper;
        }

        #region Function Management
        /// <summary>
        /// 取得首層目錄清單
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <returns></returns>
        public async Task<IEnumerable<FunctionEntity>> GetFirstFolders(string systemId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetFirstFolders");
            using (ScopeContext.PushProperty("GetFirstFolders", "取得首層目錄清單"))
            {
                try
                {
                    var sql = @" SELECT FUN_ID
                                      , FUN_NAME 
                                   FROM IAMNO_FUNCTION
                                  WHERE SYSTEM_CODE = :SystemId
                                    AND PARENT_FUN_ID = 'ROOT' ";

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                            sql, new[] { new OracleParameter("SystemId", systemId) }, _nLogger, "GetFirstFolders");

                    return dictList.Select(dict => _entityHelper.Convert<FunctionEntity>(dict)).ToList();
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"GetFirstFolders 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 根據父功能ID查詢子功能（包含遞迴子樹）
        /// 核心方法：使用 SQL CTE 遞迴查詢，直接在資料庫端取得完整功能樹
        /// 效能優化：只查詢需要的子樹，避免傳輸所有功能資料
        /// </summary>
        public async Task<IEnumerable<FunctionEntity>> GetFunctionsByParent(string systemId, string firstFolderId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetFunctionsByParent");
            using (ScopeContext.PushProperty("GetFunctionsByParent", "根據父功能ID查詢子功能（SQL CTE遞迴）"))
            {
                try
                {
                    var sql = @"WITH FunctionTree (
                                     FUN_ID
                                   , FUN_NAME
                                   , PARENT_FUN_ID
                                   , TARGET_USER_MARK
                                   , SORT_ORDER
                              ) AS ( SELECT FUN_ID
                                          , FUN_NAME
                                          , PARENT_FUN_ID
                                          , TARGET_USER_MARK
                                          , SORT_ORDER
                                       FROM IAMNO_FUNCTION
                                      WHERE SYSTEM_CODE = :SystemId 
                                        AND FUN_ID = :firstFolderId
                             
                                  UNION ALL
                             
                                     SELECT f.FUN_ID
                                          , f.FUN_NAME
                                          , f.PARENT_FUN_ID
                                          , f.TARGET_USER_MARK
                                          , f.SORT_ORDER
                                       FROM IAMNO_FUNCTION f
                                 INNER JOIN FunctionTree ft
                                         ON f.PARENT_FUN_ID = ft.FUN_ID
                                       WHERE f.SYSTEM_CODE = :SystemId
                                         AND f.FUN_ID <> 'ROOT'
                                     )
                                     SELECT FUN_ID
                                          , FUN_NAME
                                          , PARENT_FUN_ID
                                          , TARGET_USER_MARK
                                          , SORT_ORDER
                                       FROM FunctionTree
                                   ORDER BY SORT_ORDER
                                          , FUN_ID";

                    var param = new[]
                    {
                        new OracleParameter("SystemId", systemId),
                        new OracleParameter("firstFolderId", firstFolderId),
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                        sql, param, _nLogger, "GetFunctionsByParent");

                    var entityList = dictList.Select(dict => _entityHelper.Convert<FunctionEntity>(dict));

                    return entityList;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, "GetFunctionsByParent 發生例外: SystemId={SystemId}, Error={Error}", systemId, ex.ToString());
                    throw;
                }
            }
        }

        /// <summary>
        /// 取得已選程式功能清單
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="roleId">角色代碼</param>
        /// <returns></returns>
        public async Task<IEnumerable<FunctionEntity>> GetSelectedFunctions(string systemId, string roleId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetSelectedFunctions");
            using (ScopeContext.PushProperty("GetSelectedFunctions", "取得已選程式功能清單"))
            {
                try
                {
                    var sql = @"SELECT A.FUN_ID
                                     , B.FUN_NAME
                                     , B.SENSITIVE_FUN_FLAG
                                     , B.TARGET_USER_MARK
                                     , B.FUN_DESC
                                  FROM IAMNO_REL_ROLE_FUN A
                                     , IAMNO_FUNCTION B 
                                 WHERE A.SYSTEM_CODE = :systemId
                                   AND A.ROLE_ID = :roleId
                                   AND A.SYSTEM_CODE = B.SYSTEM_CODE(+)
                                   AND A.FUN_ID = B.FUN_ID(+)
                              ORDER BY FUN_ID ";

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                        sql, new[] { new OracleParameter("systemId", systemId),
                            new OracleParameter("roleId", roleId) },
                        _nLogger, "GetSelectedFunctions");


                    return dictList.Select(dict => _entityHelper.Convert<FunctionEntity>(dict)).ToList();
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"GetSelectedFunctions 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }
        #endregion

        #region 新-Function Management(含按鈕權限)

        public async Task<IEnumerable<string>> GetFunctionsBusCode(string systemCode)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetFunctionsBusCode");
            using (ScopeContext.PushProperty("GetFunctionsBusCode", "取得子系統代號"))
            {
                try
                {
                    var dict = await _oracleTraceHelper.ExecuteReaderAsync(
                    @"  SELECT 
                            distinct BUS_CODE 
                        FROM IAMNO_FUNCTION
                        WHERE SYSTEM_CODE = :systemcode
                        ORDER BY BUS_CODE ",

                    new[]
                    {
                        new OracleParameter("systemcode", systemCode),
                    });

                    return dict
                        .Select(d => d["BUS_CODE"]?.ToString())
                        .Where(x => !string.IsNullOrEmpty(x))
                        .Select(x => x!);

                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, "GetFunctionsBusCode 發生例外: SystemId={SystemId}, Error={Error}", systemCode, ex.ToString());
                    throw;
                }
            }
        }

        /// <summary>
        /// 程式功能(含按鈕權限)
        /// </summary>
        public async Task<IEnumerable<FunctionEntityDto>> GetFunctionsByPermissions(GetFunctionsQuery query, string branchCode)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetFunctionsByPermissions");
            using (ScopeContext.PushProperty("GetFunctionsByPermissions", "根據父功能ID查詢子功能（SQL CTE遞迴）"))
            {
                try
                {
                    _logger.LogDebug("GetFunctionsByPermissions 開始執行，SystemId={SystemId}, BusCode={BusCode}, BranchCode={BranchCode}",
                        query.SystemId, query.BusCode, branchCode);

                    var sqlBuilder = new StringBuilder();
                    sqlBuilder.AppendLine("SELECT");
                    sqlBuilder.AppendLine("    F.BUS_CODE AS BusCode,");
                    sqlBuilder.AppendLine("    F.FUN_ID AS FunId,");
                    sqlBuilder.AppendLine("    F.FUN_NAME AS FunName,");
                    sqlBuilder.AppendLine("    IC.CODE_CNAME AS PermissionsId,");
                    sqlBuilder.AppendLine("    IC.CODE_ENAME AS PermissionsName");
                    sqlBuilder.AppendLine("FROM IAMNO_FUNCTION F");
                    sqlBuilder.AppendLine("LEFT JOIN ICMCO_CODE IC");
                    sqlBuilder.AppendLine("    ON IC.SUB_SYS = 'IPM'");
                    sqlBuilder.AppendLine("    AND IC.DATA_TYPE = '990'");
                    sqlBuilder.AppendLine("    AND F.FUN_ID = IC.CODE");
                    sqlBuilder.AppendLine("WHERE F.SYSTEM_CODE = :systemId");
                    sqlBuilder.AppendLine("  AND F.PARENT_FUN_ID <> 'ROOT'");

                    // 根據 BusCode 篩選
                    if (!string.IsNullOrEmpty(query.BusCode))
                    {
                        sqlBuilder.AppendLine("  AND F.BUS_CODE = :busCode");
                    }

                    // 分區權限過濾
                    if (!string.IsNullOrEmpty(branchCode) && branchCode != "0")
                    {
                        sqlBuilder.AppendLine("  AND F.TARGET_USER_MARK <> 'H'");
                    }

                    sqlBuilder.AppendLine("ORDER BY F.PARENT_FUN_ID, F.FUN_ID");

                    // 建立參數集合
                    var parameters = new List<OracleParameter>
                    {
                        new OracleParameter("systemId", query.SystemId)
                    };

                    if (!string.IsNullOrEmpty(query.BusCode))
                    {
                        parameters.Add(new OracleParameter("busCode", query.BusCode));
                    }

                    _logger.LogDebug("執行 SQL：{Sql}", sqlBuilder.ToString());
                    _logger.LogDebug("參數：SystemId={SystemId}, BusCode={BusCode}", query.SystemId, query.BusCode ?? "null");

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                        sqlBuilder.ToString(), parameters.ToArray(), _nLogger, "GetFunctionsByPermissions");

                    var entityList = dictList.Select(dict => _entityHelper.Convert<FunctionEntityDto>(dict)).ToList();

                    _logger.LogInformation("GetFunctionsByPermissions 查詢完成，SystemId={SystemId}, BusCode={BusCode}, 查詢到 {Count} 筆資料",
                        query.SystemId, query.BusCode, entityList.Count);

                    return entityList;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, "GetFunctionsByPermissions 發生例外: SystemId={SystemId}, BusCode={BusCode}, Error={Error}",
                        query.SystemId, query.BusCode, ex.ToString());
                    throw;
                }
            }
        }

        /// <summary>
        /// 取得已選程式功能清單(含已選按鈕權限)
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="roleId">角色代碼</param>
        /// <returns></returns>
        public async Task<IEnumerable<FunctionsPermissionsDto>> GetSelectedFunctionsByPermissions(GetFunctionsQuery query)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetSelectedFunctions");
            using (ScopeContext.PushProperty("GetSelectedFunctions", "取得已選程式功能清單"))
            {
                try
                {
                    var sqlBuilder = new StringBuilder();
                    sqlBuilder.AppendLine("SELECT");
                    sqlBuilder.AppendLine("    B.BUS_CODE AS BusCode,");
                    sqlBuilder.AppendLine("    A.FUN_ID AS FunId,");
                    sqlBuilder.AppendLine("    C.BTN_ID AS BtnId,");
                    sqlBuilder.AppendLine("    B.FUN_NAME AS FunName,");
                    sqlBuilder.AppendLine("    B.FUN_DESC,");
                    sqlBuilder.AppendLine("    B.SENSITIVE_FUN_FLAG");
                    sqlBuilder.AppendLine("FROM IAMNO_REL_ROLE_FUN A");
                    sqlBuilder.AppendLine("LEFT JOIN IAMNO_FUNCTION B");
                    sqlBuilder.AppendLine("    ON A.SYSTEM_CODE = B.SYSTEM_CODE");
                    sqlBuilder.AppendLine("    AND A.FUN_ID = B.FUN_ID");
                    sqlBuilder.AppendLine("LEFT JOIN IAMNO_REL_FUN_BTN C");
                    sqlBuilder.AppendLine("    ON A.SYSTEM_CODE = C.SYSTEM_CODE");
                    sqlBuilder.AppendLine("    AND A.ROLE_ID = C.ROLE_ID");
                    sqlBuilder.AppendLine("    AND A.FUN_ID = C.FUN_ID");
                    sqlBuilder.AppendLine("WHERE A.SYSTEM_CODE = :systemId");
                    sqlBuilder.AppendLine("  AND A.ROLE_ID = :roleId");

                    if (!string.IsNullOrEmpty(query.BusCode))
                    {
                        sqlBuilder.AppendLine("  AND B.BUS_CODE = :busCode");
                    }

                    sqlBuilder.AppendLine("ORDER BY A.FUN_ID");

                    var parameters = new List<OracleParameter>
            {
                new OracleParameter("systemId", query.SystemId),
                new OracleParameter("roleId", query.RoleId)
            };

                    if (!string.IsNullOrEmpty(query.BusCode))
                    {
                        parameters.Add(new OracleParameter("busCode", query.BusCode));
                    }

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                        sqlBuilder.ToString(), parameters.ToArray(), _nLogger, "GetSelectedFunctions");

                    return dictList.Select(dict => _entityHelper.Convert<FunctionsPermissionsDto>(dict)).ToList();
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"GetSelectedFunctions 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 根據已授權的功能ID清單，查詢這些功能在ICMCO_CODE中的所有按鈕權限定義
        /// </summary>
        /// <param name="authorizedFunctionIds">已授權的功能ID清單</param>
        /// <param name="systemCode">系統代碼</param>
        /// <returns>功能與按鈕權限定義清單</returns>
        public async Task<IEnumerable<FunctionEntityDto>> GetButtonPermissionsByFunctionIds(List<string> authorizedFunctionIds, string systemCode)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetButtonPermissionsByFunctionIds");
            using (ScopeContext.PushProperty("GetButtonPermissionsByFunctionIds", "根據功能ID清單查詢按鈕權限定義"))
            {
                try
                {
                    if (authorizedFunctionIds == null || !authorizedFunctionIds.Any())
                    {
                        _logger.LogWarning("GetButtonPermissionsByFunctionIds: 傳入的功能ID清單為空");
                        return new List<FunctionEntityDto>();
                    }

                    _logger.LogDebug("GetButtonPermissionsByFunctionIds: SystemCode={SystemCode}, FunctionCount={Count}", 
                        systemCode, authorizedFunctionIds.Count);

                    // 使用 StringBuilder 建立 SQL

                    #region 經過ICMO_CODE 過濾的SQL（原本版本）
#if false

                    var sqlBuilder = new StringBuilder();
                                        
                    sqlBuilder.AppendLine("SELECT");
                    sqlBuilder.AppendLine("    F.BUS_CODE AS BusCode,");
                    sqlBuilder.AppendLine("    F.FUN_ID AS FunId,");
                    sqlBuilder.AppendLine("    F.FUN_NAME AS FunName,");
                    sqlBuilder.AppendLine("    IC.CODE_CNAME AS PermissionsId,");
                    sqlBuilder.AppendLine("    IC.CODE_ENAME AS PermissionsName");
                    sqlBuilder.AppendLine("FROM IAMNO_FUNCTION F");
                    sqlBuilder.AppendLine("LEFT JOIN ICMCO_CODE IC");
                    sqlBuilder.AppendLine("    ON IC.SUB_SYS = 'IPM'");
                    sqlBuilder.AppendLine("    AND IC.DATA_TYPE = '990'");
                    sqlBuilder.AppendLine("    AND F.FUN_ID = IC.CODE");
                    sqlBuilder.AppendLine("WHERE F.SYSTEM_CODE = :systemCode");
#endif
                    #endregion



                    /// 為了效能優化，改為直接查詢 IAMNO_FUNCTION，並在應用層過濾按鈕權限定義                    
                    // 使用 StringBuilder 建立 SQL
                   /*
                    var sqlBuilder = new StringBuilder();
                                        sqlBuilder.AppendLine("SELECT");
                                        sqlBuilder.AppendLine("    F.BUS_CODE AS BusCode,");
                                        sqlBuilder.AppendLine("    F.FUN_ID AS FunId,");
                                        sqlBuilder.AppendLine("    F.FUN_NAME AS FunName,");
                                        sqlBuilder.AppendLine("    NULL AS PermissionsId,");
                                        sqlBuilder.AppendLine("    NULL AS PermissionsName");
                                        sqlBuilder.AppendLine("FROM IAMNO_FUNCTION F");
                                        sqlBuilder.AppendLine("WHERE F.SYSTEM_CODE = :systemCode");
                    */
                   var sqlBuilder = new StringBuilder();
                    sqlBuilder.AppendLine("SELECT");
                    sqlBuilder.AppendLine("    F.BUS_CODE AS BusCode,");
                    sqlBuilder.AppendLine("    F.FUN_ID AS FunId,");
                    sqlBuilder.AppendLine("    F.FUN_NAME AS FunName,");
                    sqlBuilder.AppendLine("    F.CODE_CNAME AS PermissionsId,");
                    sqlBuilder.AppendLine("    F.CODE_ENAME AS PermissionsName");
                    sqlBuilder.AppendLine("FROM IAMNO_FUNCTION F");
                    sqlBuilder.AppendLine("WHERE F.SYSTEM_CODE = :systemCode");
                    sqlBuilder.AppendLine("  AND F.PARENT_FUN_ID <> 'ROOT'");

                    // 建立 IN 子句參數列表
                    var functionIdParameters = new List<string>();
                    for (int i = 0; i < authorizedFunctionIds.Count; i++)
                    {
                        functionIdParameters.Add($":functionId{i}");
                    }
                    sqlBuilder.AppendLine($"  AND F.FUN_ID IN ({string.Join(", ", functionIdParameters)})");
                    sqlBuilder.AppendLine("ORDER BY F.FUN_ID");

                    // 建立參數集合
                    var parameters = new List<OracleParameter>
                    {
                        new OracleParameter("systemCode", systemCode)
                    };

                    // 加入 IN 子句的功能ID參數
                    for (int i = 0; i < authorizedFunctionIds.Count; i++)
                    {
                        parameters.Add(new OracleParameter($"functionId{i}", authorizedFunctionIds[i]));
                    }

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                        sqlBuilder.ToString(), parameters.ToArray(), _nLogger, "GetButtonPermissionsByFunctionIds");

                    var entityList = dictList.Select(dict => _entityHelper.Convert<FunctionEntityDto>(dict)).ToList();

                    _logger.LogDebug("GetButtonPermissionsByFunctionIds: 查詢完成，返回 {Count} 筆資料", entityList.Count);

                    return entityList;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, "GetButtonPermissionsByFunctionIds 發生例外: SystemCode={SystemCode}, Error={Error}", 
                        systemCode, ex.ToString());
                    throw;
                }
            }
        }

        /// <summary>
        /// 根據已授權的功能ID清單，查詢這些功能在ICMCO_CODE中的所有按鈕權限定義
        /// </summary>
        /// <param name="authorizedFunctionIds">已授權的功能ID清單</param>
        /// <param name="systemCode">系統代碼</param>
        /// <returns>功能與按鈕權限定義清單</returns>
        public async Task<IEnumerable<FunctionEntityDto>> GetButtonPermissionsByFunctionIds_Original(List<string> authorizedFunctionIds, string systemCode)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetButtonPermissionsByFunctionIds");
            using (ScopeContext.PushProperty("GetButtonPermissionsByFunctionIds", "根據功能ID清單查詢按鈕權限定義"))
            {
                try
                {
                    if (authorizedFunctionIds == null || !authorizedFunctionIds.Any())
                    {
                        _logger.LogWarning("GetButtonPermissionsByFunctionIds: 傳入的功能ID清單為空");
                        return new List<FunctionEntityDto>();
                    }

                    _logger.LogDebug("GetButtonPermissionsByFunctionIds: SystemCode={SystemCode}, FunctionCount={Count}",
                        systemCode, authorizedFunctionIds.Count);

                    // 使用 StringBuilder 建立 SQL
                    var sqlBuilder = new StringBuilder();
                    sqlBuilder.AppendLine("SELECT");
                    sqlBuilder.AppendLine("    F.BUS_CODE AS BusCode,");
                    sqlBuilder.AppendLine("    F.FUN_ID AS FunId,");
                    sqlBuilder.AppendLine("    F.FUN_NAME AS FunName,");
                    sqlBuilder.AppendLine("    IC.CODE_CNAME AS PermissionsId,");
                    sqlBuilder.AppendLine("    IC.CODE_ENAME AS PermissionsName");
                    sqlBuilder.AppendLine("FROM IAMNO_FUNCTION F");
                    sqlBuilder.AppendLine("LEFT JOIN ICMCO_CODE IC");
                    sqlBuilder.AppendLine("    ON IC.SUB_SYS = 'IPM'");
                    sqlBuilder.AppendLine("    AND IC.DATA_TYPE = '990'");
                    sqlBuilder.AppendLine("    AND F.FUN_ID = IC.CODE");
                    sqlBuilder.AppendLine("WHERE F.SYSTEM_CODE = :systemCode");

                    // 建立 IN 子句參數列表
                    var functionIdParameters = new List<string>();
                    for (int i = 0; i < authorizedFunctionIds.Count; i++)
                    {
                        functionIdParameters.Add($":functionId{i}");
                    }
                    sqlBuilder.AppendLine($"  AND F.FUN_ID IN ({string.Join(", ", functionIdParameters)})");
                    sqlBuilder.AppendLine("ORDER BY F.FUN_ID");

                    // 建立參數集合
                    var parameters = new List<OracleParameter>
                    {
                        new OracleParameter("systemCode", systemCode)
                    };

                    // 加入 IN 子句的功能ID參數
                    for (int i = 0; i < authorizedFunctionIds.Count; i++)
                    {
                        parameters.Add(new OracleParameter($"functionId{i}", authorizedFunctionIds[i]));
                    }

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                        sqlBuilder.ToString(), parameters.ToArray(), _nLogger, "GetButtonPermissionsByFunctionIds");

                    var entityList = dictList.Select(dict => _entityHelper.Convert<FunctionEntityDto>(dict)).ToList();

                    _logger.LogDebug("GetButtonPermissionsByFunctionIds: 查詢完成，返回 {Count} 筆資料", entityList.Count);

                    return entityList;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, "GetButtonPermissionsByFunctionIds 發生例外: SystemCode={SystemCode}, Error={Error}",
                        systemCode, ex.ToString());
                    throw;
                }
            }
        }


        public async Task<bool> UpdateRoleFunctionsButton(RoleFunctionByPermissionsQuery query, string LoginUserId)
        {
            using var activity = OracleDBActivitySource.StartActivity("Repository-UpdateRoleFunctions");
            using (ScopeContext.PushProperty("UpdateRoleFunctions", "更新角色程式功能對照"))
            {
                try
                {
                    _logger.LogInformation("開始更新角色功能對照，SystemId={SystemId}, RoleId={RoleId}, 功能數={Count}",
                        query.SystemId, query.RoleId, query.SelectedFunctionByPermissions?.Count ?? 0);

                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        // 刪除現有功能
                        var deleteFunResult = await DeleteRoleFunctions(conn, tran, query.SystemId, query.RoleId);
                        var deleteBtnResult = await DeleteRoleFunctionsButton(conn, tran, query.SystemId, query.RoleId);

                        _logger.LogInformation("刪除現有功能，影響行數={RowCount}", deleteFunResult);
                        _logger.LogInformation("刪除現有功能按鈕，影響行數={RowCount}", deleteBtnResult);

                        // 新增選定功能（如果有的話）
                        if (query.SelectedFunctionByPermissions != null && query.SelectedFunctionByPermissions.Count > 0)
                        {
                            var insertCount = await InsertRoleFunctionsByPermissions(conn, tran, query.SystemId, query.RoleId,
                                query.SelectedFunctionByPermissions, LoginUserId);
                            _logger.LogInformation("新增選定功能，成功新增={Count}筆", insertCount);

                            var insertbtnCount = await InsertRoleFunctionsButtonByPermissions(conn, tran, query.SystemId, query.RoleId,
                                 query.SelectedFunctionByPermissions, LoginUserId);
                            _logger.LogInformation("新增選定功能權限，成功新增={Count}筆", insertbtnCount);
                        }
                        else
                        {
                            _logger.LogInformation("無選定功能，僅刪除現有功能");
                        }
                    });
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, "UpdateRoleFunctions error");
                    throw;
                }
            }
        }

        private async Task<int> DeleteRoleFunctionsButton(OracleConnection connection, OracleTransaction transaction,
            string systemId, string roleId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteRoleFunctions");
            using (ScopeContext.PushProperty("DeleteRoleFunctions", "刪除角色功能對照"))
            {
                try
                {
                    var sql = @"DELETE FROM IAMNO_REL_FUN_BTN
                                WHERE SYSTEM_CODE = :SystemId
                                    AND ROLE_ID = :roleId ";

                    var parameters = new
                    {
                        systemId = systemId,
                        roleId = roleId
                    };

                    var result = await connection.ExecuteAsync(sql, parameters, transaction);
                    return result;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, "DeleteRoleFunctions 刪除失敗 Message:{Message}, Inner:{Inner}",
                        ex.Message, ex.InnerException);
                    throw;
                }
            }
        }

        private async Task<int> InsertRoleFunctionsByPermissions(OracleConnection connection, OracleTransaction transaction,
            string systemId, string roleId, List<FunctionByPermissions> selectedFunctions, string loginUserId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertRoleFunctions");
            using (ScopeContext.PushProperty("InsertRoleFunctions", "新增角色功能對照"))
            {
                try
                {
                    var sql = @"INSERT INTO IAMNO_REL_ROLE_FUN
                                ( SYSTEM_CODE, ROLE_ID, FUN_ID, TXT_USER_ID, TXT_DATE )
                                VALUES
                                ( :SystemId, :roleId, :functionId, :loginUserId, SYSDATE )";

                    var insertCount = 0;
                    foreach (var selectedFunction in selectedFunctions)
                    {
                        // 解析格式："FUN_ID_TARGET_USER_MARK" 或 "FUN_ID"
                        // 只取 FUN_ID 部分（第一個底線之前的部分）
                        var functionId = selectedFunction.FunId.Split('_')[0];

                        var parameters = new
                        {
                            systemId = systemId,
                            roleId = roleId,
                            functionId = functionId,
                            loginUserId = loginUserId
                        };

                        await connection.ExecuteAsync(sql, parameters, transaction);
                        insertCount++;
                    }

                    return insertCount;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, "InsertRoleFunctions 新增失敗 Message:{Message}, Inner:{Inner}",
                        ex.Message, ex.InnerException);
                    throw;
                }
            }
        }


        private async Task<int> InsertRoleFunctionsButtonByPermissions(
            OracleConnection connection,
            OracleTransaction transaction,
            string systemId,
            string roleId,
            List<FunctionByPermissions> selectedFunctions,
            string loginUserId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertRoleFunctionsButtonByPermissions");
            using (ScopeContext.PushProperty("InsertRoleFunctionsButtonByPermissions", "新增功能權限按鈕"))
            {
                try
                {
                    var sql = @"
                        INSERT INTO IAMNO_REL_FUN_BTN
                            ( SYSTEM_CODE, ROLE_ID, FUN_ID, BTN_ID, TXT_USER_ID, TXT_DATE )
                        VALUES
                            ( :systemId, :roleId, :funId, :btnId, :loginUserId, SYSDATE )
                         ";


                    var insertCount = 0;
                    foreach (var selectedFunction in selectedFunctions)
                    {
                        // 解析格式："FUN_ID_TARGET_USER_MARK" 或 "FUN_ID"
                        // 只取 FUN_ID 部分（第一個底線之前的部分）
                        var functionId = selectedFunction.FunId.Split('_')[0];

                        foreach (var SelectedPermissions in selectedFunction.SelectedPermissions)
                        {
                            var parameters = new
                            {
                                systemId = systemId,
                                roleId = roleId,
                                funId = functionId,
                                btnId = SelectedPermissions,
                                loginUserId = loginUserId
                            };

                            await connection.ExecuteAsync(sql, parameters, transaction);
                            insertCount++;
                        }
                    }

                    return insertCount;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, "InsertRoleFunctionsButtonByPermissions 新增失敗 Message:{Message}, Inner:{Inner}",
                        ex.Message, ex.InnerException);
                    throw;
                }
            }
        }
#endregion

        #region Role Function Operations
        /// <summary>
        /// 更新角色程式功能對照
        /// </summary>
        /// <param name="query">角色功能對照查詢物件</param>
        /// <returns></returns>
        /// 對應 VB: objQIami.IamiRelRolFunIMPORT(SystemId, roleId, dt, sd)
        public async Task<bool> UpdateRoleFunctions(RoleFunctionQuery query, string LoginUserId)
        {
            using var activity = OracleDBActivitySource.StartActivity("Repository-UpdateRoleFunctions");
            using (ScopeContext.PushProperty("UpdateRoleFunctions", "更新角色程式功能對照"))
            {
                try
                {
                    _logger.LogInformation("開始更新角色功能對照，SystemId={SystemId}, RoleId={RoleId}, 功能數={Count}",
                        query.SystemId, query.RoleId, query.SelectedFunctions?.Count ?? 0);

                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        // 刪除現有功能
                        var deleteResult = await DeleteRoleFunctions(conn, tran, query.SystemId, query.RoleId);
                        _logger.LogInformation("刪除現有功能，影響行數={RowCount}", deleteResult);

                        // 新增選定功能（如果有的話）
                        if (query.SelectedFunctions != null && query.SelectedFunctions.Count > 0)
                        {
                            var insertCount = await InsertRoleFunctions(conn, tran, query.SystemId, query.RoleId,
                                query.SelectedFunctions, LoginUserId);
                            _logger.LogInformation("新增選定功能，成功新增={Count}筆", insertCount);
                        }
                        else
                        {
                            _logger.LogInformation("無選定功能，僅刪除現有功能");
                        }
                    });
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, "UpdateRoleFunctions error");
                    throw;
                }
            }
        }

        /// <summary>
        /// 刪除角色功能對照
        /// </summary>
        /// <param name="connection">連線物件</param>
        /// <param name="transaction">交易物件</param>
        /// <param name="systemId">系統代碼</param>
        /// <param name="roleId">角色代碼</param>
        /// <returns>影響行數</returns>
        private async Task<int> DeleteRoleFunctions(OracleConnection connection, OracleTransaction transaction,
            string systemId, string roleId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteRoleFunctions");
            using (ScopeContext.PushProperty("DeleteRoleFunctions", "刪除角色功能對照"))
            {
                try
                {
                    var sql = @"DELETE FROM IAMNO_REL_ROLE_FUN
                                 WHERE SYSTEM_CODE = :SystemId
                                   AND ROLE_ID = :roleId";

                    var parameters = new
                    {
                        systemId = systemId,
                        roleId = roleId
                    };

                    var result = await connection.ExecuteAsync(sql, parameters, transaction);
                    return result;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, "DeleteRoleFunctions 刪除失敗 Message:{Message}, Inner:{Inner}",
                        ex.Message, ex.InnerException);
                    throw;
                }
            }
        }

        /// <summary>
        /// 新增角色功能對照
        /// </summary>
        /// <param name="connection">連線物件</param>
        /// <param name="transaction">交易物件</param>
        /// <param name="systemId">系統代碼</param>
        /// <param name="roleId">角色代碼</param>
        /// <param name="selectedFunctions">已選功能清單（格式：FUN_ID_TARGET_USER_MARK）</param>
        /// <param name="loginUserId">操作使用者代碼</param>
        /// <returns>新增筆數</returns>
        private async Task<int> InsertRoleFunctions(OracleConnection connection, OracleTransaction transaction,
            string systemId, string roleId, List<string> selectedFunctions, string loginUserId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertRoleFunctions");
            using (ScopeContext.PushProperty("InsertRoleFunctions", "新增角色功能對照"))
            {
                try
                {
                    var sql = @"INSERT INTO IAMNO_REL_ROLE_FUN
                                ( SYSTEM_CODE, ROLE_ID, FUN_ID, TXT_USER_ID, TXT_DATE )
                                VALUES
                                ( :SystemId, :roleId, :functionId, :loginUserId, SYSDATE )";

                    var insertCount = 0;
                    foreach (var selectedFunction in selectedFunctions)
                    {
                        // 解析格式："FUN_ID_TARGET_USER_MARK" 或 "FUN_ID"
                        // 只取 FUN_ID 部分（第一個底線之前的部分）
                        var functionId = selectedFunction.Split('_')[0];

                        var parameters = new
                        {
                            systemId = systemId,
                            roleId = roleId,
                            functionId = functionId,
                            loginUserId = loginUserId
                        };

                        await connection.ExecuteAsync(sql, parameters, transaction);
                        insertCount++;
                    }

                    return insertCount;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, "InsertRoleFunctions 新增失敗 Message:{Message}, Inner:{Inner}",
                        ex.Message, ex.InnerException);
                    throw;
                }
            }
        }

        #endregion

        #region Import Functions
        /// <summary>
        /// 取得所有程式功能清單 (用於匯入驗證)
        /// 對應 VB: ViewState("FUN") = QueryALLFun(cboApListS02.SelectedValue)
        /// VB 邏輯:
        ///   recIGetCod.FUNID = row("FUN_ID")
        ///   recIGetCod.CODE_CNAME = row("FUN_NAME")
        ///   recIGetCod.CODE_ENAME = row("TARGET_USER_MARK") (若為空則設為 "ALL")
        ///   recIGetCod.CLIST = row("FUN_ID") + "-" + row("FUN_NAME")
        /// </summary>
        public async Task<IEnumerable<FunctionEntity>> GetAllFunctionsForImport(string systemId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetAllFunctionsForImport");
            using (ScopeContext.PushProperty("GetAllFunctionsForImport", "取得所有程式功能清單 (用於匯入驗證)"))
            {
                try
                {
                    // 對應 VB: QueryALLFun(ap_id)
                    // SQL: SELECT * FROM IAMI_FUNCTION WHERE AP_ID = :systemId ORDER BY FUN_ID
                    var sql = @" SELECT FUN_ID
                                      , FUN_NAME
                                      , TARGET_USER_MARK
                                   FROM IAMNO_FUNCTION
                                  WHERE SYSTEM_CODE = :SystemId
                               ORDER BY FUN_ID ";

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                            sql, new[] { new OracleParameter("SystemId", systemId) },
                            _nLogger, "GetAllFunctionsForImport");

                    return dictList.Select(dict => _entityHelper.Convert<FunctionEntity>(dict));
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, "GetAllFunctionsForImport 讀取失敗 Message:{Message}, Inner:{Inner}",
                        ex.ToString(), ex.InnerException);
                    throw;
                }
            }
        }

        /// <summary>
        /// 批次匯入角色功能對照
        /// </summary>
        /// <param name="importList">已解析的匯入資料清單</param>
        /// <param name="systemId">系統代碼</param>
        /// <param name="loginUserId">操作使用者代碼</param>
        /// <returns></returns>
        /// 對應 VB: objQIami.IamiRelRolFunIMPORT2(SystemId, dt, sd)

        public async Task<int> ImportRoleFunctions(List<ImportRowDto> importList, string systemId, string loginUserId)
        {
            using var activity = OracleDBActivitySource.StartActivity("Repository-ImportRoleFunctions");
            using (ScopeContext.PushProperty("ImportRoleFunctions", "批次匯入角色功能對照"))
            {
                try
                {
                    if (importList.Count == 0)
                    {
                        return 0;
                    }

                    _logger.LogInformation("開始批次匯入角色功能，SystemId={SystemId}, 總資料筆數={Count}, 操作人員={UserId}",
                        systemId, importList.Count, loginUserId);

                    int processedCount = 0;
                    var uniqueRoles = importList.Select(x => x.RoleId).Distinct().ToList();

                    await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        // 對每個角色執行匯入
                        foreach (var roleId in uniqueRoles)
                        {
                            var roleFunctions = importList.Where(x => x.RoleId == roleId).ToList();
                            // 1. 刪除該角色的舊資料
                            var deleteResult = await DeleteRoleFunctionsForImport(conn, tran, systemId, roleId, roleFunctions);

                            // 2. 批次插入新資料
                            var insertCount = await InsertRoleFunctionsForImport(
                                conn, tran, systemId, roleId, roleFunctions, loginUserId);

                            foreach (var func in roleFunctions)
                            {
                                var deleteFunctionsButtonResult = await DeleteFunctionsButtonsForImport(conn, tran, systemId, roleId, func.FunctionId);
                                if (!string.IsNullOrEmpty(func.buttonId))
                                {
                                    char separator = func.buttonId.Contains('|') ? '|' : ',';
                                    string[] btns = func.buttonId.Split(separator);
                                    var insertFunctionButtonsCount = await InsertFunctionButtonsForImport(conn, tran, systemId, roleId, func.FunctionId, btns, loginUserId);
                                }
                            }
                            processedCount += insertCount;
                            _logger.LogDebug("角色 {RoleId} 新增功能成功，新增筆數={Count}", roleId, insertCount);
                        }

                        _logger.LogInformation("批次匯入完成，共處理 {ProcessedCount} 筆資料", processedCount);
                    });

                    return processedCount;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, "ImportRoleFunctions 批次匯入失敗");
                    return -1;
                }
            }
        }

        /// <summary>
        /// 刪除角色功能對照（匯入專用）
        /// </summary>
        /// <param name="connection">連線物件</param>
        /// <param name="transaction">交易物件</param>
        /// <param name="systemId">系統代碼</param>
        /// <param name="roleId">角色代碼</param>
        /// <returns>影響行數</returns>
        private async Task<int> DeleteRoleFunctionsForImport(OracleConnection connection, OracleTransaction transaction,
            string systemId, string roleId, List<ImportRowDto> roleFunctions)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteRoleFunctionsForImport");
            using (ScopeContext.PushProperty("DeleteRoleFunctionsForImport", "刪除角色功能對照（匯入）"))
            {
                try
                {
                    var insertCount = 0;
                    var sql = @"DELETE FROM IAMNO_REL_ROLE_FUN
                                 WHERE SYSTEM_CODE = :SystemId
                                   AND ROLE_ID = :RoleId
                                   AND FUN_ID = :FunId";

                    foreach (var func in roleFunctions)
                    {
                        var parameters = new
                        {
                            SystemId = systemId,
                            RoleId = roleId,
                            FunId = func.FunctionId
                        };

                        await connection.ExecuteAsync(sql, parameters, transaction);
                        insertCount++;
                    }

                    return insertCount;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, "DeleteRoleFunctionsForImport 刪除失敗, SystemId={SystemId}, RoleId={RoleId}", systemId, roleId);
                    throw;
                }
            }
        }

        /// <summary>
        /// 批次新增角色功能對照（匯入專用）
        /// </summary>
        /// <param name="connection">連線物件</param>
        /// <param name="transaction">交易物件</param>
        /// <param name="systemId">系統代碼</param>
        /// <param name="roleId">角色代碼</param>
        /// <param name="roleFunctions">該角色的功能清單</param>
        /// <param name="loginUserId">操作使用者代碼</param>
        /// <returns>新增筆數</returns>
        private async Task<int> InsertRoleFunctionsForImport(OracleConnection connection, OracleTransaction transaction,
            string systemId, string roleId, List<ImportRowDto> roleFunctions, string loginUserId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertRoleFunctionsForImport");
            using (ScopeContext.PushProperty("InsertRoleFunctionsForImport", "批次新增角色功能對照（匯入）"))
            {
                try
                {
                    var sql = @"INSERT INTO IAMNO_REL_ROLE_FUN (
                                    SYSTEM_CODE, ROLE_ID, FUN_ID, 
                                    TXT_DATE, TXT_USER_ID
                                ) VALUES (
                                    :SystemId, :RoleId, :FunId,
                                    SYSDATE, :UserId
                                )";

                    var insertCount = 0;

                    foreach (var func in roleFunctions)
                    {
                        var parameters = new
                        {
                            SystemId = systemId,
                            RoleId = roleId,
                            FunId = func.FunctionId,
                            UserId = loginUserId
                        };

                        await connection.ExecuteAsync(sql, parameters, transaction);
                        insertCount++;
                    }

                    return insertCount;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, "InsertRoleFunctionsForImport 新增失敗, SystemId={SystemId}, RoleId={RoleId}", systemId, roleId);
                    throw;
                }
            }
        }

        /// <summary>
        /// 刪除功能按鈕權限對照（匯入專用）
        /// </summary>
        /// <param name="connection">連線物件</param>
        /// <param name="transaction">交易物件</param>
        /// <param name="systemId">系統代碼</param>
        /// <param name="roleId">角色代碼</param>
        /// <param name="funId">功能代碼</param>
        /// <returns>影響行數</returns>
        private async Task<int> DeleteFunctionsButtonsForImport(OracleConnection connection, OracleTransaction transaction,
            string systemId, string roleId, string funId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteFunctionsButtonForImport");
            using (ScopeContext.PushProperty("DeleteFunctionsButtonForImport", "刪除角色功能對照（匯入）"))
            {
                try
                {
                    var sql = @"DELETE FROM IAMNO_REL_FUN_BTN
                                 WHERE SYSTEM_CODE = :SystemId
                                   AND ROLE_ID = :RoleId
                                   AND FUN_ID = :FunId";

                    var parameters = new
                    {
                        SystemId = systemId,
                        RoleId = roleId,
                        FunId = funId
                    };

                    var result = await connection.ExecuteAsync(sql, parameters, transaction);
                    return result;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, "DeleteRoleFunctionsForImport 刪除失敗, SystemId={SystemId}, RoleId={RoleId}", systemId, roleId);
                    throw;
                }
            }
        }

        /// <summary>
        /// 批次新增角色功能按鈕權限對照（匯入專用）
        /// </summary>
        /// <param name="connection">連線物件</param>
        /// <param name="transaction">交易物件</param>
        /// <param name="systemId">系統代碼</param>
        /// <param name="roleId">角色代碼</param>
        /// <param name="FunctionId">該角色的功能</param>
        /// <param name="Button">該角色的功能按鈕權限</param>
        /// <param name="loginUserId">操作使用者代碼</param>
        /// <returns>新增筆數</returns>
        private async Task<int> InsertFunctionButtonsForImport(OracleConnection connection, OracleTransaction transaction,
            string systemId, string roleId, string FunctionId, string[] Button, string loginUserId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertRoleFunctionsForImport");
            using (ScopeContext.PushProperty("InsertRoleFunctionsForImport", "批次新增角色功能對照（匯入）"))
            {
                try
                {
                    var sql = @"INSERT INTO IAMNO_REL_FUN_BTN (
                                    SYSTEM_CODE, ROLE_ID, FUN_ID, BTN_ID,
                                    TXT_DATE, TXT_USER_ID
                                ) VALUES (
                                    :SystemId, :RoleId, :FunId, :BtnId,
                                    SYSDATE, :UserId
                                )";

                    var insertCount = 0;

                    foreach (var btn in Button)
                    {
                        var parameters = new
                        {
                            SystemId = systemId,
                            RoleId = roleId,
                            FunId = FunctionId,
                            BtnId = btn.Trim(),
                            UserId = loginUserId
                        };

                        await connection.ExecuteAsync(sql, parameters, transaction);
                        insertCount++;
                    }


                    return insertCount;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, "InsertRoleFunctionsForImport 新增失敗, SystemId={SystemId}, RoleId={RoleId}", systemId, roleId);
                    throw;
                }
            }
        }
        #endregion

    }
}