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
using Med3Core.IAMNC.Business.Models.Dtos;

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

        /// <summary>
        /// 資料來源白名單：來源資料表 -> 取 (SUB_SYS, DATA_TYPE, 名稱) 的固定查詢
        /// </summary>
        /// <remarks>
        /// IAMCO_FUN.DATA_SOURCE 存的是一段 SQL 字串（規格書範例：
        /// select SUB_SYS, DATA_TYPE, DATA_TYPE_NAME from ICMCO_CODETYPE），
        /// 但該欄位由 IAMNC1020 畫面自由輸入，若直接拿去執行等同開放 SQL injection。
        /// 因此這裡只從 DATA_SOURCE 認出「來源資料表名稱」，再對應到本檔寫死的查詢；
        /// 認不出來的一律回空清單，不執行任何來自資料庫的字串。
        ///
        /// 要支援新的來源，在這個字典加一筆即可，不需要改動其他程式。
        /// ICMCO_DLTEMPLATE_DEF（ICMNC0601 檔案下載範本定義）目前沒有欄位定義可依循，
        /// 待規格確認後再加入。
        /// </remarks>
        private static readonly Dictionary<string, string> DataSourceWhitelist =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ["ICMCO_CODETYPE"] =
                    @"SELECT SUB_SYS AS SubSys
                           , DATA_TYPE AS DataType
                           , DATA_TYPE_NAME AS DataTypeName
                        FROM ICMCO_CODETYPE
                       ORDER BY SUB_SYS, DATA_TYPE"
            };

        // 【停用】系統別清單（ICMCO_CODE 的 PXX/986 代碼組）。
        //
        // 資料權限設定原本以「系統別」當導覽軸，需要這份共用代碼當下拉選項。
        // 依匯入範本改為以「功能代號」導覽後（一個角色的系統別是固定的，
        // 用固定值當導覽沒有意義），畫面不再需要這份清單，系統別退成表格裡的一欄。
        //
        // 用註解而非刪除：日後若要讓系統別可在畫面上編輯，這條會再用到。
        // 系統別的合法值來源依規格書 IAMCO_FUN.DATA_SOURCE 的資料描述為
        //   系統別=ICMCO_CODE(PXX,986)
        // /// <summary>
        // /// 取得系統別清單。
        // /// </summary>
        // /// <remarks>
        // /// 依規格書 doc/IAMCO_FUN.xlsx 中 DATA_SOURCE 的資料描述：
        // ///   系統別=ICMCO_CODE(PXX,986)
        // ///   ICMNC0130=ICMCO_CODETYPE、ICMNC0601=ICMCO_DLTEMPLATE_DEF
        // /// 也就是系統別是一份與功能無關的共用代碼（ICMCO_CODE 的 PXX/986 這組），
        // /// 各功能自己的來源只負責資料類別。取碼寫法比照 IAMNC1050 等既有作業。
        // /// </remarks>
        // public async Task<IEnumerable<DataSubSystemDto>> GetDataSubSystems()
        // {
        //     using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetDataSubSystems");
        //     using (ScopeContext.PushProperty("GetDataSubSystems", "取得系統別清單"))
        //     {
        //         try
        //         {
        //             var sql = @"SELECT CODE, CODE_CNAME
        //                           FROM ICMCO_CODE
        //                          WHERE SUB_SYS = 'PXX'
        //                            AND DATA_TYPE = '986'
        //                          ORDER BY CODE";

        //             var rows = await _oracleTraceHelper.ExecuteReaderAsync(
        //                 sql, null, _nLogger, "GetDataSubSystems");

        //             return rows.Select(r => new DataSubSystemDto
        //             {
        //                 Code = r["CODE"]?.ToString() ?? string.Empty,
        //                 CodeName = r["CODE_CNAME"]?.ToString()
        //             }).ToList();
        //         }
        //         catch (Exception ex)
        //         {
        //             activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
        //             _logger.LogError(ex, "GetDataSubSystems 發生例外: {Error}", ex.ToString());
        //             throw;
        //         }
        //     }
        // }

        /// <summary>
        /// 取得某角色所有「需要資料控管」功能的資料權限設定。
        /// </summary>
        /// <remarks>
        /// 一次取回整個角色，而不是讓畫面逐支功能各問一次。
        /// 先前的作法是前端對每支已授權功能各打一次 API，選一個角色會產生
        /// 「已授權功能數 × 2」次請求（本機是 9 支功能、18 次），其中 7 支根本
        /// 不需要資料控管，問了也是白問。
        ///
        /// 這裡改成：
        ///   1. 用 IAMCO_ROLE_FUN JOIN IAMCO_FUN 直接篩出 MGR_DATA='Y' 的功能，
        ///      不需要控管的在 SQL 就排除掉
        ///   2. 該角色的既有資料權限一次撈完
        ///   3. 資料來源以來源字串為鍵做快取，多支功能共用同一個來源時只查一次
        ///
        /// 回傳每支功能的完整可選清單，不依系統別過濾——畫面的導覽軸是功能代號，
        /// 系統別是表格裡的一欄。
        /// </remarks>
        public async Task<RoleDataPermissionDto> GetRoleDataPermissions(
            string apId, string roleType, string ouId, string roleId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetRoleDataPermissions");
            using (ScopeContext.PushProperty("GetRoleDataPermissions", "取得角色資料權限"))
            {
                try
                {
                    var result = new RoleDataPermissionDto();

                    var roleParams = new[]
                    {
                        new OracleParameter("apId", apId),
                        new OracleParameter("roleType", roleType),
                        new OracleParameter("ouId", ouId),
                        new OracleParameter("roleId", roleId)
                    };

                    // 1. 該角色已授權、且需要資料控管的功能
                    var funSql = @"SELECT F.FUN_ID, F.FUN_NAME, F.RENAME_SYS, F.RENAME_DATA, F.DATA_SOURCE
                                     FROM IAMCO_ROLE_FUN RF
                                     JOIN IAMCO_FUN F
                                       ON F.AP_ID = RF.AP_ID
                                      AND F.FUN_ID = RF.FUN_ID
                                    WHERE RF.AP_ID = :apId
                                      AND RF.ROLE_TYPE = :roleType
                                      AND RF.OU_ID = :ouId
                                      AND RF.ROLE_ID = :roleId
                                      AND F.MGR_DATA = 'Y'
                                    ORDER BY F.FUN_ID";

                    var funRows = await _oracleTraceHelper.ExecuteReaderAsync(
                        funSql, roleParams, _nLogger, "GetRoleDataPermissions-Functions");

                    // 2. 該角色已授予的資料權限（所有功能一次撈完）
                    var selSql = @"SELECT FUN_ID, SUB_SYS, DATA_TYPE
                                     FROM IAMCO_ROLE_FUN_DATA
                                    WHERE AP_ID = :apId
                                      AND ROLE_TYPE = :roleType
                                      AND OU_ID = :ouId
                                      AND ROLE_ID = :roleId";

                    var selRows = await _oracleTraceHelper.ExecuteReaderAsync(
                        selSql,
                        new[]
                        {
                            new OracleParameter("apId", apId),
                            new OracleParameter("roleType", roleType),
                            new OracleParameter("ouId", ouId),
                            new OracleParameter("roleId", roleId)
                        },
                        _nLogger, "GetRoleDataPermissions-Granted");

                    var granted = selRows
                        .Select(r => $"{r["FUN_ID"]}|{r["SUB_SYS"]}|{r["DATA_TYPE"]}")
                        .ToHashSet(StringComparer.OrdinalIgnoreCase);

                    result.GrantedSubSys = selRows
                        .Select(r => r["SUB_SYS"]?.ToString() ?? string.Empty)
                        .Where(x => !string.IsNullOrEmpty(x))
                        .Distinct()
                        .ToList();

                    // 系統別不再當作導覽軸。匯入範本顯示：一個角色會有多支需要
                    // 資料控管的功能，但系統別是固定的（例：ICMNC0130S01 與
                    // ICMNC0601S01 都是 IAM）。用固定值當導覽沒有意義，
                    // 畫面改以功能代號切換，系統別退成表格裡的一欄。
                    // 這個欄位保留，讓畫面知道該角色目前的系統別是什麼。
                    result.EffectiveSubSys = result.GrantedSubSys.FirstOrDefault() ?? string.Empty;

                    // 3. 逐支功能組裝選項；同一個資料來源只查一次
                    var sourceCache = new Dictionary<string, List<DataPermissionOptionDto>?>(
                        StringComparer.OrdinalIgnoreCase);

                    foreach (var row in funRows)
                    {
                        var funId = row["FUN_ID"]?.ToString() ?? string.Empty;
                        var dataSource = row["DATA_SOURCE"]?.ToString() ?? string.Empty;

                        var dto = new FunctionDataPermissionDto
                        {
                            FunId = funId,
                            FunName = row["FUN_NAME"]?.ToString() ?? string.Empty,
                            RenameSys = string.IsNullOrWhiteSpace(row["RENAME_SYS"]?.ToString())
                                ? "系統別" : row["RENAME_SYS"]!.ToString()!,
                            RenameData = string.IsNullOrWhiteSpace(row["RENAME_DATA"]?.ToString())
                                ? "資料類別" : row["RENAME_DATA"]!.ToString()!,
                            IsDataManaged = true,   // SQL 已篩過 MGR_DATA='Y'
                            GrantedSubSys = result.GrantedSubSys
                        };

                        if (!sourceCache.TryGetValue(dataSource, out var allOptions))
                        {
                            allOptions = await LoadDataSourceOptions(dataSource, funId);
                            sourceCache[dataSource] = allOptions;
                        }

                        if (allOptions == null)
                        {
                            dto.DataSourceMessage = "此功能的資料來源尚未支援，請確認 IAMCO_FUN.DATA_SOURCE 設定";
                            result.Functions.Add(dto);
                            continue;
                        }

                        dto.DataSourceResolved = true;
                        dto.Options = allOptions
                            .Select(o => new DataPermissionOptionDto
                            {
                                SubSys = o.SubSys,
                                DataType = o.DataType,
                                DataTypeName = o.DataTypeName,
                                IsChecked = granted.Contains($"{funId}|{o.SubSys}|{o.DataType}")
                            })
                            .ToList();

                        result.Functions.Add(dto);
                    }

                    return result;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, "GetRoleDataPermissions 發生例外: {Error}", ex.ToString());
                    throw;
                }
            }
        }

        /// <summary>
        /// 依白名單解析資料來源並取回全部可選項目；來源認不出來時回 null。
        /// </summary>
        /// <remarks>
        /// DATA_SOURCE 由 IAMNC1020 畫面自由輸入，直接執行等同 SQL injection，
        /// 因此只從中認出來源資料表名稱、對應到本檔寫死的查詢。
        /// </remarks>
        private async Task<List<DataPermissionOptionDto>?> LoadDataSourceOptions(string dataSource, string funId)
        {
            var matched = DataSourceWhitelist.Keys
                .FirstOrDefault(t => (dataSource ?? string.Empty)
                    .IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0);

            if (matched == null)
            {
                // 畫面上不顯示這件事（使用者看到也處理不了），但一定要留紀錄：
                // 這是「功能標記了要控管、卻沒有可用來源」的狀態，日後補白名單時要查得到。
                _logger.LogWarning(
                    "GetRoleDataPermissions: DATA_SOURCE 不在白名單內，資料權限設定無法提供選項。"
                    + " FunId={FunId}, DataSource={DataSource}",
                    funId, dataSource);
                return null;
            }

            var rows = await _oracleTraceHelper.ExecuteReaderAsync(
                DataSourceWhitelist[matched], null, _nLogger, "GetRoleDataPermissions-Options");

            return rows.Select(r => new DataPermissionOptionDto
            {
                SubSys = r["SUBSYS"]?.ToString() ?? r["SUB_SYS"]?.ToString() ?? string.Empty,
                DataType = r["DATATYPE"]?.ToString() ?? r["DATA_TYPE"]?.ToString() ?? string.Empty,
                DataTypeName = r["DATATYPENAME"]?.ToString() ?? r["DATA_TYPE_NAME"]?.ToString()
            }).ToList();
        }

        /// <summary>
        /// 取該角色目前已授予的系統別，可排除某一支功能。
        /// </summary>
        /// <remarks>
        /// 用來檢查「一個角色只能對應一種系統別」。更新單一功能時，
        /// 該功能自己的既有資料會被整組取代，所以要排除掉，
        /// 只看其他功能把角色綁在哪個系統別上。
        /// </remarks>
        public async Task<IEnumerable<string>> GetRoleGrantedSubSys(
            string apId, string roleType, string ouId, string roleId, string? excludeFunId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetRoleGrantedSubSys");

            var sql = @"SELECT DISTINCT SUB_SYS
                          FROM IAMCO_ROLE_FUN_DATA
                         WHERE AP_ID = :apId
                           AND ROLE_TYPE = :roleType
                           AND OU_ID = :ouId
                           AND ROLE_ID = :roleId
                           AND (:excludeFunId IS NULL OR FUN_ID <> :excludeFunId)";

            var rows = await _oracleTraceHelper.ExecuteReaderAsync(
                sql,
                new[]
                {
                    new OracleParameter("apId", apId),
                    new OracleParameter("roleType", roleType),
                    new OracleParameter("ouId", ouId),
                    new OracleParameter("roleId", roleId),
                    new OracleParameter("excludeFunId", (object?)excludeFunId ?? DBNull.Value)
                },
                _nLogger, "GetRoleGrantedSubSys");

            return rows
                .Select(r => r["SUB_SYS"]?.ToString() ?? string.Empty)
                .Where(x => !string.IsNullOrEmpty(x))
                .ToList();
        }

        /// <summary>
        /// 更新某支功能的資料功能權限（先刪後增，與按鈕權限相同的全量覆蓋語意）
        /// </summary>
        public async Task<bool> UpdateFunctionDataPermissions(
            string apId, string roleType, string ouId, string roleId, string funId,
            List<DataPermissionKeyDto> selected, string loginUserId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateFunctionDataPermissions");
            using (ScopeContext.PushProperty("UpdateFunctionDataPermissions", "更新資料功能權限"))
            {
                try
                {
                    await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        // 刪除前先留痕（TXT_MARK='D'），刪完就 SELECT 不到了。
                        // 範圍限這支功能，因為這個方法本來就只處理單一功能。
                        await WriteRoleFunDataLog(conn, tran, apId, roleType, ouId, roleId, funId,
                            null, null, LogMarkDelete, loginUserId);

                        var delSql = @"DELETE FROM IAMCO_ROLE_FUN_DATA
                                        WHERE AP_ID = :apId
                                          AND ROLE_TYPE = :roleType
                                          AND OU_ID = :ouId
                                          AND ROLE_ID = :roleId
                                          AND FUN_ID = :funId";
                        await conn.ExecuteAsync(delSql,
                            new { apId, roleType, ouId, roleId, funId }, tran);

                        if (selected == null || selected.Count == 0)
                        {
                            // 全部取消授權也是一次異動，上面的 D 已經記下，這裡沒有 I 要記
                            return;
                        }

                        var insSql = @"INSERT INTO IAMCO_ROLE_FUN_DATA
                                        ( AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID, SUB_SYS, DATA_TYPE,
                                          CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER )
                                       VALUES
                                        ( :apId, :roleType, :ouId, :roleId, :funId, :subSys, :dataType,
                                          SYSDATE, :loginUserId, SYSDATE, :loginUserId )";

                        foreach (var item in selected)
                        {
                            await conn.ExecuteAsync(insSql, new
                            {
                                apId,
                                roleType,
                                ouId,
                                roleId,
                                funId,
                                subSys = item.SubSys,
                                dataType = item.DataType,
                                loginUserId
                            }, tran);
                        }

                        // 新增後留痕（TXT_MARK='I'）。前面已把這支功能的資料權限整組刪除，
                        // 此刻主表內就只有這次新增的內容，範圍剛好。
                        await WriteRoleFunDataLog(conn, tran, apId, roleType, ouId, roleId, funId,
                            null, null, LogMarkInsert, loginUserId);
                    });

                    return true;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"UpdateFunctionDataPermissions 更新失敗 Message:{ex}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 取得可設定權限的角色清單（IAMCO_ROLE）
        /// </summary>
        /// <remarks>
        /// 1031 的三張權限表都以 IAMCO_ROLE 的主鍵 AP_ID + ROLE_TYPE + OU_ID + ROLE_ID 為角色鍵，
        /// 因此角色清單必須取自 IAMCO_ROLE（1030S01 維護的同一張表），
        /// 而不是共用的 GetRoles（那支讀舊的 IAMNO_ROLE，只有兩段鍵、無法表達單位自訂角色）。
        /// 共用方法被 2010/2020/3010 等模組使用，不予更動。
        /// </remarks>
        public async Task<IEnumerable<RolePermissionOptionDto>> GetPermissionRoles(string apId, string? roleType)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetPermissionRoles");
            using (ScopeContext.PushProperty("GetPermissionRoles", "取得可設定權限的角色清單"))
            {
                try
                {
                    var sqlBuilder = new StringBuilder();
                    sqlBuilder.AppendLine("SELECT AP_ID       AS ApId");
                    sqlBuilder.AppendLine("     , ROLE_TYPE   AS RoleType");
                    sqlBuilder.AppendLine("     , OU_ID       AS OuId");
                    sqlBuilder.AppendLine("     , ROLE_ID     AS RoleId");
                    sqlBuilder.AppendLine("     , ROLE_NAME   AS RoleName");
                    sqlBuilder.AppendLine("     , ROLE_DESC   AS RoleDesc");
                    sqlBuilder.AppendLine("     , BRANCH_CODE AS BranchCode");
                    sqlBuilder.AppendLine("  FROM IAMCO_ROLE");
                    sqlBuilder.AppendLine(" WHERE AP_ID = :apId");

                    if (!string.IsNullOrEmpty(roleType))
                    {
                        sqlBuilder.AppendLine("   AND ROLE_TYPE = :roleType");
                    }

                    sqlBuilder.AppendLine(" ORDER BY ROLE_TYPE, OU_ID, ROLE_ID");

                    var parameters = new List<OracleParameter>
                    {
                        new OracleParameter("apId", apId)
                    };
                    if (!string.IsNullOrEmpty(roleType))
                    {
                        parameters.Add(new OracleParameter("roleType", roleType));
                    }

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                        sqlBuilder.ToString(), parameters.ToArray(), _nLogger, "GetPermissionRoles");

                    return dictList.Select(d => _entityHelper.Convert<RolePermissionOptionDto>(d)).ToList();
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"GetPermissionRoles 讀取失敗 Message:{ex}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        public async Task<IEnumerable<string>> GetFunctionsBusCode(string systemCode)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetFunctionsBusCode");
            using (ScopeContext.PushProperty("GetFunctionsBusCode", "取得子系統代號"))
            {
                try
                {
                    var dict = await _oracleTraceHelper.ExecuteReaderAsync(
                    @"  SELECT 
                            distinct SUB_SYS AS BUS_CODE 
                        FROM IAMCO_FUN
                        WHERE AP_ID = :systemcode
                          AND SUB_SYS IS NOT NULL
                        ORDER BY SUB_SYS ",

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

                    // 按鈕定義來自 IAMCO_FUN_BTN（1020「程式對應按鈕匯入」維護的正規關聯表）。
                    // 用 LISTAGG 併成 '|' 分隔字串，維持 Service 既有的 DTO 契約；
                    // 因為代號與名稱來自同一批列，兩邊筆數必然一致，
                    // 舊模型「CODE_CNAME 與 CODE_ENAME 筆數不一致就整筆略過」的失敗情境不再存在。
                    var sqlBuilder = new StringBuilder();
                    sqlBuilder.AppendLine("SELECT");
                    sqlBuilder.AppendLine("    F.SUB_SYS AS BusCode,");
                    sqlBuilder.AppendLine("    F.FUN_ID AS FunId,");
                    sqlBuilder.AppendLine("    F.FUN_NAME AS FunName,");
                    sqlBuilder.AppendLine("    (SELECT LISTAGG(B.BTN_ID, '|') WITHIN GROUP (ORDER BY B.SORT_ORDER, B.BTN_ID)");
                    sqlBuilder.AppendLine("       FROM IAMCO_FUN_BTN B");
                    sqlBuilder.AppendLine("      WHERE B.AP_ID = F.AP_ID AND B.FUN_ID = F.FUN_ID) AS PermissionsId,");
                    sqlBuilder.AppendLine("    (SELECT LISTAGG(B.BTN_NAME, '|') WITHIN GROUP (ORDER BY B.SORT_ORDER, B.BTN_ID)");
                    sqlBuilder.AppendLine("       FROM IAMCO_FUN_BTN B");
                    sqlBuilder.AppendLine("      WHERE B.AP_ID = F.AP_ID AND B.FUN_ID = F.FUN_ID) AS PermissionsName");
                    sqlBuilder.AppendLine("FROM IAMCO_FUN F");
                    sqlBuilder.AppendLine("WHERE F.AP_ID = :apId");
                    sqlBuilder.AppendLine("  AND F.PARENT_FUN_ID <> 'ROOT'");

                    // 根據子系統代號篩選
                    if (!string.IsNullOrEmpty(query.BusCode))
                    {
                        sqlBuilder.AppendLine("  AND F.SUB_SYS = :busCode");
                    }

                    // 分區權限過濾：IAMCO_FUN 以 USED_BY 標示使用對象
                    //   空值=全署同仁、H=署本部同仁、B=分區業務組同仁（見 doc/IAMCO_FUN.xlsx）
                    // 用 NVL 包住，否則 USED_BY 為 NULL 時條件結果是 NULL、整列會被靜默濾掉
                    if (!string.IsNullOrEmpty(branchCode) && branchCode != "0")
                    {
                        sqlBuilder.AppendLine("  AND NVL(F.USED_BY, ' ') <> 'H'");
                    }

                    sqlBuilder.AppendLine("ORDER BY F.PARENT_FUN_ID, F.FUN_ID");

                    // 建立參數集合
                    var parameters = new List<OracleParameter>
                    {
                        new OracleParameter("apId", query.SystemId)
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
                    // 角色的識別鍵是 IAMCO_ROLE 的主鍵 AP_ID + ROLE_TYPE + OU_ID + ROLE_ID，
                    // 三張權限表（IAMCO_ROLE_FUN / _BTN / _DATA）的主鍵前四欄都是它，
                    // 四欄缺一就會跨到別的組室的同名角色。
                    var sqlBuilder = new StringBuilder();
                    sqlBuilder.AppendLine("SELECT");
                    sqlBuilder.AppendLine("    B.SUB_SYS AS BusCode,");
                    sqlBuilder.AppendLine("    A.FUN_ID AS FunId,");
                    sqlBuilder.AppendLine("    C.BTN_ID AS BtnId,");
                    sqlBuilder.AppendLine("    B.FUN_NAME AS FunName,");
                    sqlBuilder.AppendLine("    B.FUN_DESC");
                    sqlBuilder.AppendLine("FROM IAMCO_ROLE_FUN A");
                    sqlBuilder.AppendLine("LEFT JOIN IAMCO_FUN B");
                    sqlBuilder.AppendLine("    ON A.AP_ID = B.AP_ID");
                    sqlBuilder.AppendLine("    AND A.FUN_ID = B.FUN_ID");
                    sqlBuilder.AppendLine("LEFT JOIN IAMCO_ROLE_FUN_BTN C");
                    sqlBuilder.AppendLine("    ON A.AP_ID = C.AP_ID");
                    sqlBuilder.AppendLine("    AND A.ROLE_TYPE = C.ROLE_TYPE");
                    sqlBuilder.AppendLine("    AND A.OU_ID = C.OU_ID");
                    sqlBuilder.AppendLine("    AND A.ROLE_ID = C.ROLE_ID");
                    sqlBuilder.AppendLine("    AND A.FUN_ID = C.FUN_ID");
                    sqlBuilder.AppendLine("WHERE A.AP_ID = :apId");
                    sqlBuilder.AppendLine("  AND A.ROLE_TYPE = :roleType");
                    sqlBuilder.AppendLine("  AND A.OU_ID = :ouId");
                    sqlBuilder.AppendLine("  AND A.ROLE_ID = :roleId");

                    if (!string.IsNullOrEmpty(query.BusCode))
                    {
                        sqlBuilder.AppendLine("  AND B.SUB_SYS = :busCode");
                    }

                    sqlBuilder.AppendLine("ORDER BY A.FUN_ID");

                    var parameters = new List<OracleParameter>
            {
                new OracleParameter("apId", query.SystemId),
                new OracleParameter("roleType", query.RoleType),
                new OracleParameter("ouId", query.OuId),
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
                   // 按鈕定義改由 IAMCO_FUN_BTN 取得（正規關聯表），
                   // 不再使用舊模型塞在 IAMNO_FUNCTION.CODE_CNAME 的 '|' 分隔字串。
                   var sqlBuilder = new StringBuilder();
                    sqlBuilder.AppendLine("SELECT");
                    sqlBuilder.AppendLine("    F.SUB_SYS AS BusCode,");
                    sqlBuilder.AppendLine("    F.FUN_ID AS FunId,");
                    sqlBuilder.AppendLine("    F.FUN_NAME AS FunName,");
                    sqlBuilder.AppendLine("    (SELECT LISTAGG(B.BTN_ID, '|') WITHIN GROUP (ORDER BY B.SORT_ORDER, B.BTN_ID)");
                    sqlBuilder.AppendLine("       FROM IAMCO_FUN_BTN B");
                    sqlBuilder.AppendLine("      WHERE B.AP_ID = F.AP_ID AND B.FUN_ID = F.FUN_ID) AS PermissionsId,");
                    sqlBuilder.AppendLine("    (SELECT LISTAGG(B.BTN_NAME, '|') WITHIN GROUP (ORDER BY B.SORT_ORDER, B.BTN_ID)");
                    sqlBuilder.AppendLine("       FROM IAMCO_FUN_BTN B");
                    sqlBuilder.AppendLine("      WHERE B.AP_ID = F.AP_ID AND B.FUN_ID = F.FUN_ID) AS PermissionsName");
                    sqlBuilder.AppendLine("FROM IAMCO_FUN F");
                    sqlBuilder.AppendLine("WHERE F.AP_ID = :systemCode");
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
                        // 刪除前先留痕，記下異動前的樣子（TXT_MARK='D'）。
                        // 順序不能顛倒——刪完就 SELECT 不到了。
                        await WriteRoleFunLog(conn, tran, query.SystemId, query.RoleType, query.OuId, query.RoleId,
                            null, LogMarkDelete, LoginUserId);
                        await WriteRoleFunBtnLog(conn, tran, query.SystemId, query.RoleType, query.OuId, query.RoleId,
                            null, null, LogMarkDelete, LoginUserId);

                        // 刪除現有功能
                        var deleteFunResult = await DeleteRoleFunctionsByPermissions(conn, tran, query.SystemId, query.RoleType, query.OuId, query.RoleId);
                        var deleteBtnResult = await DeleteRoleFunctionsButton(conn, tran, query.SystemId, query.RoleType, query.OuId, query.RoleId);

                        _logger.LogInformation("刪除現有功能，影響行數={RowCount}", deleteFunResult);
                        _logger.LogInformation("刪除現有功能按鈕，影響行數={RowCount}", deleteBtnResult);

                        // 新增選定功能（如果有的話）
                        if (query.SelectedFunctionByPermissions != null && query.SelectedFunctionByPermissions.Count > 0)
                        {
                            var insertCount = await InsertRoleFunctionsByPermissions(conn, tran, query.SystemId, query.RoleType, query.OuId, query.RoleId,
                                query.SelectedFunctionByPermissions, LoginUserId);
                            _logger.LogInformation("新增選定功能，成功新增={Count}筆", insertCount);

                            var insertbtnCount = await InsertRoleFunctionsButtonByPermissions(conn, tran, query.SystemId, query.RoleType, query.OuId, query.RoleId,
                                 query.SelectedFunctionByPermissions, LoginUserId);
                            _logger.LogInformation("新增選定功能權限，成功新增={Count}筆", insertbtnCount);

                            // 新增後留痕，記下異動後的樣子（TXT_MARK='I'）。
                            // 前面已整組刪除，所以此刻主表內就只有這次新增的內容，範圍剛好。
                            await WriteRoleFunLog(conn, tran, query.SystemId, query.RoleType, query.OuId, query.RoleId,
                                null, LogMarkInsert, LoginUserId);
                            await WriteRoleFunBtnLog(conn, tran, query.SystemId, query.RoleType, query.OuId, query.RoleId,
                                null, null, LogMarkInsert, LoginUserId);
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
        /// 刪除角色已授權的功能（IAMCO_ROLE_FUN）
        /// </summary>
        /// <remarks>
        /// 與舊的 DeleteRoleFunctions 並存：那支是舊 IAMNO_REL_ROLE_FUN 模型、
        /// 只用兩段鍵 (SYSTEM_CODE, ROLE_ID)，無法表達單位自訂角色。
        /// 這支用 IAMCO_ROLE 的四段主鍵 AP_ID + ROLE_TYPE + OU_ID + ROLE_ID。
        /// </remarks>
        private async Task<int> DeleteRoleFunctionsByPermissions(OracleConnection connection, OracleTransaction transaction,
            string apId, string roleType, string ouId, string roleId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteRoleFunctionsByPermissions");
            using (ScopeContext.PushProperty("DeleteRoleFunctionsByPermissions", "刪除角色功能對照"))
            {
                try
                {
                    var sql = @"DELETE FROM IAMCO_ROLE_FUN
                                 WHERE AP_ID = :apId
                                   AND ROLE_TYPE = :roleType
                                   AND OU_ID = :ouId
                                   AND ROLE_ID = :roleId ";

                    var parameters = new
                    {
                        apId = apId,
                        roleType = roleType,
                        ouId = ouId,
                        roleId = roleId
                    };

                    return await connection.ExecuteAsync(sql, parameters, transaction);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, "DeleteRoleFunctionsByPermissions 刪除失敗 Message:{Message}, Inner:{Inner}",
                        ex.Message, ex.InnerException);
                    throw;
                }
            }
        }

        private async Task<int> DeleteRoleFunctionsButton(OracleConnection connection, OracleTransaction transaction,
            string apId, string roleType, string ouId, string roleId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteRoleFunctions");
            using (ScopeContext.PushProperty("DeleteRoleFunctions", "刪除角色功能對照"))
            {
                try
                {
                    // 角色識別鍵四欄缺一不可，否則會刪到其他組室的同名角色
                    var sql = @"DELETE FROM IAMCO_ROLE_FUN_BTN
                                 WHERE AP_ID = :apId
                                   AND ROLE_TYPE = :roleType
                                   AND OU_ID = :ouId
                                   AND ROLE_ID = :roleId ";

                    var parameters = new
                    {
                        apId = apId,
                        roleType = roleType,
                        ouId = ouId,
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
            string apId, string roleType, string ouId, string roleId,
            List<FunctionByPermissions> selectedFunctions, string loginUserId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertRoleFunctions");
            using (ScopeContext.PushProperty("InsertRoleFunctions", "新增角色功能對照"))
            {
                try
                {
                    var sql = @"INSERT INTO IAMCO_ROLE_FUN
                                ( AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID,
                                  CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER )
                                VALUES
                                ( :apId, :roleType, :ouId, :roleId, :functionId,
                                  SYSDATE, :loginUserId, SYSDATE, :loginUserId )";

                    var insertCount = 0;
                    foreach (var selectedFunction in selectedFunctions)
                    {
                        // 解析格式："FUN_ID_TARGET_USER_MARK" 或 "FUN_ID"
                        // 只取 FUN_ID 部分（第一個底線之前的部分）
                        var functionId = selectedFunction.FunId.Split('_')[0];

                        var parameters = new
                        {
                            apId = apId,
                            roleType = roleType,
                            ouId = ouId,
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
            string apId,
            string roleType,
            string ouId,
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
                        INSERT INTO IAMCO_ROLE_FUN_BTN
                            ( AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID, BTN_ID,
                              CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER )
                        VALUES
                            ( :apId, :roleType, :ouId, :roleId, :funId, :btnId,
                              SYSDATE, :loginUserId, SYSDATE, :loginUserId )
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
                                apId = apId,
                                roleType = roleType,
                                ouId = ouId,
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
        // ───────────────────────────────────────────────────────────────────────
        // 【停用】舊的角色功能對照更新路徑（POST rolefunction/update）
        //
        // 停用原因：
        //   1. 它寫的是 IAMNO_REL_ROLE_FUN，該表已無任何地方讀取，
        //      即使寫入成功，畫面上也看不到。
        //   2. DTO 只有兩段鍵 (SystemId, RoleId)，無法表達單位自訂角色
        //      （同一個 ROLE_ID 會存在於多個 OU_ID）。
        //   3. 已無呼叫者：畫面上的「更正」走 updateByPermissions，
        //      唯一綁到這條的 <RoleFunctionPanel> 元件本身就是註解掉的。
        //
        // 用註解而非刪除，是為了保留脈絡。日後若要恢復，應改寫成
        // IAMCO_ROLE_FUN 的四段鍵模型並補上 IAMCO_ROLE_FUN_LOG 留痕；
        // 但那會與 updateByPermissions 功能重疊，需先確認是否真的需要兩條路徑。
        // ───────────────────────────────────────────────────────────────────────
        // /// <summary>
        // /// 更新角色程式功能對照
        // /// </summary>
        // /// <param name="query">角色功能對照查詢物件</param>
        // /// <returns></returns>
        // /// 對應 VB: objQIami.IamiRelRolFunIMPORT(SystemId, roleId, dt, sd)
        // public async Task<bool> UpdateRoleFunctions(RoleFunctionQuery query, string LoginUserId)
        // {
        //     using var activity = OracleDBActivitySource.StartActivity("Repository-UpdateRoleFunctions");
        //     using (ScopeContext.PushProperty("UpdateRoleFunctions", "更新角色程式功能對照"))
        //     {
        //         try
        //         {
        //             _logger.LogInformation("開始更新角色功能對照，SystemId={SystemId}, RoleId={RoleId}, 功能數={Count}",
        //                 query.SystemId, query.RoleId, query.SelectedFunctions?.Count ?? 0);

        //             return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
        //             {
        //                 // 刪除現有功能
        //                 var deleteResult = await DeleteRoleFunctions(conn, tran, query.SystemId, query.RoleId);
        //                 _logger.LogInformation("刪除現有功能，影響行數={RowCount}", deleteResult);

        //                 // 新增選定功能（如果有的話）
        //                 if (query.SelectedFunctions != null && query.SelectedFunctions.Count > 0)
        //                 {
        //                     var insertCount = await InsertRoleFunctions(conn, tran, query.SystemId, query.RoleId,
        //                         query.SelectedFunctions, LoginUserId);
        //                     _logger.LogInformation("新增選定功能，成功新增={Count}筆", insertCount);
        //                 }
        //                 else
        //                 {
        //                     _logger.LogInformation("無選定功能，僅刪除現有功能");
        //                 }
        //             });
        //         }
        //         catch (Exception ex)
        //         {
        //             activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
        //             _logger.LogError(ex, "UpdateRoleFunctions error");
        //             throw;
        //         }
        //     }
        // }

        // 【停用】僅供上方已停用的 UpdateRoleFunctions 使用
        // /// <summary>
        // /// 刪除角色功能對照
        // /// </summary>
        // /// <param name="connection">連線物件</param>
        // /// <param name="transaction">交易物件</param>
        // /// <param name="systemId">系統代碼</param>
        // /// <param name="roleId">角色代碼</param>
        // /// <returns>影響行數</returns>
        // private async Task<int> DeleteRoleFunctions(OracleConnection connection, OracleTransaction transaction,
        //     string systemId, string roleId)
        // {
        //     using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteRoleFunctions");
        //     using (ScopeContext.PushProperty("DeleteRoleFunctions", "刪除角色功能對照"))
        //     {
        //         try
        //         {
        //             var sql = @"DELETE FROM IAMNO_REL_ROLE_FUN
        //                          WHERE SYSTEM_CODE = :SystemId
        //                            AND ROLE_ID = :roleId";

        //             var parameters = new
        //             {
        //                 systemId = systemId,
        //                 roleId = roleId
        //             };

        //             var result = await connection.ExecuteAsync(sql, parameters, transaction);
        //             return result;
        //         }
        //         catch (Exception ex)
        //         {
        //             activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
        //             _logger.LogError(ex, "DeleteRoleFunctions 刪除失敗 Message:{Message}, Inner:{Inner}",
        //                 ex.Message, ex.InnerException);
        //             throw;
        //         }
        //     }
        // }

        // 【停用】僅供上方已停用的 UpdateRoleFunctions 使用
        // /// <summary>
        // /// 新增角色功能對照
        // /// </summary>
        // /// <param name="connection">連線物件</param>
        // /// <param name="transaction">交易物件</param>
        // /// <param name="systemId">系統代碼</param>
        // /// <param name="roleId">角色代碼</param>
        // /// <param name="selectedFunctions">已選功能清單（格式：FUN_ID_TARGET_USER_MARK）</param>
        // /// <param name="loginUserId">操作使用者代碼</param>
        // /// <returns>新增筆數</returns>
        // private async Task<int> InsertRoleFunctions(OracleConnection connection, OracleTransaction transaction,
        //     string systemId, string roleId, List<string> selectedFunctions, string loginUserId)
        // {
        //     using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertRoleFunctions");
        //     using (ScopeContext.PushProperty("InsertRoleFunctions", "新增角色功能對照"))
        //     {
        //         try
        //         {
        //             var sql = @"INSERT INTO IAMNO_REL_ROLE_FUN
        //                         ( SYSTEM_CODE, ROLE_ID, FUN_ID, TXT_USER_ID, TXT_DATE )
        //                         VALUES
        //                         ( :SystemId, :roleId, :functionId, :loginUserId, SYSDATE )";

        //             var insertCount = 0;
        //             foreach (var selectedFunction in selectedFunctions)
        //             {
        //                 // 解析格式："FUN_ID_TARGET_USER_MARK" 或 "FUN_ID"
        //                 // 只取 FUN_ID 部分（第一個底線之前的部分）
        //                 var functionId = selectedFunction.Split('_')[0];

        //                 var parameters = new
        //                 {
        //                     systemId = systemId,
        //                     roleId = roleId,
        //                     functionId = functionId,
        //                     loginUserId = loginUserId
        //                 };

        //                 await connection.ExecuteAsync(sql, parameters, transaction);
        //                 insertCount++;
        //             }

        //             return insertCount;
        //         }
        //         catch (Exception ex)
        //         {
        //             activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
        //             _logger.LogError(ex, "InsertRoleFunctions 新增失敗 Message:{Message}, Inner:{Inner}",
        //                 ex.Message, ex.InnerException);
        //             throw;
        //         }
        //     }
        // }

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

        #region IAMNC1031 匯入（IAMCO_* 資料模型）

        /// <summary>
        /// 匯入用：取指定角色類型下的所有角色。
        /// CSV 只帶角色代號，OU_ID 要靠這份清單回推；同一 (ROLE_TYPE, ROLE_ID)
        /// 若對到多個 OU_ID，服務層要判定為無法辨識而讓整份檔案失敗，不可任選一個。
        /// </summary>
        public async Task<IEnumerable<(string RoleType, string OuId, string RoleId)>> GetRolesForImport(
            string apId, string roleType)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetRolesForImport");
            var sql = @"SELECT ROLE_TYPE, OU_ID, ROLE_ID
                          FROM IAMCO_ROLE
                         WHERE AP_ID = :apId
                           AND ROLE_TYPE = :roleType";
            var rows = await _oracleTraceHelper.ExecuteReaderAsync(
                sql,
                new[] { new OracleParameter("apId", apId), new OracleParameter("roleType", roleType) },
                _nLogger, "GetRolesForImport");

            return rows.Select(r => (
                r["ROLE_TYPE"]?.ToString() ?? string.Empty,
                r["OU_ID"]?.ToString() ?? string.Empty,
                r["ROLE_ID"]?.ToString() ?? string.Empty)).ToList();
        }

        /// <summary>匯入用：取應用系統下所有程式功能的資料控管設定</summary>
        public async Task<IEnumerable<(string FunId, string MgrData, string DataSource)>> GetFunctionsForImport(string apId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetFunctionsForImport");
            var sql = @"SELECT FUN_ID, MGR_DATA, DATA_SOURCE
                          FROM IAMCO_FUN
                         WHERE AP_ID = :apId";
            var rows = await _oracleTraceHelper.ExecuteReaderAsync(
                sql, new[] { new OracleParameter("apId", apId) }, _nLogger, "GetFunctionsForImport");

            return rows.Select(r => (
                r["FUN_ID"]?.ToString() ?? string.Empty,
                r["MGR_DATA"]?.ToString() ?? string.Empty,
                r["DATA_SOURCE"]?.ToString() ?? string.Empty)).ToList();
        }

        /// <summary>匯入用：取每支功能定義了哪些按鈕（IAMCO_FUN_BTN）</summary>
        public async Task<IEnumerable<(string FunId, string BtnId)>> GetFunctionButtonsForImport(string apId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetFunctionButtonsForImport");
            var sql = @"SELECT FUN_ID, BTN_ID
                          FROM IAMCO_FUN_BTN
                         WHERE AP_ID = :apId";
            var rows = await _oracleTraceHelper.ExecuteReaderAsync(
                sql, new[] { new OracleParameter("apId", apId) }, _nLogger, "GetFunctionButtonsForImport");

            return rows.Select(r => (
                r["FUN_ID"]?.ToString() ?? string.Empty,
                r["BTN_ID"]?.ToString() ?? string.Empty)).ToList();
        }

        /// <summary>匯入用：取角色目前已授權的程式功能（IAMCO_ROLE_FUN）</summary>
        public async Task<IEnumerable<(string RoleType, string OuId, string RoleId, string FunId)>> GetRoleFunctionsForImport(string apId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetRoleFunctionsForImport");
            var sql = @"SELECT ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID
                          FROM IAMCO_ROLE_FUN
                         WHERE AP_ID = :apId";
            var rows = await _oracleTraceHelper.ExecuteReaderAsync(
                sql, new[] { new OracleParameter("apId", apId) }, _nLogger, "GetRoleFunctionsForImport");

            return rows.Select(r => (
                r["ROLE_TYPE"]?.ToString() ?? string.Empty,
                r["OU_ID"]?.ToString() ?? string.Empty,
                r["ROLE_ID"]?.ToString() ?? string.Empty,
                r["FUN_ID"]?.ToString() ?? string.Empty)).ToList();
        }

        /// <summary>匯入用：取角色目前已授予的資料權限（IAMCO_ROLE_FUN_DATA）</summary>
        public async Task<IEnumerable<(string RoleType, string OuId, string RoleId, string FunId, string SubSys, string DataType)>>
            GetRoleFunctionDataForImport(string apId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetRoleFunctionDataForImport");
            var sql = @"SELECT ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID, SUB_SYS, DATA_TYPE
                          FROM IAMCO_ROLE_FUN_DATA
                         WHERE AP_ID = :apId";
            var rows = await _oracleTraceHelper.ExecuteReaderAsync(
                sql, new[] { new OracleParameter("apId", apId) }, _nLogger, "GetRoleFunctionDataForImport");

            return rows.Select(r => (
                r["ROLE_TYPE"]?.ToString() ?? string.Empty,
                r["OU_ID"]?.ToString() ?? string.Empty,
                r["ROLE_ID"]?.ToString() ?? string.Empty,
                r["FUN_ID"]?.ToString() ?? string.Empty,
                r["SUB_SYS"]?.ToString() ?? string.Empty,
                r["DATA_TYPE"]?.ToString() ?? string.Empty)).ToList();
        }

        /// <summary>
        /// 匯入用：解析某支功能的資料來源，回傳可選的 (SUB_SYS, DATA_TYPE)。
        /// 與畫面共用同一份白名單，因此匯入不會放行畫面上選不到的組合。
        /// 來源無法解析時回 null（與「來源是空的」區分開）。
        /// </summary>
        public async Task<HashSet<string>?> GetDataSourcePairsForImport(string dataSource)
        {
            var matched = DataSourceWhitelist.Keys
                .FirstOrDefault(t => (dataSource ?? string.Empty).IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0);

            if (matched == null)
            {
                return null;
            }

            var rows = await _oracleTraceHelper.ExecuteReaderAsync(
                DataSourceWhitelist[matched], null, _nLogger, "GetDataSourcePairsForImport");

            return rows.Select(r =>
            {
                var subSys = r["SUBSYS"]?.ToString() ?? r["SUB_SYS"]?.ToString() ?? string.Empty;
                var dataType = r["DATATYPE"]?.ToString() ?? r["DATA_TYPE"]?.ToString() ?? string.Empty;
                return $"{subSys}|{dataType}";
            }).ToHashSet(StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 匯入寫入。三個工作表放在同一個交易裡，任何一筆丟例外就整批回滾——不做部分匯入。
        /// </summary>
        /// <remarks>
        /// 語意是「只新增，不刪除」：檔案沒提到的既有設定一律保留，
        /// 已存在的組合直接略過（權限的授予與否沒有可更新的欄位，重複授予等於沒變）。
        /// 呼叫前服務層必須已完成全部驗證，這裡不再判斷資料正確性。
        ///
        /// 三張表在同一個交易內依序寫入，所以第 2、3 張工作表可以依賴
        /// 第 1 張工作表當次新建的功能授權，不必分兩次匯入。
        /// </remarks>
        public async Task<int> ImportRolePermissions(
            string apId, string roleType,
            List<RolePermissionImportRowDto> funRows,
            List<RolePermissionImportRowDto> btnRows,
            List<RolePermissionImportRowDto> dataRows,
            string loginUserId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-ImportRolePermissions");
            using (ScopeContext.PushProperty("ImportRolePermissions", "匯入角色權限"))
            {
                var affected = 0;

                // 沒有 ROLE_FUN 的按鈕或資料權限是孤兒資料，畫面上讀不到，
                // 所以按鈕與資料兩張表也各自先確保功能授權存在。
                var funSql = @"INSERT INTO IAMCO_ROLE_FUN
                                ( AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID,
                                  CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER )
                               SELECT :apId, :roleType, :ouId, :roleId, :funId,
                                      SYSDATE, :loginUserId, SYSDATE, :loginUserId
                                 FROM dual
                                WHERE NOT EXISTS (
                                      SELECT 1 FROM IAMCO_ROLE_FUN
                                       WHERE AP_ID = :apId AND ROLE_TYPE = :roleType
                                         AND OU_ID = :ouId AND ROLE_ID = :roleId
                                         AND FUN_ID = :funId )";

                var btnSql = @"INSERT INTO IAMCO_ROLE_FUN_BTN
                                ( AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID, BTN_ID,
                                  CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER )
                               SELECT :apId, :roleType, :ouId, :roleId, :funId, :btnId,
                                      SYSDATE, :loginUserId, SYSDATE, :loginUserId
                                 FROM dual
                                WHERE NOT EXISTS (
                                      SELECT 1 FROM IAMCO_ROLE_FUN_BTN
                                       WHERE AP_ID = :apId AND ROLE_TYPE = :roleType
                                         AND OU_ID = :ouId AND ROLE_ID = :roleId
                                         AND FUN_ID = :funId AND BTN_ID = :btnId )";

                var dataSql = @"INSERT INTO IAMCO_ROLE_FUN_DATA
                                 ( AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID, SUB_SYS, DATA_TYPE,
                                   CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER )
                                SELECT :apId, :roleType, :ouId, :roleId, :funId, :subSys, :dataType,
                                       SYSDATE, :loginUserId, SYSDATE, :loginUserId
                                  FROM dual
                                 WHERE NOT EXISTS (
                                       SELECT 1 FROM IAMCO_ROLE_FUN_DATA
                                        WHERE AP_ID = :apId AND ROLE_TYPE = :roleType
                                          AND OU_ID = :ouId AND ROLE_ID = :roleId
                                          AND FUN_ID = :funId AND SUB_SYS = :subSys
                                          AND DATA_TYPE = :dataType )";

                await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                {
                    // 匯入是 INSERT ... WHERE NOT EXISTS，已存在的組合不會寫入。
                    // 留痕只記「真的寫進去的那些」——用回傳筆數判斷，
                    // 否則重複匯入同一份檔案會在 LOG 裡留下一堆其實沒異動的紀錄。
                    async Task<int> EnsureRoleFunction(RolePermissionImportRowDto row)
                    {
                        var inserted = await conn.ExecuteAsync(funSql, new
                        {
                            apId, roleType, ouId = row.OuId, roleId = row.RoleId,
                            funId = row.FunId, loginUserId
                        }, tran);

                        if (inserted > 0)
                        {
                            await WriteRoleFunLog(conn, tran, apId, roleType, row.OuId, row.RoleId,
                                row.FunId, LogMarkInsert, loginUserId);
                        }

                        return inserted;
                    }

                    // ---------- 第 1 張：角色對應功能 ----------
                    foreach (var row in funRows)
                    {
                        affected += await EnsureRoleFunction(row);
                    }

                    // ---------- 第 2 張：角色按鈕功能 ----------
                    foreach (var row in btnRows)
                    {
                        affected += await EnsureRoleFunction(row);

                        foreach (var btnId in row.BtnIds)
                        {
                            var inserted = await conn.ExecuteAsync(btnSql, new
                            {
                                apId, roleType, ouId = row.OuId, roleId = row.RoleId,
                                funId = row.FunId, btnId, loginUserId
                            }, tran);
                            affected += inserted;

                            if (inserted > 0)
                            {
                                await WriteRoleFunBtnLog(conn, tran, apId, roleType, row.OuId, row.RoleId,
                                    row.FunId, btnId, LogMarkInsert, loginUserId);
                            }
                        }
                    }

                    // ---------- 第 3 張：角色資料權限 ----------
                    foreach (var row in dataRows)
                    {
                        affected += await EnsureRoleFunction(row);

                        foreach (var dataType in row.DataTypes)
                        {
                            var inserted = await conn.ExecuteAsync(dataSql, new
                            {
                                apId, roleType, ouId = row.OuId, roleId = row.RoleId,
                                funId = row.FunId, subSys = row.SubSys, dataType, loginUserId
                            }, tran);
                            affected += inserted;

                            if (inserted > 0)
                            {
                                await WriteRoleFunDataLog(conn, tran, apId, roleType, row.OuId, row.RoleId,
                                    row.FunId, row.SubSys, dataType, LogMarkInsert, loginUserId);
                            }
                        }
                    }
                });

                _logger.LogInformation(
                    "ImportRolePermissions 完成。ApId={ApId}, 功能={Fun}, 按鈕={Btn}, 資料={Data}, 實際寫入={Affected}",
                    apId, funRows.Count, btnRows.Count, dataRows.Count, affected);

                return affected;
            }
        }

        #endregion


        #region 異動留痕（IAMCO_*_LOG）

        /// <summary>
        /// LOG 表的寫法：從主表把「現在長什麼樣」整列 SELECT 出來，補上 TXT_MARK／LOG_USER／LOG_DATE 後寫進 LOG 表。
        /// 比照 IAMNC1030 既有作法，欄位對應規格書 doc/IAMCO_ROLE_FUN*_LOG.xlsx。
        /// </summary>
        /// <remarks>
        /// TXT_MARK 依規格是 I:新增、U:更新、D:刪除。
        /// 1031 的「更正」是整組刪掉重建，所以留下的是 D 與 I 兩批，沒有 U：
        /// 刪除前記一批 D（異動前的樣子），新增後記一批 I（異動後的樣子），
        /// 兩批對照就能還原這次改了什麼。匯入只新增不刪除，因此只會有 I。
        ///
        /// 一律在呼叫端的同一個交易內執行——LOG 與主表必須同生共死，
        /// 否則會出現「主表改了但沒留痕」或反過來的狀況。
        /// </remarks>
        private const string LogMarkInsert = "I";
        private const string LogMarkDelete = "D";

        /// <summary>角色已授權功能（IAMCO_ROLE_FUN）留痕。funId 給值時只記該支功能。</summary>
        private async Task WriteRoleFunLog(
            OracleConnection conn, OracleTransaction tran,
            string apId, string roleType, string ouId, string roleId, string? funId,
            string mark, string loginUserId)
        {
            var sql = @"INSERT INTO IAMCO_ROLE_FUN_LOG
                        ( AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID,
                          CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER,
                          TXT_MARK, LOG_USER, LOG_DATE )
                        SELECT AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID,
                               CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER,
                               :mark, :loginUserId, SYSDATE
                          FROM IAMCO_ROLE_FUN
                         WHERE AP_ID = :apId
                           AND ROLE_TYPE = :roleType
                           AND OU_ID = :ouId
                           AND ROLE_ID = :roleId
                           AND (:funId IS NULL OR FUN_ID = :funId)";

            await conn.ExecuteAsync(sql,
                new { apId, roleType, ouId, roleId, funId, mark, loginUserId }, tran);
        }

        /// <summary>按鈕權限（IAMCO_ROLE_FUN_BTN）留痕</summary>
        private async Task WriteRoleFunBtnLog(
            OracleConnection conn, OracleTransaction tran,
            string apId, string roleType, string ouId, string roleId, string? funId, string? btnId,
            string mark, string loginUserId)
        {
            var sql = @"INSERT INTO IAMCO_ROLE_FUN_BTN_LOG
                        ( AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID, BTN_ID,
                          CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER,
                          TXT_MARK, LOG_USER, LOG_DATE )
                        SELECT AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID, BTN_ID,
                               CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER,
                               :mark, :loginUserId, SYSDATE
                          FROM IAMCO_ROLE_FUN_BTN
                         WHERE AP_ID = :apId
                           AND ROLE_TYPE = :roleType
                           AND OU_ID = :ouId
                           AND ROLE_ID = :roleId
                           AND (:funId IS NULL OR FUN_ID = :funId)
                           AND (:btnId IS NULL OR BTN_ID = :btnId)";

            await conn.ExecuteAsync(sql,
                new { apId, roleType, ouId, roleId, funId, btnId, mark, loginUserId }, tran);
        }

        /// <summary>資料權限（IAMCO_ROLE_FUN_DATA）留痕</summary>
        private async Task WriteRoleFunDataLog(
            OracleConnection conn, OracleTransaction tran,
            string apId, string roleType, string ouId, string roleId, string? funId,
            string? subSys, string? dataType,
            string mark, string loginUserId)
        {
            var sql = @"INSERT INTO IAMCO_ROLE_FUN_DATA_LOG
                        ( AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID, SUB_SYS, DATA_TYPE,
                          CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER,
                          TXT_MARK, LOG_USER, LOG_DATE )
                        SELECT AP_ID, ROLE_TYPE, OU_ID, ROLE_ID, FUN_ID, SUB_SYS, DATA_TYPE,
                               CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER,
                               :mark, :loginUserId, SYSDATE
                          FROM IAMCO_ROLE_FUN_DATA
                         WHERE AP_ID = :apId
                           AND ROLE_TYPE = :roleType
                           AND OU_ID = :ouId
                           AND ROLE_ID = :roleId
                           AND (:funId IS NULL OR FUN_ID = :funId)
                           AND (:subSys IS NULL OR SUB_SYS = :subSys)
                           AND (:dataType IS NULL OR DATA_TYPE = :dataType)";

            await conn.ExecuteAsync(sql,
                new { apId, roleType, ouId, roleId, funId, subSys, dataType, mark, loginUserId }, tran);
        }

        #endregion
    }
}
