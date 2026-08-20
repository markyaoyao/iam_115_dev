using Med3Core.IAMNC.Business.EF.Helper;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using Oracle.ManagedDataAccess.Client;
using System.Diagnostics;
using System.Text;

namespace Med3Core.IAMNC.Repository
{
    public class MenuRepository : IMenuRepository
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<MenuRepository> _logger;
        private readonly IOracleTracingHelper _oracleTraceHelper;
        private readonly IIAMNCFlowLibRepository _IAMNCFlowLibRepository;
        private readonly IDictionaryToEntityHelper _entityHelper;
        private readonly ActivitySource OracleDBActivitySource = new ActivitySource("OrcaleDbService");

        public MenuRepository(ILogger<MenuRepository> logger, IOracleTracingHelper oracleTraceHelper, IDictionaryToEntityHelper entityHelper)
        {
            _logger = logger;
            _oracleTraceHelper = oracleTraceHelper;
            _entityHelper = entityHelper;
        }

        /// <summary>
        /// 查詢使用者的功能選單
        /// </summary>
        /// <param name="systemId">系統代碼 (ex: 'IAMNC')</param>
        /// <param name="busCode">業務代碼 (ex: 'IAM')，可為 null 查詢所有業務</param>
        /// <param name="loginbranchCode">分區別代碼</param>
        /// <param name="loginUserId">使用者ID</param>
        /// <returns>功能選單實體列表</returns>
        public async Task<List<MenuFunctionEntity?>> GetUserMenuFunctions(string loginbranchCode, string loginUserId, string systemId, string busCode)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetUserMenuFunctions");
            using (ScopeContext.PushProperty("GetUserMenuFunctions", "查詢使用者功能選單"))
            {
                try
                {
                    _nLogger.Info("開始查詢使用者功能選單: systemId={systemId}, UserId={UserId}, loginbranchCode={loginbranchCode}", systemId, loginUserId, loginbranchCode);

                    var sb = new StringBuilder();
                    sb.AppendLine("SELECT * FROM (");
                    //   ==================== 第一部分：從角色權限取得功能 ====================
                    sb.AppendLine("    SELECT A.FUN_ID, ");
                    sb.AppendLine("           A.PARENT_FUN_ID, ");
                    sb.AppendLine("           A.FUN_NAME, ");
                    sb.AppendLine("           A.FUN_TYPE, ");
                    sb.AppendLine("           A.FUN_DESC,");
                    sb.AppendLine("           A.PRG_PATH, ");
                    sb.AppendLine("           A.REMOTE_CALL_FLAG, ");
                    sb.AppendLine("           A.SORT_ORDER,");
                    sb.AppendLine("           A.SYSTEM_CODE,");
                    sb.AppendLine("           A.BUS_CODE,  -- 新增：業務代碼");
                    sb.AppendLine("           'N' AS SINGLE_AUTH_FG");
                    sb.AppendLine("      FROM IAMNO_FUNCTION A,");
                    sb.AppendLine("           IAMNO_REL_USER_ROLE B,");
                    sb.AppendLine("           IAMNO_REL_ROLE_FUN C");
                    sb.AppendLine("     WHERE A.SYSTEM_CODE = :systemId");
                    sb.AppendLine("       AND A.BUS_CODE = 'IAM'  -- ⭐ 過濾業務子系統");
                    sb.AppendLine("       AND A.FUN_VISIBLE = 'Y'");
                    sb.AppendLine("       AND B.SYSTEM_CODE = A.SYSTEM_CODE");
                    sb.AppendLine("       AND B.BRANCH_CODE = :branchCode");
                    sb.AppendLine("       AND B.USER_ID = :userId");
                    sb.AppendLine("       AND C.SYSTEM_CODE = A.SYSTEM_CODE");
                    sb.AppendLine("       AND C.FUN_ID = A.FUN_ID");
                    sb.AppendLine("       AND C.ROLE_ID = B.ROLE_ID");
                    sb.AppendLine("    ");
                    sb.AppendLine("    UNION");
                    sb.AppendLine("    ");
                    // -- ==================== 第二部分：從個人權限取得功能 ====================
                    sb.AppendLine("    SELECT E.FUN_ID, ");
                    sb.AppendLine("           E.PARENT_FUN_ID, ");
                    sb.AppendLine("           E.FUN_NAME, ");
                    sb.AppendLine("           E.FUN_TYPE, ");
                    sb.AppendLine("           E.FUN_DESC,");
                    sb.AppendLine("           E.PRG_PATH, ");
                    sb.AppendLine("           E.REMOTE_CALL_FLAG, ");
                    sb.AppendLine("           E.SORT_ORDER,");
                    sb.AppendLine("           E.SYSTEM_CODE,");
                    sb.AppendLine("           E.BUS_CODE,  -- 新增：業務代碼");
                    sb.AppendLine("           NVL(");
                    sb.AppendLine("               (SELECT 'N'");
                    sb.AppendLine("                  FROM IAMNO_FUNCTION F,");
                    sb.AppendLine("                       IAMNO_REL_USER_ROLE G,");
                    sb.AppendLine("                       IAMNO_REL_ROLE_FUN H");
                    sb.AppendLine("                 WHERE F.SYSTEM_CODE = :systemId");
                    sb.AppendLine("                   AND F.BUS_CODE = 'IAM'  -- ⭐ 過濾業務子系統");
                    sb.AppendLine("                   AND F.FUN_VISIBLE = 'Y'");
                    sb.AppendLine("                   AND G.SYSTEM_CODE = F.SYSTEM_CODE");
                    sb.AppendLine("                   AND G.BRANCH_CODE = :branchCode");
                    sb.AppendLine("                   AND G.USER_ID = :userId");
                    sb.AppendLine("                   AND H.SYSTEM_CODE = F.SYSTEM_CODE");
                    sb.AppendLine("                   AND H.FUN_ID = F.FUN_ID");
                    sb.AppendLine("                   AND H.ROLE_ID = G.ROLE_ID");
                    sb.AppendLine("                   AND E.PARENT_FUN_ID = F.FUN_ID");
                    sb.AppendLine("                   AND ROWNUM = 1),");
                    sb.AppendLine("               'Y') AS SINGLE_AUTH_FG");
                    sb.AppendLine("      FROM IAMNO_REL_USER_FUN D,");
                    sb.AppendLine("           IAMNO_FUNCTION E");
                    sb.AppendLine("     WHERE D.SYSTEM_CODE = :systemId");
                    sb.AppendLine("       AND D.BRANCH_CODE = :branchCode");
                    sb.AppendLine("       AND D.USER_ID = :userId");
                    sb.AppendLine("       AND D.FUN_ID = E.FUN_ID");
                    sb.AppendLine("       AND E.SYSTEM_CODE = :systemId");
                    sb.AppendLine("       AND E.BUS_CODE = 'IAM'  -- ⭐ 過濾業務子系統");
                    sb.AppendLine("       AND E.FUN_VISIBLE = 'Y'");
                    sb.AppendLine("       AND NOT EXISTS (");
                            //             -- 排除已經在角色權限中的功能
                    sb.AppendLine("               SELECT 1");
                    sb.AppendLine("                 FROM IAMNO_FUNCTION F,");
                    sb.AppendLine("                      IAMNO_REL_USER_ROLE G,");
                    sb.AppendLine("                      IAMNO_REL_ROLE_FUN H");
                    sb.AppendLine("                WHERE F.SYSTEM_CODE = :systemId");
                    sb.AppendLine("                  AND F.BUS_CODE = 'IAM'  -- ⭐ 過濾業務子系統");
                    sb.AppendLine("                  AND F.FUN_VISIBLE = 'Y'");
                    sb.AppendLine("                  AND G.SYSTEM_CODE = F.SYSTEM_CODE");
                    sb.AppendLine("                  AND G.BRANCH_CODE = :branchCode");
                    sb.AppendLine("                  AND G.USER_ID = :userId");
                    sb.AppendLine("                  AND H.SYSTEM_CODE = F.SYSTEM_CODE");
                    sb.AppendLine("                  AND H.FUN_ID = F.FUN_ID");
                    sb.AppendLine("                  AND H.ROLE_ID = G.ROLE_ID");
                    sb.AppendLine("                  AND D.FUN_ID = F.FUN_ID)");
                    sb.AppendLine(") ");
                    sb.AppendLine("ORDER BY SORT_ORDER, FUN_ID");

                    var parameters = new[]
                    {
                        new OracleParameter("systemId", systemId),
                        new OracleParameter("branchCode", loginbranchCode),
                        new OracleParameter("userId", loginUserId),
                        new OracleParameter("busCode", busCode)
                    };

                    var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sb.ToString(), parameters, _nLogger, "GetUserMenuFunctions");
                    var result = dictList.Select(dict => _entityHelper.Convert<MenuFunctionEntity>(dict)).ToList();

                    
                    // 將 string? 型別的 null 欄位補上空字串
                    foreach (var item in result)
                    {
                        if (item == null) continue;
                        item.PARENT_FUN_ID ??= string.Empty;
                        item.FUN_TYPE ??= string.Empty;
                        item.FUN_DESC ??= string.Empty;
                        item.PRG_PATH ??= string.Empty;
                        item.SORT_ORDER ??= 0;
                        item.REMOTE_CALL_FLAG ??= string.Empty;
                        item.BUS_CODE ??= string.Empty;
                        item.SINGLE_AUTH_FG ??= string.Empty;
                    }

                    _nLogger.Info("查詢使用者功能選單完成: systemId={systemId}, UserId={UserId} BranchCode={loginbranchCode}", systemId, loginUserId, loginbranchCode);
                    return result;




                    _nLogger.Info("查詢使用者功能選單完成: systemId={systemId}, UserId={UserId} BranchCode={loginbranchCode}", systemId, loginUserId, loginbranchCode);
                    return result;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, $"LoadTreeView 新增失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }
    }
}
