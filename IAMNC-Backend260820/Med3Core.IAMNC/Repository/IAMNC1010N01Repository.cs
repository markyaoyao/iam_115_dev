using Dapper;
using Med3Core.IAMNC.Business.EF.Helper;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Domain.Enums;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using Oracle.ManagedDataAccess.Client;
using System.Diagnostics;
using System.Text;

namespace Med3Core.IAMNC.Repository
{
    public class IAMNC1010N01Repository : IIAMNC1010N01Repository
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<IAMNC1010N01Repository> _logger;
        private readonly IOracleTracingHelper _oracleTraceHelper;
        private readonly IDictionaryToEntityHelper _entityHelper;
        private readonly ActivitySource OracleDBActivitySource = new ActivitySource("OrcaleDbService");

        public IAMNC1010N01Repository(ILogger<IAMNC1010N01Repository> logger, IOracleTracingHelper oracleTraceHelper, IDictionaryToEntityHelper entityHelper)
        {
            _logger = logger;
            _oracleTraceHelper = oracleTraceHelper;
            _entityHelper = entityHelper;
        }

        /// <summary>
        /// 取得系統資訊
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="systemName">系統名稱</param>
        /// <returns></returns>
        public async Task<PagedEntityResult<AppEntity>> GetSystemInfo(string? systemId, string? systemName, int pageIndex, int pageSize)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetAuthorityRoleList");
            using (ScopeContext.PushProperty("GetSystemDetail", "取得系統資訊"))
            {
                try
                {
                    var offset = (pageIndex - 1) * pageSize;
                    var parameters = new[]
                    {
                        new OracleParameter("systemId", systemId ?? (object)DBNull.Value),
                        new OracleParameter("systemName", systemName ?? (object)DBNull.Value),
                        new OracleParameter("offset", offset),
                        new OracleParameter("pageSize", pageSize)
                    };

                    var sb = new StringBuilder();
                    sb.AppendLine("SELECT AP_ID");
                    sb.AppendLine("     , AP_NAME");
                    sb.AppendLine("     , AP_VER");
                    sb.AppendLine("     , AP_PATH");
                    sb.AppendLine("     , AP_LOGO");
                    sb.AppendLine("     , AP_DESC");
                    sb.AppendLine("     , VALID_S_DATE");
                    sb.AppendLine("     , VALID_E_DATE");
                    sb.AppendLine("     , CREATE_DATE");
                    sb.AppendLine("     , CREATE_USER");
                    sb.AppendLine("     , TXT_DATE");
                    sb.AppendLine("     , TXT_USER");
                    sb.AppendLine("     , COUNT(*) OVER() AS TOTAL_COUNT");
                    sb.AppendLine("  FROM IAMCO_APP");
                    sb.AppendLine(" WHERE (:systemId IS NULL OR AP_ID LIKE '%' || :systemId || '%')");
                    sb.AppendLine("   AND (:systemName IS NULL OR AP_NAME LIKE '%' || :systemName || '%')");
                    sb.AppendLine(" ORDER BY AP_ID"); // 舊表 SORT_ORDER 全為 NULL，實際排序本來就是系統代碼，行為不變
                    sb.AppendLine(" OFFSET :offset ROWS FETCH NEXT :pageSize ROWS ONLY");


                    string sql = sb.ToString();
                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                         sql, parameters, _nLogger, "GetSystemDetail");

                    int totalCount = 0;
                    if (dictList.Count > 0 && dictList[0].TryGetValue("TOTAL_COUNT", out var totalObj) && totalObj != null)
                    {
                        totalCount = Convert.ToInt32(totalObj);
                    }

                    var entityList = dictList
                                    .Select(dict => _entityHelper.Convert<AppEntity>(dict))
                                    .ToList();

                    return new PagedEntityResult<AppEntity>
                    {
                        TotalCount = totalCount,
                        Entity = entityList
                    };
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"GetSystemDetail 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }


        /// <summary>
        /// 新增系統與功能權利
        /// </summary>
        /// <param name="query"></param>
        /// <param name="loginUserId"></param>
        /// <param name="isFuncitonExists"></param>
        /// <returns></returns>
        public async Task<bool> CreateSystemAndFunction(SystemQuery query, string loginUserId, bool isFuncitonExists)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CreateSystemAndFunction");
            using (ScopeContext.PushProperty("CreateSystemAndFunction", "新增系統與功能權利"))
            {
                try
                {
                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                         
                        await CreateSystem(conn, tran, query, loginUserId);

                        // 新增操作紀錄到 IAMCO_APP_LOG
                        await InsertSystemLog(conn, tran, query.SystemId, loginUserId, LogKind.Create);

                        // 2026-08-12 SA 確認：1010 僅新增 IAMCO_APP，不建立或更新 FUNCTION/ROOT 權限。
                        // if (isFuncitonExists)
                        // {
                        //     await UpdateSystemFunction(conn, tran, query.SystemId, query.SystemName, loginUserId);
                        // }
                        // else
                        // {
                        //     await CreateSystemFunction(conn, tran, query.SystemId, query.SystemName, loginUserId);
                        // }
                    });

                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"CreateSystemAndFunction 新增失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 更新系統與功能權利
        /// </summary>
        /// <param name="query"></param>
        /// <param name="loginUserId"></param>
        /// <param name="isFuncitonExists"></param>
        /// <returns></returns>
        public async Task<bool> UpdateSystemAndFunction(SystemQuery query, string loginUserId, bool isFuncitonExists)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateSystemAndFunction");
            using (ScopeContext.PushProperty("UpdateSystemAndFunction", "更新系統與功能權利"))
            {
                try
                {
                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        await UpdateSystem(conn, tran, query, loginUserId);

                        // 新增操作紀錄到 IAMCO_APP_LOG
                        await InsertSystemLog(conn, tran, query.SystemId, loginUserId, LogKind.Update);

                        // 2026-08-12 SA 確認：1010 僅更新 IAMCO_APP，不更新 FUNCTION/ROOT 權限。
                        // if (isFuncitonExists)
                        // {
                        //     await UpdateSystemFunction(conn, tran, query.SystemId, query.SystemName, loginUserId);
                        // }
                    });

                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"UpdateSystemAndFunction 更新失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }


        /// <summary>
        /// 刪除系統與功能權利
        /// </summary>
        /// <param name="systemId"></param>
        /// <param name="loginUserId"></param>
        /// <param name="isFuncitonExists"></param>
        /// <returns></returns>
        public async Task<bool> DeleteSystemAndFunction(string systemId, string loginUserId, bool isFuncitonExists)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteSystemAndFunction");
            using (ScopeContext.PushProperty("DeleteSystemAndFunction", "刪除系統與功能權利"))
            {
                try
                {
                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        // 新增操作紀錄到 IAMCO_APP_LOG（先記後刪，保留刪除前的資料快照）
                        await InsertSystemLog(conn, tran, systemId, loginUserId, LogKind.Delete);

                        await DeleteSystem(conn, tran, systemId);

                        // 2026-08-12 SA 確認：1010 僅刪除 IAMCO_APP，不刪除 FUNCTION/ROOT 權限。
                        // if (isFuncitonExists)
                        // {
                        //     await DeleteSystemFunction(conn, tran, systemId);
                        // }
                    });

                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"DeleteSystemAndFunction 刪除失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 確認系統代碼是否存在
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <returns></returns>
        public async Task<bool> CheckSystemIdExists(string systemId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CheckIAMFunctionExists");
            using (ScopeContext.PushProperty("CheckSystemIDExists", "確認系統代碼是否存在"))
            {
                try
                {
                    var result = await _oracleTraceHelper.ExecuteScalarAsync(
                            @" SELECT COUNT(1) FROM IAMCO_APP WHERE AP_ID = :SystemId",
                            new[] { new OracleParameter("SystemId", systemId) });

                    _nLogger.Info("CheckSystemIdExists 執行完成, SystemId: {0}, 存在: {1}",
                     systemId, result != null && Convert.ToInt32(result) > 0);

                    return result != null && Convert.ToInt32(result) > 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"CheckSystemIDExists 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }


        /// <summary>
        /// 確認系統代碼是否包含功能權利
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <returns></returns>
        public async Task<bool> CheckFunctionExists(string systemId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CheckFunctionExists");
            using (ScopeContext.PushProperty("CheckFunctionExists", "確認系統代碼是否包含功能權利"))
            {
                try
                {
                    var result = await _oracleTraceHelper.ExecuteScalarAsync(
                            @" SELECT COUNT(1) FROM IAMNO_FUNCTION WHERE SYSTEM_CODE = :SystemId",
                            new[] { new OracleParameter("SystemId", systemId) });

                    _nLogger.Info("CheckFunctionExists 執行完成, SystemId: {0}, 存在: {1}",
                     systemId, result != null && Convert.ToInt32(result) > 0);

                    return result != null && Convert.ToInt32(result) > 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"CheckFunctionExists 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 新增系統
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        private async Task CreateSystem(OracleConnection connection, OracleTransaction transaction, SystemQuery query, string loginUserId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CreateSystem");

            using (ScopeContext.PushProperty("CreateSystem", "新增系統"))
            {
                try
                {
                    var sql = @" INSERT INTO IAMCO_APP (
                                             AP_ID
                                           , AP_NAME
                                           , AP_VER
                                           , AP_PATH
                                           , AP_LOGO
                                           , AP_DESC
                                           , VALID_S_DATE
                                           , VALID_E_DATE
                                           , CREATE_DATE
                                           , CREATE_USER
                                           , TXT_DATE
                                           , TXT_USER
                                  ) VALUES (
                                             :SystemId
                                           , :systemName
                                           , :systemVersion
                                           , :systemPrgPath
                                           , :systemIconPath
                                           , :systemDesc
                                           , TO_DATE(:activateStartDate,'YYYYMMDD')
                                           , TO_DATE(:activateEndDate,'YYYYMMDD')
                                           , SYSDATE
                                           , :createUserId
                                           , SYSDATE
                                           , :txtUserId
                                           )";



                    var param = new
                    {
                        systemId = query.SystemId,
                        systemName = query.SystemName,
                        systemVersion = query.SystemVersion,
                        systemPrgPath = query.SystemPrgPath,
                        systemIconPath = query.SystemIconPath,
                        systemDesc = query.SystemDesc,
                        activateStartDate = query.ActivateStartDate,
                        activateEndDate = query.ActivateEndDate,
                        txtUserId= loginUserId,
                        createUserId= loginUserId
                    };

                    await connection.ExecuteAsync(sql, param, transaction);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"CreateSystem 新增失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 更新系統
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        private async Task UpdateSystem(OracleConnection connection, OracleTransaction transaction, SystemQuery query, string loginUserId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateSystem");
            using (ScopeContext.PushProperty("UpdateSystem", "更新系統"))
            {
                try
                {
                    var sql = @"UPDATE IAMCO_APP
                                   SET AP_NAME = :systemName
                                     , AP_VER = :systemVersion
                                     , AP_PATH = :systemPrgPath
                                     , AP_LOGO = :systemIconPath
                                     , AP_DESC = :systemDesc
                                     , VALID_S_DATE = TO_DATE(:activateStartDate, 'YYYYMMDD')
                                     , VALID_E_DATE = TO_DATE(:activateEndDate, 'YYYYMMDD')
                                     , TXT_DATE = SYSDATE
                                     , TXT_USER = :txtUserId
                                 WHERE AP_ID = :SystemId";

                    var param = new
                    {
                        systemId = query.SystemId,
                        systemName = query.SystemName,
                        systemVersion = query.SystemVersion,
                        systemPrgPath = query.SystemPrgPath,
                        systemIconPath = query.SystemIconPath,
                        systemDesc = query.SystemDesc,
                        activateStartDate = query.ActivateStartDate,
                        activateEndDate = query.ActivateEndDate,
                        txtUserId = loginUserId
                    };

                    await connection.ExecuteAsync(sql, param, transaction);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"UpdateSystem 更新失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 刪除系統
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <returns></returns>
        private async Task DeleteSystem(OracleConnection connection, OracleTransaction transaction, string systemId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteSystem");
            using (ScopeContext.PushProperty("DeleteSystem", "刪除系統"))
            {
                try
                {
                    var sql = @"DELETE FROM IAMCO_APP WHERE AP_ID = :SystemId";
                    await connection.ExecuteAsync(sql, new { systemId = systemId }, transaction);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"DeleteSystem 刪除失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 新增系統功能權利
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="systemName">系統名稱</param>
        /// <param name="loginUserID">使用者代碼</param>
        /// <returns></returns>
        private async Task CreateSystemFunction(OracleConnection connection, OracleTransaction transaction, string systemId, string systemName, string loginUserID)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CreateSystemFunction");
            using (ScopeContext.PushProperty("CreateSystemFunction", "取得系統資訊"))
            {
                try
                {
                    var sql = @" INSERT INTO IAMNO_FUNCTION (
                                             SYSTEM_CODE
                                           , FUN_ID
                                           , FUN_NAME    
                                           , FUN_TYPE     
                                           , FUN_VISIBLE   
                                           , PARENT_FUN_ID    
                                           , CREATE_DATE
                                           , CREATE_USER_ID   
                                           , TXT_DATE    
                                           , TXT_USER_ID 
                                  ) VALUES (
                                             :SystemId
                                           , 'ROOT'
                                           , :systemName || '使用權'
                                           , '1'
                                           , 'N'
                                           , 'ROOT'
                                           , SYSDATE
                                           , :loginUserID
                                           , SYSDATE
                                           , :loginUserID   )";

                    var param = new
                    {
                        systemId,
                        systemName,
                        loginUserID
                    };

                    await connection.ExecuteAsync(sql, param, transaction);

                    // 新增操作紀錄
                    await InsertFunctionLog(connection, transaction, systemId, LogKind.Create);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"CreateSystemFunction 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 更新系統功能權利
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="systemName">系統名稱</param>
        /// <param name="loginUserID">使用者代碼</param>
        /// <returns></returns>
        private async Task UpdateSystemFunction(OracleConnection connection, OracleTransaction transaction, string systemId, string systemName, string loginUserID)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateSystemFunction");
            using (ScopeContext.PushProperty("UpdateSystemFunction", "更新系統功能權利"))
            {
                try
                {
                    var sql = @"    UPDATE IAMNO_FUNCTION
                                       SET FUN_NAME = :systemName || '使用權'
                                         , FUN_TYPE = '1'
                                         , FUN_VISIBLE = 'N'   
                                         , PARENT_FUN_ID = 'ROOT'    
                                         , TXT_DATE = SYSDATE  
                                         , TXT_USER_ID = :loginUserID      
                                     WHERE SYSTEM_CODE  = :SystemId
                                       AND FUN_ID = 'ROOT' ";

                    var param = new
                    {
                        systemId,
                        systemName,
                        loginUserID
                    };

                    await connection.ExecuteAsync(sql, param, transaction);

                    // 新增操作紀錄
                    await InsertFunctionLog(connection, transaction, systemId, LogKind.Update);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"UpdateSystemFunction 更新失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 刪除系統功能權利
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <returns></returns>
        private async Task DeleteSystemFunction(OracleConnection connection, OracleTransaction transaction, string systemId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteSystemFunction");
            using (ScopeContext.PushProperty("DeleteSystemFunction", "刪除系統功能權利"))
            {
                try
                {
                    // 新增操作紀錄
                    await InsertFunctionLog(connection, transaction, systemId, LogKind.Delete);

                    var sql = @"DELETE IAMNO_FUNCTION WHERE FUN_ID = 'ROOT' AND SYSTEM_CODE = :SystemId";
                    await connection.ExecuteAsync(sql, new { systemId }, transaction);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"DeleteSystemFunction 刪除失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        #region 紀錄 LOG 表
        /// <summary>
        /// 新增操作紀錄到 IAMCO_APP_LOG
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="systemId">系統代碼</param>
        /// <param name="loginUserId">本次異動人員</param>
        /// <param name="Acton">記錄此次的步驟; C: 新增; U: 更新; D: 刪除;</param>
        /// <returns></returns>
        private async Task InsertSystemLog(OracleConnection connection, OracleTransaction transaction, string systemId, string loginUserId, string Acton)
        {
            try
            {
                const string sql = @"
                                INSERT INTO IAMCO_APP_LOG
                                (
                                    AP_ID,
                                    AP_NAME,
                                    AP_VER,
                                    AP_PATH,
                                    AP_LOGO,
                                    AP_DESC,
                                    VALID_S_DATE,
                                    VALID_E_DATE,
                                    CREATE_DATE,
                                    CREATE_USER,
                                    TXT_DATE,
                                    TXT_USER,
                                    LOG_USER,
                                    LOG_DATE,
                                    TXT_MARK
                                )
                                SELECT
                                    AP_ID,
                                    AP_NAME,
                                    AP_VER,
                                    AP_PATH,
                                    AP_LOGO,
                                    AP_DESC,
                                    VALID_S_DATE,
                                    VALID_E_DATE,
                                    CREATE_DATE,
                                    CREATE_USER,
                                    TXT_DATE,
                                    TXT_USER,
                                    :LOG_USER_ID,
                                    SYSDATE,
                                    :TXT_MARK
                                FROM IAMCO_APP
                                WHERE AP_ID = :SYSTEM_CODE";

                using var cmd = connection.CreateCommand();

                cmd.Transaction = transaction;
                cmd.CommandText = sql;
                cmd.BindByName = true;

                cmd.Parameters.Add(
                        new OracleParameter("LOG_USER_ID", OracleDbType.Varchar2)
                        {
                            Value = loginUserId
                        });

                cmd.Parameters.Add(
                    new OracleParameter("TXT_MARK", OracleDbType.Varchar2)
                    {
                        Value = Acton
                    });

                cmd.Parameters.Add(
                        new OracleParameter("SYSTEM_CODE", OracleDbType.Varchar2)
                        {
                            Value = systemId
                        });

                var rows = await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    $"InsertSystemLog 新增失敗 Message:{ex}, Inner:{ex.InnerException}");

                throw;
            }
        }

        /// <summary>
        /// 新增操作紀錄到 IAMNO_FUNCTION_LOG
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="Acton">記錄步驟</param>
        /// <returns></returns>
        private async Task InsertFunctionLog(OracleConnection connection, OracleTransaction transaction, string systemId, string Acton)
        {
            try
            {
                const string sql = @"
                                INSERT INTO IAMNO_FUNCTION_LOG
                                (
                                    SYSTEM_CODE,
                                    FUN_ID,
                                    FUN_NAME,
                                    FUN_TYPE,
                                    FUN_VISIBLE,
                                    EXP_PATH,
                                    PRG_PATH,
                                    PARENT_FUN_ID,
                                    FUN_DESC,
                                    SORT_ORDER,
                                    BUS_CODE,
                                    FUN_CATEGORY,
                                    SENSITIVE_FUN_FLAG,
                                    IS_AUTH_FUNCTION,
                                    EMAIL,
                                    FUN_COLOR,
                                    FUN_ICON,
                                    PRG_ACTION,
                                    IS_SINGLE_AUTH,
                                    TARGET_USER_MARK,
                                    REMOTE_CALL_FLAG,
                                    MGR_OU_ID,
                                    CREATE_DATE,
                                    CREATE_USER_ID,
                                    TXT_DATE,
                                    TXT_USER_ID,
                                    MGR_OU_ID1,
                                    MGR_OU_ID2,
                                    MGR_OU_ID3,
                                    MGR_OU_ID4,
                                    MGR_OU_ID5,
                                    MGR_OU_ID6,
                                    OU_ID,
                                    AUDIT_TYPE,
                                    AUDIT_REASON,
                                    REMOTE_BUS_CODE,
                                    REMOTE_FUN_CODE,
                                    LOG_KIND
                                )
                                SELECT
                                    SYSTEM_CODE,
                                    FUN_ID,
                                    FUN_NAME,
                                    FUN_TYPE,
                                    FUN_VISIBLE,
                                    EXP_PATH,
                                    PRG_PATH,
                                    PARENT_FUN_ID,
                                    FUN_DESC,
                                    SORT_ORDER,
                                    BUS_CODE,
                                    FUN_CATEGORY,
                                    SENSITIVE_FUN_FLAG,
                                    IS_AUTH_FUNCTION,
                                    EMAIL,
                                    FUN_COLOR,
                                    FUN_ICON,
                                    PRG_ACTION,
                                    IS_SINGLE_AUTH,
                                    TARGET_USER_MARK,
                                    REMOTE_CALL_FLAG,
                                    MGR_OU_ID,
                                    CREATE_DATE,
                                    CREATE_USER_ID,
                                    TXT_DATE,
                                    TXT_USER_ID,
                                    MGR_OU_ID1,
                                    MGR_OU_ID2,
                                    MGR_OU_ID3,
                                    MGR_OU_ID4,
                                    MGR_OU_ID5,
                                    MGR_OU_ID6,
                                    OU_ID,
                                    AUDIT_TYPE,
                                    AUDIT_REASON,
                                    REMOTE_BUS_CODE,
                                    REMOTE_FUN_CODE,
                                    :LOG_KIND
                                FROM IAMNO_FUNCTION
                                WHERE SYSTEM_CODE = :SYSTEM_CODE";

                using var cmd = connection.CreateCommand();

                cmd.Transaction = transaction;
                cmd.CommandText = sql;
                cmd.BindByName = true;

                cmd.Parameters.Add(
                       new OracleParameter("SYSTEM_CODE", OracleDbType.Varchar2)
                       {
                           Value = systemId
                       });

                cmd.Parameters.Add(
                    new OracleParameter("LOG_KIND", OracleDbType.Varchar2)
                    {
                        Value = Acton
                    });

                var rows = await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    $"InsertFunctionLog 新增失敗 Message:{ex}, Inner:{ex.InnerException}");

                throw;
            }
        }
        #endregion
    }
}
