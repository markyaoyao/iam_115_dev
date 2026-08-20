using Dapper;
using Med3Core.IAMNC.Business.EF.Helper;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Domain.Enums;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Diagnostics;
using System.Text;

namespace Med3Core.IAMNC.Repository
{
    /// <summary>
    /// IAMNC1020 程式功能權利設定 Repository
    /// 主表：IAMCO_FUN（取代 IAMNO_FUNCTION）＋ 子表 IAMCO_FUN_BTN
    /// 異動紀錄：IAMCO_FUN_LOG / IAMCO_FUN_BTN_LOG（交易內先記後刪，比照 1010 IAMCO_APP_LOG）
    /// </summary>
    public class IAMNC1020N01Repository : IIAMNC1020N01Repository
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<IAMNC1020N01Repository> _logger;
        private readonly IOracleTracingHelper _oracleTraceHelper;
        private readonly IDictionaryToEntityHelper _entityHelper;
        private readonly ActivitySource OracleDBActivitySource = new ActivitySource("OrcaleDbService");

        public IAMNC1020N01Repository(ILogger<IAMNC1020N01Repository> logger, IOracleTracingHelper oracleTraceHelper, IDictionaryToEntityHelper entityHelper)
        {
            _logger = logger;
            _oracleTraceHelper = oracleTraceHelper;
            _entityHelper = entityHelper;
        }

        /// <summary>
        /// 取得功能權利
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<PagedEntityResult<FunEntity>> GetFunctions(FunctionSearchQuery query)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetFunctions");
            using (ScopeContext.PushProperty("GetFunctions", "取得功能權利"))
            {
                try
                {
                    // 計算分頁參數
                    var startRow = (query.PageIndex - 1) * query.PageSize + 1;
                    var endRow = query.PageIndex * query.PageSize;

                    var sql = @"WITH FilteredData AS (
                                              SELECT A.*
                                                     , ROW_NUMBER() OVER(ORDER BY FUN_ID, SORT_ORDER) AS ROW_NUM
                                                     , COUNT(*) OVER() AS TOTAL_COUNT
                                                FROM IAMCO_FUN A
                                               WHERE AP_ID = :SystemId
                                                 AND (:FunctionId IS NULL OR UPPER(FUN_ID) LIKE '%' || UPPER(:FunctionId) || '%')
                                                 AND (:FunctionName IS NULL OR FUN_NAME LIKE '%' || :FunctionName || '%')
                                                 AND (:ParentFunctionId IS NULL OR UPPER(PARENT_FUN_ID) LIKE '%' || UPPER(:ParentFunctionId) || '%')
                                                 AND (:IsSingleAuth IS NULL OR NVL(IS_SINGLE_AUTH,'N') = DECODE(:IsSingleAuth,'Y','Y','N'))
                                                 AND (:TargetUserMark IS NULL OR
                                                 (:TargetUserMark = 'A') OR
                                                 (:TargetUserMark IN ('H','B') AND USED_BY = :TargetUserMark) OR
                                                 (:TargetUserMark = '' AND USED_BY IS NULL))
                                                 AND (:RemoteCallFlag IS NULL OR REMOTE_CALL = :RemoteCallFlag)
                                )
                                SELECT FD.*
                                  FROM FILTEREDDATA FD
                                 WHERE ROW_NUM BETWEEN :StartRow AND :EndRow";

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                            sql,
                            new[] {
                                new OracleParameter("SystemId", query.SystemId),
                                new OracleParameter("FunctionId", query.FunctionId),
                                new OracleParameter("FunctionName", query.FunctionName),
                                new OracleParameter("ParentFunctionId", query.ParentFunctionId),
                                new OracleParameter("IsSingleAuth", query.IsSingleAuth),
                                new OracleParameter("TargetUserMark", query.TargetUserMark),
                                new OracleParameter("RemoteCallFlag", query.RemoteCallFlag),
                                new OracleParameter("StartRow", startRow),
                                new OracleParameter("EndRow", endRow)},
                            _nLogger, "GetFunctions");


                    int totalCount = 0;
                    if (dictList.Count > 0 && dictList[0].TryGetValue("TOTAL_COUNT", out var totalObj) && totalObj != null)
                    {
                        totalCount = Convert.ToInt32(totalObj);
                    }

                    var entityList = dictList
                                    .Select(dict => _entityHelper.Convert<FunEntity>(dict))
                                    .ToList();

                    return new PagedEntityResult<FunEntity>
                    {
                        TotalCount = totalCount,
                        Entity = entityList
                    };
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"GetFunctions 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 取得功能權利明細
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="functionId">功能權利代碼</param>
        /// <returns></returns>
        public async Task<FunEntity> GetFunctionDetail(string systemId, string functionId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetFunctionDetail");
            using (ScopeContext.PushProperty("GetFunctionDetail", "取得功能權利明細"))
            {
                try
                {
                    var sql = "SELECT * FROM IAMCO_FUN WHERE AP_ID = :SystemId AND FUN_ID = :funId";
                    var param = new[]
                    {
                        new OracleParameter("SystemId", systemId),
                        new OracleParameter("funId", functionId)
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                            sql, param, _nLogger, "GetFunctionDetail");

                    var dict = dictList.FirstOrDefault();
                    if (dict == null)
                        return null;

                    return _entityHelper.Convert<FunEntity>(dict);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"GetFunctionDetail 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 取得功能按鍵清單（IAMCO_FUN_BTN）
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="functionId">功能權利代碼</param>
        /// <returns></returns>
        public async Task<IEnumerable<FunBtnEntity>> GetFunctionButtons(string systemId, string functionId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetFunctionButtons");
            using (ScopeContext.PushProperty("GetFunctionButtons", "取得功能按鍵清單"))
            {
                try
                {
                    var sql = @"SELECT AP_ID, FUN_ID, BTN_ID, BTN_NAME, SORT_ORDER
                                  FROM IAMCO_FUN_BTN
                                 WHERE AP_ID = :SystemId
                                   AND FUN_ID = :funId
                              ORDER BY SORT_ORDER, BTN_ID";

                    var param = new[]
                    {
                        new OracleParameter("SystemId", systemId),
                        new OracleParameter("funId", functionId)
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                            sql, param, _nLogger, "GetFunctionButtons");

                    return dictList.Select(dict => _entityHelper.Convert<FunBtnEntity>(dict)).ToList();
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"GetFunctionButtons 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }


        /// <summary>
        /// 檢查功能按鍵是否已存在（IAMCO_FUN_BTN）
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="functionId">程式功能代碼</param>
        /// <param name="btnId">程式按鈕代碼</param>
        /// <returns></returns>
        public async Task<bool> CheckFunBtnExists(string systemId, string functionId, string btnId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CheckFunBtnExists");
            using (ScopeContext.PushProperty("CheckFunBtnExists", "檢查功能按鍵是否已存在"))
            {
                try
                {
                    var sql = "SELECT COUNT(1) AS CNT FROM IAMCO_FUN_BTN WHERE AP_ID = :SystemId AND FUN_ID = :funId AND BTN_ID = :btnId ";
                    var param = new[]
                    {
                        new OracleParameter("SystemId", systemId),
                        new OracleParameter("funId", functionId),
                        new OracleParameter("btnId", btnId),
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                            sql, param, _nLogger, "CheckFunBtnExists");

                    var cnt = dictList.FirstOrDefault()?["CNT"];
                    return cnt != null && Convert.ToInt32(cnt) > 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"CheckFunBtnExists 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 取得父層程式名稱
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="parentFunctionId">父程式代號</param>
        /// <returns></returns>
        public async Task<string> GetParentFunctionName(string systemId, string parentFunctionId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetParentFunctionName");
            using (ScopeContext.PushProperty("GetParentFunctionName", "取得父層程式名稱"))
            {
                try
                {
                    var sql = "SELECT FUN_NAME FROM IAMCO_FUN WHERE AP_ID = :SystemId AND FUN_ID = :funId";
                    var param = new[]
                    {
                        new OracleParameter("SystemId", systemId),
                        new OracleParameter("funId", parentFunctionId)
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                            sql, param, _nLogger, "GetParentFunctionName");


                    return dictList.FirstOrDefault()?["FUN_NAME"]?.ToString() ?? string.Empty;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"GetParentFunctionName 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 檢查功能代碼是否已存在（IAMCO_FUN；取代共用層讀舊表的 CheckFunctionExists）
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="functionId">功能權利代碼</param>
        /// <returns></returns>
        public async Task<bool> CheckFunExists(string systemId, string functionId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CheckFunExists");
            using (ScopeContext.PushProperty("CheckFunExists", "檢查功能代碼是否已存在"))
            {
                try
                {
                    var sql = "SELECT COUNT(1) AS CNT FROM IAMCO_FUN WHERE AP_ID = :SystemId AND FUN_ID = :funId";
                    var param = new[]
                    {
                        new OracleParameter("SystemId", systemId),
                        new OracleParameter("funId", functionId)
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                            sql, param, _nLogger, "CheckFunExists");

                    var cnt = dictList.FirstOrDefault()?["CNT"];
                    return cnt != null && Convert.ToInt32(cnt) > 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"CheckFunExists 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 新增功能權利（IAMCO_FUN + IAMCO_FUN_LOG，同一交易）
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="loginUserId">登入者代碼</param>
        /// <returns></returns>
        public async Task<bool> CreateFunction(FunEntity entity, string loginUserId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CreateFunction");
            using (ScopeContext.PushProperty("CreateFunction", "新增功能權利"))
            {
                try
                {
                    var result = await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        try
                        {
                            var sb = new StringBuilder();
                            sb.AppendLine("INSERT INTO IAMCO_FUN (");
                            sb.AppendLine("            AP_ID");
                            sb.AppendLine("          , FUN_ID");
                            sb.AppendLine("          , FUN_NAME");
                            sb.AppendLine("          , FUN_PATH");
                            sb.AppendLine("          , PARENT_FUN_ID");
                            sb.AppendLine("          , FUN_DESC");
                            sb.AppendLine("          , OU_ID");
                            sb.AppendLine("          , MGR_OU_ID0");
                            sb.AppendLine("          , MGR_OU_ID1");
                            sb.AppendLine("          , MGR_OU_ID2");
                            sb.AppendLine("          , MGR_OU_ID3");
                            sb.AppendLine("          , MGR_OU_ID4");
                            sb.AppendLine("          , MGR_OU_ID5");
                            sb.AppendLine("          , MGR_OU_ID6");
                            sb.AppendLine("          , USED_BY");
                            sb.AppendLine("          , IS_SINGLE_AUTH");
                            sb.AppendLine("          , IS_VISIBLE");
                            sb.AppendLine("          , REMOTE_CALL");
                            sb.AppendLine("          , REMOTE_SUB_SYS");
                            sb.AppendLine("          , REMOTE_FUN_ID");
                            sb.AppendLine("          , SORT_ORDER");
                            sb.AppendLine("          , AUDIT_TYPE");
                            sb.AppendLine("          , AUDIT_LEVEL");
                            sb.AppendLine("          , AUDIT_REASON");
                            sb.AppendLine("          , AUDIT_EXPAND1");
                            sb.AppendLine("          , AUDIT_EXPAND2");
                            sb.AppendLine("          , AUDIT_EXPAND3");
                            sb.AppendLine("          , SUB_SYS");
                            sb.AppendLine("          , MGR_DATA");
                            sb.AppendLine("          , CREATE_DATE");
                            sb.AppendLine("          , CREATE_USER");
                            sb.AppendLine("          , TXT_DATE");
                            sb.AppendLine("          , TXT_USER");
                            sb.AppendLine(") VALUES (");
                            sb.AppendLine("            :apId");
                            sb.AppendLine("          , :funId");
                            sb.AppendLine("          , :funName");
                            sb.AppendLine("          , :funPath");
                            sb.AppendLine("          , :parentFunId");
                            sb.AppendLine("          , :funDesc");
                            sb.AppendLine("          , :ouId");
                            sb.AppendLine("          , :mgrOuId0");
                            sb.AppendLine("          , :mgrOuId1");
                            sb.AppendLine("          , :mgrOuId2");
                            sb.AppendLine("          , :mgrOuId3");
                            sb.AppendLine("          , :mgrOuId4");
                            sb.AppendLine("          , :mgrOuId5");
                            sb.AppendLine("          , :mgrOuId6");
                            sb.AppendLine("          , :usedBy");
                            sb.AppendLine("          , :isSingleAuth");
                            sb.AppendLine("          , :isVisible");
                            sb.AppendLine("          , :remoteCall");
                            sb.AppendLine("          , :remoteSubSys");
                            sb.AppendLine("          , :remoteFunId");
                            sb.AppendLine("          , :sortOrder");
                            sb.AppendLine("          , :auditType");
                            sb.AppendLine("          , :auditLevel");
                            sb.AppendLine("          , :auditReason");
                            sb.AppendLine("          , :auditExpand1");
                            sb.AppendLine("          , :auditExpand2");
                            sb.AppendLine("          , :auditExpand3");
                            sb.AppendLine("          , :subSys");
                            sb.AppendLine("          , :mgrData");
                            sb.AppendLine("          , SYSDATE");
                            sb.AppendLine("          , :createUser");
                            sb.AppendLine("          , SYSDATE");
                            sb.AppendLine("          , :txtUser)");

                            var affectedRows = await conn.ExecuteAsync(sb.ToString(), BuildFunParams(entity), tran);
                            if (affectedRows <= 0)
                            {
                                throw new InvalidOperationException($"CreateFunction 新增 IAMCO_FUN 失敗，未寫入任何資料。AP_ID={entity.AP_ID}, FUN_ID={entity.FUN_ID}");
                            }

                            await InsertFunLog(conn, tran, entity.AP_ID, entity.FUN_ID, loginUserId, LogKind.Create);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, $"CreateFunction 交易內執行失敗 AP_ID={entity.AP_ID}, FUN_ID={entity.FUN_ID}");
                            throw;
                        }
                    });

                    if (!result)
                    {
                        throw new InvalidOperationException($"CreateFunction 交易未成功完成。AP_ID={entity.AP_ID}, FUN_ID={entity.FUN_ID}");
                    }

                    return true;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"CreateFunction 新增失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 更新功能權利（IAMCO_FUN + IAMCO_FUN_LOG；buttons 不為 null 時同步 IAMCO_FUN_BTN + LOG，同一交易）
        /// </summary>
        /// <param name="updateEntity"></param>
        /// <param name="buttons">功能按鍵清單（null 表示不異動按鍵）</param>
        /// <param name="loginUserId">登入者代碼</param>
        /// <returns></returns>
        public async Task<bool> UpdateFunction(FunEntity updateEntity, List<FunBtnEntity>? buttons, string loginUserId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateFunction");
            using (ScopeContext.PushProperty("UpdateFunction", "更新功能權利"))
            {
                try
                {
                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        var sb = new StringBuilder();
                        sb.AppendLine("UPDATE IAMCO_FUN");
                        sb.AppendLine("   SET FUN_NAME = :funName");
                        sb.AppendLine("     , FUN_PATH = :funPath");
                        sb.AppendLine("     , PARENT_FUN_ID = :parentFunId");
                        sb.AppendLine("     , FUN_DESC = :funDesc");
                        sb.AppendLine("     , OU_ID = :ouId");
                        sb.AppendLine("     , MGR_OU_ID0 = :mgrOuId0");
                        sb.AppendLine("     , MGR_OU_ID1 = :mgrOuId1");
                        sb.AppendLine("     , MGR_OU_ID2 = :mgrOuId2");
                        sb.AppendLine("     , MGR_OU_ID3 = :mgrOuId3");
                        sb.AppendLine("     , MGR_OU_ID4 = :mgrOuId4");
                        sb.AppendLine("     , MGR_OU_ID5 = :mgrOuId5");
                        sb.AppendLine("     , MGR_OU_ID6 = :mgrOuId6");
                        sb.AppendLine("     , USED_BY = :usedBy");
                        sb.AppendLine("     , IS_SINGLE_AUTH = :isSingleAuth");
                        sb.AppendLine("     , IS_VISIBLE = :isVisible");
                        sb.AppendLine("     , REMOTE_CALL = :remoteCall");
                        sb.AppendLine("     , REMOTE_SUB_SYS = :remoteSubSys");
                        sb.AppendLine("     , REMOTE_FUN_ID = :remoteFunId");
                        sb.AppendLine("     , SORT_ORDER = :sortOrder");
                        sb.AppendLine("     , AUDIT_TYPE = :auditType");
                        sb.AppendLine("     , AUDIT_LEVEL = :auditLevel");
                        sb.AppendLine("     , AUDIT_REASON = :auditReason");
                        sb.AppendLine("     , AUDIT_EXPAND1 = :auditExpand1");
                        sb.AppendLine("     , AUDIT_EXPAND2 = :auditExpand2");
                        sb.AppendLine("     , AUDIT_EXPAND3 = :auditExpand3");
                        sb.AppendLine("     , SUB_SYS = :subSys");
                        sb.AppendLine("     , MGR_DATA = :mgrData");
                        sb.AppendLine("     , TXT_DATE = SYSDATE");
                        sb.AppendLine("     , TXT_USER = :txtUser");
                        sb.AppendLine(" WHERE AP_ID = :apId");
                        sb.AppendLine("   AND FUN_ID = :funId");

                        var updateParams = BuildFunParams(updateEntity);
                        updateParams.Remove("createUser");

                        await conn.ExecuteAsync(sb.ToString(), updateParams, tran);

                        // 同步功能按鍵（簡化版：先記 LOG → 全刪 → 重插 → 記 LOG）
                        if (buttons != null)
                        {
                            await SyncFunctionButtons(conn, tran, updateEntity.AP_ID, updateEntity.FUN_ID, buttons, loginUserId);
                        }

                        // 新增操作紀錄到 IAMCO_FUN_LOG
                        await InsertFunLog(conn, tran, updateEntity.AP_ID, updateEntity.FUN_ID, loginUserId, LogKind.Update);
                    });
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"UpdateFunction 更新失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 刪除功能權利(刪除所有的相關聯的Table)
        /// IAMCO_FUN / IAMCO_FUN_BTN 先記 LOG 後刪；
        /// 舊 REL 表(IAMNO_REL_ROLE_FUN / IAMNO_REL_USER_FUN)過渡期照舊連動刪除 TODO(待確認#5)
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="functionIds">功能權利代碼清單</param>
        /// <param name="loginUserId">登入者代碼</param>
        /// <returns></returns>
        public async Task<bool> DeleteAllRelativeFunctions(string systemId, List<string> functionIds, string loginUserId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteAllRelativeFunctions");
            using (ScopeContext.PushProperty("DeleteAllRelativeFunctions", "刪除功能權利與相關資料"))
            {
                try
                {
                    if (!functionIds?.Any() == true)
                    {
                        return false;
                    }

                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        // 先記後刪，保留刪除前的資料快照
                        foreach (var funId in functionIds)
                        {
                            await InsertFunLog(conn, tran, systemId, funId, loginUserId, LogKind.Delete);
                            await InsertFunBtnLog(conn, tran, systemId, funId, loginUserId, LogKind.Delete);
                        }

                        await DeleteFunctionButtons(conn, tran, systemId, functionIds);
                        await DeleteFunction(conn, tran, systemId, functionIds);
                        await DeleteRelRolFun(conn, tran, systemId, functionIds);
                        await DeleteRelUserFun(conn, tran, systemId, functionIds);
                    });
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"DeleteAllRelativeFunctions 刪除失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 刪除前確認功能代碼影響
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="functionId">功能權利代碼</param>
        /// <returns></returns>
        public async Task<IEnumerable<FunEntity>> CheckBeforeDelete(string systemId, string functionId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CheckBeforeDelete");
            using (ScopeContext.PushProperty("CheckBeforeDelete", "刪除前確認功能代碼影響"))
            {
                try
                {
                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                                        @"SELECT FUN_ID
                                               , PARENT_FUN_ID
                                               , FUN_NAME
                                               , FUN_DESC
                                               , FUN_PATH
                                               , REMOTE_CALL
                                               , LEVEL
                                            FROM IAMCO_FUN
                                           WHERE AP_ID = :SystemId
                                             AND FUN_ID <> 'ROOT'
                                      START WITH FUN_ID = :functionId
                                      CONNECT BY PRIOR FUN_ID = PARENT_FUN_ID
                               ORDER SIBLINGS BY FUN_ID",
                            new[] { new OracleParameter("SystemId", systemId),
                                    new OracleParameter("functionId", functionId)}
                            , _nLogger, "CheckBeforeDelete");

                    var entityList = dictList
                        .Select(dict => _entityHelper.Convert<FunEntity>(dict))
                        .ToList();

                    return entityList;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"CheckBeforeDelete 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 驗證父功能代號是否存在並取得詳細資訊
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="parentFunctionId">父功能代號</param>
        /// <returns></returns>
        public async Task<FunEntity?> CheckParentFunctionExists(string systemId, string parentFunctionId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CheckParentFunctionExists");
            using (ScopeContext.PushProperty("CheckParentFunctionExists", "驗證父功能代號是否存在"))
            {
                try
                {
                    var sql = @"SELECT * FROM IAMCO_FUN
                                        WHERE AP_ID = :systemId
                                          AND FUN_ID = :parentFunctionId";

                    var parameters = new[]
                    {
                        new OracleParameter("systemId", systemId),
                        new OracleParameter("parentFunctionId", parentFunctionId)
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                        sql, parameters, _nLogger, "CheckParentFunctionExists");

                    var dict = dictList.FirstOrDefault();

                    if (dict == null)
                    {
                        return null;
                    }

                    return _entityHelper.Convert<FunEntity>(dict);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError("CheckParentFunctionExists 發生例外: SystemId={SystemId}, ParentFunctionId={ParentFunctionId}, Error={Error}",
                        systemId, parentFunctionId, ex.ToString());
                    throw;
                }
            }
        }

        /// <summary>
        /// 獲取功能階層資料（樹狀圖用；取代共用層讀舊表的 GetFunctionHierarchyData）
        /// </summary>
        /// <param name="systemId">系統代號</param>
        /// <returns></returns>
        public async Task<IEnumerable<FunEntity>> GetFunctionHierarchyData(string systemId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetFunctionHierarchyData");
            using (ScopeContext.PushProperty("GetFunctionHierarchyData", "獲取功能階層資料"))
            {
                try
                {
                    var sql = @"SELECT AP_ID
                                     , FUN_ID
                                     , FUN_NAME
                                     , PARENT_FUN_ID
                                     , IS_VISIBLE
                                     , FUN_PATH
                                     , FUN_DESC
                                     , SORT_ORDER
                                     , USED_BY
                                     , REMOTE_CALL
                                  FROM IAMCO_FUN
                                 WHERE AP_ID = :SystemId
                              ORDER BY FUN_ID";

                    var parameters = new[] { new OracleParameter("SystemId", systemId) };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                        sql, parameters, _nLogger, "GetFunctionHierarchyData");

                    return dictList.Select(dict => _entityHelper.Convert<FunEntity>(dict)).ToList();
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, "GetFunctionHierarchyData 發生例外: SystemId={SystemId}", systemId);
                    throw;
                }
            }
        }

        /// <summary>
        /// 獲取首層目錄選項
        /// </summary>
        /// <param name="systemId">系統代號</param>
        /// <returns>首層目錄選項</returns>
        public async Task<IEnumerable<FunEntity>> GetFirstFolderOptions(string systemId)
        {

            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetFirstFolderOptions");
            using (ScopeContext.PushProperty("GetFirstFolderOptions", "獲取首層目錄選項"))
            {
                try
                {
                    var sql = @"
                    SELECT FUN_ID
                         , FUN_NAME
                         , FUN_DESC
                      FROM IAMCO_FUN
                     WHERE AP_ID = :SystemId
                       AND PARENT_FUN_ID = 'ROOT'
                       AND IS_VISIBLE = 'Y'
                  ORDER BY SORT_ORDER
                         , FUN_ID";

                    var parameters = new OracleParameter[]
                    {
                    new("SystemId", systemId)
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                        sql, parameters, _nLogger, "GetFirstFolderOptions");

                    return dictList.Select(dict => _entityHelper.Convert<FunEntity>(dict));
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, "GetFirstFolderOptions 發生例外: SystemId={SystemId}, Error={Error}", systemId, ex.ToString());
                    throw;
                }
            }
        }

        /// <summary>
        /// 獲取程式路徑清單
        /// </summary>
        /// <param name="systemId">系統代號</param>
        /// <returns>程式路徑清單</returns>
        public async Task<IEnumerable<FunEntity>> GetProgramPaths(string systemId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetProgramPaths");
            using (ScopeContext.PushProperty("GetProgramPaths", "獲取程式路徑清單"))
            {
                try
                {
                    var sql = @"
                    SELECT FUN_ID
                         , FUN_NAME
                         , FUN_PATH
                         , PARENT_FUN_ID
                      FROM IAMCO_FUN
                     WHERE AP_ID = :SystemId
                       AND FUN_PATH IS NOT NULL
                  ORDER BY PARENT_FUN_ID
                         , SORT_ORDER
                         , FUN_ID";

                    var parameters = new[]
                    {
                        new OracleParameter("SystemId", systemId),
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                        sql, parameters, _nLogger, "GetProgramPaths");

                    return dictList.Select(dict => _entityHelper.Convert<FunEntity>(dict));
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError("GetProgramPaths 發生例外: SystemId={SystemId}, Error={Error}",
                        systemId, ex.ToString());
                    throw;
                }
            }
        }

        /// <summary>
        /// 查詢使用特定功能的角色清單（過渡期仍讀舊 REL 表）TODO(待確認#5)
        /// </summary>
        /// <param name="systemId">系統代號</param>
        /// <param name="functionId">功能代號</param>
        /// <returns>使用該功能的角色清單</returns>
        public async Task<IEnumerable<RoleByFunctionEntity>> GetRolesByFunction(string systemId, string functionId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetRolesByFunction");
            using (ScopeContext.PushProperty("GetRolesByFunction", "查詢使用特定功能的角色清單"))
            {
                try
                {
                    var sql = @"
                    SELECT a.ROLE_ID
                         , b.ROLE_NAME
                         , a.SYSTEM_CODE
                         , a.FUN_ID
                      FROM IAMNO_REL_ROLE_FUN a
                         , IAMNO_ROLE b
                     WHERE a.SYSTEM_CODE = :SystemId
                       AND a.FUN_ID = :functionId
                       AND a.ROLE_ID = b.ROLE_ID(+)
                  ORDER BY a.ROLE_ID";

                    var parameters = new[]
                    {
                        new OracleParameter("SystemId", systemId),
                        new OracleParameter("functionId", functionId)
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                        sql, parameters, _nLogger, "GetRolesByFunction");

                    return dictList.Select(dict => _entityHelper.Convert<RoleByFunctionEntity>(dict));
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError("GetRolesByFunction 發生例外: SystemId={SystemId}, FunctionId={FunctionId}, Error={Error}",
                        systemId, functionId, ex.ToString());
                    throw;
                }
            }
        }

        #region S04 CSV 匯入（維持讀寫舊表 IAMNO_FUNCTION）TODO(待確認#7)

        /// <summary>
        /// 取得指定系統的所有功能資料（舊表；僅供 S04 CSV 匯入重複檢查）
        /// </summary>
        public async Task<IEnumerable<FunctionEntity>> GetFunctionsBySystem(string systemId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetFunctionsBySystem");
            using (ScopeContext.PushProperty("GetFunctionsBySystem", "取得系統所有功能資料"))
            {
                try
                {
                    var sql = @"SELECT SYSTEM_CODE, FUN_ID, FUN_NAME, PARENT_FUN_ID, FUN_VISIBLE,
                                       IS_SINGLE_AUTH, PRG_PATH, SORT_ORDER, TARGET_USER_MARK,
                                       REMOTE_CALL_FLAG, FUN_DESC, TXT_DATE, TXT_USER_ID
                                FROM IAMNO_FUNCTION
                                WHERE SYSTEM_CODE = :SystemId
                                ORDER BY FUN_ID";

                    var parameters = new[] { new OracleParameter("SystemId", systemId) };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "GetFunctionsBySystem");

                    return dictList.Select(dict => _entityHelper.Convert<FunctionEntity>(dict)).ToList();
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, "GetFunctionsBySystem 發生例外: SystemId={SystemId}", systemId);
                    throw;
                }
            }
        }

        /// <summary>
        /// 批次插入功能資料（舊表；僅供 S04 CSV 匯入）
        /// 參考 VB.NET: IAMICommonLib.vb 的 IamiFunIMPORT 方法中的 INSERT INTO IAMNO_FUNCTION (第3689-3708行)
        /// </summary>
        public async Task<bool> BatchInsertFunctions(List<FunctionEntity> functions)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-BatchInsertFunctions");
            using (ScopeContext.PushProperty("BatchInsertFunctions", "批次插入功能資料"))
            {
                try
                {
                    if (!functions.Any()) return true;

                    var sb = new StringBuilder();
                    sb.AppendLine("INSERT INTO IAMNO_FUNCTION (");
                    sb.AppendLine("  SYSTEM_CODE,");
                    sb.AppendLine("  BUS_CODE,");
                    sb.AppendLine("  FUN_ID,");
                    sb.AppendLine("  FUN_NAME,");
                    sb.AppendLine("  FUN_CATEGORY,");
                    sb.AppendLine("  FUN_VISIBLE,");
                    sb.AppendLine("  PRG_PATH,");
                    sb.AppendLine("  PARENT_FUN_ID,");
                    sb.AppendLine("  SORT_ORDER,");
                    sb.AppendLine("  IS_SINGLE_AUTH,");
                    sb.AppendLine("  TARGET_USER_MARK,");
                    sb.AppendLine("  REMOTE_CALL_FLAG,");
                    sb.AppendLine("  FUN_DESC,");
                    sb.AppendLine("  TXT_DATE,");
                    sb.AppendLine("  TXT_USER_ID,");
                    sb.AppendLine("  CREATE_DATE,");
                    sb.AppendLine("  CREATE_USER_ID");
                    sb.AppendLine(") VALUES (");
                    sb.AppendLine("  :SYSTEM_CODE,");
                    sb.AppendLine("  :BUS_CODE,");
                    sb.AppendLine("  :FUN_ID,");
                    sb.AppendLine("  :FUN_NAME,");
                    sb.AppendLine("  :FUN_CATEGORY,");
                    sb.AppendLine("  :FUN_VISIBLE,");
                    sb.AppendLine("  :PRG_PATH,");
                    sb.AppendLine("  :PARENT_FUN_ID,");
                    sb.AppendLine("  :SORT_ORDER,");
                    sb.AppendLine("  :IS_SINGLE_AUTH,");
                    sb.AppendLine("  :TARGET_USER_MARK,");
                    sb.AppendLine("  :REMOTE_CALL_FLAG,");
                    sb.AppendLine("  :FUN_DESC,");
                    sb.AppendLine("  SYSDATE,");
                    sb.AppendLine("  :TXT_USER_ID,");
                    sb.AppendLine("  SYSDATE,");
                    sb.AppendLine("  :CREATE_USER_ID");
                    sb.AppendLine(")");

                    var sql = sb.ToString();
                    bool success = false;
                    await _oracleTraceHelper.ExecuteTransactionAsync(async (connection, transaction) =>
                    {
                        // 批次插入所有功能資料 - 使用 Dapper 的批次功能
                        var affectedRows = await connection.ExecuteAsync(sql, functions, transaction);
                        success = affectedRows > 0;
                    });

                    return success;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, "BatchInsertFunctions 發生例外");
                    return false;
                }
            }
        }

        #endregion

        #region 私有方法（交易內操作）

        /// <summary>
        /// 組 IAMCO_FUN INSERT/UPDATE 共用參數（空字串一律轉 DBNull）
        /// </summary>
        private static Dictionary<string, object> BuildFunParams(FunEntity entity)
        {
            static object? V(string? value) => string.IsNullOrEmpty(value) ? null : value;

            return new Dictionary<string, object>
            {
                { "apId", entity.AP_ID },
                { "funId", entity.FUN_ID },
                { "funName", entity.FUN_NAME },
                { "funPath", V(entity.FUN_PATH) },
                { "parentFunId", entity.PARENT_FUN_ID },
                { "funDesc", V(entity.FUN_DESC) },
                { "ouId", V(entity.OU_ID) },
                { "mgrOuId0", V(entity.MGR_OU_ID0) },
                { "mgrOuId1", V(entity.MGR_OU_ID1) },
                { "mgrOuId2", V(entity.MGR_OU_ID2) },
                { "mgrOuId3", V(entity.MGR_OU_ID3) },
                { "mgrOuId4", V(entity.MGR_OU_ID4) },
                { "mgrOuId5", V(entity.MGR_OU_ID5) },
                { "mgrOuId6", V(entity.MGR_OU_ID6) },
                { "usedBy", V(entity.USED_BY) },
                { "isSingleAuth", V(entity.IS_SINGLE_AUTH) },
                { "isVisible", V(entity.IS_VISIBLE) },
                { "remoteCall", V(entity.REMOTE_CALL) },
                { "remoteSubSys", V(entity.REMOTE_SUB_SYS) },
                { "remoteFunId", V(entity.REMOTE_FUN_ID) },
                { "sortOrder", V(entity.SORT_ORDER) },
                { "auditType", entity.AUDIT_TYPE },
                { "auditLevel", V(entity.AUDIT_LEVEL) },
                { "auditReason", V(entity.AUDIT_REASON) },
                { "auditExpand1", V(entity.AUDIT_EXPAND1) },
                { "auditExpand2", V(entity.AUDIT_EXPAND2) },
                { "auditExpand3", V(entity.AUDIT_EXPAND3) },
                { "subSys", V(entity.SUB_SYS) },
                { "mgrData", V(entity.MGR_DATA) },
                { "createUser", V(entity.CREATE_USER) },
                { "txtUser", V(entity.TXT_USER) }
            };
        }

        /// <summary>
        /// 同步功能按鍵（簡化版：既有列記 D LOG → 全刪 → 重插 → 記 C LOG）
        /// </summary>
        private async Task SyncFunctionButtons(OracleConnection connection, OracleTransaction transaction,
            string systemId, string functionId, List<FunBtnEntity> buttons, string loginUserId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-SyncFunctionButtons");
            using (ScopeContext.PushProperty("SyncFunctionButtons", "同步功能按鍵"))
            {
                try
                {
                    // 既有按鍵先記 LOG 再整批刪除
                    await InsertFunBtnLog(connection, transaction, systemId, functionId, loginUserId, LogKind.Delete);

                    await connection.ExecuteAsync(
                        "DELETE FROM IAMCO_FUN_BTN WHERE AP_ID = :SystemId AND FUN_ID = :funId",
                        new { SystemId = systemId, funId = functionId }, transaction);

                    if (buttons.Count == 0)
                    {
                        return;
                    }

                    var insertSql = @"INSERT INTO IAMCO_FUN_BTN (
                                          AP_ID, FUN_ID, BTN_ID, BTN_NAME, SORT_ORDER,
                                          CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER
                                      ) VALUES (
                                          :apId, :funId, :btnId, :btnName, :sortOrder,
                                          SYSDATE, :createUser, SYSDATE, :txtUser
                                      )";

                    foreach (var btn in buttons)
                    {
                        await connection.ExecuteAsync(insertSql, new Dictionary<string, object>
                        {
                            { "apId", systemId },
                            { "funId", functionId },
                            { "btnId", btn.BTN_ID },
                            { "btnName", btn.BTN_NAME },
                            { "sortOrder", btn.SORT_ORDER },
                            { "createUser", loginUserId },
                            { "txtUser", loginUserId }
                        }, transaction);
                    }

                    // 重插完成後記一批新增 LOG
                    await InsertFunBtnLog(connection, transaction, systemId, functionId, loginUserId, LogKind.Create);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"SyncFunctionButtons 失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 新增操作紀錄到 IAMCO_FUN_LOG（比照 1010 IAMCO_APP_LOG 寫法；LOG_DATE 無預設值，程式給 SYSDATE）
        /// </summary>
        private async Task InsertFunLog(OracleConnection connection, OracleTransaction transaction,
            string systemId, string functionId, string loginUserId, string action)
        {
            try
            {
                const string sql = @"
                                INSERT INTO IAMCO_FUN_LOG
                                (
                                    AP_ID, FUN_ID, FUN_NAME, FUN_PATH, PARENT_FUN_ID, FUN_DESC,
                                    OU_ID, MGR_OU_ID0, MGR_OU_ID1, MGR_OU_ID2, MGR_OU_ID3,
                                    MGR_OU_ID4, MGR_OU_ID5, MGR_OU_ID6,
                                    USED_BY, IS_SINGLE_AUTH, IS_VISIBLE,
                                    REMOTE_CALL, REMOTE_SUB_SYS, REMOTE_FUN_ID,
                                    SORT_ORDER, AUDIT_TYPE, AUDIT_LEVEL, AUDIT_REASON,
                                    AUDIT_EXPAND1, AUDIT_EXPAND2, AUDIT_EXPAND3,
                                    SUB_SYS, MGR_DATA, RENAME_SYS, RENAME_DATA, DATA_SOURCE,
                                    CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER,
                                    TXT_MARK, LOG_USER, LOG_DATE
                                )
                                SELECT
                                    AP_ID, FUN_ID, FUN_NAME, FUN_PATH, PARENT_FUN_ID, FUN_DESC,
                                    OU_ID, MGR_OU_ID0, MGR_OU_ID1, MGR_OU_ID2, MGR_OU_ID3,
                                    MGR_OU_ID4, MGR_OU_ID5, MGR_OU_ID6,
                                    USED_BY, IS_SINGLE_AUTH, IS_VISIBLE,
                                    REMOTE_CALL, REMOTE_SUB_SYS, REMOTE_FUN_ID,
                                    SORT_ORDER, AUDIT_TYPE, AUDIT_LEVEL, AUDIT_REASON,
                                    AUDIT_EXPAND1, AUDIT_EXPAND2, AUDIT_EXPAND3,
                                    SUB_SYS, MGR_DATA, RENAME_SYS, RENAME_DATA, DATA_SOURCE,
                                    CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER,
                                    :TXT_MARK, :LOG_USER_ID, SYSDATE
                                FROM IAMCO_FUN
                                WHERE AP_ID = :AP_ID
                                  AND FUN_ID = :FUN_ID";

                using var cmd = connection.CreateCommand();

                cmd.Transaction = transaction;
                cmd.CommandText = sql;
                cmd.BindByName = true;

                cmd.Parameters.Add(new OracleParameter("TXT_MARK", OracleDbType.Varchar2) { Value = action });
                cmd.Parameters.Add(new OracleParameter("LOG_USER_ID", OracleDbType.Varchar2) { Value = loginUserId });
                cmd.Parameters.Add(new OracleParameter("AP_ID", OracleDbType.Varchar2) { Value = systemId });
                cmd.Parameters.Add(new OracleParameter("FUN_ID", OracleDbType.Varchar2) { Value = functionId });

                var affectedRows = await cmd.ExecuteNonQueryAsync();
                if (affectedRows <= 0)
                {
                    throw new InvalidOperationException($"InsertFunLog 新增失敗，未寫入任何 LOG 資料。AP_ID={systemId}, FUN_ID={functionId}, Action={action}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"InsertFunLog 新增失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 新增操作紀錄到 IAMCO_FUN_BTN_LOG（該功能現有全部按鍵的快照；LOG_DATE 無預設值，程式給 SYSDATE）
        /// </summary>
        private async Task InsertFunBtnLog(OracleConnection connection, OracleTransaction transaction,
            string systemId, string functionId, string loginUserId, string action)
        {
            try
            {
                const string sql = @"
                                INSERT INTO IAMCO_FUN_BTN_LOG
                                (
                                    AP_ID, FUN_ID, BTN_ID, BTN_NAME, SORT_ORDER,
                                    CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER,
                                    TXT_MARK, LOG_USER, LOG_DATE
                                )
                                SELECT
                                    AP_ID, FUN_ID, BTN_ID, BTN_NAME, SORT_ORDER,
                                    CREATE_DATE, CREATE_USER, TXT_DATE, TXT_USER,
                                    :TXT_MARK, :LOG_USER_ID, SYSDATE
                                FROM IAMCO_FUN_BTN
                                WHERE AP_ID = :AP_ID
                                  AND FUN_ID = :FUN_ID";

                using var cmd = connection.CreateCommand();

                cmd.Transaction = transaction;
                cmd.CommandText = sql;
                cmd.BindByName = true;

                cmd.Parameters.Add(new OracleParameter("TXT_MARK", OracleDbType.Varchar2) { Value = action });
                cmd.Parameters.Add(new OracleParameter("LOG_USER_ID", OracleDbType.Varchar2) { Value = loginUserId });
                cmd.Parameters.Add(new OracleParameter("AP_ID", OracleDbType.Varchar2) { Value = systemId });
                cmd.Parameters.Add(new OracleParameter("FUN_ID", OracleDbType.Varchar2) { Value = functionId });

                await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"InsertFunBtnLog 新增失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 刪除功能按鍵資料
        /// </summary>
        private async Task DeleteFunctionButtons(OracleConnection connection, OracleTransaction transaction, string systemId, List<string> functionIds)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteFunctionButtons");
            using (ScopeContext.PushProperty("DeleteFunctionButtons", "刪除功能按鍵資料"))
            {
                try
                {
                    var inClause = string.Join(",", functionIds.Select((_, i) => $":funId{i}"));
                    var sql = $@"DELETE FROM IAMCO_FUN_BTN WHERE AP_ID = :SystemId AND FUN_ID IN ({inClause})";
                    var deleteParams = CreateParametersForDapper(systemId, functionIds);

                    await connection.ExecuteAsync(sql, deleteParams, transaction);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"DeleteFunctionButtons 刪除失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 刪除功能資料
        /// </summary>
        private async Task DeleteFunction(OracleConnection connection, OracleTransaction transaction, string systemId, List<string> functionIds)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteSystemFunction");
            using (ScopeContext.PushProperty("DeleteSystemFunction", "刪除系統功能權利"))
            {
                try
                {
                    var inClause = string.Join(",", functionIds.Select((_, i) => $":funId{i}"));
                    var sql = $@"DELETE FROM IAMCO_FUN WHERE AP_ID = :SystemId AND FUN_ID IN ({inClause})";
                    var deleteParams = CreateParametersForDapper(systemId, functionIds);

                    await connection.ExecuteAsync(sql, deleteParams, transaction);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"DeleteSystemFunction 刪除失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 刪除角色功能關聯資料（舊表，過渡期照舊）TODO(待確認#5)
        /// </summary>
        private async Task DeleteRelRolFun(OracleConnection connection, OracleTransaction transaction, string systemId, List<string> functionIds)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteRelRolFun");
            using (ScopeContext.PushProperty("DeleteRelRolFun", "刪除角色功能關聯"))
            {
                try
                {
                    var inClause = string.Join(",", functionIds.Select((_, i) => $":funId{i}"));
                    var sql = $@"DELETE FROM IAMNO_REL_ROLE_FUN WHERE SYSTEM_CODE = :SystemId AND FUN_ID IN ({inClause})";
                    var deleteParams = CreateParametersForDapper(systemId, functionIds);

                    await connection.ExecuteAsync(sql, deleteParams, transaction);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"DeleteRelRolFun 刪除失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 刪除使用者功能關聯資料（舊表，過渡期照舊）TODO(待確認#5)
        /// </summary>
        private async Task DeleteRelUserFun(OracleConnection connection, OracleTransaction transaction, string systemId, List<string> functionIds)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteRelUserFun");
            using (ScopeContext.PushProperty("DeleteRelUserFun", "刪除使用者功能關聯資料"))
            {
                try
                {
                    var inClause = string.Join(",", functionIds.Select((_, i) => $":funId{i}"));
                    var sql = $@"DELETE FROM IAMNO_REL_USER_FUN WHERE SYSTEM_CODE = :SystemId AND FUN_ID IN ({inClause})";
                    var deleteParams = CreateParametersForDapper(systemId, functionIds);

                    await connection.ExecuteAsync(sql, deleteParams, transaction);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"DeleteRelUserFun 刪除失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        private object CreateParametersForDapper(string systemId, List<string> functionIds)
        {
            var parameters = new Dictionary<string, object>
            {
                { "SystemId", systemId }
            };

            for (int i = 0; i < functionIds.Count; i++)
            {
                parameters.Add($"funId{i}", functionIds[i]);
            }

            return parameters;
        }

        #region CSV 批次匯入操作
        /// <summary>
        /// 批次匯入程式功能
        /// </summary>
        /// <param name="importList">匯入資料清單</param>
        /// <param name="loginUserId">登入使用者代碼</param>
        /// <returns>實際處理筆數，-1 表示失敗</returns>
        public async Task<bool> ImportFunFromCSV( List<FunEntity> importList, LoginContext loginContext)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-ImportFunFromCSV");
            using (ScopeContext.PushProperty("ImportFunFromCSV", "批次匯入程式功能"))
            {
                try
                {
                    _nLogger.Info("開始批次匯入程式功能，資料筆數={Count}", importList.Count);

                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        // 寫入主表
                        await InsertFunList(conn, tran, importList, loginContext);

                        // 寫入LOG表
                        await InsertFunLogList(conn, tran, importList, loginContext, LogKind.Create);
                    });
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _nLogger.Error(ex, "1020 ImportFunFromCSV 批次匯入程式功能失敗 Message:{Message}, Inner:{InnerException}", ex.ToString(), ex.InnerException);
                    throw;
                }
            }
        }

        /// <summary>
        /// 批次新增程式功能主表
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="AddFunDto"></param>
        public async Task<bool> InsertFunList(OracleConnection connection, OracleTransaction transaction, List<FunEntity> AddFunDto, LoginContext loginContext)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertFunList");
            using (ScopeContext.PushProperty("InsertFunList", "批次新增程式功能"))
            {
                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("INSERT INTO IAMCO_FUN (");
                    sb.AppendLine("            AP_ID");
                    sb.AppendLine("          , FUN_ID");
                    sb.AppendLine("          , FUN_NAME");
                    sb.AppendLine("          , FUN_PATH");
                    sb.AppendLine("          , PARENT_FUN_ID");
                    sb.AppendLine("          , FUN_DESC");
                    sb.AppendLine("          , OU_ID");
                    sb.AppendLine("          , MGR_OU_ID0");
                    sb.AppendLine("          , MGR_OU_ID1");
                    sb.AppendLine("          , MGR_OU_ID2");
                    sb.AppendLine("          , MGR_OU_ID3");
                    sb.AppendLine("          , MGR_OU_ID4");
                    sb.AppendLine("          , MGR_OU_ID5");
                    sb.AppendLine("          , MGR_OU_ID6");
                    sb.AppendLine("          , USED_BY");
                    sb.AppendLine("          , IS_SINGLE_AUTH");
                    sb.AppendLine("          , IS_VISIBLE");
                    sb.AppendLine("          , REMOTE_CALL");
                    sb.AppendLine("          , REMOTE_SUB_SYS");
                    sb.AppendLine("          , REMOTE_FUN_ID");
                    sb.AppendLine("          , SORT_ORDER");
                    sb.AppendLine("          , AUDIT_TYPE");
                    sb.AppendLine("          , AUDIT_LEVEL");
                    sb.AppendLine("          , AUDIT_REASON");
                    sb.AppendLine("          , AUDIT_EXPAND1");
                    sb.AppendLine("          , AUDIT_EXPAND2");
                    sb.AppendLine("          , AUDIT_EXPAND3");
                    sb.AppendLine("          , SUB_SYS");
                    sb.AppendLine("          , CREATE_DATE");
                    sb.AppendLine("          , CREATE_USER");
                    sb.AppendLine("          , TXT_DATE");
                    sb.AppendLine("          , TXT_USER");
                    sb.AppendLine(") VALUES (");
                    sb.AppendLine("            :apId");
                    sb.AppendLine("          , :funId");
                    sb.AppendLine("          , :funName");
                    sb.AppendLine("          , :funPath");
                    sb.AppendLine("          , :parentFunId");
                    sb.AppendLine("          , :funDesc");
                    sb.AppendLine("          , :ouId");
                    sb.AppendLine("          , :mgrOuId0");
                    sb.AppendLine("          , :mgrOuId1");
                    sb.AppendLine("          , :mgrOuId2");
                    sb.AppendLine("          , :mgrOuId3");
                    sb.AppendLine("          , :mgrOuId4");
                    sb.AppendLine("          , :mgrOuId5");
                    sb.AppendLine("          , :mgrOuId6");
                    sb.AppendLine("          , :usedBy");
                    sb.AppendLine("          , :isSingleAuth");
                    sb.AppendLine("          , :isVisible");
                    sb.AppendLine("          , :remoteCall");
                    sb.AppendLine("          , :remoteSubSys");
                    sb.AppendLine("          , :remoteFunId");
                    sb.AppendLine("          , :sortOrder");
                    sb.AppendLine("          , :auditType");
                    sb.AppendLine("          , :auditLevel");
                    sb.AppendLine("          , :auditReason");
                    sb.AppendLine("          , :auditExpand1");
                    sb.AppendLine("          , :auditExpand2");
                    sb.AppendLine("          , :auditExpand3");
                    sb.AppendLine("          , :subSys");
                    sb.AppendLine("          , SYSDATE");
                    sb.AppendLine("          , :createUser");
                    sb.AppendLine("          , SYSDATE");
                    sb.AppendLine("          , :txtUser)");

                    using (var command = connection.CreateCommand())
                    {
                        command.Transaction = transaction;
                        command.CommandText = sb.ToString();
                        command.BindByName = true;
                        command.ArrayBindCount = AddFunDto.Count;

                        command.Parameters.Add("apId", OracleDbType.Varchar2, AddFunDto.Select(d => d.AP_ID).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("funId", OracleDbType.Varchar2, AddFunDto.Select(d => d.FUN_ID).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("funName", OracleDbType.Varchar2, AddFunDto.Select(d => d.FUN_NAME).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("funPath", OracleDbType.Varchar2, AddFunDto.Select(d => d.FUN_PATH).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("parentFunId", OracleDbType.Varchar2, AddFunDto.Select(d => d.PARENT_FUN_ID).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("funDesc", OracleDbType.Varchar2, AddFunDto.Select(d => d.FUN_DESC).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("ouId", OracleDbType.Varchar2, AddFunDto.Select(d => d.OU_ID).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("mgrOuId0", OracleDbType.Varchar2, AddFunDto.Select(d => d.MGR_OU_ID0).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("mgrOuId1", OracleDbType.Varchar2, AddFunDto.Select(d => d.MGR_OU_ID1).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("mgrOuId2", OracleDbType.Varchar2, AddFunDto.Select(d => d.MGR_OU_ID2).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("mgrOuId3", OracleDbType.Varchar2, AddFunDto.Select(d => d.MGR_OU_ID3).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("mgrOuId4", OracleDbType.Varchar2, AddFunDto.Select(d => d.MGR_OU_ID4).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("mgrOuId5", OracleDbType.Varchar2, AddFunDto.Select(d => d.MGR_OU_ID5).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("mgrOuId6", OracleDbType.Varchar2, AddFunDto.Select(d => d.MGR_OU_ID6).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("usedBy", OracleDbType.Varchar2, AddFunDto.Select(d => d.USED_BY).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("isSingleAuth", OracleDbType.Varchar2, AddFunDto.Select(d => d.IS_SINGLE_AUTH).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("isVisible", OracleDbType.Varchar2, AddFunDto.Select(d => d.IS_VISIBLE).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("remoteCall", OracleDbType.Varchar2, AddFunDto.Select(d => d.REMOTE_CALL).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("remoteSubSys", OracleDbType.Varchar2, AddFunDto.Select(d => d.REMOTE_SUB_SYS).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("remoteFunId", OracleDbType.Varchar2, AddFunDto.Select(d => d.REMOTE_FUN_ID).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("sortOrder", OracleDbType.Varchar2, AddFunDto.Select(d => d.SORT_ORDER).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("auditType", OracleDbType.Varchar2, AddFunDto.Select(d => d.AUDIT_TYPE).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("auditLevel", OracleDbType.Varchar2, AddFunDto.Select(d => d.AUDIT_LEVEL).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("auditReason", OracleDbType.Varchar2, AddFunDto.Select(d => d.AUDIT_REASON).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("auditExpand1", OracleDbType.Varchar2, AddFunDto.Select(d => d.AUDIT_EXPAND1).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("auditExpand2", OracleDbType.Varchar2, AddFunDto.Select(d => d.AUDIT_EXPAND2).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("auditExpand3", OracleDbType.Varchar2, AddFunDto.Select(d => d.AUDIT_EXPAND3).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("subSys", OracleDbType.Varchar2, AddFunDto.Select(d => d.SUB_SYS).ToArray(), ParameterDirection.Input);
                        
                        command.Parameters.Add(new OracleParameter("createUser", OracleDbType.Varchar2, Enumerable.Repeat(loginContext.UserId, AddFunDto.Count).ToArray(), ParameterDirection.Input));
                        command.Parameters.Add(new OracleParameter("txtUser", OracleDbType.Varchar2, Enumerable.Repeat(loginContext.UserId, AddFunDto.Count).ToArray(), ParameterDirection.Input));

                        var affectedRows = await command.ExecuteNonQueryAsync();
                        if (affectedRows <= 0)
                        {
                            throw new InvalidOperationException($"InsertFunList 新增 IAMCO_FUN 失敗，未寫入任何資料。");
                        }
                    }

                    return true;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"InsertFunList 新增失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 批次新增程式功能紀錄表
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="AddFunDto"></param>
        /// <param name="Acton">記錄此次的步驟; I: 新增; D: 刪除; U: 更新;</param>
        public async Task<bool> InsertFunLogList(OracleConnection connection, OracleTransaction transaction, List<FunEntity> AddFunDto, LoginContext loginContext, string Acton)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertFunLogList");
            using (ScopeContext.PushProperty("InsertFunLogList", "批次新增程式功能紀錄"))
            {
                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("INSERT INTO IAMCO_FUN_LOG (");
                    sb.AppendLine("            AP_ID");
                    sb.AppendLine("          , FUN_ID");
                    sb.AppendLine("          , FUN_NAME");
                    sb.AppendLine("          , FUN_PATH");
                    sb.AppendLine("          , PARENT_FUN_ID");
                    sb.AppendLine("          , FUN_DESC");
                    sb.AppendLine("          , OU_ID");
                    sb.AppendLine("          , MGR_OU_ID0");
                    sb.AppendLine("          , MGR_OU_ID1");
                    sb.AppendLine("          , MGR_OU_ID2");
                    sb.AppendLine("          , MGR_OU_ID3");
                    sb.AppendLine("          , MGR_OU_ID4");
                    sb.AppendLine("          , MGR_OU_ID5");
                    sb.AppendLine("          , MGR_OU_ID6");
                    sb.AppendLine("          , USED_BY");
                    sb.AppendLine("          , IS_SINGLE_AUTH");
                    sb.AppendLine("          , IS_VISIBLE");
                    sb.AppendLine("          , REMOTE_CALL");
                    sb.AppendLine("          , REMOTE_SUB_SYS");
                    sb.AppendLine("          , REMOTE_FUN_ID");
                    sb.AppendLine("          , SORT_ORDER");
                    sb.AppendLine("          , AUDIT_TYPE");
                    sb.AppendLine("          , AUDIT_LEVEL");
                    sb.AppendLine("          , AUDIT_REASON");
                    sb.AppendLine("          , AUDIT_EXPAND1");
                    sb.AppendLine("          , AUDIT_EXPAND2");
                    sb.AppendLine("          , AUDIT_EXPAND3");
                    sb.AppendLine("          , SUB_SYS");
                    sb.AppendLine("          , MGR_DATA");
                    sb.AppendLine("          , RENAME_SYS");
                    sb.AppendLine("          , RENAME_DATA");
                    sb.AppendLine("          , DATA_SOURCE");
                    sb.AppendLine("          , CREATE_DATE");
                    sb.AppendLine("          , CREATE_USER");
                    sb.AppendLine("          , TXT_DATE");
                    sb.AppendLine("          , TXT_USER");
                    sb.AppendLine("          , TXT_MARK");
                    sb.AppendLine("          , LOG_USER");
                    sb.AppendLine("          , LOG_DATE");
                    sb.AppendLine(") SELECT ");
                    sb.AppendLine("            AP_ID");
                    sb.AppendLine("          , FUN_ID");
                    sb.AppendLine("          , FUN_NAME");
                    sb.AppendLine("          , FUN_PATH");
                    sb.AppendLine("          , PARENT_FUN_ID");
                    sb.AppendLine("          , FUN_DESC");
                    sb.AppendLine("          , OU_ID");
                    sb.AppendLine("          , MGR_OU_ID0");
                    sb.AppendLine("          , MGR_OU_ID1");
                    sb.AppendLine("          , MGR_OU_ID2");
                    sb.AppendLine("          , MGR_OU_ID3");
                    sb.AppendLine("          , MGR_OU_ID4");
                    sb.AppendLine("          , MGR_OU_ID5");
                    sb.AppendLine("          , MGR_OU_ID6");
                    sb.AppendLine("          , USED_BY");
                    sb.AppendLine("          , IS_SINGLE_AUTH");
                    sb.AppendLine("          , IS_VISIBLE");
                    sb.AppendLine("          , REMOTE_CALL");
                    sb.AppendLine("          , REMOTE_SUB_SYS");
                    sb.AppendLine("          , REMOTE_FUN_ID");
                    sb.AppendLine("          , SORT_ORDER");
                    sb.AppendLine("          , AUDIT_TYPE");
                    sb.AppendLine("          , AUDIT_LEVEL");
                    sb.AppendLine("          , AUDIT_REASON");
                    sb.AppendLine("          , AUDIT_EXPAND1");
                    sb.AppendLine("          , AUDIT_EXPAND2");
                    sb.AppendLine("          , AUDIT_EXPAND3");
                    sb.AppendLine("          , SUB_SYS");
                    sb.AppendLine("          , MGR_DATA");
                    sb.AppendLine("          , RENAME_SYS");
                    sb.AppendLine("          , RENAME_DATA");
                    sb.AppendLine("          , DATA_SOURCE");
                    sb.AppendLine("          , CREATE_DATE");
                    sb.AppendLine("          , CREATE_USER");
                    sb.AppendLine("          , TXT_DATE");
                    sb.AppendLine("          , TXT_USER");
                    sb.AppendLine("          , :TXT_MARK");
                    sb.AppendLine("          , :LOG_USER_ID");
                    sb.AppendLine("          , SYSDATE");
                    sb.AppendLine("  FROM IAMCO_FUN");
                    sb.AppendLine("  WHERE AP_ID = :AP_ID AND FUN_ID = :FUN_ID");

                    using (var command = connection.CreateCommand())
                    {
                        command.Transaction = transaction;
                        command.CommandText = sb.ToString();
                        command.BindByName = true;
                        command.ArrayBindCount = AddFunDto.Count;

                        command.Parameters.Add("AP_ID", OracleDbType.Varchar2, AddFunDto.Select(d => d.AP_ID).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("FUN_ID", OracleDbType.Varchar2, AddFunDto.Select(d => d.FUN_ID).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add(new OracleParameter("LOG_USER_ID", OracleDbType.Varchar2, Enumerable.Repeat(loginContext.UserId, AddFunDto.Count).ToArray(), ParameterDirection.Input));
                        command.Parameters.Add(new OracleParameter("TXT_MARK", OracleDbType.Varchar2, Enumerable.Repeat(Acton, AddFunDto.Count).ToArray(), ParameterDirection.Input));

                        var affectedRows = await command.ExecuteNonQueryAsync();
                        if (affectedRows <= 0)
                        {
                            throw new InvalidOperationException($"InsertFunLogList 新增 IAMCO_FUN_LOG 失敗，未寫入任何資料。");
                        }
                    }

                    return true;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"InsertFunLogList 新增失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 批次匯入程式對應按鈕功能
        /// </summary>
        /// <param name="importList">匯入資料清單</param>
        /// <param name="loginContext">登入使用者資訊</param>
        /// <returns>實際處理筆數，-1 表示失敗</returns>
        public async Task<bool> ImportFunBtnFromCSV(List<FunBtnEntity> importList, LoginContext loginContext)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-ImportFunBtnFromCSV");
            using (ScopeContext.PushProperty("ImportFunBtnFromCSV", "批次匯入程式對應按鈕功能"))
            {
                try
                {
                    _nLogger.Info("開始批次匯入程式對應按鈕功能，資料筆數={Count}", importList.Count);

                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        // 寫入主表
                        await InsertFunBtnList(conn, tran, importList, loginContext);

                        // 寫入LOG表
                        await InsertFunBtnLogList(conn, tran, importList, loginContext, LogKind.Create);
                    });
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _nLogger.Error(ex, "1020 ImportFunBtnFromCSV 批次匯入程式對應按鈕功能失敗 Message:{Message}, Inner:{InnerException}", ex.ToString(), ex.InnerException);
                    throw;
                }
            }
        }

        /// <summary>
        /// 批次新增程式對應按鈕功能主表
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="AddDto"></param>
        public async Task<bool> InsertFunBtnList(OracleConnection connection, OracleTransaction transaction, List<FunBtnEntity> AddDto, LoginContext loginContext)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertFunBtnList");
            using (ScopeContext.PushProperty("InsertFunBtnList", "批次新增程式對應按鈕功能"))
            {
                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("INSERT INTO IAMCO_FUN_BTN (");
                    sb.AppendLine("            AP_ID");
                    sb.AppendLine("          , FUN_ID");
                    sb.AppendLine("          , BTN_ID");
                    sb.AppendLine("          , BTN_NAME");
                    sb.AppendLine("          , SORT_ORDER");
                    sb.AppendLine("          , CREATE_DATE");
                    sb.AppendLine("          , CREATE_USER");
                    sb.AppendLine("          , TXT_DATE");
                    sb.AppendLine("          , TXT_USER");
                    sb.AppendLine(") VALUES (");
                    sb.AppendLine("            :apId");
                    sb.AppendLine("          , :funId");
                    sb.AppendLine("          , :btnId");
                    sb.AppendLine("          , :btnName");
                    sb.AppendLine("          , :sortOrder");
                    sb.AppendLine("          , SYSDATE");
                    sb.AppendLine("          , :createUser");
                    sb.AppendLine("          , SYSDATE");
                    sb.AppendLine("          , :txtUser)");

                    using (var command = connection.CreateCommand())
                    {
                        command.Transaction = transaction;
                        command.CommandText = sb.ToString();
                        command.BindByName = true;
                        command.ArrayBindCount = AddDto.Count;

                        command.Parameters.Add("apId", OracleDbType.Varchar2, AddDto.Select(d => d.AP_ID).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("funId", OracleDbType.Varchar2, AddDto.Select(d => d.FUN_ID).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("btnId", OracleDbType.Varchar2, AddDto.Select(d => d.BTN_ID).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("btnName", OracleDbType.Varchar2, AddDto.Select(d => d.BTN_NAME).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("sortOrder", OracleDbType.Varchar2, AddDto.Select(d => d.SORT_ORDER).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add(new OracleParameter("createUser", OracleDbType.Varchar2, Enumerable.Repeat(loginContext.UserId, AddDto.Count).ToArray(), ParameterDirection.Input));
                        command.Parameters.Add(new OracleParameter("txtUser", OracleDbType.Varchar2, Enumerable.Repeat(loginContext.UserId, AddDto.Count).ToArray(), ParameterDirection.Input));

                        var affectedRows = await command.ExecuteNonQueryAsync();
                        if (affectedRows <= 0)
                        {
                            throw new InvalidOperationException($"InsertFunBtnList 新增 IAMCO_FUN_BTN 失敗，未寫入任何資料。");
                        }
                    }

                    return true;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"InsertFunBtnList 新增失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 批次新增程式對應按鈕功能紀錄表
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="AddDto"></param>
        /// <param name="Acton">記錄此次的步驟; I: 新增; D: 刪除; U: 更新;</param>
        public async Task<bool> InsertFunBtnLogList(OracleConnection connection, OracleTransaction transaction, List<FunBtnEntity> AddDto, LoginContext loginContext, string Acton)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertFunBtnLogList");
            using (ScopeContext.PushProperty("InsertFunBtnLogList", "批次新增程式對應按鈕功能紀錄表"))
            {
                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("INSERT INTO IAMCO_FUN_BTN_LOG (");
                    sb.AppendLine("            AP_ID");
                    sb.AppendLine("          , FUN_ID");
                    sb.AppendLine("          , BTN_ID");
                    sb.AppendLine("          , BTN_NAME");
                    sb.AppendLine("          , SORT_ORDER");
                    sb.AppendLine("          , CREATE_DATE");
                    sb.AppendLine("          , CREATE_USER");
                    sb.AppendLine("          , TXT_DATE");
                    sb.AppendLine("          , TXT_USER");
                    sb.AppendLine("          , TXT_MARK");
                    sb.AppendLine("          , LOG_USER");
                    sb.AppendLine("          , LOG_DATE");
                    sb.AppendLine(") SELECT ");
                    sb.AppendLine("            AP_ID");
                    sb.AppendLine("          , FUN_ID");
                    sb.AppendLine("          , BTN_ID");
                    sb.AppendLine("          , BTN_NAME");
                    sb.AppendLine("          , SORT_ORDER");
                    sb.AppendLine("          , CREATE_DATE");
                    sb.AppendLine("          , CREATE_USER");
                    sb.AppendLine("          , TXT_DATE");
                    sb.AppendLine("          , TXT_USER");
                    sb.AppendLine("          , :TXT_MARK");
                    sb.AppendLine("          , :LOG_USER_ID");
                    sb.AppendLine("          , SYSDATE");
                    sb.AppendLine("  FROM IAMCO_FUN_BTN");
                    sb.AppendLine("  WHERE AP_ID = :apId AND FUN_ID = :funId AND BTN_ID = :btnId");

                    using (var command = connection.CreateCommand())
                    {
                        command.Transaction = transaction;
                        command.CommandText = sb.ToString();
                        command.BindByName = true;
                        command.ArrayBindCount = AddDto.Count;

                        command.Parameters.Add("apId", OracleDbType.Varchar2, AddDto.Select(d => d.AP_ID).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("funId", OracleDbType.Varchar2, AddDto.Select(d => d.FUN_ID).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add("btnId", OracleDbType.Varchar2, AddDto.Select(d => d.BTN_ID).ToArray(), ParameterDirection.Input);
                        command.Parameters.Add(new OracleParameter("LOG_USER_ID", OracleDbType.Varchar2, Enumerable.Repeat(loginContext.UserId, AddDto.Count).ToArray(), ParameterDirection.Input));
                        command.Parameters.Add(new OracleParameter("TXT_MARK", OracleDbType.Varchar2, Enumerable.Repeat(Acton, AddDto.Count).ToArray(), ParameterDirection.Input));

                        var affectedRows = await command.ExecuteNonQueryAsync();
                        if (affectedRows <= 0)
                        {
                            throw new InvalidOperationException($"InsertFunBtnLogList 新增 IAMCO_FUN_BTN_LOG 失敗，未寫入任何資料。");
                        }
                    }

                    return true;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"InsertFunBtnLogList 新增失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        #endregion

        #endregion
    }
}
