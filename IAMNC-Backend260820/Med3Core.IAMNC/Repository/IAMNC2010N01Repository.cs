using Dapper;
using Med3Core.IAMNC.Business.EF.Helper;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC2010;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.IAMNC1031;
using Med3Core.IAMNC.Business.Queries.IAMNC2010;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Domain.Entity.IAMNC2010;
using Med3Core.IAMNC.Domain.Entity.ReviewFlow;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using Oracle.ManagedDataAccess.Client;
using System.Diagnostics;
using System.Text;
using static Med3Core.IAMNC.Business.Models.Common.ErrorCodes;

namespace Med3Core.IAMNC.Repository
{
    /// <summary>
    /// IAMNC2010N01 使用者功能權利申請資料存取層
    /// </summary>
    /// <remarks>
    /// 此資料存取層負責處理使用者功能權利申請相關的資料庫操作，包含：
    /// 1. 權責角色清單查詢
    /// 2. 角色與功能權限對應關係查詢
    /// 3. 已授權角色查詢
    /// 4. 自訂角色權限申請單的CRUD操作
    /// 5. 申請單明細及功能權利資料查詢
    /// 所有資料庫操作皆透過 Oracle Tracing Helper 執行，並記錄 Activity 追蹤
    /// </remarks>
    public class IAMNC2010N01Repository : IIAMNC2010N01Repository
    {
        protected static readonly NLog.Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<IAMNC2020N01Repository> _logger;
        private readonly IOracleTracingHelper _oracleTraceHelper;
        private readonly IDictionaryToEntityHelper _entityHelper;
        private readonly ActivitySource OracleDBActivitySource = new ActivitySource("OrcaleDbService");
        private readonly IIAMNCFlowLibRepository _IAMNCFlowLibRepository;
        private readonly IDateExtentions _dateExtentions;
        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="IAMNCFlowLibRepository">IAMNC流程庫資料存取介面</param>
        /// <param name="logger">日誌記錄器介面</param>
        /// <param name="oracleTraceHelper">Oracle追蹤輔助介面</param>
        /// <param name="entityHelper">字典轉實體輔助介面</param>
        public IAMNC2010N01Repository(IIAMNCFlowLibRepository IAMNCFlowLibRepository, ILogger<IAMNC2020N01Repository> logger, IOracleTracingHelper oracleTraceHelper, IDictionaryToEntityHelper entityHelper, IDateExtentions dateExtentions)
        {
            _IAMNCFlowLibRepository = IAMNCFlowLibRepository;
            _logger = logger;
            _oracleTraceHelper = oracleTraceHelper;
            _entityHelper = entityHelper;
            _dateExtentions = dateExtentions;
        }

        /// <summary>
        /// 查詢讀取權責角色清單資料 (SQL100)
        /// </summary>
        /// <param name="systemId">系統代碼，用於篩選特定系統的角色</param>
        /// <param name="roleKind">角色類別，可為空時查詢所有類別</param>
        /// <param name="submitOuId">提交組織單位識別碼，用於篩選管理組織單位</param>
        /// <returns>角色實體清單</returns>
        /// <remarks>
        /// 從IAMNO_ROLE資料表查詢權責角色清單，依據以下條件篩選：
        /// 1. 系統代碼必須符合
        /// 2. 角色類別符合或查詢全部（使用DECODE）
        /// 3. 管理組織單位識別碼必須符合
        /// 結果依角色代碼排序
        /// </remarks>
        public async Task<List<RoleEntity>> GetAuthorityRoleList(string systemId, string roleKind, string submitOuId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetAuthorityRoleList");
            using (ScopeContext.PushProperty("GetAuthorityRoleList", "查詢讀取權責角色清單資料"))
            {
                try
                {
                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                            @"SELECT a.ROLE_KIND
                                   , a.ROLE_ID
                                   , a.ROLE_NAME 
                                FROM IAMNO_ROLE a
                                WHERE a.SYSTEM_CODE = :SystemId
                                  AND a.ROLE_KIND = DECODE(:roleKind,'',a.ROLE_KIND, :roleKind)
                                  AND a.MGR_OU_ID = :submitOuId                             
                             ORDER BY ROLE_ID",
                            new[] {
                                new OracleParameter("SystemId", systemId),
                                new OracleParameter("roleKind", roleKind),
                                new OracleParameter("submitOuId", submitOuId)},
                            _nLogger, "GetAuthorityRoleList");

                    var entityList = dictList
                                    .Select(dict => _entityHelper.Convert<RoleEntity>(dict))
                                    .ToList();

                    return entityList;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"GetAuthorityRoleList 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 查詢現行角色與功能權利對照檔資料 (SQL110)
        /// </summary>
        /// <param name="systemId">系統代碼，用於篩選特定系統的角色</param>
        /// <param name="roleKind">角色類別，可為空時查詢所有類別</param>
        /// <param name="roleId">角色識別碼</param>
        /// <returns>角色功能實體清單</returns>
        /// <remarks>
        /// 從IAMNO_ROLE、IAMNO_REL_ROLE_FUN及IAMNO_FUNCTION資料表聯查，取得：
        /// 1. 角色基本資料（代碼、名稱、類別、說明等）
        /// 2. 角色對應的功能權限清單
        /// 3. 功能的敏感標記（含子查詢判斷）
        /// 使用外部連接(+)以包含無功能權限的角色
        /// 結果依功能代碼排序
        /// </remarks>
        public async Task<List<RoleFunctionEntity>> GetCurrentRoleFunctionMapping(string systemId, string? roleKind, string roleId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetAuthorityRoleList");
            using (ScopeContext.PushProperty("GetAuthorityRoleList", "查詢讀取權責角色清單資料"))
            {
                try
                {
                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                        @"SELECT A.SYSTEM_CODE
                               , A.ROLE_KIND
                               , A.ROLE_ID
                               , A.ROLE_NAME
                               , A.ROLE_TYPE
                               , A.ROLE_DESC
                               , A.MGR_BRANCH_CODE
                               , NULL AS TXT_MARK
                               , C.FUN_ID
                               , C.FUN_NAME
                               , C.FUN_DESC
                               , C.MGR_OU_ID AS FUN_MGR_OU_ID,
                       CASE WHEN C.SENSITIVE_FUN_FLAG = 'Y'
                            THEN 'Y'
                            ELSE
                                ( SELECT 'Y' 
                                    FROM IAMNO_FUNCTION Y
                                   WHERE Y.FUN_CATEGORY = '1'
                                     AND UPPER(B.FUN_ID) LIKE '%'|| UPPER(Y.FUN_ID) ||'%'
                                     AND Y.SENSITIVE_FUN_FLAG = 'Y'
                                     AND ROWNUM = 1
                                ) END AS SENSITIVE_FUN_FLAG
                             FROM IAMNO_ROLE A 
                                , IAMNO_REL_ROLE_FUN B
                                , IAMNO_FUNCTION C
                            WHERE A.SYSTEM_CODE = :SystemId
                              AND A.ROLE_KIND = DECODE(:roleKind,'', A.ROLE_KIND, :roleKind) 
                              AND A.ROLE_ID = :roleId
                              AND A.ROLE_ID = B.ROLE_ID(+)
                              AND B.FUN_ID = C.FUN_ID(+)
                         ORDER BY FUN_ID",
                            new[] {
                                new OracleParameter("SystemId", systemId),
                                new OracleParameter("roleKind", roleKind),
                                new OracleParameter("roleId", roleId)},
                            _nLogger, "GetCurrentRoleFunctionMapping");

                    var entityList = dictList
                                    .Select(dict => _entityHelper.Convert<RoleFunctionEntity>(dict))
                                    .ToList();

                    return entityList;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"GetAuthorityRoleList 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }


        /// <summary>
        /// 讀取使用者已授權角色清單 (SQL120)
        /// </summary>
        /// <param name="systemId">系統代碼，用於篩選特定系統的角色</param>
        /// <param name="branchCode">分區別代碼</param>
        /// <param name="userId">使用者識別碼</param>
        /// <returns>已授權的角色實體清單</returns>
        /// <remarks>
        /// 從IAMNO_REL_USER_ROLE及IAMNO_ROLE資料表查詢使用者已授權的角色清單，包含：
        /// 1. 角色代碼及名稱
        /// 2. 敏感角色標記（透過子查詢判斷角色是否包含敏感功能）
        /// 使用外部連接(+)以確保資料完整性
        /// 結果會過濾掉角色類別為空的記錄
        /// </remarks>
        public async Task<List<RoleEntity>> GetAuthorizedRoleList(string systemId, string branchCode, string userId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetAuthorityRoleList");
            using (ScopeContext.PushProperty("GetAuthorityRoleList", "讀取已授權角色"))
            {
                try
                {
                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                            @"SELECT A.ROLE_ID 
                                   , B.ROLE_NAME,
                                    ( SELECT 'Y' 
                                        FROM IAMNO_REL_ROLE_FUN X
                                           , IAMNO_FUNCTION Y 
                                       WHERE X.ROLE_ID = A.ROLE_ID
                                         AND Y.FUN_CATEGORY= '1'
                                         AND UPPER(X.FUN_ID)  LIKE '%'|| UPPER(Y.FUN_ID) ||'%'
                                         AND Y.SENSITIVE_FUN_FLAG = 'Y'
                                         AND ROWNUM = 1
                                    ) AS SENSITIVE_ROLE_MARK
                                 FROM IAMNO_REL_USER_ROLE A
                                    , IAMNO_ROLE B
                                WHERE A.SYSTEM_CODE = :SystemId 
                                  AND A.BRANCH_CODE = :branchCode 
                                  AND A.USER_ID = :userId 
                                  AND A.SYSTEM_CODE = B.SYSTEM_CODE(+)
                                  ANDA.ROLE_ID = B.ROLE_ID(+)",
                            new[] {
                                new OracleParameter("SystemId", systemId),
                                new OracleParameter("branchCode", branchCode),
                                new OracleParameter("userId", userId)},
                            _nLogger, "GetAuthorizedRoleList");

                    var entityList = dictList
                        .Select(dict => _entityHelper.Convert<RoleEntity>(dict))
                        .Where(entity => !string.IsNullOrWhiteSpace(entity.ROLE_KIND))
                        .ToList();

                    return entityList;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"GetAuthorityRoleList 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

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
                       , FUN_DESC
                       , MGR_OU_ID
                       , MGR_OU_ID1
                       , MGR_OU_ID2
                       , MGR_OU_ID3
                       , MGR_OU_ID4
                       , MGR_OU_ID5
                       , MGR_OU_ID6
                  ) AS (
                       -- Anchor: 選取指定的第一層資料夾
                       SELECT FUN_ID
                            , FUN_NAME
                            , PARENT_FUN_ID
                            , TARGET_USER_MARK
                            , SORT_ORDER
                            , FUN_DESC
                            , MGR_OU_ID
                            , MGR_OU_ID1
                            , MGR_OU_ID2
                            , MGR_OU_ID3
                            , MGR_OU_ID4
                            , MGR_OU_ID5
                            , MGR_OU_ID6
                         FROM IAMNO_FUNCTION
                        WHERE SYSTEM_CODE = :systemId 
                          AND FUN_ID = :firstFolderId
                       
                       UNION ALL
                       
                       -- Recursive: 遞迴查詢所有子功能
                       SELECT f.FUN_ID
                            , f.FUN_NAME
                            , f.PARENT_FUN_ID
                            , f.TARGET_USER_MARK
                            , f.SORT_ORDER
                            , f.FUN_DESC
                            , f.MGR_OU_ID
                            , f.MGR_OU_ID1
                            , f.MGR_OU_ID2
                            , f.MGR_OU_ID3
                            , f.MGR_OU_ID4
                            , f.MGR_OU_ID5
                            , f.MGR_OU_ID6
                         FROM IAMNO_FUNCTION f
                   INNER JOIN FunctionTree ft
                           ON f.PARENT_FUN_ID = ft.FUN_ID
                        WHERE f.SYSTEM_CODE = :systemId
                          AND f.FUN_ID <> 'ROOT'
                  )
                  SELECT FUN_ID
                       , FUN_NAME
                       , PARENT_FUN_ID
                       , TARGET_USER_MARK
                       , SORT_ORDER
                       , FUN_DESC
                       , MGR_OU_ID
                       , MGR_OU_ID1
                       , MGR_OU_ID2
                       , MGR_OU_ID3
                       , MGR_OU_ID4
                       , MGR_OU_ID5
                       , MGR_OU_ID6
                    FROM FunctionTree
                ORDER BY SORT_ORDER, FUN_ID";

                    var param = new[]
                    {
                        new OracleParameter("systemId", systemId),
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
        /// 取得
        /// </summary>
        /// <param name="query"></param>
        /// <param name="branchCode"></param>
        /// <returns></returns>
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
        /// 取得自訂角色權限申請主檔清單 (SQL200)
        /// </summary>
        /// <param name="entity">查詢條件物件，包含分區代碼、申請日期區間、申請類型、申請單號、提交者等條件</param>
        /// <returns>自訂角色權限申請實體集合</returns>
        /// <remarks>
        /// 從IAMNO_REVIEW_FLOW_CTRL及IAMNO_REVIEW_RGT_MST資料表查詢申請單清單，包含：
        /// 1. 申請單號、申請日期、表單類型、申請類型
        /// 2. 提交者資訊（分區代碼、使用者代碼、組織單位）
        /// 3. 審核狀態、決定日期、決定標記
        /// 支援是否已審核的條件篩選，並提供分頁功能
        /// 結果依申請日期及申請單號排序
        /// </remarks>
        public async Task<PagedEntityResult<ApplicationListEntity>> GetCustomRoleApplication(ApplicationsQueryEntity entity)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetCustomRolePermissionApplication");
            using (ScopeContext.PushProperty("GetCustomRolePermissionApplication", "取得自訂角色權限申請主檔"))
            {
                try
                {
                    var sqlBuilder = new StringBuilder();
                    var parameters = new List<OracleParameter>();

                    sqlBuilder.AppendLine("SELECT M.FLOW_PROC_NO AS APPLY_NO");
                    sqlBuilder.AppendLine("     , GIAM_TO_CDATE(M.APPLY_DATE) AS APPLY_DATE");
                    sqlBuilder.AppendLine("     , M.FORM_TYPE");
                    sqlBuilder.AppendLine("     , M.APPLY_TYPE");
                    sqlBuilder.AppendLine("     , M.SUBMIT_BRANCH_CODE");
                    sqlBuilder.AppendLine("     , M.SUBMIT_USER_ID");
                    sqlBuilder.AppendLine("     , M.SUBMIT_OU_ID");
                    sqlBuilder.AppendLine("     , M.REVIEW_STATUS AS DECIDE_MARK");
                    sqlBuilder.AppendLine("     , M.NEXT_REVIEW_ORDER");
                    sqlBuilder.AppendLine("     , GIAM_TO_CDATE(U.DECIDE_DATE) AS DECIDE_DATE");
                    sqlBuilder.AppendLine("     , COUNT(*) OVER() AS TOTAL_COUNT");
                    sqlBuilder.AppendLine("  FROM IAMNO_REVIEW_FLOW_CTRL M");
                    sqlBuilder.AppendLine("     , IAMNO_REVIEW_RGT_MST U");
                    sqlBuilder.AppendLine(" WHERE M.FORM_TYPE = 'D'");
                    sqlBuilder.AppendLine("   AND M.BUS_CODE = 'IAM'");
                    // 分區代碼 (必填)
                    sqlBuilder.AppendLine("   AND M.SUBMIT_BRANCH_CODE = :branchCode");
                    parameters.Add(new OracleParameter("branchCode", entity.BranchCode));

                    sqlBuilder.AppendLine("   AND M.SUBMIT_USER_ID = :loginUserId");
                    parameters.Add(new OracleParameter("loginUserId", entity.UserId));

                    // 申請類型 (選填)
                    if (!string.IsNullOrEmpty(entity.ApplyType))
                    {
                        sqlBuilder.AppendLine("   AND M.APPLY_TYPE = :applyType");
                        parameters.Add(new OracleParameter("applyType", entity.ApplyType));
                    }

                    // 申請日期範圍
                    sqlBuilder.AppendLine("   AND M.APPLY_DATE >= TO_DATE(:applySDate,'yyyymmdd')");
                    sqlBuilder.AppendLine("   AND M.APPLY_DATE <= TO_DATE(:applyEDate,'yyyymmdd')");

                    parameters.Add(new OracleParameter("applySDate", entity.ApplySDate));
                    parameters.Add(new OracleParameter("applyEDate", entity.ApplyEDate));

                    // 申請單號 (選填,模糊查詢)
                    if (!string.IsNullOrEmpty(entity.ApplyNo))
                    {
                        sqlBuilder.AppendLine("   AND M.FLOW_PROC_NO LIKE :applyNo");
                        parameters.Add(new OracleParameter("applyNo", $"%{entity.ApplyNo}%"));
                    }

                    sqlBuilder.AppendLine("   AND M.FLOW_PROC_NO  = U.APPLY_NO");

                    // 只查未核定
                    if (!entity.IsApproved)
                    {
                        sqlBuilder.AppendLine("   AND U.DECIDE_DATE IS NULL");
                    }

                    sqlBuilder.AppendLine("ORDER BY M.APPLY_DATE, M.FLOW_PROC_NO");

                    // 計算 OFFSET 值 (避免在 SQL 中使用算術運算)
                    int offsetRows = (entity.PageIndex - 1) * entity.PageSize;

                    sqlBuilder.AppendLine("OFFSET :offsetRows ROWS");
                    sqlBuilder.AppendLine(" FETCH NEXT :pageSize ROWS ONLY");

                    parameters.Add(new OracleParameter("offsetRows", offsetRows));
                    parameters.Add(new OracleParameter("pageSize", entity.PageSize));


                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sqlBuilder.ToString(), parameters.ToArray(), _nLogger, "GetCustomRolePermissionApplication)");

                    int totalCount = 0;

                    if (dictList != null && dictList.Count > 0 && dictList[0].TryGetValue("TOTAL_COUNT", out var totalObj) && totalObj != null)
                    {
                        totalCount = Convert.ToInt32(totalObj);
                    }

                    var applications = dictList?
                        .Select(dict => _entityHelper.Convert<ApplicationListEntity>(dict))
                        .ToList() ?? new List<ApplicationListEntity>();

                    return new PagedEntityResult<ApplicationListEntity>
                    {
                        TotalCount = totalCount,
                        Entity = applications
                    };
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"GetCustomRolePermissionApplication 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 查詢自訂角色申請單的角色資料明細 (SQL310)
        /// </summary>
        /// <param name="applyNo">申請單號</param>
        /// <returns>自訂角色申請功能實體，若無資料則回傳null</returns>
        /// <remarks>
        /// 從IAMNO_REVIEW_ROLE_FUN資料表查詢申請單的角色資料明細，包含：
        /// 1. 申請單基本資訊（申請單號、表單類型、申請類型）
        /// 2. 系統代碼、權限類型、管理組織單位
        /// 3. 角色資訊（類別、代碼、名稱、說明）
        /// 4. 異動資訊（異動日期、異動人員）
        /// 僅查詢資料類型為'R'（角色）的記錄，並取第一筆資料
        /// </remarks>
        public async Task<CustomRoleAppFunEntity?> GetCustomRoleApplicationDetail(string applyNo)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetCustomRoleApplicationDetail");
            using (ScopeContext.PushProperty("GetCustomRoleApplicationDetail", "取得自訂角色權限申請主檔明細"))
            {

                var sqlBuilder = new StringBuilder();
                sqlBuilder.AppendLine("SELECT CTR.FLOW_PROC_NO AS APPLY_NO");
                sqlBuilder.AppendLine("     , CTR.FORM_TYPE");
                sqlBuilder.AppendLine("     , GIAM_TO_CDATE(CTR.APPLY_DATE) AS APPLY_DATE");
                sqlBuilder.AppendLine("     , CTR.JOINT_REVIEW_MARK");
                sqlBuilder.AppendLine("     , CTR.SUBMIT_BRANCH_CODE");
                sqlBuilder.AppendLine("     , CTR.SUBMIT_USER_ID");
                sqlBuilder.AppendLine("     , CTR.SUBMIT_OU_ID");
                sqlBuilder.AppendLine("     , CTR.REVIEW_STATUS AS DECIDE_MARK");
                sqlBuilder.AppendLine("     , GIAM_TO_CDATE(CTR.REVIEW_DATE) AS DECIDE_DATE");
                //  sqlBuilder.AppendLine("     , CTR.APPLY_BRANCH_CODE");
                //   sqlBuilder.AppendLine("     , CTR.APPLY_USER_ID");
                //   sqlBuilder.AppendLine("     , CTR.APPLY_OU_ID");
                sqlBuilder.AppendLine("     , CTR.APPLY_TYPE");
                sqlBuilder.AppendLine("     , CTR.APPLY_DESC");
                sqlBuilder.AppendLine("     , CTR.REVIEW_BRANCH_CODE");
                sqlBuilder.AppendLine("     , CTR.NEXT_REVIEW_ORDER");
                sqlBuilder.AppendLine("     , CTR.REVIEW_MGR_ID");
                sqlBuilder.AppendLine("     , U.SYSTEM_CODE");
                sqlBuilder.AppendLine("     , U.RIGHT_TYPE");
                sqlBuilder.AppendLine("     , U.MGR_OU_ID");
                sqlBuilder.AppendLine("     , U.RIGHT_KIND");
                sqlBuilder.AppendLine("     , U.RIGHT_ID");
                sqlBuilder.AppendLine("     , U.RIGHT_NAME");
                sqlBuilder.AppendLine("     , U.RIGHT_DESC");
                sqlBuilder.AppendLine("  FROM IAMNO_REVIEW_FLOW_CTRL CTR");
                sqlBuilder.AppendLine("     , IAMNO_REVIEW_ROLE_FUN U");
                sqlBuilder.AppendLine(" WHERE CTR.BUS_CODE     = 'IAM'");
                sqlBuilder.AppendLine("   AND CTR.FLOW_PROC_NO = :applyNo");
                sqlBuilder.AppendLine("   AND CTR.FLOW_PROC_NO = U.APPLY_NO");
                sqlBuilder.AppendLine("   AND U.Data_Type = 'R'");

                try
                {
                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                        sqlBuilder.ToString(),
                        new[] {
                            new OracleParameter("applyNo", applyNo)},
                        _nLogger, "GetCustomRoleApplicationDetail");

                    var result = dictList.Select(dict => _entityHelper.Convert<CustomRoleAppFunEntity>(dict)).FirstOrDefault();

                    return result;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"GetCustomRoleApplicationDetail 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 查詢自訂角色申請單的功能權限資料清單 (SQL320)
        /// </summary>
        /// <param name="applyNo">申請單號</param>
        /// <returns>自訂角色申請功能實體集合</returns>
        /// <remarks>
        /// 從IAMNO_REVIEW_ROLE_FUN及IAMNO_FUNCTION資料表查詢申請單的功能權限清單，包含：
        /// 1. 申請單基本資訊
        /// 2. 功能權限資訊（代碼、名稱、說明）
        /// 3. 敏感功能標記（含子查詢判斷是否為敏感功能）
        /// 4. 管理組織單位、異動標記等資訊
        /// 僅查詢資料類型為'F'（功能）的記錄
        /// 使用外部連接(+)以包含功能主檔不存在的資料
        /// </remarks>
        public async Task<IEnumerable<CustomFunctionEntity?>> GetCustomRoleApplicationFun(string applyNo)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetCustomRoleApplicationFunction");
            using (ScopeContext.PushProperty("GetCustomRoleApplicationFunction", "查詢(自訂)角色申請功能權利資料"))
            {
                var sqlBuilder = new StringBuilder();
                sqlBuilder.AppendLine("SELECT A.RIGHT_TYPE");
                sqlBuilder.AppendLine("     , A.MGR_OU_ID");
                sqlBuilder.AppendLine("     , A.DATA_TXT_MARK");
                sqlBuilder.AppendLine("     , CASE WHEN B.SENSITIVE_FUN_FLAG = 'Y' THEN 'Y'");
                sqlBuilder.AppendLine("            ELSE (SELECT 'Y'");
                sqlBuilder.AppendLine("                    FROM IAMNO_FUNCTION Y");
                sqlBuilder.AppendLine("                   WHERE Y.FUN_CATEGORY = '1'");
                sqlBuilder.AppendLine("                     AND UPPER(B.FUN_ID) LIKE '%' || UPPER(Y.FUN_ID) || '%'");
                sqlBuilder.AppendLine("                     AND Y.SENSITIVE_FUN_FLAG = 'Y'");
                sqlBuilder.AppendLine("                     AND ROWNUM = 1)");
                sqlBuilder.AppendLine("       END AS SENSITIVE_FUN_FLAG");
                sqlBuilder.AppendLine("     , A.RIGHT_KIND");
                sqlBuilder.AppendLine("     , A.RIGHT_ID");              
                sqlBuilder.AppendLine("     , A.RIGHT_NAME");                
                sqlBuilder.AppendLine("     , A.RIGHT_NAME");
                sqlBuilder.AppendLine("     , B.FUN_DESC");
                sqlBuilder.AppendLine("  FROM IAMNO_REVIEW_ROLE_FUN A");
                sqlBuilder.AppendLine("     , IAMNO_FUNCTION B");
                sqlBuilder.AppendLine(" WHERE A.APPLY_NO = :applyNo");
                sqlBuilder.AppendLine("   AND A.DATA_TYPE = 'F'");
                sqlBuilder.AppendLine("   AND A.RIGHT_ID = B.FUN_ID(+)");

                try
                {
                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                       sqlBuilder.ToString(),
                        new[] {
                            new OracleParameter("applyNo", applyNo)},
                        _nLogger, "GetCustomRoleApplicationFunction");


                    var result = dictList.Select(dict => _entityHelper.Convert<CustomFunctionEntity>(dict)).ToList();

                    // For each function, query button review info and populate BUTTON_ID
                    foreach (var fun in result)
                    {
                        try
                        {
                            if (fun == null) continue;

                            var buttonQuery = new ButtonReviewQuery
                            {
                                ApplyNo = applyNo,
                                FunctionId = fun.RIGHT_ID,
                                RoleId = fun.ROLE_ID ?? string.Empty,
                                SystemId = string.Empty
                            };

                            var buttons = await GetButtonReviewInfo(buttonQuery);

                            fun.BUTTON_ID = buttons?.Where(b => !string.IsNullOrEmpty(b.ButtonId)).Select(b => b.ButtonId!).ToList();
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning(ex, "GetCustomRoleApplicationFun: failed to load buttons for RIGHT_ID={RightId}, APPLY_NO={ApplyNo}", fun.RIGHT_ID, applyNo);
                        }
                    }

                    return result;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"GetCustomRoleApplicationFunction 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        

        /// <summary>
        /// 新增自訂角色權限申請單
        /// </summary>
        /// <param name="applyNo">申請單號</param>
        /// <param name="request">申請單資料傳輸物件</param>
        /// <param name="reviewFlow">審核流程控制物件</param>
        /// <param name="manegers">會簽主管資訊集合</param>
        /// <returns>執行成功回傳true，失敗則拋出例外</returns>
        /// <remarks>
        /// 透過交易機制執行以下新增作業：
        /// 1. 新增審核權限主檔資料 (SQLF110)
        /// 2. 新增審核使用者資料
        /// 3. 新增角色明細資料 (SQLF120)
        /// 4. 新增功能明細資料
        /// 5. 若需會簽，新增會簽清單資料 (SQLF130)
        /// 6. 寫入權限管理審查結果檔
        /// 7. 新增權限管理審查流程管控檔
        /// 所有操作在單一交易中執行，確保資料一致性
        /// </remarks>
        public async Task<bool> InsertCustomRolePermissionApplication(string applyNo, CustomRoleApprovalRequestDto request, ReviewFlowCtrl reviewFlow, IEnumerable<FlowUserInfoEntity>? manegers)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertCustomRolePermissionApplication");
            using (ScopeContext.PushProperty("InsertCustomRolePermissionApplication", "新增(自訂)角色權限申請單"))
            {
                try
                {
                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        // SQLF110
                        await _IAMNCFlowLibRepository.InserReviewRgtMst(conn, tran, applyNo, request);
                        //await _IAMNCFlowLibRepository.InsertReviewUser(conn, tran, applyNo, request);

                        // SQLF120
                        await _IAMNCFlowLibRepository.InsertRoleDetail(conn, tran, applyNo, request);
                        await _IAMNCFlowLibRepository.InsertReviewFunctionDetail(conn, tran, applyNo, request);
                        // 新增申請按鈕角色 2025-5-15
                        await _IAMNCFlowLibRepository.InsertReviewButtonDetail(conn, tran, applyNo, request);

                        if (request.JointReviewMark && manegers.Count() > 0)
                        {
                            // SQLF130
                            await _IAMNCFlowLibRepository.InsertJointReviewList(conn, tran, applyNo, request.FormType, request.SubmitterId, manegers);
                        }

                        /*寫入權限管理審查結果檔*/
                        await _IAMNCFlowLibRepository.InsertReviewFlowRecord(conn, tran, reviewFlow);
                        /*新增權限管理審查流程管控檔*/
                        await _IAMNCFlowLibRepository.InsertReviewFlowCrtl(conn, tran, reviewFlow);
                    });
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"InsertCustomRolePermissionApplication 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 根據已授權的功能ID清單，查詢這些功能在ICMCO_CODE中的所有按鈕權限定義
        /// </summary>
        /// <param name="ApplyNo" >申請單號</param>
        /// <param name="RoleId" >角色代號</param>
        /// <param name="FunctionId" >功能權利代號</param>
        /// <param name="ButtonId" >按鈕功能代號</param>      
        /// <returns>功能與按鈕權限定義清單</returns>
        public async Task<IEnumerable<ButtonReviewDto>> GetButtonReviewInfo(ButtonReviewQuery query)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetButtonReviewInfo");
            using (ScopeContext.PushProperty("GetButtonReviewInfo", "申請角色按鈕權限清單"))
            {
                try
                {
                    if (query == null || string.IsNullOrWhiteSpace(query.ApplyNo))
                    {
                        _logger.LogWarning("GetButtonReviewInfo: ApplyNo is required");
                        return Enumerable.Empty<ButtonReviewDto>();
                    }

                    _logger.LogDebug("GetButtonReviewByApplyNo: ApplyNo={ApplyNo}, RoleId={RoleId}, FunctionId={FunctionId}, ButtonId={ButtonId}",
                        query.ApplyNo, query.RoleId, query.FunctionId, query.ButtonId);

                    var sqlBuilder = new StringBuilder();
                    sqlBuilder.AppendLine("SELECT");
                    sqlBuilder.AppendLine("  APPLY_NO   AS ApplyNo,");
                    sqlBuilder.AppendLine("  ROLE_ID    AS RoleId,");
                    sqlBuilder.AppendLine("  FUN_ID     AS FunctionId,");
                    sqlBuilder.AppendLine("  BTN_ID     AS ButtonId,");
                    sqlBuilder.AppendLine("  TXT_DATE   AS TxtDate,");
                    sqlBuilder.AppendLine("  TXT_USER_ID AS TxtUserId");
                    sqlBuilder.AppendLine(" FROM IAMNO_REVIEW_FUN_BTN");
                    sqlBuilder.AppendLine(" WHERE APPLY_NO = :applyNo");
                    sqlBuilder.AppendLine("  AND ROLE_ID = NVL(:roleId, ROLE_ID)");
                    sqlBuilder.AppendLine("  AND BTN_ID  = NVL(:buttonId, BTN_ID)");
                    sqlBuilder.AppendLine("  AND FUN_ID  = NVL(:functionId, FUN_ID)");
                    sqlBuilder.AppendLine("ORDER BY FUN_ID, BTN_ID");

                    var parameters = new List<OracleParameter>
                    {
                        new OracleParameter("applyNo", query.ApplyNo),
                        new OracleParameter("roleId", (object?)query.RoleId ?? DBNull.Value),
                        new OracleParameter("buttonId", (object?)query.ButtonId ?? DBNull.Value),
                        new OracleParameter("functionId", (object?)query.FunctionId ?? DBNull.Value),
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sqlBuilder.ToString(), parameters.ToArray(), _nLogger, "GetButtonReviewInfo");

                    var result = dictList.Select(dict => _entityHelper.Convert<ButtonReviewDto>(dict)).ToList();

                    if (result != null && result.Count > 0)
                    {
                        for (int i = 0; i < result.Count; i++)
                        {
                            var item = result[i];
                            item.TxtDate = _dateExtentions.ConvertToROCDateString(result[i].TxtDate);
                        }
                    }


                    _logger.LogDebug("GetButtonReviewInfo: 查詢完成，返回 {Count} 筆資料", result.Count);

                    return result;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, "GetButtonReviewInfo 發生例外: ApplyNo={ApplyNo}, Error={Error}", query?.ApplyNo, ex.ToString());
                    throw;
                }
            }
        }

        /// <summary>
        /// 根據已授權的功能ID清單，查詢這些功能在ICMCO_CODE中的所有按鈕權限定義
        /// </summary>
        /// <param name="ApplyNo" >申請單號</param>
        /// <param name="RoleId" >角色代號</param>
        /// <param name="FunctionId" >功能權利代號</param>
        /// <param name="ButtonId" >按鈕功能代號</param>      
        /// <returns>功能與按鈕權限定義清單</returns>
        public async Task<bool> CheckButtonReviewExists(ButtonReviewDto query)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CheckButtonReviewExists");
            using (ScopeContext.PushProperty("CheckButtonReviewExists", "檢查申請角色按鈕權限是否存在"))
            {
                try
                {
                 
                    _logger.LogDebug("CheckButtonReviewExists: ApplyNo={ApplyNo}, RoleId={RoleId}, FunctionId={FunctionId}, ButtonId={ButtonId}",
                        query.ApplyNo, query.RoleId, query.FunctionId, query.ButtonId);

                    var sqlBuilder = new StringBuilder();
                    sqlBuilder.AppendLine("SELECT");
                    sqlBuilder.AppendLine("  APPLY_NO   AS ApplyNo,");
                    sqlBuilder.AppendLine("  SYSTEM_CODE    AS SystemId,");
                    sqlBuilder.AppendLine("  ROLE_ID    AS RoleId,");
                    sqlBuilder.AppendLine("  FUN_ID     AS FunctionId,");
                    sqlBuilder.AppendLine("  BTN_ID     AS ButtonId,");
                    sqlBuilder.AppendLine("  TXT_DATE   AS TxtDate,");
                    sqlBuilder.AppendLine("  TXT_USER_ID AS TxtUserId");
                    sqlBuilder.AppendLine(" FROM IAMNO_REVIEW_FUN_BTN");
                    sqlBuilder.AppendLine(" WHERE APPLY_NO = :applyNo");
                    sqlBuilder.AppendLine("  AND SYSTEM_CODE = :systemId");
                    sqlBuilder.AppendLine("  AND ROLE_ID = :roleId");
                    sqlBuilder.AppendLine("  AND BTN_ID  = :buttonId");
                    sqlBuilder.AppendLine("  AND FUN_ID  = :functionId");
                    sqlBuilder.AppendLine("ORDER BY FUN_ID, BTN_ID");

                    var parameters = new List<OracleParameter>
                    {
                        new OracleParameter("applyNo", query.ApplyNo),
                        new OracleParameter("systemId", query.SystemId),
                        new OracleParameter("roleId", (object?)query.RoleId ?? DBNull.Value),
                        new OracleParameter("buttonId", (object?)query.ButtonId ?? DBNull.Value),
                        new OracleParameter("functionId", (object?)query.FunctionId ?? DBNull.Value),
                    };
                    
                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sqlBuilder.ToString(), parameters.ToArray(), _nLogger, "CheckButtonReviewExists");

                    var result = dictList.Select(dict => _entityHelper.Convert<ButtonReviewDto>(dict)).ToList();

                    if (result != null && result.Count > 0)
                    {
                         return true;
                    }
                    else  {
                        return false;
                    }
 
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, "CheckButtonReviewExists 發生例外: ApplyNo={ApplyNo}, Error={Error}", query?.ApplyNo, ex.ToString());
                    throw;
                }
            }
        }


        /// <summary>
        /// 新增自訂角色申請單的功能按鈕權限資料
        /// </summary>
        /// <param name="ApplyNo" >申請單號</param>
        /// <param name="RoleId" >角色代號</param>
        /// <param name="FunctionId" >功能權利代號</param>
        /// <param name="ButtonId" >按鈕功能代號</param>      
        /// <returns>功能與按鈕權限定義清單</returns>
        public async Task<bool> CreateButtonReviewInfo(ButtonReviewDto entity)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CreateButtonReviewInfo");
            using (ScopeContext.PushProperty("CreateButtonReviewInfo", "新增角色功能按鈕權利"))
            {
                try
                {
                    if (entity.TxtDate != null) entity.TxtDate = _dateExtentions.ConvertROCToGregorianString(entity.TxtDate);

                    var sb = new StringBuilder();
                    sb.AppendLine("INSERT INTO IAMNO_REVIEW_FUN_BTN (");
                    sb.AppendLine("           APPLY_NO");
                    sb.AppendLine("          , SYSTEM_CODE");
                    sb.AppendLine("          , ROLE_ID");
                    sb.AppendLine("          , FUN_ID");
                    sb.AppendLine("          , BTN_ID");
                    sb.AppendLine("          , TXT_DATE");
                    sb.AppendLine("          , TXT_USER_ID");

                    sb.AppendLine(") VALUES (");
                    sb.AppendLine("            :applyNo");
                    sb.AppendLine("          , :systemId");
                    sb.AppendLine("          , :roleId");
                    sb.AppendLine("          , :funId");
                    sb.AppendLine("          , :btnId");
                    sb.AppendLine("          , :txtDate");
                    sb.AppendLine("          , :txtUserId)");

                    return await _oracleTraceHelper.ExecuteNonQueryAsync(
                        sb.ToString(),
                        new[] {
                            new OracleParameter("applyNo", entity.ApplyNo),
                            new OracleParameter("systemId", entity.SystemId),
                            new OracleParameter("roleId", entity.RoleId),
                            new OracleParameter("funId", entity.FunctionId),
                            new OracleParameter("btnId", entity.ButtonId),
                            new OracleParameter("txtDate", DateTime.Now),
                            new OracleParameter("txtUserId", entity.TxtUserId)

                        },
                        _nLogger, "CreateButtonReviewInfo"
                    );
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"CreateButtonReviewInfo 新增失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }
        /// <summary>
        /// 刪除自訂角色申請單的功能按鈕權限資料
        /// </summary>
        /// <param name="ApplyNo" >申請單號</param>
        /// <param name="RoleId" >角色代號</param>
        /// <param name="FunctionId" >功能權利代號</param>
        /// <param name="ButtonId" >按鈕功能代號</param>      
        /// <returns>功能與按鈕權限定義清單</returns>
        public async Task<bool> DeleteButtonReviewInfo( ButtonReviewDto query)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteButtonReviewInfo");
            using (ScopeContext.PushProperty("DeleteButtonReviewInfo", "刪除自訂角色申請單的功能按鈕權限"))
            {
          
                    try
                    {
                        
                        return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                        {
                            await DeleteButtonRole(conn, tran, query);
                       
                        });
                    }
                    catch (Exception ex)
                    {
                        activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                        _logger.LogError(ex, $"DeleteButtonReviewInfo 刪除失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                        throw;
                    }
                 
            }
        }
            /// <summary>
            /// 刪除自訂角色申請單的功能按鈕權限資料
            /// </summary>
            /// <param name="ApplyNo" >申請單號</param>
            /// <param name="RoleId" >角色代號</param>
            /// <param name="FunctionId" >功能權利代號</param>
            /// <param name="ButtonId" >按鈕功能代號</param>      
            /// <returns>功能與按鈕權限定義清單</returns>
        public async Task<bool> DeleteButtonRole(OracleConnection connection, OracleTransaction transaction, ButtonReviewDto query)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteButtonReviewInfo");
            using (ScopeContext.PushProperty("DeleteButtonReviewInfo", "刪除自訂角色申請單的功能按鈕權限"))
            {
                try
                {
                    var sql = @"
                        DELETE FROM IAMNO_REVIEW_FUN_BTN
                        WHERE APPLY_NO   = :applyNo
                        AND SYSTEM_CODE = :systemCode
                        AND ROLE_ID     = :roleId
                        AND FUN_ID      = :funId
                        AND BTN_ID      = :btnId";

                    var deleteParams = new Dictionary<string, object>
                    {
                        { "applyNo",    query.ApplyNo ?? (object)DBNull.Value },
                        { "systemCode", query.SystemId ?? (object)DBNull.Value },
                        { "roleId",     query.RoleId ?? (object)DBNull.Value },
                        { "funId",      query.FunctionId ?? (object)DBNull.Value },
                        { "btnId",      query.ButtonId ?? (object)DBNull.Value }
                    };


                    return await connection.ExecuteAsync(sql, deleteParams, transaction) > 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"DeleteButtonReviewInfo 刪除失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }
    }

}
