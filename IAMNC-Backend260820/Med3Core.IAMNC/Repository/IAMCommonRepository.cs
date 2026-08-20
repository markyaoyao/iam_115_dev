using Med3Core.IAMNC.Business.EF.Helper;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.Common;
using Med3Core.IAMNC.Business.Queries.IAMNC1031;
using Med3Core.IAMNC.Business.Queries.IAMNC4030;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Domain.Entity.Common;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using Oracle.ManagedDataAccess.Client;
using System.Diagnostics;
using System.Text;

namespace Med3Core.IAMNC.Repository
{
    /// <summary>
    /// IAM共用資料庫存取層
    /// </summary>
    /// <remarks>
    /// 此Repository負責處理IAM系統共用的資料庫操作，包含：
    /// 1. 使用者驗證與權限檢查
    /// 2. 系統、功能、角色資料查詢
    /// 3. 申請單流程資料查詢
    /// 4. 分區別與組織資料查詢
    /// </remarks>
    public class IAMCommonRepository : IIAMCommonRepository
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<IAMCommonRepository> _logger;
        private readonly IOracleTracingHelper _oracleTraceHelper;        
        private readonly IDictionaryToEntityHelper _entityHelper;
        private readonly ActivitySource OracleDBActivitySource = new ActivitySource("OrcaleDbService");
        private readonly IKmsRepository _kmsRepository;

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="logger">日誌記錄器</param>
        /// <param name="oracleTraceHelper">Oracle追蹤輔助工具</param>
        /// <param name="entityHelper">字典轉實體輔助工具</param>
        public IAMCommonRepository(ILogger<IAMCommonRepository> logger, IOracleTracingHelper oracleTraceHelper, IDictionaryToEntityHelper entityHelper, IKmsRepository kmsRepository)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _oracleTraceHelper = oracleTraceHelper ?? throw new ArgumentNullException(nameof(oracleTraceHelper));
            _entityHelper = entityHelper;
            _kmsRepository = kmsRepository;
        }

        /// <summary>
        /// 讀取使用者帳戶原則資料
        /// </summary>
        /// <param name="policyId"></param>
        /// <returns></returns>
        public async Task<UserPolicyEntity?> GetUserPolicList(string policyId)
        {
            using var activity = OracleDBActivitySource.StartActivity("GetUserPolicList");
            try
            {
                var sql = @"
                        Select 
                            NVL(ID_MIN_LEN, 1) AS IdMinLen
                            ,NVL(ID_DISABLE_IN_DAYS, 0) AS IdDisableInDays
                            ,DEFAULT_PASS AS DPass 
                            ,NVL(PASS_MIN_LEN, 0) AS PassMinLen
                            ,PASS_NO_SAME_ID_NAME AS PassNoSameIdName
                            ,PASS_NO_SPEC_CHAR AS PassNoSpecChar
                            ,PASS_MIX_CHAR_NUM AS PassMixCharNum
                            ,PASS_NO_DEFAULT AS PassNoDefault
                            ,NVL(PASS_NO_SAME_PAST_TIMES,0) AS PassNoSamePastTimes
                            ,PASS_NO_CHANGE AS PassNoChange
                            ,PASS_CHANGE_IN_DAYS AS PassChangeInDays
                            , CASE 
                                WHEN NVL(ID_UNLOCK_IN_MINS, 0) = 0
                                THEN 'Y' ELSE 'N' 
                              END AS IdUnlockDefault
                            ,ID_UNLOCK_IN_MINS AS IdUnlockInMins
                            ,NVL(ID_LOCK_IN_CONT_TIMES, 0) AS IdLockInContTimes
                            ,NVL(ID_DISABLE_IN_NONCONT_TIMES, 0) AS IdDisableInNoncontTimes
                        From IAMNO_USER_POLICY 
                        Where POLICY_ID  =:policyid";

                var parameters = new List<OracleParameter>
                {
                    new("policyid", policyId)
                };

                var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "GetUserPolicList");

                var data = dictList.Select(d => _entityHelper.Convert<UserPolicyEntity>(d)).FirstOrDefault();

                //本機無法用加解密 測試用明碼
                var DPass = new[] { data.DPass };
                var dPassDecrypted = (await _kmsRepository.GetDecrypted(DPass));
                data.DPass = dPassDecrypted.Length > 0 ? dPassDecrypted.First() : "";

                return data;
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                _logger.LogError(ex, $"GetUserPolicList 讀取失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 確認使用者是否存在
        /// </summary>
        /// <param name="userId">登入者代碼</param>
        /// <param name="branchCode">登入者分區別</param>
        /// <returns>使用者名稱（若不存在則回傳null）</returns>
        /// <remarks>
        /// 從IAMNO_USER表查詢使用者資料，用於驗證使用者是否存在
        /// </remarks>
        public async Task<string?> CheckUserIdExist(string userId, string branchCode)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CheckUserIdExist");
            using (ScopeContext.PushProperty("CheckUserIdExist", "確認使用者是否存在"))
            {
                try
                {
                    var parameters = new List<OracleParameter>
                    {
                        new OracleParameter("userId", userId),
                    };

                    var sql = new StringBuilder();
                    sql.AppendLine("SELECT USER_NAME");
                    sql.AppendLine("  FROM IAMCO_USER");
                    sql.AppendLine(" WHERE USER_ID = :userId");

                    ///
                    /// 暫時不用分區別檢查，因為有些使用者可能跨分區別存在
                    ///

                    /*
                    if (branchCode != null)
                    {
                        sql.AppendLine("   AND BRANCH_CODE = :branchCode");
                        parameters.Add(new OracleParameter("branchCode", branchCode));
                    }
                   */
                    // 使用 ExecuteScalarAsync 直接取得單一欄位值
                    var result = await _oracleTraceHelper.ExecuteScalarAsync(sql.ToString(), parameters);
                    return result?.ToString();
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _nLogger.Error(ex, $"CheckUserIdExist 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 取得使用者相關資料
        /// </summary>
        /// <param name="userId">使用者代碼</param>
        /// <param name="branchCode">分區別</param>
        /// <returns>使用者名稱（若不存在則回傳null）</returns>
        /// <remarks>
        /// 取得使用者相關資料
        /// </remarks>
        public async Task<GetUserInfoEntity?> QueryUserInfo(string userId, string branchCode)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CheckUserIdExist");
            using (ScopeContext.PushProperty("CheckUserIdExist", "確認使用者是否存在"))
            {
                try
                {
                    var sql = new StringBuilder();
                    sql.AppendLine("SELECT ");
                    sql.AppendLine(" USER_NAME AS UserName");
                    sql.AppendLine(", OU_ID AS OuId");
                    sql.AppendLine(", USER_KIND AS UserKind");
                    sql.AppendLine(", MGR_USER_ID AS MgrUserId");
                    sql.AppendLine(", (SELECT USER_NAME FROM IAMNO_USER B  WHERE  A.MGR_USER_ID = B.USER_ID ) AS MgrUserName");
                    sql.AppendLine(", GIAM_TO_CDATE(VALID_S_DATE) AS ValidSDate");
                    sql.AppendLine(", GIAM_TO_CDATE(VALID_E_DATE) AS ValidEDate");
                    sql.AppendLine(", USER_DESC AS UserDesc");
                    sql.AppendLine(", WLIST_MARK AS WlistMark");
                    sql.AppendLine(", GIAM_TO_CDATE(WLIST_S_DATE) AS WlistSDate");
                    sql.AppendLine(", GIAM_TO_CDATE(WLIST_E_DATE) AS WlistEDate");
                    sql.AppendLine("  FROM IAMNO_USER A");
                    sql.AppendLine(" WHERE BRANCH_CODE = :branchCode");
                    sql.AppendLine("   AND USER_ID = :userId");

                    var parameters = new List<OracleParameter>
                    {
                        new OracleParameter("userId", userId),
                        new OracleParameter("branchCode", branchCode),
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql.ToString(), parameters, _nLogger, "取得使用者相關資料");
                    return dictList.Select(d => _entityHelper.Convert<GetUserInfoEntity>(d)).FirstOrDefault();
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _nLogger.Error(ex, $"CheckUserIdExist 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 取得使用者相關資料ByUserId
        /// </summary>
        /// <param name="userId">使用者代碼</param>
        /// <returns>使用者名稱（若不存在則回傳null）</returns>
        /// <remarks>
        /// 取得使用者相關資料
        /// </remarks>
        public async Task<GetUserInfoEntity?> QueryUserInfoByUserId(string userId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CheckUserIdExist");
            using (ScopeContext.PushProperty("CheckUserIdExist", "確認使用者是否存在"))
            {
                try
                {
                    var sql = new StringBuilder();
                    sql.AppendLine("SELECT ");
                    sql.AppendLine(" USER_NAME AS UserName");
                    sql.AppendLine(", USER_ID AS UserId");
                    sql.AppendLine(", OU_ID AS OuId");
                    sql.AppendLine(", APPRO_LEVEL AS ApproLevel");
                    sql.AppendLine(", BRANCH_CODE As BranchCode");
                    sql.AppendLine(", USER_KIND AS UserKind");
                    sql.AppendLine(", MGR_ID AS MgrId");
                    sql.AppendLine(", (SELECT USER_NAME FROM IAMCO_USER B  WHERE  A.MGR_ID = B.USER_ID ) AS MgrUserName");
                  //  sql.AppendLine(", GIAM_TO_CDATE(VALID_S_DATE) AS ValidSDate");
                  //  sql.AppendLine(", GIAM_TO_CDATE(VALID_E_DATE) AS ValidEDate");
                    sql.AppendLine(", USER_DESC AS UserDesc");
                  //  sql.AppendLine(", WLIST_MARK AS WlistMark");
                  //  sql.AppendLine(", GIAM_TO_CDATE(WLIST_S_DATE) AS WlistSDate");
                  //  sql.AppendLine(", GIAM_TO_CDATE(WLIST_E_DATE) AS WlistEDate");
                    sql.AppendLine(", PRINTER_GROUP AS PrinterGroup");
                    sql.AppendLine("  FROM IAMCO_USER A");
                    sql.AppendLine("WHERE USER_ID = :userId");

                    var parameters = new List<OracleParameter>
                    {
                        new OracleParameter("userId", userId)
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql.ToString(), parameters, _nLogger, "取得使用者相關資料");
                    return dictList.Select(d => _entityHelper.Convert<GetUserInfoEntity>(d)).FirstOrDefault();
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _nLogger.Error(ex, $"CheckUserIdExist 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 檢查指定使用者（依系統、分區、使用者代碼）是否擁有指定功能的權限（包含角色授權與直接授權）
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="functionId">功能代碼</param>
        /// <param name="loginUserId">登入者代碼</param>
        /// <param name="loginBranchCode">登入者分區別</param>
        /// <returns>true(有權限)/false(無權限)</returns>
        /// <remarks>
        /// IAM_CheckFunction
        /// 用途說明：
        /// 本功能用於判斷某個使用者是否有權限執行某個功能，會同時檢查
        /// 1.	使用者是否因為所屬角色而擁有該功能權限
        /// 2.	使用者是否被直接授權該功能權限
        /// 只要任一條件成立，即視為有權限。
        /// </remarks>
        public async Task<bool> CheckUserFuncionPermission(string systemId, string functionId, string loginUserId, string loginBranchCode)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CheckUserFuncionPermission");
            using (ScopeContext.PushProperty("CheckUserFuncionPermission", "檢查使用者是否擁有指定功能權限"))
            {
                try
                {
                    var sql = new StringBuilder();
                    sql.AppendLine("SELECT B.FUN_ID");
                    sql.AppendLine("FROM IAMNO_REL_USER_ROLE A,");
                    sql.AppendLine("     IAMNO_REL_ROLE_FUN B ");
                    sql.AppendLine("WHERE A.SYSTEM_CODE = :systemId");
                    sql.AppendLine("  AND A.BRANCH_CODE = :loginBranchCode");
                    sql.AppendLine("  AND A.USER_ID = :userId");
                    sql.AppendLine("  AND A.ROLE_ID = b.ROLE_ID");
                    sql.AppendLine("  AND B.FUN_ID = :functionId");
                    sql.AppendLine("  AND ROWNUM = 1");
                    sql.AppendLine("UNION");
                    sql.AppendLine("SELECT A.FUN_ID");
                    sql.AppendLine("FROM IAMNO_REL_USER_FUN A");
                    sql.AppendLine("WHERE a.SYSTEM_CODE = :systemId");
                    sql.AppendLine("  AND a.BRANCH_CODE = :loginBranchCode");
                    sql.AppendLine("  AND a.USER_ID = :userId");
                    sql.AppendLine("  AND a.FUN_ID = :functionId");
                    sql.AppendLine("  AND ROWNUM = 1");

                    var parameters = new List<OracleParameter>
                    {
                        new OracleParameter("systemId", systemId),
                        new OracleParameter("loginBranchCode", loginBranchCode),
                        new OracleParameter("userId", loginUserId),
                        new OracleParameter("functionId", functionId),
                    };

                    var result = await _oracleTraceHelper.ExecuteScalarAsync(sql.ToString(), parameters);

                    return result != null && !string.IsNullOrEmpty(result.ToString());
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _nLogger.Error(ex, $"CheckUserFuncionPermission 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// SQL310 取得使用者資料
        /// </summary>
        /// <param name="userId">使用者代碼</param>
        /// <param name="ouId">組室別代碼</param>
        /// <param name="branchCode">分區別代碼</param>
        /// <returns>使用者資訊實體</returns>
        /// <remarks>
        /// 從IAMNO_USER和IAMNO_UNIT表查詢使用者的完整資訊，包含使用者名稱和組織名稱
        /// </remarks>
        public async Task<UserInfoEntity> GetUserInfo(string userId, string? branchCode, string? ouId)
        {
            var sql = new StringBuilder();
            
            sql.AppendLine("SELECT U.BRANCH_CODE");
            sql.AppendLine("     , U.USER_ID");
          //  sql.AppendLine("     , U.VALID_S_DATE");
          //  sql.AppendLine("     , U.VALID_E_DATE");
            sql.AppendLine("     , NVL(U.USER_NAME, U.USER_ID) AS USER_NAME");
            sql.AppendLine("     , U.OU_ID");
            sql.AppendLine("     , NVL(O.OU_NAME, U.OU_ID) AS OU_NAME");
            sql.AppendLine("     , U.USER_EMAIL");
          // sql.AppendLine("     , U.ID_LOCK_STATE");
            sql.AppendLine("FROM IAMCO_USER U");
            sql.AppendLine("LEFT JOIN IAMCO_UNIT O");
            sql.AppendLine("       ON U.BRANCH_CODE = O.BRANCH_CODE");
            sql.AppendLine("      AND U.OU_ID = O.OU_ID");
          


            var parameters = new List<OracleParameter>();

            if (!string.IsNullOrEmpty(userId))
            {
                sql.AppendLine("  WHERE U.USER_ID = :userId");
                parameters.Add(new OracleParameter("userId", userId));
            }

            if (!string.IsNullOrEmpty(branchCode))
            {
                sql.AppendLine("  AND U.BRANCH_CODE = :branchCode");
                parameters.Add(new OracleParameter("branchCode", branchCode));
            }

            if (!string.IsNullOrEmpty(ouId))
            {
                sql.AppendLine("  AND U.OU_ID = :ouId");
                parameters.Add(new OracleParameter("ouId", ouId));
            }

            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetUserInfo", ActivityKind.Client);
            using (ScopeContext.PushProperty("SqlCommand", sql))
            {
                try
                {
                    var dict = await _oracleTraceHelper.ExecuteReaderAsync(
                        sql.ToString(),
                        parameters.ToArray(),
                        _nLogger,
                        "取得使用者資訊");

                    activity?.SetStatus(ActivityStatusCode.Ok, "GetUserInfo 取得使用者資訊 分區別代碼:" + branchCode! + ", 使用者代碼:" + userId + ", 組室別代碼:" + ouId + "取得成功, 執行者:" + userId);
                    return dict.Select(_entityHelper.Convert<UserInfoEntity>).FirstOrDefault();
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"GetUserInfo 取得使用者資訊失敗 Message:{ex.ToString}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 確認申請單號是否存在
        /// </summary>
        /// <param name="applyNo">申請單號</param>
        /// <returns>申請單數量（0表示不存在，大於0表示存在）</returns>
        /// <remarks>
        /// 從IAMNO_REVIEW_PROC_REC表查詢指定申請單號的記錄數量
        /// </remarks>
        public async Task<int> CheckApplyNo(string applyNo)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-CheckApplyNo");
                var dict = await _oracleTraceHelper.ExecuteReaderAsync(
                    @" SELECT COUNT(*) AS COUNT FROM IAMCO_APPLY_FLOW WHERE APPLY_NO = :applyNo",
                    new[]
                   {
                        new OracleParameter("applyNo", applyNo)
                    });

                int count = 0;

                if (dict.FirstOrDefault() != null && dict.FirstOrDefault().TryGetValue("COUNT", out var value) && value != null)
                {
                    count = Convert.ToInt32(value);
                }

                return count;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"CheckApplyNo failed Message:{ex.Message},Inner:{ex.InnerException}");
                return -1;
            }
        }

        /// <summary>
        /// 確認系統代碼是否存在
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <returns>true(存在)/false(不存在)</returns>
        /// <remarks>
        /// 從IAMNO_APPLICATION表查詢系統代碼是否存在
        /// </remarks>
        public async Task<bool> CheckSystemIdExists(string systemId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CheckIAMFunctionExists");
            using (ScopeContext.PushProperty("CheckSystemIDExists", "確認系統代碼是否存在"))
            {
                try
                {
                    var result = await _oracleTraceHelper.ExecuteScalarAsync(
                            @" SELECT COUNT(1) FROM IAMNO_APPLICATION WHERE SYSTEM_CODE = :SystemId",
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
        /// 取得系統列表
        /// </summary>
        /// <returns>系統實體集合</returns>
        /// <remarks>
        /// 從IAMNO_APPLICATION表查詢所有系統資料，按排序順序和系統代碼排列
        /// </remarks>
        public async Task<IEnumerable<AppEntity>> GetSystemList()
        {
            const string sql = @"SELECT AP_ID
                                      , AP_NAME                              
                                   FROM IAMCO_APP
                               ORDER BY AP_ID";

            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetSystemList", ActivityKind.Client);
            using (ScopeContext.PushProperty("SqlCommand", sql))
            {
                try
                {
                    var dict = await _oracleTraceHelper.ExecuteReaderAsync(
                        sql, null, _nLogger, "取得系統列表");

                    return dict.Select(_entityHelper.Convert<AppEntity>);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"GetSystemList 取得系統列表失敗 Message:{ex.ToString}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 取得專案角色類別
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <returns>角色類別字串集合</returns>
        /// <remarks>
        /// 從IAMNO_ROLE表查詢指定系統的所有角色類別（已分組去重並排序）
        /// </remarks>
        public async Task<IEnumerable<string>> GetRoleKinds(string systemId)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetRoleKindList");
                var dict = await _oracleTraceHelper.ExecuteReaderAsync
                    (@" SELECT ROLE_KIND  
                          FROM IAMNO_ROLE  
                         WHERE SYSTEM_CODE = :SystemId  
                      GROUP BY ROLE_KIND  
                      ORDER BY ROLE_KIND ",
                       new[]
                       {
                         new OracleParameter("SystemId", systemId),
                       });

                return dict.Select(item => item["ROLE_KIND"]?.ToString() ?? string.Empty).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetRoleKindList failed Message:{ex.Message},Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 取得角色清單
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <returns>角色實體集合</returns>
        /// <remarks>
        /// 從IAMNO_ROLE表查詢指定系統的所有角色資料
        /// </remarks>
        public async Task<IEnumerable<RoleEntity>> GetRoles(string systemId, string? roleKind = null, string? roleId = null)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetRoles");
            using (ScopeContext.PushProperty("GetRoles", "取得所有角色列表"))
            {
                try
                {
                    var sqlBuilder = new System.Text.StringBuilder();
                    sqlBuilder.AppendLine("SELECT ROLE_ID");
                    sqlBuilder.AppendLine("     , ROLE_NAME");
                    sqlBuilder.AppendLine("     , ROLE_KIND");
                    sqlBuilder.AppendLine("     , ROLE_DESC");
                    sqlBuilder.AppendLine("     , MGR_OU_ID");
                    sqlBuilder.AppendLine("     , MGR_BRANCH_CODE");
                    sqlBuilder.AppendLine("     , CREATE_USER_ID");
                    sqlBuilder.AppendLine("  FROM IAMNO_ROLE");
                    sqlBuilder.AppendLine(" WHERE SYSTEM_CODE = :systemId");
                    if (roleKind != null)
                    {
                        sqlBuilder.AppendLine(" AND ROLE_KIND = :roleKind");

                    }
                    if (roleKind != null)
                    {
                        sqlBuilder.AppendLine(" AND ROLE_ID = :roleId");

                    }
                    sqlBuilder.AppendLine("ORDER BY ROLE_ID");

                    var sql = sqlBuilder.ToString();

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync
                        (sql, new[] { new OracleParameter("systemId", systemId), new OracleParameter("roleKind", roleKind), new OracleParameter("roleId", roleId) }, _nLogger, "GetRoles");

                    return dictList.Select(dict => _entityHelper.Convert<RoleEntity>(dict)).ToList();
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"GetRoles failed Message:{ex.Message},Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 取得系統預設角色
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <returns>角色實體集合</returns>
        /// <remarks>
        /// 從IAMNO_ROLE表查詢指定系統的所有角色資料
        /// </remarks>
        public async Task<IEnumerable<RoleEntity>> GetDefaultRoles(string systemId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetRoles");
            using (ScopeContext.PushProperty("GetRoles", "取得系統預設角色"))
            {
                try
                {
                    var sqlBuilder = new System.Text.StringBuilder();
                    sqlBuilder.AppendLine("SELECT ROLE_ID");
                    sqlBuilder.AppendLine("     , ROLE_NAME");
                    sqlBuilder.AppendLine("     , ROLE_KIND");
                    sqlBuilder.AppendLine("     , ROLE_DESC");
                    sqlBuilder.AppendLine("     , MGR_OU_ID");
                    sqlBuilder.AppendLine("     , MGR_BRANCH_CODE");
                    sqlBuilder.AppendLine("     , CREATE_USER_ID");
                    sqlBuilder.AppendLine("  FROM IAMNO_ROLE");
                    sqlBuilder.AppendLine(" WHERE SYSTEM_CODE = :systemId");
                    sqlBuilder.AppendLine(" AND ROLE_TYPE = '1' ");
                    sqlBuilder.AppendLine("ORDER BY ROLE_ID");

                    var sql = sqlBuilder.ToString();

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync
                        (sql, new[] { new OracleParameter("systemId", systemId) }, _nLogger, "GetRoles");

                    return dictList.Select(dict => _entityHelper.Convert<RoleEntity>(dict)).ToList();
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"GetRoles failed Message:{ex.Message},Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 取得申請單最後處理人員階層與流程
        /// </summary>
        /// <param name="applyNo">申請單號</param>
        /// <returns>申請單最後審查資訊實體（若無資料則回傳null）</returns>
        /// <remarks>
        /// 從IAMNO_REVIEW_FLOW_CTRL表查詢申請單的當前審查階層和下一審查階層
        /// </remarks>
        public async Task<ApplicationLastReviewEntity?> GetApplicationLastReview(string applyNo)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetApplicationLastReview");
                var dict = await _oracleTraceHelper.ExecuteReaderAsync
                    (@"  SELECT REVIEW_ORDER 
                              , NEXT_REVIEW_ORDER
                           FROM IAMNO_REVIEW_FLOW_CTRL
                          WHERE BUS_CODE = 'IAM'
                            AND FLOW_PROC_NO = :applyNo ",
                       new[]
                       {
                           new OracleParameter("applyNo", applyNo),
                       });

                return dict.Select(_entityHelper.Convert<ApplicationLastReviewEntity>).FirstOrDefault();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetApplicationLastReview failed Message:{ex.Message},Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 獲取系統基本資訊
        /// </summary>
        /// <param name="systemId">系統代號</param>
        /// <returns>系統資訊</returns>
        public async Task<SystemEntity?> GetSystemDetail(string systemId)
        {
            using var activity = OracleDBActivitySource.StartActivity("GetSystemDetail");
            activity?.SetTag("SystemId", systemId);

            try
            {
                var sql = @"
                    SELECT SYSTEM_CODE
                         , SYSTEM_NAME
                         , SYSTEM_DESC
                         , IS_VISIBLE 
                    FROM IAMNO_APPLICATION 
                    WHERE SYSTEM_CODE = :SystemId";

                var parameters = new OracleParameter[]
                {
                    new("SystemId", systemId)
                };

                var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                    sql, parameters, _nLogger, "GetSystemDetail");

                return dictList.Select(_entityHelper.Convert<SystemEntity>).FirstOrDefault();
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                _logger.LogError(ex, "GetSystemDetail 發生例外: SystemId={SystemId}, Error={Error}", systemId, ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 獲取功能階層資料 - 對應VB: LoadTreeView SQL查詢
        /// </summary>
        /// <param name="systemId">系統代號</param>
        /// <returns>功能階層資料</returns>
        /// getOptionFun
        /// <summary>
        /// 取得功能階層資料（可選擇是否包含 ROOT）
        /// 對應 VB: QueryOptionFun 中的 SELECT * FROM IAMI_FUNCTION WHERE AP_ID = :systemId
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="includeRoot">是否包含 ROOT 節點（預設：false，向後兼容）
        /// - true: 包含 ROOT，用於功能選擇（使用者可選 ROOT 作為起點）
        /// - false: 排除 ROOT，用於 TreeView 顯示或其他不需要 ROOT 的場景
        /// </param>
        /// <returns>功能清單</returns>
        public async Task<IEnumerable<FunctionEntity>> GetFunctionHierarchyData(string systemId, bool includeRoot = false)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetFunctionHierarchyData");
            using (ScopeContext.PushProperty("GetFunctionHierarchyData", $"取得功能階層資料(includeRoot={includeRoot})"))
            {
                try
                {
                    var sqlBuilder = new StringBuilder();
                    sqlBuilder.AppendLine(@"
                        SELECT FUN_ID
                             , FUN_NAME
                             , PARENT_FUN_ID
                             , FUN_TYPE
                             , FUN_DESC
                             , PRG_PATH
                             , REMOTE_CALL_FLAG
                             , SORT_ORDER
                             , FUN_VISIBLE
                             , IS_SINGLE_AUTH
                             , CASE 
                                   WHEN TARGET_USER_MARK IS NULL OR TRIM(TARGET_USER_MARK) = '' 
                                   THEN 'ALL' 
                                   ELSE TARGET_USER_MARK 
                               END AS TARGET_USER_MARK
                          FROM IAMNO_FUNCTION
                         WHERE SYSTEM_CODE = :SystemId");

                    // 根據參數決定是否排除 ROOT
                    if (!includeRoot)
                    {
                        sqlBuilder.AppendLine("AND FUN_ID <> 'ROOT'");
                    }

                    sqlBuilder.AppendLine("ORDER BY FUN_ID");

                    var param = new List<OracleParameter>
                    {
                        new("SystemId", systemId.Trim())
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                        sqlBuilder.ToString(), param, _nLogger, "GetFunctionHierarchyData");

                    return dictList.Select(dict => _entityHelper.Convert<FunctionEntity>(dict)).ToList();
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, "GetFunctionHierarchyData 讀取失敗，SystemId: {SystemId}, IncludeRoot: {IncludeRoot}",
                        systemId, includeRoot);
                    throw;
                }
            }
        }

        /// <summary>
        /// 確認功能權利是否存在
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="functionId">功能權利代碼</param>
        /// <returns>true(存在)/false(不存在)</returns>
        /// <remarks>
        /// 從IAMNO_FUNCTION表查詢指定系統的功能權利是否存在
        /// </remarks>
        public async Task<bool> CheckFunctionExists(string systemId, string functionId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CheckFunctionExists");
            using (ScopeContext.PushProperty("CheckFunctionExists", "確認功能權利是否存在"))
            {
                try
                {
                    var result = await _oracleTraceHelper.ExecuteScalarAsync(
                           @" SELECT COUNT(1) 
                                FROM IAMNO_FUNCTION
                               WHERE SYSTEM_CODE = :SystemId
                                 AND FUN_ID = :functionId",
                            new[] { new OracleParameter("SystemId", systemId),
                                    new OracleParameter("functionId", functionId)});

                    return result != null && Convert.ToInt32(result) > 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"CheckFunctionExists 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 檢查角色是否存在
        /// </summary>
        /// <param name="apId">系統代碼</param>
        /// <param name="roleId">角色代碼</param>
        /// <returns>true(存在)/false(不存在)</returns>
        /// <remarks>
        /// 從IAMCO_ROLE表查詢指定系統的角色是否存在
        /// </remarks>
        public async Task<bool> CheckRoleExists(string apId, string roleId, string ouId)
        {
            using var activity = OracleDBActivitySource.StartActivity("Repository-CheckRoleExists");
            using (ScopeContext.PushProperty("CheckRoleExists", "檢查角色是否存在"))
            {
                try
                {
                    var sql = @"
                    SELECT COUNT(1)
                      FROM IAMCO_ROLE
                     WHERE AP_ID = :apId
                       AND ROLE_ID = :roleId 
                       AND OU_ID = :ouId";

                    var parameters = new OracleParameter[]
                    {
                        new OracleParameter("apId", apId),
                        new OracleParameter("roleId", roleId),
                        new OracleParameter("ouId", ouId)
                    };

                    var result = await _oracleTraceHelper.ExecuteScalarAsync(sql, parameters);

                    return result != null && Convert.ToInt32(result) > 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"CheckRoleExists 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 檢查角色程式功能是否存在
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="roleId">角色代碼</param>
        /// <param name="functionId">程式功能代碼</param>
        /// <returns>true(存在)/false(不存在)</returns>
        /// <remarks>
        /// 從IAMNO_REL_ROLE_FUN表查詢指定角色是否擁有指定的功能權限
        /// </remarks>
        public async Task<bool> CheckRoleFunctionExists(string systemId, string roleId, string functionId)
        {
            using var activity = OracleDBActivitySource.StartActivity("Repository-CheckRoleFunctionExists");
            using (ScopeContext.PushProperty("CheckRoleFunctionExists", "檢查角色程式功能是否存在"))
            {
                try
                {
                    var sql = @"
                    SELECT COUNT(*)
                      FROM IAMNO_REL_ROLE_FUN
                     WHERE SYSTEM_CODE = :systemId
                       AND ROLE_ID = :roleId
                       AND FUN_ID = :functionId";

                    var parameters = new OracleParameter[]
                    {
                        new OracleParameter("systemId", systemId),
                        new OracleParameter("roleId", roleId),
                        new OracleParameter("functionId", functionId)
                    };

                    var result = await _oracleTraceHelper.ExecuteScalarAsync(sql, parameters);
                    return result != null && Convert.ToInt32(result) > 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"CheckRoleFunctionExists 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 檢查ICMCO_CODE表中是否存在指定的程式
        /// </summary>
        /// <param name="subSys">系統代碼</param>
        /// <param name="dataType">資料代碼</param>
        /// <param name="code">程式功能代碼</param>
        /// <returns>true(存在)/false(不存在)</returns>
        /// <remarks>
        /// 檢查ICMCO_CODE表中是否存在指定的程式、資料類型和代碼組合
        /// </remarks>
        public async Task<bool> CheckIcmcoCodeFunctionExists(string subSys, string dataType , string code)
        {
            using var activity = OracleDBActivitySource.StartActivity("Repository-CheckIcmcoCodeFunctionExists");
            using (ScopeContext.PushProperty("CheckRoleFunctionExists", "檢查ICMCO_CODE表中是否存在指定的程式"))
            {
                try
                {
                    var sql = @"
                    SELECT COUNT(*)
                      FROM ICMCO_CODE
                     WHERE SUB_SYS = :subSys
                       AND DATA_TYPE = :dataType
                       AND CODE = :code";
                 
                    var parameters = new OracleParameter[]
                    {
                        new OracleParameter("subSys", subSys),
                        new OracleParameter("dataType", dataType),
                        new OracleParameter("code", code)
                    };

                    var result = await _oracleTraceHelper.ExecuteScalarAsync(sql, parameters);
                    return result != null && Convert.ToInt32(result) > 0;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"CheckIcmcoCodeFunctionExists 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }



        /// <summary>
        /// 取得組室別列表
        /// </summary>
        /// <param name="branchCode">分區別代碼</param>
        /// <returns>組室別實體集合</returns>
        /// <remarks>
        /// 從IAMNO_UNIT表查詢所有組室別代碼與名稱，按排序順序和組室別代碼排列
        /// </remarks>
        public async Task<IEnumerable<OrganizationEntity>> GetOrganizationList(string branchCode)
        {
            var sb = new StringBuilder();
            sb.AppendLine("   SELECT OU_ID");
            sb.AppendLine("        , OU_NAME");
            sb.AppendLine("     FROM IAMCO_UNIT");             
            sb.AppendLine("    WHERE BRANCH_CODE = :branchCode");
            sb.AppendLine("    AND FSTART= '1' "); // 1:啟用; 0:停用
            sb.AppendLine(" ORDER BY SORT_ORDER");
            sb.AppendLine("        , OU_ID");

            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetOrganizationList", ActivityKind.Client);
            using (ScopeContext.PushProperty("SqlCommand", sb.ToString()))
            {
                try
                {
                    var dict = await _oracleTraceHelper.ExecuteReaderAsync(
                        sb.ToString(), new[] { new OracleParameter("branchCode", branchCode) }
                        , _nLogger, "取得組室別列表");

                    return dict.Select(_entityHelper.Convert<OrganizationEntity>);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"GetOrganizationList 取得組室別列表失敗 Message:{ex.ToString}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 取得已選取使用者列表(SQL310)
        /// </summary>
        /// <param name="applyNo">申請單號</param>
        /// <returns>組已選取使用者實體集合</returns>
        public async Task<List<SelectedUserListEntity>> GetSelectedUserList(string applyNo)
        {
            var sb = new StringBuilder();
            sb.AppendLine(@" SELECT
                            M.BRANCH_CODE as BranchCode
                            ,M.USER_ID as UserId
                            ,NVL(U.USER_NAME, U.USER_ID) AS UserName
                            ,U.OU_ID as OuId
                            ,NVL(O.OU_NAME, U.OU_ID) AS OuName
                        FROM IAMNO_REVIEW_USER_LIST M
                        LEFT JOIN IAMCO_USER U
                            ON U.BRANCH_CODE = M.BRANCH_CODE
                            AND U.USER_ID = M.USER_ID
                        LEFT JOIN IAMCO_UNIT O
                               ON O.BRANCH_CODE = U.BRANCH_CODE
                              AND O.OU_ID = U.OU_ID
                        WHERE M.APPLY_NO = :applyno
                        ORDER BY M.USER_ID");

            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetSelectedUserList", ActivityKind.Client);
            using (ScopeContext.PushProperty("SqlCommand", sb.ToString()))
            {
                try
                {
                    var dict = await _oracleTraceHelper.ExecuteReaderAsync(sb.ToString(), new[] { new OracleParameter("applyno", applyNo) }, _nLogger, "取得已選取使用者列表");

                    return dict.Select(d => _entityHelper.Convert<SelectedUserListEntity>(d)).ToList();
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"GetSelectedUserList 取得已選取使用者列表失敗 Message:{ex.ToString}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 取得組織單位選擇列表
        /// </summary>
        /// <param name="branchCode"></param>
        /// <param name="ouId"></param>
        /// <returns></returns>
        public async Task<List<OrganizationEntity>> GetSelectOuList(string branchCode, string ouId)
        {
            var sb = new StringBuilder();
            sb.AppendLine(@" SELECT 
                                distinct a.CODE AS OU_ID
                                ,NVL(B.OU_NAME ,a.CODE) OU_NAME
                            FROM ICMCO_CODE A
                            LEFT JOIN IAMNO_UNIT B
                                ON a.BRANCH_CODE = B.BRANCH_CODE
                                AND a.CODE = B.OU_ID
                            WHERE A.SUB_SYS = 'IAM'
                                AND a.DATA_TYPE = '501'
                                AND a.VALID_S_DATE <= SYSDATE
                                AND a.VALID_E_DATE > TRUNC(SYSDATE)
                                AND a.BRANCH_CODE = DECODE(:branchcode,'A',a.BRANCH_CODE,:branchcode)
                                AND a.CODE_CNAME = :ouid
                            ORDER BY a.CODE");

            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetSelectOuList", ActivityKind.Client);
            using (ScopeContext.PushProperty("SqlCommand", sb.ToString()))
            {
                try
                {
                    var dict = await _oracleTraceHelper.ExecuteReaderAsync(sb.ToString()
                        , new[] {
                            new OracleParameter("branchcode", branchCode)
                            ,new OracleParameter("ouid", ouId)
                        }
                        , _nLogger, "取得組織單位選擇列表");

                    return dict.Select(d => _entityHelper.Convert<OrganizationEntity>(d)).ToList();
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"GetSelectOuList 取得組織單位選擇列表失敗 Message:{ex.ToString}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        public async Task<IEnumerable<UserInfoEntity>> GetUsersOfSameUnitByUnit(string submitBranchCode, List<string> applyOuId, string? loginBranchCode, string? userId, string? searchMethod)
        {
            int n = 0;
            var parameters = new List<OracleParameter>();

            string sql = @"
                        SELECT 
                            b.OU_ID
                            ,a.USER_ID
                            ,a.USER_NAME
                        FROM IAMNO_USER a
                        JOIN 
                        (
                            SELECT 
                            * 
                            FROM IAMNO_USER 
                            WHERE BRANCH_CODE = :submitBranchCode
                            AND OU_ID IN (";

            foreach (var item in applyOuId)
            {
                sql += (n != 0 ? "," : "") + @" :applyOuId" + n;
                parameters.Add(new OracleParameter("applyOuId" + n, item));
                n++;
            }

            sql += @")) b 
                        ON a.USER_ID = b.USER_ID
                    WHERE a.BRANCH_CODE = :loginBranchCode
                        AND a.USER_ID = b.USER_ID";

            if (!string.IsNullOrEmpty(searchMethod) && !string.IsNullOrEmpty(userId))
            {
                if (searchMethod == "=")
                {
                    sql += @" AND a.USER_ID = :userID";
                    parameters.Add(new OracleParameter("userID", userId));
                }
                else if (searchMethod == "%")
                {
                    sql += @" AND a.USER_ID LIKE :userID";
                    parameters.Add(new OracleParameter("userID", userId + "%"));
                }
            }

            sql += @" ORDER BY b.OU_ID ,a.USER_ID";

            using var activity = OracleDBActivitySource.StartActivity("OracleDB -GetUsersOfSameUnitByUnit");
            using (ScopeContext.PushProperty("SqlCommand", sql))
            {
                try
                {
                    parameters.Add(new OracleParameter("submitBranchCode", submitBranchCode));
                    parameters.Add(new OracleParameter("loginBranchCode", loginBranchCode ?? string.Empty));

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "取得使用者同單位人員列表");
                    return dictList.Select(_entityHelper.Convert<UserInfoEntity>);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, $"GetUsersOfSameUnitByUnit 取得使用者同單位人員列表失敗 Message:{ex.ToString}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 查詢授權項目（角色和功能）
        /// 對應VB的第二個SQL查詢（UNION ALL）
        /// </summary>
        /// <summary>
        /// 查詢授權項目（角色和功能）
        /// 對應VB的第二個SQL查詢（UNION ALL）
        /// </summary>
        public async Task<List<AuthorizedItemEntity>> QueryAuthorizedItems(AuthorizedRoleFunQuery query)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-QueryAuthorizedItems");
            using (ScopeContext.PushProperty("QueryAuthorizedItems", "查詢授權項目"))
            {
                try
                {
                    var parameters = new List<OracleParameter>();
                    var sqlBuilder = new StringBuilder();

                    var request = BuildAuthorizationDetailQuery(sqlBuilder, parameters, query);

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(request.sql.ToString(), request.Parameters);

                    var entityList = dictList
                        .Select(dict => _entityHelper.Convert<AuthorizedItemEntity>(dict))
                        .ToList();

                    return entityList;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _nLogger.Error(ex, $"QueryAuthorizedItems 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 取得同單位人員列表
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<IEnumerable<UserInfoEntity>> GetUsersOfSameUnitByUnit(UsersOfSameUnitByQuery query)
        {
            int n = 0;
            var parameters = new List<OracleParameter>();

            string sql = @"
                        SELECT a.OU_ID
                             , a.USER_ID
                             , a.USER_NAME
                          FROM IAMCO_USER a
                        JOIN 
                        (
                            SELECT 
                                DISTINCT USER_ID 
                            FROM IAMCO_USER_APP 
                            WHERE ID_LOCK_STATE IS NOT NULL";

            sql += @") b 
                        ON a.USER_ID = b.USER_ID
                    WHERE a.BRANCH_CODE = :branchCode
                        AND a.USER_ID = b.USER_ID
                        AND a.OU_ID IN(";

            foreach (var item in query.orgOuID)
            {
                sql += (n != 0 ? "," : "") + @" :applyOuId" + n;
                parameters.Add(new OracleParameter("applyOuId" + n, item));
                n++;
            }
            sql += @")";
            if (!string.IsNullOrEmpty(query.searchMethod) && !string.IsNullOrEmpty(query.userId))
            {
                if (query.searchMethod == "1")
                {
                    sql += @" AND a.USER_ID = :userID";
                    parameters.Add(new OracleParameter("userID", query.userId));
                }
                else if (query.searchMethod == "2")
                {
                    sql += @" AND a.USER_ID LIKE :userID";
                    parameters.Add(new OracleParameter("userID", query.userId + "%"));
                }
            }

            sql += @" ORDER BY a.OU_ID ,a.USER_ID";

            using var activity = OracleDBActivitySource.StartActivity("OracleDB -GetUsersOfSameUnitByUnit");
            using (ScopeContext.PushProperty("SqlCommand", sql))
            {
                try
                {
                    parameters.Add(new OracleParameter("branchCode", query.branchCode));
                    parameters.Add(new OracleParameter("submitBranchCode", query.submitBranchCode ?? string.Empty));

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "取得使用者同單位人員列表");
                    return dictList.Select(_entityHelper.Convert<UserInfoEntity>);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, $"GetUsersOfSameUnitByUnit 取得使用者同單位人員列表失敗 Message:{ex.ToString}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 取得使用者主管
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<ApplySupervisorInfoEntity?> GetApplicantSupervisor(string userId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetApplicantSupervisor");
            using (ScopeContext.PushProperty("GetApplicantSupervisor", "取得使用者主管"))
            {
                try
                {
                    var sql = @" 
                        SELECT 
                          MGR.USER_ID AS UserId
                          , MGR.USER_NAME AS UserName
                          , MGR.BRANCH_CODE AS BranchCode
                          , MGR.OU_ID AS OuId
                          , MGR.USER_EMAIL AS UserEmail
                          , MGR.APPRO_LEVEL AS ApproLevel
                          , MGR.MGR_ID AS MgrId
                        FROM IAMCO_USER U
                        INNER JOIN IAMCO_USER MGR
                          ON U.MGR_ID = MGR.USER_ID
                        WHERE U.USER_ID = :userid";

                    var parameters = new List<OracleParameter>
                    {
                        new OracleParameter("userid", userId)
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql.ToString(), parameters, _nLogger, "取得使用者主管資料");
                    return dictList.Select(d => _entityHelper.Convert<ApplySupervisorInfoEntity>(d)).FirstOrDefault();
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _nLogger.Error(ex, $"GetApplicantSupervisor 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        //temp
        public async Task<List<PxxtCodeEntity>> tempPxxtCode(string p_SUB_SYS, string p_DATA_TYPE, string p_CODE = "")
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-TEMP_PXXT_CODE");
            var parameters = new List<OracleParameter>
            {

                new OracleParameter("subsys", p_SUB_SYS),
                new OracleParameter("dataType", p_DATA_TYPE),
                new OracleParameter("p_CODE", String.IsNullOrEmpty(p_CODE)? DBNull.Value: p_CODE),
                new OracleParameter("cname",  DBNull.Value),
                new OracleParameter("ename",  DBNull.Value),
            };

            var dt = new List<Dictionary<string, object>>();

            var strSql = new StringBuilder();
            strSql.AppendLine("SELECT A.CODE,");
            strSql.AppendLine("       A.CODE_CNAME");
            strSql.AppendLine("  FROM ICMCO_CODE A");
            strSql.AppendLine(" WHERE A.SUB_SYS = :subsys");
            strSql.AppendLine("   AND A.DATA_TYPE = :dataType");
            strSql.AppendLine("   AND (A.CODE = :p_CODE OR NVL(:p_CODE, 'X') = 'X')");
            strSql.AppendLine("   AND (A.CODE_CNAME = :cname OR NVL(:cname, 'X') = 'X')");
            strSql.AppendLine("   AND (A.CODE_ENAME = :ename OR NVL(:ename, 'X') = 'X')");
            //    strSql.AppendLine("   AND A.BRANCH_CODE = :branchCode");
            strSql.AppendLine("   AND A.VALID_S_DATE <= TRUNC(SYSDATE)");
            strSql.AppendLine("   AND A.VALID_E_DATE >= TRUNC(SYSDATE)");
            strSql.AppendLine("   AND A.VALID_S_DATE = (");
            strSql.AppendLine("       SELECT MAX(VALID_S_DATE)");
            strSql.AppendLine("         FROM ICMCO_CODE");
            strSql.AppendLine("        WHERE SUB_SYS = :subsys");
            strSql.AppendLine("          AND DATA_TYPE = :dataType");
            strSql.AppendLine("          AND CODE = A.CODE");
            strSql.AppendLine("          AND (CODE = :p_CODE OR NVL(:p_CODE, 'X') = 'X')");
            strSql.AppendLine("          AND (CODE_CNAME = :cname OR NVL(:cname, 'X') = 'X')");
            strSql.AppendLine("          AND (CODE_ENAME = :ename OR NVL(:ename, 'X') = 'X')");
            //    strSql.AppendLine("          AND BRANCH_CODE = :branchCode");
            strSql.AppendLine("          AND VALID_S_DATE <= TRUNC(SYSDATE)");
            strSql.AppendLine("          AND VALID_E_DATE >= TRUNC(SYSDATE)");
            strSql.AppendLine("          AND TXT_STATUS <> '3'");
            strSql.AppendLine("   )");
            strSql.AppendLine("   AND A.TXT_STATUS <> '3'");
            strSql.AppendLine(" ORDER BY A.CODE");

            try
            {
                dt = await _oracleTraceHelper.ExecuteReaderAsync(strSql.ToString(),
                parameters, _nLogger, "查詢PXX");

                List<PxxtCodeEntity> list = dt.AsEnumerable().Select(dr => new PxxtCodeEntity
                {
                    //SUB_SYS = dr["SUB_SYS"]?.ToString() ?? string.Empty,
                    //DATA_TYPE = dr["DATA_TYPE"]?.ToString() ?? string.Empty,
                    CODE = dr["CODE"]?.ToString() ?? string.Empty,
                    CODE_CNAME = dr["CODE_CNAME"]?.ToString() ?? string.Empty,
                    //CODE_ENAME = dr["CODE_ENAME"]?.ToString() ?? string.Empty,
                    //VALID_S_DATE = dr["VALID_S_DATE"]?.ToString() ?? string.Empty,
                    //VALID_E_DATE = dr["VALID_E_DATE"]?.ToString() ?? string.Empty,
                    //LIST_CTEXT = $"{dr["CODE"]}-{dr["CODE_CNAME"]}"
                }).ToList();


                var logger = LogManager.GetCurrentClassLogger();
                logger.Info($"查詢PXXT_CODE");

                return list;
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB TEMP_PXXT_CODE 讀取失敗");
                throw;
            }
        }

        /// <summary>
        /// 登入者雍有的Funtion
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<List<FuntionInfoDto>> GetLoginUserFuntionInfo(LoginUserInfoQuery query, string funCategory)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetLoginUserFuntionInfo");

 
                var dict = await _oracleTraceHelper.ExecuteReaderAsync(
                     @"                        
                        SELECT 
                            DISTINCT SYSTEM_CODE AS SysCode
                            , FUN_ID AS FunId
                            , FUN_NAME AS FunName
                            , PRG_PATH AS PrgPath
                            , PARENT_FUN_ID AS ParentFunId
                            , FUN_VISIBLE AS FunVisible
                            , ROLE_ID AS RoleId
                        FROM
                        (
                                SELECT 
                                    F.FUN_ID
                                    , F.SYSTEM_CODE
                                    , F.FUN_NAME
                                    , F.PRG_PATH
                                    , F.PARENT_FUN_ID
                                    , F.FUN_VISIBLE
                                    , UR.ROLE_ID
                                FROM IAMNO_FUNCTION F
                                INNER JOIN IAMNO_REL_ROLE_FUN RF
                                    ON F.FUN_ID = RF.FUN_ID
                                INNER JOIN IAMNO_ROLE R
                                    ON RF.ROLE_ID = R.ROLE_ID
                                INNER JOIN IAMNO_REL_USER_ROLE UR
                                    ON R.ROLE_ID = UR.ROLE_ID
                              --  WHERE F.BUS_CODE = :buscode  --不使用BUS_CODE過濾條件
                                WHERE F.FUN_CATEGORY = :funcategory
                                AND UR.USER_ID = :userid
                                AND UR.BRANCH_CODE = :branchcode
                                UNION
                                SELECT 
                                    F.FUN_ID
                                    , F.SYSTEM_CODE
                                    , F.FUN_NAME
                                    , F.PRG_PATH
                                    , F.PARENT_FUN_ID
                                    , F.FUN_VISIBLE
                                    , NULL AS ROLE_ID
                                FROM IAMNO_FUNCTION F
                                INNER JOIN IAMNO_REL_USER_FUN UF
                                    ON F.FUN_ID = UF.FUN_ID
                              --  WHERE F.BUS_CODE = :buscode --不使用BUS_CODE過濾條件
                                WHERE F.FUN_CATEGORY = :funcategory
                                AND UF.USER_ID = :userid
                                AND UF.BRANCH_CODE = :branchcode
                            ) A
                            ORDER BY A.FUN_ID asc
                        ",
                    new[]
                    {
                        new OracleParameter("buscode", query.busCode),
                        new OracleParameter("funcategory", funCategory),
                        new OracleParameter("userid", query.userId),
                        new OracleParameter("branchcode", query.branchCode)
                    });

  
                 
                return dict.Select(_entityHelper.Convert<FuntionInfoDto>).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetLoginUserFuntionInfo failed Message:{ex.Message},Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 登入者雍有的Funtion
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<List<FuntionInfoDto>> GetFuntionInfoByRoleId(string roleId, string funCategory)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetFuntionInfoByRoleId");

                var dict = await _oracleTraceHelper.ExecuteReaderAsync(
                     @"
                        SELECT DISTINCT
                             F.SYSTEM_CODE AS SysCode
                            , F.FUN_ID AS FunId                            
                            , F.FUN_NAME AS FunName
                            , F.PRG_PATH AS PrgPath
                            , F.PARENT_FUN_ID AS ParentFunId
                            , F.FUN_VISIBLE AS FunVisible
                        FROM IAMNO_FUNCTION F
                        INNER JOIN IAMNO_REL_ROLE_FUN RF
                            ON F.FUN_ID = RF.FUN_ID
                        WHERE RF.ROLE_ID = :roleId
                            AND F.FUN_CATEGORY = :funCategory
                        ORDER BY F.FUN_ID ASC
                        ",
                    new[]
                    {
                        new OracleParameter("roleId", roleId),
                        new OracleParameter("funCategory", funCategory)
                    });

                return dict.Select(_entityHelper.Convert<FuntionInfoDto>).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetFuntionInfoByRoleId failed Message:{ex.Message},Inner:{ex.InnerException}");
                throw;
            }
        }
        /// <summary>
        /// 登入者雍有的Funtion
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<List<ButtonPermissionInfoDto>> GetButtonPermissionInfo(LoginUserInfoQuery query, string funCategory)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetLoginUserFuntionInfo");

                var dict = await _oracleTraceHelper.ExecuteReaderAsync(
                     @"                        
                        SELECT 
                            FUN_ID AS FunId
                            ,BTN_ID AS BtnId
                        FROM
                        (
                                SELECT 
                                    RF.FUN_ID
                                    , FB.BTN_ID
                                FROM IAMNO_FUNCTION F
                                INNER JOIN IAMNO_REL_ROLE_FUN RF
                                    ON F.FUN_ID = RF.FUN_ID
                                INNER JOIN IAMNO_ROLE R
                                    ON RF.ROLE_ID = R.ROLE_ID
                                INNER JOIN IAMNO_REL_USER_ROLE UR
                                    ON R.ROLE_ID = UR.ROLE_ID
                                INNER JOIN IAMNO_REL_FUN_BTN FB
                                    ON RF.SYSTEM_CODE = FB.SYSTEM_CODE
                                    AND RF.ROLE_ID = FB.ROLE_ID
                                    AND RF.FUN_ID = FB.FUN_ID
                                -- WHERE F.BUS_CODE = :buscode  -- 不使用
                                WHERE F.FUN_CATEGORY = :funcategory
                                AND UR.USER_ID = :userid
                                AND UR.BRANCH_CODE = :branchcode
                                UNION
                                SELECT 
                                    UF.FUN_ID
                                    , FB.BTN_ID
                                FROM IAMNO_FUNCTION F
                                INNER JOIN IAMNO_REL_USER_FUN UF
                                    ON F.FUN_ID = UF.FUN_ID
                                INNER JOIN IAMNO_REL_FUN_BTN FB
                                    ON UF.USER_ID = FB.ROLE_ID
                                    AND UF.FUN_ID = FB.FUN_ID
                               -- WHERE F.BUS_CODE = :buscode  -- 不使用
                                WHERE F.FUN_CATEGORY = :funcategory
                                AND UF.USER_ID = :userid
                                AND UF.BRANCH_CODE = :branchcode
                            ) A
                            ORDER BY A.FUN_ID asc
                        ",
                    new[]
                    {
                        new OracleParameter("buscode", query.busCode),
                        new OracleParameter("funcategory", funCategory),
                        new OracleParameter("userid", query.userId),
                        new OracleParameter("branchcode", query.branchCode)
                    });

                return dict.Select(_entityHelper.Convert<ButtonPermissionInfoDto>).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetLoginUserFuntionInfo failed Message:{ex.Message},Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 登入者雍有的Funtion
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<List<ButtonPermissionInfoDto>> GetButtonPermissionInfoByRoleId(string roleId, string funCategory)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-ButtonPermissionInfoByRoleId");

                var dict = await _oracleTraceHelper.ExecuteReaderAsync(
                     @"
                        SELECT
                            FB.FUN_ID AS FunId
                            ,FB.BTN_ID AS BtnId
                        FROM IAMNO_REL_ROLE_FUN RF
                        INNER JOIN IAMNO_FUNCTION F
                            ON RF.FUN_ID = F.FUN_ID
                        INNER JOIN IAMNO_REL_FUN_BTN FB
                            ON RF.SYSTEM_CODE = FB.SYSTEM_CODE
                            AND RF.ROLE_ID = FB.ROLE_ID
                            AND RF.FUN_ID = FB.FUN_ID
                        WHERE RF.ROLE_ID = :roleId
                            AND F.FUN_CATEGORY = :funCategory
                        ORDER BY FB.FUN_ID ASC
                        ",
                    new[]
                    {
                        new OracleParameter("roleId", roleId),
                        new OracleParameter("funCategory", funCategory)
                    });

                return dict.Select(_entityHelper.Convert<ButtonPermissionInfoDto>).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetLoginUserFuntionInfo failed Message:{ex.Message},Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 取得子系統代號
        /// </summary>
        /// <param name="systemCode">系統代碼</param>
        /// <returns></returns>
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
        /// 根據傳入的FUN_ID清單，查詢這些功能在ICMCO_CODE中的所有按鈕權限定義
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

        /// <summary>
        /// 取得指定子系統的畫面功能清單
        /// </summary>
        /// <param name="busCode">子系統代碼</param>
        /// <returns>功能與按鈕權限定義清單</returns>
        public async Task<IEnumerable<FunctionEntity>> GetSubFunction(string busCode)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetSubFunction");
            using (ScopeContext.PushProperty("GetSubFunction", "取得指定子系統的畫面功能清單"))
            {
                try
                {
                    if (string.IsNullOrEmpty(busCode))
                    {
                        _nLogger.Warn("GetSubFunction: 傳入的子系統代碼為空");
                        return Enumerable.Empty<FunctionEntity>();
                    }

                    _nLogger.Debug("GetSubFunction: BusCode = {busCode}", busCode);

                    // 使用 StringBuilder 建立 SQL
                    StringBuilder sql = new StringBuilder();
                    sql.Append("SELECT DISTINCT FUN_ID, FUN_NAME ");
                    sql.Append("FROM IAMNO_FUNCTION ");
                    sql.Append("WHERE SUBSTR(FUN_ID, 4, 2) = 'NC' ");
                    sql.Append("AND FUN_TYPE = '2' ");
                    sql.Append("AND PRG_PATH IS NOT NULL ");
                    sql.Append("AND SUBSTR(FUN_ID, 1, 3) = :busCode ");
                    sql.Append("ORDER BY FUN_ID");

                    var parameters = new List<OracleParameter>
                    {
                        new OracleParameter("busCode", busCode)
                    };
                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                        sql.ToString(),
                        parameters,
                        _nLogger,
                        "GetSubFunction");

                    var entityList = dictList.Select(dict => _entityHelper.Convert<FunctionEntity>(dict)).ToList();

                    _nLogger.Debug("GetSubFunction: 查詢完成，返回 {Count} 筆資料", entityList.Count);

                    return entityList;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _nLogger.Error(ex, "GetSubFunction 發生例外: BusCode = {busCode}", busCode, ex.ToString());
                    throw;
                }
            }
        }

        /// <summary>
        /// 建立授權明細查詢 SQL (角色 + 功能 UNION ALL)
        /// </summary>
        private (StringBuilder sql, List<OracleParameter> Parameters) BuildAuthorizationDetailQuery(StringBuilder sqlBuilder, List<OracleParameter> parameters, AuthorizedRoleFunQuery request)
        {
            sqlBuilder.AppendLine("-- 查詢授權明細 (角色 + 功能)");

            // Part A: 角色授權
            sqlBuilder.AppendLine("SELECT");
            sqlBuilder.AppendLine("    u.USER_ID,");
            sqlBuilder.AppendLine("    u.USER_NAME,");
            sqlBuilder.AppendLine("    ur.SYSTEM_CODE,");
            sqlBuilder.AppendLine("    a.SYSTEM_NAME,");
            sqlBuilder.AppendLine("    'R' AS ROLE_FUN_TYPE,");
            sqlBuilder.AppendLine("    ur.ROLE_ID AS CODE,");
            sqlBuilder.AppendLine("   NVL(r.ROLE_NAME, ur.ROLE_ID) AS CNAME,");
            //sqlBuilder.AppendLine("    r.ROLE_REMARK AS Description,");
            //sqlBuilder.AppendLine("    ur.CRE_DT AS CREDT,");
            sqlBuilder.AppendLine("    ur.BRANCH_CODE");
            sqlBuilder.AppendLine("FROM IAMNO_USER u");
            sqlBuilder.AppendLine("INNER JOIN IAMNO_REL_USER_ROLE ur ON u.USER_ID = ur.USER_ID AND u.BRANCH_CODE = ur.BRANCH_CODE");
            sqlBuilder.AppendLine("LEFT JOIN IAMNO_ROLE r ON ur.ROLE_ID = r.ROLE_ID AND ur.SYSTEM_CODE = r.SYSTEM_CODE");
            sqlBuilder.AppendLine("LEFT JOIN IAMNO_APPLICATION a ON ur.SYSTEM_CODE = a.SYSTEM_CODE");
            sqlBuilder.AppendLine("WHERE 1=1");

            AppendWhereConditions(sqlBuilder, parameters, request, "u", includeApId: true, apTableAlias: "ur", paramSuffix: "");

            sqlBuilder.AppendLine();
            sqlBuilder.AppendLine("UNION ALL");
            sqlBuilder.AppendLine();

            // Part B: 功能授權
            sqlBuilder.AppendLine("SELECT");
            sqlBuilder.AppendLine("    u.USER_ID,");
            sqlBuilder.AppendLine("    u.USER_NAME,");
            sqlBuilder.AppendLine("    uf.SYSTEM_CODE,");
            sqlBuilder.AppendLine("    a.SYSTEM_NAME,");
            sqlBuilder.AppendLine("    'F' AS ROLE_FUN_TYPE,");
            sqlBuilder.AppendLine("    uf.FUN_ID AS CODE,");
            sqlBuilder.AppendLine("    NVL(f.FUN_NAME, uf.FUN_ID) AS CNAME,");
            //sqlBuilder.AppendLine("    f.FUN_REMARK AS Description,");
            //sqlBuilder.AppendLine("    uf.CRE_DT AS CREDT,");
            sqlBuilder.AppendLine("    uf.BRANCH_CODE");
            sqlBuilder.AppendLine("FROM IAMNO_USER u");
            sqlBuilder.AppendLine("INNER JOIN IAMNO_REL_USER_FUN uf ON u.USER_ID = uf.USER_ID AND u.BRANCH_CODE = uf.BRANCH_CODE");
            sqlBuilder.AppendLine("LEFT JOIN IAMNO_FUNCTION f ON uf.FUN_ID = f.FUN_ID AND uf.SYSTEM_CODE = f.SYSTEM_CODE");
            sqlBuilder.AppendLine("LEFT JOIN IAMNO_APPLICATION a ON uf.SYSTEM_CODE = a.SYSTEM_CODE");
            sqlBuilder.AppendLine("WHERE 1=1");

            AppendWhereConditions(sqlBuilder, parameters, request, "u", includeApId: true, apTableAlias: "uf", paramSuffix: "2");

            // 排序
            //sqlBuilder.AppendLine(isForPrint
            //    ? "ORDER BY USER_ID, SYSTEM_CODE, ROLE_FUN_TYPE, CODE"
            //    : "ORDER BY SYSTEM_CODE, ROLE_FUN_TYPE, CODE");

            // 排序
            sqlBuilder.AppendLine("ORDER BY SYSTEM_CODE, ROLE_FUN_TYPE, CODE");

            return (sqlBuilder, parameters);
        }

        /// <summary>
        /// 加入 WHERE 條件（統一處理所有條件）
        /// </summary>
        private void AppendWhereConditions(
            StringBuilder sqlBuilder,
            List<OracleParameter> parameters,
            AuthorizedRoleFunQuery request,
            string userTableAlias,
            bool includeApId = false,
            string? apTableAlias = null,
            string paramSuffix = "")
        {
            // 1. 分區別條件 (必要)
            sqlBuilder.AppendLine($"  AND {userTableAlias}.BRANCH_CODE = :BranchCode{paramSuffix}");
            parameters.Add(new OracleParameter($"BranchCode{paramSuffix}", OracleDbType.Varchar2)
            {
                Value = request.BranchCode
            });

            // 2. 使用者ID條件 (必要，支援多筆)
            if (request.UserIds != null && request.UserIds.Count != 0)
            {
                if (request.UserIds.Count == 1)
                {
                    sqlBuilder.AppendLine($"  AND {userTableAlias}.USER_ID = :UserId{paramSuffix}");
                    parameters.Add(new OracleParameter($"UserId{paramSuffix}", OracleDbType.Varchar2)
                    {
                        Value = request.UserIds[0]
                    });
                }
                else
                {
                    var paramNames = string.Join(",", request.UserIds.Select((_, i) => $":UserId{paramSuffix}{i}"));
                    sqlBuilder.AppendLine($"  AND {userTableAlias}.USER_ID IN ({paramNames})");
                    for (int i = 0; i < request.UserIds.Count; i++)
                    {
                        parameters.Add(new OracleParameter($"UserId{paramSuffix}{i}", OracleDbType.Varchar2)
                        {
                            Value = request.UserIds[i]
                        });
                    }
                }
            }

            // 3. 組織單位條件 (選填，支援多筆)
            if (request.OuIds != null && request.OuIds.Any())
            {
                if (request.OuIds.Count == 1)
                {
                    sqlBuilder.AppendLine($"  AND {userTableAlias}.OU_ID = :OuId{paramSuffix}");
                    parameters.Add(new OracleParameter($"OuId{paramSuffix}", OracleDbType.Varchar2)
                    {
                        Value = request.OuIds[0]
                    });
                }
                else
                {
                    var paramNames = string.Join(",", request.OuIds.Select((_, i) => $":OuId{paramSuffix}{i}"));
                    sqlBuilder.AppendLine($"  AND {userTableAlias}.OU_ID IN ({paramNames})");
                    for (int i = 0; i < request.OuIds.Count; i++)
                    {
                        parameters.Add(new OracleParameter($"OuId{paramSuffix}{i}", OracleDbType.Varchar2)
                        {
                            Value = request.OuIds[i]
                        });
                    }
                }
            }

            // 4. 啟用狀態條件
            if (!string.IsNullOrWhiteSpace(request.IdEnable) && request.IdEnable != "A")
            {
                sqlBuilder.AppendLine($"  AND {userTableAlias}.ID_ENABLE = :IdEnable{paramSuffix}");
                parameters.Add(new OracleParameter($"IdEnable{paramSuffix}", OracleDbType.Varchar2)
                {
                    Value = request.IdEnable
                });
            }

            // 5. 有效日期條件
            if (request.EDate != null)
            {
                sqlBuilder.AppendLine($"  AND ({userTableAlias}.SDATE IS NULL OR {userTableAlias}.SDATE <= :EffectiveDate{paramSuffix})");
                sqlBuilder.AppendLine($"  AND ({userTableAlias}.EDATE IS NULL OR {userTableAlias}.EDATE >= :EffectiveDate{paramSuffix})");
                parameters.Add(new OracleParameter($"EffectiveDate{paramSuffix}", OracleDbType.Date)
                {
                    Value = request.EDate
                });
            }

            // 6. 應用系統條件 (選填，僅用於授權明細查詢)
            if (includeApId && !string.IsNullOrWhiteSpace(request.SystemId) && !string.IsNullOrWhiteSpace(apTableAlias))
            {
                sqlBuilder.AppendLine($"  AND {apTableAlias}.SYSTEM_CODE = :SystemId{paramSuffix}");
                parameters.Add(new OracleParameter($"SystemId{paramSuffix}", OracleDbType.Varchar2)
                {
                    Value = request.SystemId
                });
            }
        }

        /// <summary>
        /// 讀取使用者帳號名稱與角色清單
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="branchCode"></param>
        /// <returns></returns>
        /// <exception cref="NullReferenceException"></exception>
        public async Task<IEnumerable<RoleEntity>> GetRoleListById(string userId, string? branchCode)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetRoleList");

                var sql = @"
                             SELECT DISTINCT 
                                 a.AP_ID
                                 , a.ROLE_ID  
                               FROM IAMCO_USER_ROLE a
                              WHERE a.BRANCH_CODE = DECODE(:branchCode, '', a.BRANCH_CODE, :branchCode)
                                AND a.USER_ID = :userId
                           ORDER BY a.AP_ID, a.ROLE_ID";

                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("userId", userId),
                    new OracleParameter("branchCode", branchCode ?? (object)DBNull.Value)
                };
                return await _oracleTraceHelper.ExecuteQueryAsync<RoleEntity>(sql, parameters, _nLogger, "讀取使用者角色清單，查詢完成");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetRoleList] 一般錯誤 - Message: {ex.Message}");
                _nLogger.Error(ex, $"[GetRoleList] 一般錯誤 - Message: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 查詢使用者已授予的角色
        /// </summary>
        /// <param name="branchCode">業務組別代碼</param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<IEnumerable<RoleEntity>> GetUserAssignedRoles(string systemCode, string branchCode, string userId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetUserAssignedRoles");
            var sql = @"
                          SELECT b.ROLE_ID
                            , b.ROLE_NAME
                            , b.ROLE_TYPE
                            , b.ROLE_KIND
                            , b.ROLE_DESC
                            , b.SORT_ORDER
                            , b.MGR_BRANCH_CODE
                            , b.MGR_OU_ID
                            , ( SELECT CASE WHEN count(*) > 0 THEN 'Y' ELSE 'N' END AS Flag
                                FROM IAMNO_REL_ROLE_FUN x
                                  , IAMNO_FUNCTION y
                                      WHERE x.SYSTEM_CODE = a.SYSTEM_CODE
                                      AND x.ROLE_ID     = a.ROLE_ID
                                      AND x.SYSTEM_CODE = y.SYSTEM_CODE
                                      AND x.FUN_ID      = y.FUN_ID
                                      AND y.SENSITIVE_FUN_FLAG = 'Y'
                                  ) AS HAS_SENSITIVE_FUN_FLAG   
                               FROM IAMNO_REL_USER_ROLE a
                                  , IAMNO_ROLE b
                               WHERE a.SYSTEM_CODE = :systemCode
                               AND a.BRANCH_CODE = :branchCode
                               AND a.USER_ID = :userId
                               AND a.SYSTEM_CODE = b.SYSTEM_CODE 
                               AND a.ROLE_ID = b.ROLE_ID
                              ORDER BY a.ROLE_ID ";
            var parameters = new List<OracleParameter>
            {
               new OracleParameter("systemCode",systemCode),
               new OracleParameter("branchCode",branchCode),
               new OracleParameter("userId",userId),
            };
            return await _oracleTraceHelper.ExecuteQueryAsync<RoleEntity>(sql, parameters, _nLogger, "讀取使用者已授予的角色，查詢完成");
        }



        /// <summary>
        /// 使用者已授予功能權利查詢
        /// </summary>
        /// <param name="systemCode">系統代碼</param>
        /// <param name="branchCode">業務組別代碼</param>
        /// <param name="userId">使用者代碼</param>
        /// <returns></returns>
        public async Task<IEnumerable<FunctionEntity>> GetUserAssignedFunctions(string systemCode, string branchCode, string userId, string? busCode)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetUserAssignedFunctions");
            // 底下修增加 REMOTE_CALL_FLAG、REMOTE_BUS_CODE、REMOTE_FUN_CODE Eric 2026/6/3
            var sql = @"
               SELECT x.FUN_ID, x.FUN_NAME, x.PARENT_FUN_ID, x.BUS_CODE, x.SORT_ORDER, x.PRG_PATH, x.SINGLE_AUTH_FLAG,x.REMOTE_CALL_FLAG, x.REMOTE_BUS_CODE, x.REMOTE_FUN_CODE
               FROM ( 
               SELECT A.FUN_ID, A.PARENT_FUN_ID, A.FUN_NAME, A.FUN_TYPE, A.FUN_DESC      
                     ,A.PRG_PATH, A.REMOTE_CALL_FLAG, SORT_ORDER, A.BUS_CODE, 'N' AS  SINGLE_AUTH_FLAG    
                     ,A.REMOTE_BUS_CODE, A.REMOTE_FUN_CODE
               FROM IAMNO_FUNCTION A,             
                 IAMNO_REL_USER_ROLE B,          
                 IAMNO_REL_ROLE_FUN C           
              WHERE A.SYSTEM_CODE =  :systemCode                                            
                AND A.FUN_VISIBLE = 'Y'                                                 
                AND B.SYSTEM_CODE = A.SYSTEM_CODE                                             
                AND B.BRANCH_CODE = :branchCode                                      
                AND B.USER_ID = :userId                                           
                AND C.SYSTEM_CODE = A.SYSTEM_CODE                                             
                AND C.FUN_ID = A.FUN_ID                                            
                AND C.ROLE_ID = B.ROLE_ID
                AND A.FUN_ID <> 'ROOT'
            UNION                                                                     
             SELECT E.FUN_ID, E.PARENT_FUN_ID, E.FUN_NAME, E.FUN_TYPE, E.FUN_DESC      
                ,E.PRG_PATH, E.REMOTE_CALL_FLAG, SORT_ORDER, E.BUS_CODE,                       
                 NVl(                                                               
                      (SELECT 'N'                                                     
                         FROM IAMNO_FUNCTION F,   
                              IAMNO_REL_USER_ROLE G,
                              IAMNO_REL_ROLE_FUN H 
                        WHERE F.SYSTEM_CODE = :systemCode                                 
                          AND F.FUN_VISIBLE = 'Y'                                      
                          AND G.SYSTEM_CODE = F.SYSTEM_CODE                                  
                          AND G.BRANCH_CODE = :branchCode                           
                          AND G.USER_ID = :userId                                
                          AND H.SYSTEM_CODE = F.SYSTEM_CODE                                  
                          AND H.FUN_ID = F.FUN_ID                                 
                          AND H.ROLE_ID = G.ROLE_ID                                 
                          AND E.PARENT_FUN_ID=F.FUN_ID                                 
                          AND ROWNUM = 1)                                              
                 ,'Y') AS  SINGLE_AUTH_FLAG
                 ,E.REMOTE_BUS_CODE, E.REMOTE_FUN_CODE
                FROM IAMNO_REL_USER_FUN D,           
                 IAMNO_FUNCTION E             
               WHERE D.SYSTEM_CODE = :systemCode                                                  
                AND D.BRANCH_CODE = :branchCode                                      
                AND D.USER_ID = :userId                                                
                AND D.FUN_ID = E.FUN_ID                                                 
                AND E.SYSTEM_CODE = :systemCode                                                  
                AND E.FUN_VISIBLE = 'Y'                                                 
                AND NOT EXISTS (                                                        
                     SELECT 1                                                        
                       FROM IAMNO_FUNCTION F,  
                            IAMNO_REL_USER_ROLE G,
                            IAMNO_REL_ROLE_FUN H
                      WHERE F.SYSTEM_CODE = :systemCode                                 
                        AND F.FUN_VISIBLE = 'Y'                                      
                        AND G.SYSTEM_CODE = F.SYSTEM_CODE                                  
                        AND G.BRANCH_CODE = :branchCode                           
                        AND G.USER_ID = :userId                                
                        AND H.SYSTEM_CODE = F.SYSTEM_CODE                                  
                        AND H.FUN_ID = F.FUN_ID                                 
                        AND H.ROLE_ID = G.ROLE_ID                                 
                        AND D.FUN_ID = F.FUN_ID ) 
             ) x  
               WHERE (
              ( :busCode IS NOT NULL AND x.BUS_CODE = :busCode)
               OR
              ( :busCode IS NULL AND x.BUS_CODE != 'IAM')
            )
            ORDER BY x.PARENT_FUN_ID
              , x.SORT_ORDER
              , x.FUN_ID";

            try
            {
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("systemCode",systemCode),
                    new OracleParameter("branchCode",branchCode),
                    new OracleParameter("userId",userId),
                    new OracleParameter("busCode",busCode ?? (object)DBNull.Value),
                };
                var result = await _oracleTraceHelper.ExecuteQueryAsync<FunctionEntity>(sql, parameters, _nLogger, "查詢使用者已授予功能權利，查詢完成");
                return result;
            }
            catch (OracleException oex)
            {
                Console.WriteLine($"[GetUserAssignedFunctions] Oracle 錯誤 - ErrorCode: {oex.Number}, Message: {oex.Message}");
                Console.WriteLine($"[GetUserAssignedFunctions] 錯誤 SQL: {sql}");
                Console.WriteLine($"[GetUserAssignedFunctions] 參數: SystemCode={systemCode}, BranchCode={branchCode}, UserId={userId}, BusCode={busCode ?? "NULL"}");
                _nLogger.Error(oex, $"[GetUserAssignedFunctions] Oracle 錯誤 - ErrorCode: {oex.Number}, Message: {oex.Message}");
                _nLogger.Error($"[GetUserAssignedFunctions] 錯誤 SQL: {sql}");
                _nLogger.Error($"[GetUserAssignedFunctions] 參數: SystemCode={systemCode}, BranchCode={branchCode}, UserId={userId}, BusCode={busCode ?? "NULL"}");

                // 特別檢查是否為資料表不存在的錯誤 (ORA-00942)
                if (oex.Number == 942)
                {
                    Console.WriteLine($"[GetUserAssignedFunctions] 偵測到資料表或視圖不存在錯誤 (ORA-00942)");
                    Console.WriteLine($"[GetUserAssignedFunctions] 請檢查以下資料表是否存在:");
                    Console.WriteLine($"  - IAMNO_FUNCTION");
                    Console.WriteLine($"  - IAMNO_REL_USER_ROLE");
                    Console.WriteLine($"  - IAMNO_REL_ROLE_FUN");
                    Console.WriteLine($"  - IAMNO_REL_USER_FUN");
                    _nLogger.Error($"[GetUserAssignedFunctions] 偵測到資料表或視圖不存在錯誤 (ORA-00942)");
                    _nLogger.Error($"[GetUserAssignedFunctions] 請檢查以下資料表是否存在:");
                    _nLogger.Error($"  - IAMNO_FUNCTION");
                    _nLogger.Error($"  - IAMNO_REL_USER_ROLE");
                    _nLogger.Error($"  - IAMNO_REL_ROLE_FUN");
                    _nLogger.Error($"  - IAMNO_REL_USER_FUN");
                }

                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetUserAssignedFunctions] 一般錯誤 - Message: {ex.Message}");
                _nLogger.Error(ex, $"[GetUserAssignedFunctions] 一般錯誤 - Message: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 取得主管資料
        /// </summary>      
        /// <param name="ouId">組室別代碼</param>
        /// <param name="branchCode">分區別代碼</param>
        /// <returns>使用者資訊實體</returns>         
        public async Task<List<MgrInfoEntity>> GetSupervisorList(string branchCode, string? ouId)
        {
            var sql = new StringBuilder();
            sql.AppendLine("SELECT U.BRANCH_CODE");
            sql.AppendLine("     , U.USER_ID");
            sql.AppendLine("     , U.USER_NAME");
            sql.AppendLine("     , U.OU_ID");
            sql.AppendLine("     , U.APPRO_LEVEL");
            sql.AppendLine("  FROM IAMCO_USER U");
            sql.AppendLine(" WHERE U.BRANCH_CODE = :branchCode");
            sql.AppendLine("   AND U.APPRO_LEVEL LIKE '%1'");

            var parameters = new List<OracleParameter>
            {
                new OracleParameter("branchCode", branchCode)
            };

            if (!string.IsNullOrEmpty(ouId))
            {
                sql.AppendLine("   AND U.OU_ID = :ouId");
                parameters.Add(new OracleParameter("ouId", ouId));
            }

            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetSupervisorList", ActivityKind.Client);
            using (ScopeContext.PushProperty("SqlCommand", sql))
            {
                try
                {
                    var dict = await _oracleTraceHelper.ExecuteReaderAsync(
                        sql.ToString(),
                        parameters.ToArray(),
                        _nLogger,
                        "取得主管資訊");

                    activity?.SetStatus(ActivityStatusCode.Ok, "GetSupervisorList 取得主管資訊 分區別代碼:" + branchCode + ", 組室別代碼:" + (ouId ?? "全部") + " 取得成功");
                    return dict.Select(_entityHelper.Convert<MgrInfoEntity>).ToList();
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"GetSupervisorList 取得主管資訊失敗 Message:{ex.ToString}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }
          
    }
}