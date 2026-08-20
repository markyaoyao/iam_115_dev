using Med3Core.IAMNC.Business.EF.Helper;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Domain.Entity;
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
    /// IAMNC2020N01 使用者角色授權申請資料庫存取層
    /// </summary>
    /// <remarks>
    /// 此Repository負責處理使用者角色授權申請相關的資料庫操作，包含：
    /// 1. 角色與權限資料查詢
    /// 2. 使用者角色關聯查詢
    /// 3. 組織資訊查詢
    /// 4. 申請單流程資料查詢
    /// </remarks>
    public partial class IAMNC2020N01Repository : IIAMNC2020N01Repository
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<IAMNC2020N01Repository> _logger;
        private readonly IOracleTracingHelper _oracleTraceHelper;
        private readonly IDictionaryToEntityHelper _entityHelper;
        private readonly IIAMNCFlowLibRepository _IAMNCFlowLibRepository;

        private readonly ActivitySource OracleDBActivitySource = new ActivitySource("OrcaleDbService");

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="IAMNCFlowLibRepository">IAMNC流程庫資料庫存取介面</param>
        /// <param name="logger">日誌記錄器</param>
        /// <param name="oracleTraceHelper">Oracle追蹤輔助工具</param>
        /// <param name="entityHelper">字典轉實體輔助工具</param>
        public IAMNC2020N01Repository(IIAMNCFlowLibRepository IAMNCFlowLibRepository, ILogger<IAMNC2020N01Repository> logger, IOracleTracingHelper oracleTraceHelper, IDictionaryToEntityHelper entityHelper)
        {
            _IAMNCFlowLibRepository = IAMNCFlowLibRepository;
            _logger = logger;
            _oracleTraceHelper = oracleTraceHelper;
            _entityHelper = entityHelper;
        }

        /// <summary>
        /// 取得專案角色類別
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <returns>角色類別字串集合</returns>
        /// <remarks>
        /// 從IAMNO_ROLE表查詢指定系統的所有角色類別（已分組去重）
        /// </remarks>
        public async Task<IEnumerable<string>> GetRoleKinds(string systemId)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetRoleKindList");
                var dict = await _oracleTraceHelper.ExecuteReaderAsync
                    (@" SELECT ROLE_KIND  
                          FROM IAMNO_ROLE  
                         WHERE SYSTEM_CODE = :systemId  
                      GROUP BY ROLE_KIND   ",
                       new[]
                       {
                         new OracleParameter("systemId", systemId),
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
        /// 取得使用者角色對應資料
        /// </summary>
        /// <param name="query">使用者角色對應查詢條件</param>
        /// <returns>使用者角色對應實體集合</returns>
        /// <remarks>
        /// 查詢角色檔(IAMNO_ROLE)及使用者角色關聯檔(IAMNO_USER_ROLE_MAP)，
        /// 回傳符合條件的角色資料，並標示使用者是否已被授權該角色
        /// </remarks>
        public async Task<IEnumerable<UserRoleMappingEntity>> GetUserRoleMapping(string branchCode, string userId, string ouId, string systemId)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetUserRoleMapping");
                var sqlBuilder = new StringBuilder();
                var parameters = new List<OracleParameter>();

                sqlBuilder.AppendLine("SELECT a.ROLE_ID,");
                sqlBuilder.AppendLine("       a.ROLE_KIND,");
                sqlBuilder.AppendLine("       a.ROLE_NAME,");
                sqlBuilder.AppendLine("       b.AUTH_MARK,");
                sqlBuilder.AppendLine("       b.SENSITIVE_ROLE_MARK,");
                sqlBuilder.AppendLine("       a.MGR_OU_ID,");
                sqlBuilder.AppendLine("       DECODE(a.MGR_OU_ID, NULL, 'Y', :ouId, 'Y', 'N') AS APPLY_MARK");
                sqlBuilder.AppendLine("FROM IAMNO_ROLE a");
                sqlBuilder.AppendLine("LEFT JOIN (");
                sqlBuilder.AppendLine("    SELECT z.ROLE_ID,");
                sqlBuilder.AppendLine("           'Y' AS AUTH_MARK,");
                sqlBuilder.AppendLine("           (SELECT 'Y'");
                sqlBuilder.AppendLine("            FROM IAMNO_REL_ROLE_FUN x");
                sqlBuilder.AppendLine("            JOIN IAMNO_FUNCTION y");
                sqlBuilder.AppendLine("              ON UPPER(x.FUN_ID) LIKE '%' || UPPER(y.FUN_ID) || '%'");
                sqlBuilder.AppendLine("             AND y.FUN_CATEGORY = '1'");
                sqlBuilder.AppendLine("             AND y.SENSITIVE_FUN_FLAG = 'Y'");
                sqlBuilder.AppendLine("            WHERE x.ROLE_ID = z.ROLE_ID");
                sqlBuilder.AppendLine("              AND ROWNUM = 1");
                sqlBuilder.AppendLine("           ) AS SENSITIVE_ROLE_MARK");
                sqlBuilder.AppendLine("    FROM IAMNO_REL_USER_ROLE z");
                sqlBuilder.AppendLine("    WHERE z.SYSTEM_CODE = :SystemId");
                sqlBuilder.AppendLine("      AND z.BRANCH_CODE = :branchCode");
                sqlBuilder.AppendLine("      AND z.USER_ID = :userId");
                sqlBuilder.AppendLine(") b ON a.ROLE_ID = b.ROLE_ID");
                sqlBuilder.AppendLine("WHERE a.SYSTEM_CODE = :SystemId");
                sqlBuilder.AppendLine("ORDER BY CASE WHEN a.ROLE_TYPE = '2' THEN 0 ELSE 1 END,");
                sqlBuilder.AppendLine("         a.ROLE_ID ASC");

                var dict = await _oracleTraceHelper.ExecuteReaderAsync
                    (sqlBuilder.ToString(),
                      //(@"  SELECT a.ROLE_ID
                      //          , a.ROLE_KIND
                      //          , a.ROLE_NAME
                      //          , b.AUTH_MARK
                      //          , b.SENSITIVE_ROLE_MARK
                      //          , a.MGR_OU_ID
                      //          , DECODE(a.MGR_OU_ID, NULL, 'Y', :ouId, 'Y', 'N') AS APPLY_MARK
                      //       FROM IAMNO_ROLE a
                      //  LEFT JOIN ( SELECT z.ROLE_ID
                      //                   , 'Y' AS AUTH_MARK
                      //                   , ( SELECT 'Y'
                      //                         FROM IAMNO_REL_ROLE_FUN x
                      //                         JOIN IAMNO_FUNCTION y
                      //                           ON UPPER(x.FUN_ID) LIKE '%' || UPPER(y.FUN_ID) || '%'
                      //                          AND y.FUN_CATEGORY = '1'
                      //                          AND y.SENSITIVE_FUN_FLAG = 'Y'
                      //                        WHERE x.ROLE_ID = z.ROLE_ID
                      //                          AND ROWNUM = 1
                      //                     ) AS SENSITIVE_ROLE_MARK
                      //                FROM IAMNO_REL_USER_ROLE z
                      //               WHERE z.SYSTEM_CODE = :SystemId
                      //                 AND z.BRANCH_CODE = :branchCode
                      //                 AND z.USER_ID = :userId
                      //            ) b ON a.ROLE_ID = b.ROLE_ID
                      //      WHERE a.SYSTEM_CODE = :SystemId
                      //  CASE WHEN a.ROLE_TYPE = '2' THEN 0 ELSE 1 END
                      //          , a.ROLE_ID ASC ",
                      new[]
                       {
                           new OracleParameter("ouId", ouId),
                           new OracleParameter("SystemId", systemId),
                           new OracleParameter("branchCode", branchCode),
                           new OracleParameter("userId", userId),
                          new OracleParameter("SystemId", systemId),
                       });

                return dict.Select(_entityHelper.Convert<UserRoleMappingEntity>);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetUserRoleMapping failed Message:{ex.Message},Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 讀取使用者已授權角色
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="branchCode">分區代碼</param>
        /// <param name="userId">使用者代碼</param>
        /// <returns></returns>
        public async Task<IEnumerable<AuthorizedRolesEntity>> GetAuthorizedRoles(string systemId, string branchCode, string userId)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetAuthorizedRoles");
                var dict = await _oracleTraceHelper.ExecuteReaderAsync
                    (@"  SELECT a.ROLE_ID
                               , b.ROLE_NAME, 
                               ( SELECT 'Y' 
                                   FROM IAMNO_REL_ROLE_FUN
                                  WHERE ROLE_ID = a.ROLE_ID
                                    AND UPPER(FUN_ID) LIKE '%PLAIN%'
                                    AND ROWNUM = 1
                               ) AS PLAIN_MARK
                            FROM IAMNO_REL_USER_ROLE a
                       LEFT JOIN IAMNO_ROLE b
                              ON a.SYSTEM_CODE = b.SYSTEM_CODE
                             AND a.ROLE_ID = b.ROLE_ID
                           WHERE a.SYSTEM_CODE = :SystemId
                             AND a.BRANCH_CODE = :branchCode
                          AND a.USER_ID = :userId ",
                       new[]
                       {
                           new OracleParameter("SystemId", systemId),
                           new OracleParameter("branchCode", branchCode),
                           new OracleParameter("userId",userId),
                       });

                return dict.Select(_entityHelper.Convert<AuthorizedRolesEntity>);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetAuthorizedRoles failed Message:{ex.Message},Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 取得角色與功能權利對照
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<IEnumerable<RoleFunctionEntity>> GetRoleFunctionMapping(RoleFunMappingQuery query)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetRoleFunctionMapping");

                var paramList = new List<OracleParameter>();
                var inClause = new StringBuilder();
                int index = 0;

                paramList.Add(new OracleParameter("SystemId", query.SystemId));

                foreach (var roleId in query.RoleIds)
                {
                    var paramName = $"roleId{index}";
                    inClause.Append($":{paramName}");
                    if (index < query.RoleIds.Count - 1)
                        inClause.Append(", ");

                    paramList.Add(new OracleParameter(paramName, roleId));
                    index++;
                }

                var dict = await _oracleTraceHelper.ExecuteReaderAsync
                    ($@"  SELECT distinct a.SYSTEM_CODE
                                        , a.ROLE_ID
                                        , b.ROLE_NAME
                                        , a.FUN_ID
                                        , c.FUN_NAME
                                        , c.SENSITIVE_FUN_FLAG			
                           FROM IAMNO_REL_ROLE_FUN a
                              , IAMNO_ROLE b
                              , IAMNO_FUNCTION c 
                         WHERE a.SYSTEM_CODE = :SystemId                ---系統別
                           AND a.ROLE_ID IN ({inClause})         -- 申請角色
                           AND a.role_id = b.role_id(+)
                           AND a.fun_id  = c.fun_id(+)
                      ORDER BY a.SYSTEM_CODE
                             , a.ROLE_ID
                             , a.FUN_ID ", paramList);

                return dict.Select(_entityHelper.Convert<RoleFunctionEntity>);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetRoleFunctionMapping failed Message:{ex.Message},Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 取得角色與功能權利對照
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<IEnumerable<FunctionPermissionEntity>> GetFunctionPermission(RoleFunMappingQuery query)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetFunctionPermission");

                var paramList = new List<OracleParameter>();
                var inClause = new StringBuilder();
                int index = 0;

                paramList.Add(new OracleParameter("SystemId", query.SystemId));

                foreach (var roleId in query.RoleIds)
                {
                    var paramName = $"roleId{index}";
                    inClause.Append($":{paramName}");
                    if (index < query.RoleIds.Count - 1)
                        inClause.Append(", ");

                    paramList.Add(new OracleParameter(paramName, roleId));
                    index++;
                }

                var dict = await _oracleTraceHelper.ExecuteReaderAsync
                    ($@" SELECT DISTINCT A.SYSTEM_CODE
                                       , A.FUN_ID
                                       , C.FUN_NAME
                                       , C.SENSITIVE_FUN_FLAG			
                           FROM IAMNO_REL_ROLE_FUN A
                              , IAMNO_ROLE B
                              , IAMNO_FUNCTION C 
                          WHERE A.SYSTEM_CODE = :SystemId                --- 系統別
                            AND  A.ROLE_ID IN ({inClause})                   --- 申請角色 
                            AND  A.ROLE_ID = B.ROLE_ID(+)
                            AND  A.FUN_ID  = C.FUN_ID(+)
                       ORDER BY A.SYSTEM_CODE, A.FUN_ID ", paramList);

                return dict.Select(_entityHelper.Convert<FunctionPermissionEntity>);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetFunctionPermission failed Message:{ex.ToString()},Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 取得申請單最後處理人員階層與流程
        /// </summary>
        /// <param name="applyNo">申請單號</param>
        /// <returns></returns>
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

        ///// <summary>
        ///// 刪除角色權限申請單
        ///// </summary>
        ///// <param name="applyNo">申請單號</param>
        ///// <returns></returns>
        //public async Task<int> DeleteApplicationByKey(string applyNo)
        //{
        //    using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteApplicationByKey");
        //    using (ScopeContext.PushProperty("DeleteApplicationByKey", "刪除角色權限申請單"))
        //    {
        //        try
        //        {
        //            var sqls = new[]
        //            {
        //                "DELETE FROM IAMNO_REVIEW_RGT_MST WHERE APPLY_NO = :applyNo",
        //                "DELETE FROM IAMNO_REVIEW_ROLE_FUN WHERE APPLY_NO = :applyNo",
        //                "DELETE FROM IAMNO_REVIEW_USER WHERE APPLY_NO = :applyNo",
        //                "DELETE FROM IAMNO_REVIEW_USER_LIST WHERE APPLY_NO = :applyNo",
        //                "DELETE FROM IAMNO_REVIEW_FLOW_CTRL WHERE FLOW_PROC_NO = :applyNo",
        //                "DELETE FROM IAMNO_REVIEW_PROC_REC WHERE BUS_CODE = 'IAM' AND APPLY_NO = :applyNo"
        //            };

        //            int totalRows = 0;

        //            await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
        //            {
        //                int totalRows = 0;
        //                foreach (var sql in sqls)
        //                {
        //                    totalRows += await conn.ExecuteAsync(sql, new { applyNo }, tran);
        //                }
        //            });

        //            return totalRows;
        //        }
        //        catch (Exception ex)
        //        {
        //            activity?.SetStatus(ActivityStatusCode.Error, ex.Message);

        //            _logger.LogError(ex, $"DeleteApplicationByKey 刪除失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
        //            throw;
        //        }
        //    }
        //}
    }
}