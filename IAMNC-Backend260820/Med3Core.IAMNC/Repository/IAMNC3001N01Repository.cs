using Amazon.Runtime.Internal;
using Dapper;
using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.EF.Helper;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC3001;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Business.Queries.IAMNC2050;
using Med3Core.IAMNC.Business.Queries.IAMNC3001;
using Med3Core.IAMNC.Business.Queries.IAMNC4010;
using Med3Core.IAMNC.Business.Queries.IAMNC4020;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.IAMNC.Repository.ReviewFlow;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using OpenTelemetry;
using Oracle.ManagedDataAccess.Client;
using System.Diagnostics;
using System.Text;
using static Med3Core.IAMNC.Business.Models.Common.ErrorCodes;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Med3Core.IAMNC.Repository
{
    public class IAMNC3001N01Repository : IIAMNC3001N01Repository
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<IAMNC3001N01Repository> _logger;
        private readonly IOracleTracingHelper _oracleTraceHelper;
        private readonly IDictionaryToEntityHelper _entityHelper;
        private readonly IIAMNCFlowLibRepository _IAMNCFlowLibRepository;
        private readonly ActivitySource OracleDBActivitySource = new ActivitySource("OrcaleDbService");

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="logger">日誌記錄器介面</param>
        /// <param name="oracleTraceHelper">Oracle追蹤輔助介面</param>
        /// <param name="entityHelper">字典轉實體輔助介面</param>
        public IAMNC3001N01Repository(IIAMNCFlowLibRepository IAMNCFlowLibRepository, ILogger<IAMNC3001N01Repository> logger, IOracleTracingHelper oracleTraceHelper, IDictionaryToEntityHelper entityHelper)
        {
            _IAMNCFlowLibRepository = IAMNCFlowLibRepository;
            _logger = logger;
            _oracleTraceHelper = oracleTraceHelper;
            _entityHelper = entityHelper;
        }

        /// <summary>
        /// A1: 單位主管層級別
        /// </summary>
        /// <returns></returns>
        public async Task<bool> CheckUserRolePermission(string branchCode, string userId, string roldId)
        {
            using var activity = OracleDBActivitySource.StartActivity("CheckUserRolePermission");
            try
            {
                var sql = @"     
                            SELECT
                                X
                            FROM IAMNO_RLE_USER_ROLE
                            WHERE BRANCH_CODE = :branchcode
                                AND USER_ID = :userid
                                AND ROLE_ID = :roldid
                            ";

                var parameters = new List<OracleParameter> {

                    new("branchcode", branchCode),
                    new("userid", userId),
                    new("roldid", roldId)
                };

                var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "CheckUserRolePermission");
                if (dictList.Count > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                _logger.LogError(ex,
                    $"CheckUserRolePermission 讀取失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// A1: 單位主管層級別
        /// </summary>
        /// <returns></returns>
        public async Task<string> ReviewDecideLevel(string branchCode, string userId)
        {
            using var activity = OracleDBActivitySource.StartActivity("GetSelApplyNo");
            try
            {
                var sql = @"     
                            SELECT
                                *
                            FROM IAMNO_REL_USER_ROLE
                            WHERE SYSTEM_CODE = 'MED3'
                                AND BRANCH_CODE = :branchcode
                                AND USER_ID = :userid
                                AND ROLE_ID = 'IAM_EXM_A1'
                                AND ROWNUM = 1
                            ";

                var parameters = new List<OracleParameter> {

                    new("branchcode", branchCode),
                    new("userid", userId)
                };

                var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "GetSelApplyNo");
                if (dictList.Count > 0)
                {
                    return "A1";
                }
                else
                {
                    return "X";
                }
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                _logger.LogError(ex,
                    $"GetSelApplyNo 讀取失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 表單產製批次號(表單產製編制號)
        /// </summary>
        /// <returns></returns>
        public async Task<List<SelApplyNoDto>> GetSelApplyNo()
        {
            using var activity = OracleDBActivitySource.StartActivity("GetSelApplyNo");
            try
            {
                var sql = @"     
                            SELECT 
                                BATCH_NO AS BATCHNO, CREATE_DATE AS CREATEDATE
                            FROM 
                            (
                                SELECT
                                    BATCH_NO, CREATE_DATE
                                FROM IAMNO_REVIEW_REG_CONF
                                ORDER BY BATCH_NO DESC
                            )
                            WHERE ROWNUM < 10
                            ";

                var parameters = new List<OracleParameter> { };

                var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "GetSelApplyNo");

                return dictList.Select(dict => _entityHelper.Convert<SelApplyNoDto>(dict)).ToList();
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                _logger.LogError(ex,
                    $"GetSelApplyNo 讀取失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 依表單產製批次號欄位選項重新讀取變更s.表單產製日期欄位顯示資料
        /// </summary>
        /// <param name="branchCode">產製批次號</param>
        /// <returns></returns>
        public async Task<ApplyNoDateDto> GetApplyNoDate(string branchCode)
        {
            using var activity = OracleDBActivitySource.StartActivity("GetApplyNoDate");
            try
            {
                var sql = @" 
                            SELECT
                                GIAM_TO_CDATE(SDate) AS SDate
                                , GIAM_TO_CDATE(EDate) AS EDate
                                , MSG_SEQ AS MsgSeq
                                , GIAM_TO_CDATE(PGM_PROC_DATE) AS PgmProcDate
                            FROM IAMNO_REVIEW_REG_CONF
                            WHERE BATCH_NO = :batchno 
                            ";

                var parameters = new List<OracleParameter> {
                    new("batchno", branchCode)
                };

                var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "GetApplyNoDate");

                return dictList.Select(dict => _entityHelper.Convert<ApplyNoDateDto>(dict)).FirstOrDefault();
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                _logger.LogError(ex,
                    $"GetApplyNoDate 讀取失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 「分區別」和「確認層級別」連動產生「組織單位」清單
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<List<SelMgrOuIdDto>> GetSelMgrOuId(SelMgrOuIdEntity query)
        {
            using var activity = OracleDBActivitySource.StartActivity("GetSelMgrOuId");
            try
            {
                var sql = new StringBuilder();

                switch (query.reviewlevel.ToUpper())
                {
                    case "A0":
                        sql.AppendLine(" SELECT MGROUID ,MGROUNAME");
                        sql.AppendLine(" FROM (");
                        sql.AppendLine("    SELECT");
                        sql.AppendLine("        A.OU_ID AS MGROUID,");
                        sql.AppendLine("        NVL(U.OU_NAME, A.OU_ID) AS MGROUNAME");
                        sql.AppendLine("    FROM IAMNO_USER A");
                        sql.AppendLine("    LEFT JOIN IAMNO_UNIT U");
                        sql.AppendLine("        ON A.OU_ID = U.OU_ID");
                        sql.AppendLine("        AND A.BRANCH_CODE = U.BRANCH_CODE");
                        sql.AppendLine("    WHERE A.USER_ID = :loginuserid");

                        if (!string.IsNullOrEmpty(query.branchCode) && query.branchCode != "A")
                            sql.AppendLine("        AND A.BRANCH_CODE = :branchcode");

                        sql.AppendLine("    UNION");
                        sql.AppendLine("    SELECT DISTINCT");
                        sql.AppendLine("        C.CODE AS MGROUID,");
                        sql.AppendLine("        NVL(U2.OU_NAME, C.CODE) AS MGROUNAME");
                        sql.AppendLine("    FROM ICMCO_CODE C");
                        sql.AppendLine("    LEFT JOIN IAMNO_UNIT U2");
                        sql.AppendLine("        ON C.BRANCH_CODE = U2.BRANCH_CODE");
                        sql.AppendLine("    WHERE C.SUB_SYS = 'IAM'");
                        sql.AppendLine("        AND C.DATA_TYPE = '500'");

                        if (!string.IsNullOrEmpty(query.branchCode) && query.branchCode != "A")
                            sql.AppendLine("        AND C.BRANCH_CODE = :branchcode");

                        sql.AppendLine("        AND C.CODE_CNAME = :loginuserid");
                        sql.AppendLine("         AND C.VALID_S_DATE <= SYSDATE");
                        sql.AppendLine("        AND C.VALID_E_DATE > TRUNC(SYSDATE)");
                        sql.AppendLine(" )");

                        break;
                    case "A1":
                        sql.AppendLine(" SELECT MGROUID ,MGROUNAME");
                        sql.AppendLine(" FROM (");
                        sql.AppendLine("    SELECT");
                        sql.AppendLine("        A.OU_ID AS MGROUID,");
                        sql.AppendLine("        NVL(U.OU_NAME, A.OU_ID) AS MGROUNAME");
                        sql.AppendLine("    FROM IAMNO_USER A");
                        sql.AppendLine("    LEFT JOIN IAMNO_UNIT U");
                        sql.AppendLine("        ON A.OU_ID = U.OU_ID");
                        sql.AppendLine("        AND A.BRANCH_CODE = U.BRANCH_CODE");
                        sql.AppendLine("    WHERE A.USER_ID = :loginuserid");

                        if (!string.IsNullOrEmpty(query.branchCode) && query.branchCode != "A")
                            sql.AppendLine("        AND A.BRANCH_CODE = :branchcode");

                        sql.AppendLine("    UNION");
                        sql.AppendLine("    SELECT DISTINCT");
                        sql.AppendLine("        C.CODE AS MGROUID,");
                        sql.AppendLine("        NVL(U2.OU_NAME, C.CODE) AS MGROUNAME");
                        sql.AppendLine("    FROM ICMCO_CODE C");
                        sql.AppendLine("    LEFT JOIN IAMNO_UNIT U2");
                        sql.AppendLine("        ON C.CODE = U2.OU_ID");
                        sql.AppendLine("    WHERE C.SUB_SYS = 'IAM'");
                        sql.AppendLine("        AND C.DATA_TYPE = '501'");

                        if (!string.IsNullOrEmpty(query.branchCode) && query.branchCode !="A")
                            sql.AppendLine("        AND C.BRANCH_CODE = :branchcode");

                        sql.AppendLine("        AND C.CODE_CNAME = :loginuserid");
                        sql.AppendLine("        AND C.VALID_S_DATE <= SYSDATE");
                        sql.AppendLine("        AND C.VALID_E_DATE > TRUNC(SYSDATE)");
                        sql.AppendLine(" ) ORDER BY MGROUID");
                        break;
                }

                var parameters = new List<OracleParameter>
                {
                    new("branchcode", query.branchCode),
                    new("loginuserid", query.loginUserId)
                };

                var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql.ToString(), parameters, _nLogger, "GetSelMgrOuId");
                return dictList.Select(dict => _entityHelper.Convert<SelMgrOuIdDto>(dict)).ToList();
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                _logger.LogError(ex,
                    $"GetSelMgrOuId 讀取失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 判斷是否已勾選過申請或核定移除註記
        /// </summary>
        /// <param name="applyNo">表單編號</param>
        /// <returns></returns>
        public async Task<string> CheckRemoveMark(string applyNo)
        {
            string result = "N";
            using var activity = OracleDBActivitySource.StartActivity("CheckRemoveMark");
            try
            {
                var sql = @"     
                            SELECT 
                                REMOVE_MARK
                            FROM IAMNO_REVIEW_RGT_MST
                            WHERE APPLY_NO = :applyno
                            ";

                var parameters = new List<OracleParameter>
                {
                    new("applyno", applyNo),
                };

                var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "CheckRemoveMark");

                if (dictList.Count != 0 && dictList[0].TryGetValue("REMOVE_MARK", out var removeMark) && removeMark != null)
                {
                    if (removeMark.ToString() == "Y")
                    {
                        result = "Y";
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                _logger.LogError(ex,
                    $"CheckRemoveMark 讀取失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 清單資料
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<IEnumerable<Dictionary<string, object>>> GetPermissionReviewCasesList(PermissionReviewCasesEntity query)
        {
            using var activity = OracleDBActivitySource.StartActivity("GetPermissionReviewCasesList");
            try
            {
                var para = new List<OracleParameter> { };
                var sb = new StringBuilder();

                #region 備份:原始 SQL 結構，保留以供參考 2026-04-21 remove by Eric
#if false

                sb.AppendLine("SELECT");
                sb.AppendLine("    ROW_NUMBER() OVER (");
                sb.AppendLine("        ORDER BY ");
                sb.AppendLine("            MM.FlowProcNo");
                sb.AppendLine("    ) AS Seq,");
                sb.AppendLine("    MM.*,");
                sb.AppendLine("    -- ✔ SEL_MARK：只保留 A0 / A1");
                sb.AppendLine("    CASE ");
                sb.AppendLine("        WHEN MM.CaseProcStatus = '0' THEN");
                sb.AppendLine("            CASE ");
                sb.AppendLine("                WHEN MM.ReviewOrder = 'A0'");
                sb.AppendLine("                     AND MM.SubmitBranchCode = :loginbranchcode");
                sb.AppendLine("                     AND MM.SubmitUserId     = :loginuserid THEN 'Y'");
                sb.AppendLine("                WHEN MM.ReviewOrder = 'A1'");
                sb.AppendLine("                     AND MM.SubmitBranchCode = :loginbranchcode");
                sb.AppendLine("                     AND MM.SubmitOuId       = :loginouid THEN 'Y'");
                sb.AppendLine("                ELSE 'N'");
                sb.AppendLine("            END");
                sb.AppendLine("        ELSE 'N'");
                sb.AppendLine("    END AS SelMark,");
                sb.AppendLine("    MM.ReviewOrder AS ExmPrsnOrder");
                sb.AppendLine("FROM (");
                sb.AppendLine("    SELECT ");
                sb.AppendLine("          CTR.FLOW_PROC_NO AS FlowProcNo");
                sb.AppendLine("        , CTR.FORM_TYPE AS FormType");
                sb.AppendLine("        , CTR.APPLY_TYPE AS ApplyType");
                sb.AppendLine("        , GIAM_TO_CDATE(CTR.APPLY_DATE) AS ApplyDate");
                sb.AppendLine("        , CTR.JOINT_REVIEW_MARK AS JointReviewMark");
                sb.AppendLine("        , CTR.BUS_CODE AS BusCode");
                sb.AppendLine("        , CTR.REVIEW_BRANCH_CODE AS ReviewBranchCode");
                sb.AppendLine("        , GIAM_TO_CDATE(CTR.REVIEW_DATE) AS CtrReviewDate ");
                sb.AppendLine("        , CTR.NEXT_REVIEW_ORDER AS ReviewOrder");
                sb.AppendLine("        , CTR.NEXT_REVIEW_MGR_ID AS ReviewMgr");
                sb.AppendLine("        , D.AGENT_USER_ID AS AngentUserId");
                sb.AppendLine("        , CTR.REVIEW_STATUS AS ReviewStatus");
                sb.AppendLine("        , CTR.STEP_NO AS StepNo");
                sb.AppendLine("        , CTR.MEMO AS Menmo");
                sb.AppendLine("        , CTR.APPLY_BRANCH_CODE AS ApplyBranchCode");
                sb.AppendLine("        , CTR.APPLY_USER_ID AS ApplyUserId");
                sb.AppendLine("        , U.USER_NAME AS ApplyUserName");
                sb.AppendLine("        , CTR.APPLY_OU_ID AS ApplyOuId");
                sb.AppendLine("        , CTR.SUBMIT_USER_ID AS SubmitUserId");
                sb.AppendLine("        , CTR.SUBMIT_BRANCH_CODE AS SubmitBranchCode");
                sb.AppendLine("        , CTR.SUBMIT_OU_ID AS SubmitOuId");
                sb.AppendLine("        , CTR.MULTI_USER_MARK AS MultiUserMark");
                sb.AppendLine("        , NVL(OU.OU_NAME, CTR.APPLY_OU_ID) AS ApplyOuName");
                sb.AppendLine("        , CASE ");
                sb.AppendLine("              WHEN CTR.REVIEW_ORDER = 'Z' THEN 'Z'");
                sb.AppendLine("              WHEN CTR.REVIEW_ORDER = 'A0'");
                sb.AppendLine("                   OR CTR.REVIEW_ORDER = :OwnExmA1 THEN '0'");
                sb.AppendLine("              ELSE 'W'");
                sb.AppendLine("          END AS CaseProcStatus");
                sb.AppendLine("        , MST.REMOVE_MARK AS RemoveMark");
                sb.AppendLine("        , MST.REVIEW_USER_ID AS ReviewUserId");
                sb.AppendLine("        , GIAM_TO_CDATE(MST.REVIEW_DATE) AS MstReviewDate ");
                sb.AppendLine("        , MST.DECIDE_USER_ID AS DecideUserId");
                sb.AppendLine("        , GIAM_TO_CDATE(MST.DECIDE_DATE) AS DecideDate");
                sb.AppendLine("        , MST.MGR_USER_ID AS MgrUserId");
                sb.AppendLine("        , MGR.USER_NAME AS MgrUserName");
                sb.AppendLine("        , GIAM_TO_CDATE(MST.MGR_REVIEW_DATE) AS MgrReviewDate");
                sb.AppendLine("        , GIAM_TO_CDATE(MST.PM_REVIEW_DATE) AS PmReviewDate");
                sb.AppendLine("        , MST.PM_USER_ID AS PmUserId");
                sb.AppendLine("        , MST.ROLE_CNT AS RoleCnt");
                sb.AppendLine("        , MST.FUN_CNT AS FunCnt");
                sb.AppendLine("        , NVL(OU1.OU_NAME, CTR.SUBMIT_OU_ID) AS MgrOuName");
                sb.AppendLine("        , CTR.WLIST_MARK AS WlistMark");
                sb.AppendLine("        , GIAM_TO_CDATE(CTR.WLIST_S_DATE) AS WlistSDate");
                sb.AppendLine("        , GIAM_TO_CDATE(CTR.WLIST_E_DATE) AS WlistEDate");
                sb.AppendLine("    FROM IAMNO_REVIEW_FLOW_CTRL CTR");
                sb.AppendLine("    INNER JOIN IAMNO_REVIEW_RGT_MST MST");
                sb.AppendLine("        ON CTR.FLOW_PROC_NO = MST.APPLY_NO");
                sb.AppendLine("    LEFT JOIN IAMNO_DELEGATE D");
                sb.AppendLine("        ON CTR.NEXT_REVIEW_ORDER = D.REVIEW_ORDER");
                sb.AppendLine("        AND CTR.NEXT_REVIEW_MGR_ID = D.REVIEW_USER_ID");
                sb.AppendLine("    LEFT JOIN IAMNO_UNIT OU");
                sb.AppendLine("        ON CTR.APPLY_BRANCH_CODE = OU.BRANCH_CODE");
                sb.AppendLine("        AND CTR.APPLY_OU_ID = OU.OU_ID");
                sb.AppendLine("    LEFT JOIN IAMNO_UNIT OU1");
                sb.AppendLine("        ON CTR.SUBMIT_BRANCH_CODE = OU1.BRANCH_CODE");
                sb.AppendLine("        AND CTR.SUBMIT_OU_ID = OU1.OU_ID");
                sb.AppendLine("    LEFT JOIN IAMNO_USER U");
                sb.AppendLine("        ON U.USER_ID = CTR.APPLY_USER_ID");
                sb.AppendLine("        AND U.BRANCH_CODE = CTR.APPLY_BRANCH_CODE");
                sb.AppendLine("    LEFT JOIN IAMNO_USER MGR");
                sb.AppendLine("        ON MGR.USER_ID = MST.MGR_USER_ID");
                sb.AppendLine("    WHERE ");
                sb.AppendLine("        CTR.FORM_TYPE = 'B'");

                if (query.branchCode != "A")
                    sb.AppendLine("     AND CTR.APPLY_BRANCH_CODE = :branchcode");

                if (!string.IsNullOrEmpty(query.mgrOuId))
                    sb.AppendLine("     AND CTR.APPLY_OU_ID = DECODE(:mgrouid, 'A', CTR.APPLY_OU_ID, :mgrouid)");

                sb.AppendLine("         AND CTR.FLOW_PROC_NO LIKE :flow_proc_no");
                sb.AppendLine(") MM");
                sb.AppendLine("WHERE");

                sb.AppendLine("( ");
                sb.AppendLine(" -- A0");
                sb.AppendLine(" ( :exmLevel IN ('A','A0')");
                sb.AppendLine(" AND MM.ReviewOrder = 'A0'");
                sb.AppendLine(" AND MM.SubmitBranchCode = :loginbranchcode");
                sb.AppendLine(" AND MM.SubmitUserId= :loginuserid");
                sb.AppendLine(" )");
                sb.AppendLine(" OR");
                sb.AppendLine(" -- A1");
                sb.AppendLine(" ( :exmLevel IN ('A','A1')");
                sb.AppendLine(" AND :OwnExmA1 = 'A1'");
                sb.AppendLine(" AND MM.ReviewOrder = 'A1'");
                sb.AppendLine(" AND MM.SubmitBranchCode = :loginbranchcode");
                if (!string.IsNullOrEmpty(query.loginOuId))
                {
                    sb.AppendLine("     AND MM.SubmitOuId  = :loginouid ");
                }
                sb.AppendLine(" )");
                sb.AppendLine(")");

                if (!string.IsNullOrEmpty(query.caseProcStatus))
                {
                    sb.AppendLine("     AND MM.CaseProcStatus = DECODE(:caseprocstatus, 'A', MM.CaseProcStatus, :caseprocstatus) ");
                }


                //舊邏輯
#endif
                #endregion

                //========== 日期參數預處理 ==========
                 string startDate = UtilityHelper.ConvertRocToAd(query.ApplySDate) ?? "19000101"; 
                 string endDate = UtilityHelper.ConvertRocToAd(query.ApplyEDate) ?? "29991231";

                // --- 2024-06 更新：重構 SQL 結構，優化權限判斷與分頁邏輯 ---
                // --- 外層查詢：負責分頁序號產生與 UI 標記 (SelMark) ---
                // 基礎 SQL 結構
                sb.AppendLine("SELECT");
                sb.AppendLine("    ROW_NUMBER() OVER (ORDER BY MM.FlowProcNo) AS Seq,");
                sb.AppendLine("    MM.*,");
                sb.AppendLine("    CASE ");
                sb.AppendLine("        WHEN MM.CaseProcStatus = '0' THEN");
                sb.AppendLine("            CASE ");
                sb.AppendLine("                WHEN MM.ReviewOrder = 'A0'");
                sb.AppendLine("                     AND MM.SubmitBranchCode = :loginbranchcode_sel");
                sb.AppendLine("                     AND MM.SubmitUserId     = :loginuserid_sel THEN 'Y'");
                sb.AppendLine("                WHEN MM.ReviewOrder = 'A1'");
                sb.AppendLine("                     AND MM.SubmitBranchCode = :loginbranchcode_sel2");
                sb.AppendLine("                     AND MM.SubmitOuId       = :loginouid_sel THEN 'Y'");
                sb.AppendLine("                ELSE 'N'");
                sb.AppendLine("            END");
                sb.AppendLine("        ELSE 'N'");
                sb.AppendLine("    END AS SelMark,");
                sb.AppendLine("    MM.ReviewOrder AS ExmPrsnOrder");
                sb.AppendLine("FROM (");
                sb.AppendLine("    SELECT ");
                sb.AppendLine("          CTR.FLOW_PROC_NO AS FlowProcNo, CTR.FORM_TYPE AS FormType, CTR.APPLY_TYPE AS ApplyType");
                sb.AppendLine("        , GIAM_TO_CDATE(CTR.APPLY_DATE) AS ApplyDate");
                sb.AppendLine("        , CTR.JOINT_REVIEW_MARK AS JointReviewMark, CTR.BUS_CODE AS BusCode, CTR.REVIEW_BRANCH_CODE AS ReviewBranchCode");
                sb.AppendLine("        , GIAM_TO_CDATE(CTR.REVIEW_DATE) AS CtrReviewDate ");
                sb.AppendLine("        , CTR.NEXT_REVIEW_ORDER AS ReviewOrder, CTR.NEXT_REVIEW_MGR_ID AS ReviewMgr");
                sb.AppendLine("        , D.AGENT_USER_ID AS AngentUserId, CTR.REVIEW_STATUS AS ReviewStatus, CTR.STEP_NO AS StepNo");
                sb.AppendLine("        , CTR.MEMO AS Memo"); // 修正拼字
                sb.AppendLine("        , CTR.APPLY_BRANCH_CODE AS ApplyBranchCode, CTR.APPLY_USER_ID AS ApplyUserId, U.USER_NAME AS ApplyUserName");
                sb.AppendLine("        , CTR.APPLY_OU_ID AS ApplyOuId, CTR.SUBMIT_USER_ID AS SubmitUserId, CTR.SUBMIT_BRANCH_CODE AS SubmitBranchCode");
                sb.AppendLine("        , CTR.SUBMIT_OU_ID AS SubmitOuId, CTR.MULTI_USER_MARK AS MultiUserMark");
                sb.AppendLine("        , NVL(OU.OU_NAME, CTR.APPLY_OU_ID) AS ApplyOuName");
                sb.AppendLine("        , CASE ");
                sb.AppendLine("              WHEN CTR.REVIEW_ORDER = 'Z' THEN 'Z'");
                sb.AppendLine("              WHEN CTR.REVIEW_ORDER = 'A0' OR CTR.REVIEW_ORDER = :OwnExmA1_sub THEN '0'");
                sb.AppendLine("              ELSE 'W'");
                sb.AppendLine("          END AS CaseProcStatus");
                sb.AppendLine("        , MST.REMOVE_MARK AS RemoveMark, MST.REVIEW_USER_ID AS ReviewUserId");
                sb.AppendLine("        , GIAM_TO_CDATE(MST.REVIEW_DATE) AS MstReviewDate, MST.DECIDE_USER_ID AS DecideUserId");
                sb.AppendLine("        , GIAM_TO_CDATE(MST.DECIDE_DATE) AS DecideDate, MST.MGR_USER_ID AS MgrUserId, MGR.USER_NAME AS MgrUserName");
                sb.AppendLine("        , GIAM_TO_CDATE(MST.MGR_REVIEW_DATE) AS MgrReviewDate, GIAM_TO_CDATE(MST.PM_REVIEW_DATE) AS PmReviewDate");
                sb.AppendLine("        , MST.PM_USER_ID AS PmUserId, MST.ROLE_CNT AS RoleCnt, MST.FUN_CNT AS FunCnt");
                sb.AppendLine("        , NVL(OU1.OU_NAME, CTR.SUBMIT_OU_ID) AS MgrOuName");
                sb.AppendLine("        , CTR.WLIST_MARK AS WlistMark, GIAM_TO_CDATE(CTR.WLIST_S_DATE) AS WlistSDate, GIAM_TO_CDATE(CTR.WLIST_E_DATE) AS WlistEDate");
                sb.AppendLine("    FROM IAMNO_REVIEW_FLOW_CTRL CTR");
                sb.AppendLine("    INNER JOIN IAMNO_REVIEW_RGT_MST MST ON CTR.FLOW_PROC_NO = MST.APPLY_NO");
                sb.AppendLine("    LEFT JOIN IAMNO_DELEGATE D ON CTR.NEXT_REVIEW_ORDER = D.REVIEW_ORDER AND CTR.NEXT_REVIEW_MGR_ID = D.REVIEW_USER_ID");
                sb.AppendLine("    LEFT JOIN IAMNO_UNIT OU ON CTR.APPLY_BRANCH_CODE = OU.BRANCH_CODE AND CTR.APPLY_OU_ID = OU.OU_ID");
                sb.AppendLine("    LEFT JOIN IAMNO_UNIT OU1 ON CTR.SUBMIT_BRANCH_CODE = OU1.BRANCH_CODE AND CTR.SUBMIT_OU_ID = OU1.OU_ID");
                sb.AppendLine("    LEFT JOIN IAMNO_USER U ON U.USER_ID = CTR.APPLY_USER_ID AND U.BRANCH_CODE = CTR.APPLY_BRANCH_CODE");
                sb.AppendLine("    LEFT JOIN IAMNO_USER MGR ON MGR.USER_ID = MST.MGR_USER_ID");
                sb.AppendLine("    WHERE CTR.FORM_TYPE = 'B'");

                // --- 繫結順序必須與 SQL 出現順序嚴格一致 (若 BindByName = false) ---
                // 1. SelMark 區塊的參數
                para.Add(new OracleParameter("loginbranchcode_sel", query.loginBranchCode));
                para.Add(new OracleParameter("loginuserid_sel", query.loginUserId));
                para.Add(new OracleParameter("loginbranchcode_sel2", query.loginBranchCode));
                para.Add(new OracleParameter("loginouid_sel", query.loginOuId));
                // 2. CaseProcStatus 區塊的參數
                para.Add(new OracleParameter("OwnExmA1_sub", query.OwnExmA1));

                // 3. 內層過濾
                if (query.branchCode != "A")
                {
                    sb.AppendLine("     AND CTR.APPLY_BRANCH_CODE = :branchcode");
                    para.Add(new OracleParameter("branchcode", query.branchCode));
                }

                if (!string.IsNullOrEmpty(query.mgrOuId))
                {
                    sb.AppendLine("     AND CTR.APPLY_OU_ID = DECODE(:mgrouid, 'A', CTR.APPLY_OU_ID, :mgrouid)");
                    para.Add(new OracleParameter("mgrouid", query.mgrOuId));
                    para.Add(new OracleParameter("mgrouid2", query.mgrOuId)); // DECODE 內第二次使用
                }

                sb.AppendLine("         AND CTR.FLOW_PROC_NO LIKE :flow_proc_no");
                para.Add(new OracleParameter("flow_proc_no", query.applyNo + "%"));

                // 2026/4/22 加日期過濾在內層，CTR 在此作用域合法  
                if (!string.IsNullOrEmpty(startDate)&& !string.IsNullOrEmpty(endDate))
                {
                    sb.AppendLine("         AND CTR.APPLY_DATE BETWEEN TO_DATE(:startDate, 'YYYYMMDD') AND TO_DATE(:endDate, 'YYYYMMDD')");
                    para.Add(new OracleParameter("startDate", startDate));
                    para.Add(new OracleParameter("endDate", endDate));
                }

                sb.AppendLine(") MM");
                sb.AppendLine("WHERE (");

                // --- 外層權限過濾 (注意參數順序) ---
                sb.AppendLine("  ( :exmLevel_A0 IN ('A','A0') AND MM.ReviewOrder = 'A0' AND MM.SubmitBranchCode = :loginbranch_A0 AND MM.SubmitUserId = :loginuser_A0 )");
                para.Add(new OracleParameter("exmLevel_A0", query.exmLevel));
                para.Add(new OracleParameter("loginbranch_A0", query.loginBranchCode));
                para.Add(new OracleParameter("loginuser_A0", query.loginUserId));

                sb.AppendLine("  OR");
                sb.AppendLine("  ( :exmLevel_A1 IN ('A','A1') AND :OwnExmA1_val = 'A1' AND MM.ReviewOrder = 'A1' AND MM.SubmitBranchCode = :loginbranch_A1");
                para.Add(new OracleParameter("exmLevel_A1", query.exmLevel));
                para.Add(new OracleParameter("OwnExmA1_val", query.OwnExmA1));
                para.Add(new OracleParameter("loginbranch_A1", query.loginBranchCode));

                if (!string.IsNullOrEmpty(query.loginOuId))
                {
                    sb.AppendLine("     AND MM.SubmitOuId = :loginouid_A1 ");
                    para.Add(new OracleParameter("loginouid_A1", query.loginOuId));
                }
                sb.AppendLine("  )");
                sb.AppendLine(")");

                if (!string.IsNullOrEmpty(query.caseProcStatus))
                {
                    sb.AppendLine("AND MM.CaseProcStatus = DECODE(:caseprocstatus, 'A', MM.CaseProcStatus, :caseprocstatus)");
                    para.Add(new OracleParameter("caseprocstatus", query.caseProcStatus));
                    para.Add(new OracleParameter("caseprocstatus2", query.caseProcStatus));
                }

                sb.AppendLine("ORDER BY MM.ReviewOrder, MM.ApplyOuId, MM.ApplyBranchCode, MM.ApplyUserId");

                // 提示：強烈建議在數據訪問層啟用 command.BindByName = true; 
                // 這樣可以使用具名繫結而不用擔心順序問題。
                return await _oracleTraceHelper.ExecuteReaderAsync(sb.ToString(), para, _nLogger, "GetPermissionReviewCasesList");
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                _logger.LogError(ex,
                    $"GetPermissionReviewCasesList 讀取失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }

        // <summary>
        /// 依表單產製批次號欄位選項重新讀取變更
        /// </summary>
        /// <param name="batchNo">產製批號</param>
        /// <returns></returns>
        public async Task<List<ReviewRegConfDto>> GetReviewRegConfList(string batchNo)
        {
            using var activity = OracleDBActivitySource.StartActivity("GetReviewRegConfList");
            try
            {
                var sql = @"
                        SELECT 
                        SDATE,
                        EDATE,
                        MSG_SQL,
                        PGM_PROC_DATE
                        FROM IAMNO_REVIEW_REG_CONF
                        WHERE BATCH_NO = :batchno
                    ";

                var parameters = new List<OracleParameter>
                {
                    new("batchno", batchNo)
                };

                var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "GetReviewRegConfList");

                return dictList.Select(dict => _entityHelper.Convert<ReviewRegConfDto>(dict)).ToList();
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                _logger.LogError(ex, $"GetReviewRegConfList 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 查詢定期權限確認基本資料
        /// </summary>
        /// <param name="nextReviewOrder"></param>
        /// <param name="applyNo">表單編號</param>
        /// <returns></returns>
        public async Task<QueryPeriodicPermissionReviewBaseDataDto> QueryPeriodicPermissionReviewBaseData(string nextReviewOrder, string applyNo)
        {
            using var activity = OracleDBActivitySource.StartActivity("QueryPeriodicPermissionReviewBaseData");
            try
            {
                var sql = @"     
                            SELECT 
                                CTR.FLOW_PROC_NO AS FLOWPROCNO,
                                CTR.FORM_TYPE AS FORMTYPE,
                                CTR.APPLY_TYPE AS APPLYTYPE,
                                GIAM_TO_CDATE(CTR.APPLY_DATE) AS APPLYDATE,
                                CTR.JOINT_REVIEW_MARK AS JOINTREVIEWMARK,
                                CTR.BUS_CODE AS BUSCODE,
                                CTR.NEXT_REVIEW_BRANCH_CODE AS NEXTREVIEWBRANCHCODE,
                                GIAM_TO_CDATE(CTR.REVIEW_DATE) AS REVIEWDATE,
                                CTR.NEXT_STEP_NO AS NEXTSTEPNO,
                                CTR.NEXT_REVIEW_ORDER AS NEXTREVIEWORDER,
                                CTR.REVIEW_STATUS AS REVIEWSTATUS,
                                CTR.MEMO AS MEMO,
                                CTR.APPLY_BRANCH_CODE AS APPLYBRANCHCODE,
                                CTR.APPLY_USER_ID AS APPLYUSERID,
                                NVL(U.USER_NAME,CTR.APPLY_USER_ID) AS APPLYUSERNAME,
                                CTR.APPLY_OU_ID AS APPLYOUID,
                                CTR.SUBMIT_BRANCH_CODE AS SUBMITBRANCHCODE,
                                CTR.SUBMIT_USER_ID AS SUBMITUSERID,
                                CTR.SUBMIT_OU_ID AS SUBMITOUID,
                                CTR.MULTI_USER_MARK AS MULTIUSERMARK,
                                NVL(OU.OU_NAME, CTR.APPLY_OU_ID) AS OUNAME,
                                DECODE(
                                    CTR.NEXT_REVIEW_ORDER,
                                    :nextrevieworder, '0',
                                    'Z', 'Z',
                                    'R', 'R',
                                    'W'
                                ) AS CASEPROCSTATUS,
                                MST.REMOVE_MARK AS REMOVEMARK,
                                MST.REVIEW_USER_ID AS REVIEWUSERID,
                                GIAM_TO_CDATE(MST.REVIEW_DATE) AS REVIEWUSERDATE,
                                MST.DECIDE_USER_ID AS DECIDEUSERID,
                                GIAM_TO_CDATE(MST.DECIDE_DATE) AS DECIDEDATE,
                                MST.MGR_USER_ID AS MGRUSERID,
                                NVL( MU.USER_NAME, MST.MGR_USER_ID) AS MGRUSERNAME,
                                MST.MGR_REVIEW_DATE AS MGRREVIEWDATE,
                                MST.PM_USER_ID AS PMUSERID,
                                MST.PM_REVIEW_DATE AS PMREVIEWDATE,
                                MST.ROLE_CNT AS ROLECNT,
                                MST.FUN_CNT AS FUNCNT,
                                NVL(OU1.OU_NAME, CTR.SUBMIT_OU_ID) AS MGROUNAME,
                                CTR.WLIST_MARK AS WLISTMARK,
                                GIAM_TO_CDATE(CTR.WLIST_S_DATE) AS WLISTSDATE,
                                GIAM_TO_CDATE(CTR.WLIST_E_DATE) AS WLISTEDATE,
                                Case  
                                    WHEN :nextrevieworder = 'A0' AND CTR.REVIEW_ORDER = '00' THEN 'N'
                                    when :nextrevieworder = 'A1' AND CTR.REVIEW_ORDER = 'A0' THEN 'Y'
                                    ELSE 'Y' END AS APPLYREMOVEMARK,
                                Case  
                                    WHEN :nextrevieworder = 'A0' AND CTR.REVIEW_ORDER = '00' THEN 'Y'
                                    when :nextrevieworder = 'A1' AND CTR.REVIEW_ORDER = 'A0' THEN 'N'
                                    ELSE 'Y' END AS ReviewRemoveMark
                            FROM IAMNO_REVIEW_FLOW_CTRL CTR
                            LEFT JOIN IAMNO_UNIT OU
                                ON CTR.APPLY_BRANCH_CODE = OU.BRANCH_CODE
                               AND CTR.APPLY_OU_ID      = OU.OU_ID
                            JOIN IAMNO_REVIEW_RGT_MST MST
                                ON CTR.FLOW_PROC_NO = MST.APPLY_NO
                            LEFT JOIN IAMNO_UNIT OU1
                                ON CTR.SUBMIT_BRANCH_CODE = OU1.BRANCH_CODE
                                AND CTR.SUBMIT_OU_ID       = OU1.OU_ID
                            LEFT JOIN IAMNO_USER U
                                ON CTR.APPLY_BRANCH_CODE  = U.BRANCH_CODE
                                AND CTR.APPLY_USER_ID      = U.USER_ID
                            LEFT JOIN IAMNO_USER MU
                                ON MST.MGR_USER_ID = MU.USER_ID
                            WHERE CTR.FORM_TYPE = 'B'
                              AND CTR.FLOW_PROC_NO = :applyno
                            ";

                var parameters = new List<OracleParameter>
                {
                    new("nextrevieworder", nextReviewOrder),
                    new("applyno", applyNo)
                };

                var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "QueryPeriodicPermissionReviewBaseData");

                return dictList.Select(d => _entityHelper.Convert<QueryPeriodicPermissionReviewBaseDataDto>(d)).FirstOrDefault();
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                _logger.LogError(ex,
                    $"QueryPeriodicPermissionReviewBaseData 讀取失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 查詢申請角色與功能明細    
        /// </summary>
        /// <param name="applyNo">表單編號</param>
        /// <param name="datatype">R:角色 F:功能</param>
        /// <returns></returns>
        public async Task<List<ApplyRoleDetailDto>> GetApplyRoleDetailList(string applyNo, string dataType)
        {
            using var activity = OracleDBActivitySource.StartActivity("GetApplyRoleDetailList");
            try
            {
                var sql = @"     
                            SELECT 
                                A.SYSTEM_CODE AS SystemCode,
                                A.DATA_TYPE AS DataType,
                                A.RIGHT_ID AS Code,
                                NVL(B.ROLE_NAME, A.SYSTEM_CODE) AS CName,
                                A.APPLY_REMOVE_MARK AS ApplyRemoveMark,
                                A.REVIEW_REMOVE_MARK AS ReviewRemoveMark,
                                A.MGR_OU_ID AS MGROUID
                            FROM IAMNO_REVIEW_ROLE_FUN A
                            LEFT JOIN IAMNO_ROLE B
                                   ON A.RIGHT_ID = B.ROLE_ID
                                  AND A.SYSTEM_CODE = B.SYSTEM_CODE
                            WHERE A.FORM_TYPE = 'B'
                                AND A.DATA_TYPE = :datatype
                                AND A.APPLY_NO  = :applyno
                            ORDER BY DECODE(A.SYSTEM_CODE, 'MED3', '0', A.SYSTEM_CODE), CODE
                            ";

                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("datatype", dataType),
                    new OracleParameter("applyno", applyNo)
                };

                var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "GetApplyRoleDetailList");

                return dictList.Select(d => _entityHelper.Convert<ApplyRoleDetailDto>(d)).ToList();
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                _logger.LogError(ex,
                    $"GetApplyRoleDetailList 讀取失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 查詢流程是否為待確認狀態函式 
        /// </summary>
        /// <param name="applyNo">表單編號</param>
        /// <param name="nextrevieworder">確認級別層</param>
        /// <returns></returns>
        public async Task<IsWaitingFlowDto?> CheckIsWaitingFlow(string applyNo, string nextrevieworder)
        {
            using var activity = OracleDBActivitySource.StartActivity("CheckIsWaitingFlow");
            try
            {
                var sql = @"     
                            SELECT 
                                CASE WHEN NEXT_REVIEW_ORDER != 'Z' THEN REVIEW_ORDER ELSE 'Z' END RtnLastFlowStatus,
                                CASE
                                WHEN :nextrevieworder ='A0' THEN 
                                 CASE WHEN NEXT_REVIEW_ORDER != 'Z' THEN Decode(REVIEW_ORDER, '00','0','W') ELSE 'Z' END
                                WHEN :nextrevieworder ='A1' THEN 
                                  CASE WHEN NEXT_REVIEW_ORDER != 'Z' THEN Decode(REVIEW_ORDER, 'A0','0','W') ELSE 'Z' END
                                ELSE 
                                  CASE WHEN NEXT_REVIEW_ORDER != 'Z' THEN Decode(REVIEW_ORDER, 'A1','0','W') ELSE 'Z' END
                                END CaseProcStatus
                                FROM IAMNO_REVIEW_FLOW_CTRL
                                WHERE flow_proc_no = :applyno;
                            ";

                var parameters = new List<OracleParameter>
                {
                    new("applyno", applyNo),
                    new("nextrevieworder", nextrevieworder)
                };

                var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "CheckIsWaitingFlow");

                return dictList.Select(d => _entityHelper.Convert<IsWaitingFlowDto>(d)).FirstOrDefault();
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                _logger.LogError(ex,
                    $"CheckIsWaitingFlow 讀取失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }

        public async Task<bool> SubmitOK(List<Submit30001FlowEntity> query)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-SubmitOK");
            using (ScopeContext.PushProperty("SubmitOK", "更新"))
            {
                try
                {
                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        foreach (var item in query)
                        {
                            string VRemoveMark = "N";

                            VRemoveMark = await CheckRemoveMark(item.SubmitOK.ApplyNo);

                            UpdReviewRgtMstEntity mst = new UpdReviewRgtMstEntity();
                            mst.removeMark = VRemoveMark;
                            mst.reviewBranchCode = item.Ctrl.ThisReviewBranchCode;
                            mst.applyNo = item.SubmitOK.ApplyNo;
                            mst.userId = item.Ctrl.NextReviewerId;
                            mst.txtUserId = item.Ctrl.ThisReviewerId;

                            await UpdateReviewRgtMst(conn, tran, mst);

                            ///*寫入權限管理審查結果檔*/
                    await _IAMNCFlowLibRepository.InsertReviewFlowRecord(conn, tran, item.Ctrl);
                            ///*新增權限管理審查流程管控檔*/
                            await _IAMNCFlowLibRepository.UpdateReviewFlowCrtl(conn, tran, item.Ctrl);
                        }
                    });
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"SubmitOK 更新 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        public async Task<bool> SubmitDecide(ReviewFlowCtrl requestDto, SubmitDecideEntity query)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-SubmitDecide");
            using (ScopeContext.PushProperty("SubmitDecide", "更新"))
            {
                try
                {
                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        string VRemoveMark = "N";

                        if (query.ThisReviewOrder == "A0" || query.ThisReviewOrder == "A1")
                        {
                            foreach (var item in query.RoleDetailLists)
                            {
                                if (query.ThisReviewOrder == "A0" && item.CheckApplyRemove)
                                {
                                    VRemoveMark = "Y";
                                    UpdReviewRoleFunEntity data = new UpdReviewRoleFunEntity();
                                    data.ApplyNo = query.ApplyNo;
                                    data.ApplyId = item.Code;
                                    data.CurReviewlvl = query.ThisReviewOrder;
                                    data.Systemcode = item.SystemCode;
                                    data.DataType = item.DataType;
                                    data.TxtUserId = requestDto.ThisReviewerId;
                                    await UpdateReviewRoleFun(conn, tran, data);
                                }
                                else if (query.ThisReviewOrder == "A1" && item.CheckDecideRemove)
                                {
                                    VRemoveMark = "Y";
                                    UpdReviewRoleFunEntity data = new UpdReviewRoleFunEntity();
                                    data.ApplyNo = query.ApplyNo;
                                    data.ApplyId = item.Code;
                                    data.CurReviewlvl = query.ThisReviewOrder;
                                    data.Systemcode = item.SystemCode;
                                    data.DataType = item.DataType;
                                    data.TxtUserId = requestDto.ThisReviewerId;
                                    await UpdateReviewRoleFun(conn, tran, data);
                                }
                            }

                            foreach (var item in query.ApplyDetailLists)
                            {
                                if (query.ThisReviewOrder == "A0" && item.CheckApplyRemove)
                                {
                                    UpdReviewRoleFunEntity data = new UpdReviewRoleFunEntity();
                                    data.ApplyNo = query.ApplyNo;
                                    data.ApplyId = item.Code;
                                    data.CurReviewlvl = query.ThisReviewOrder;
                                    data.Systemcode = item.SystemCode;
                                    data.DataType = item.DataType;
                                    data.TxtUserId = requestDto.ThisReviewerId;
                                    await UpdateReviewRoleFun(conn, tran, data);
                                }
                                else if (query.ThisReviewOrder == "A1" && item.CheckDecideRemove)
                                {
                                    UpdReviewRoleFunEntity data = new UpdReviewRoleFunEntity();
                                    data.ApplyNo = query.ApplyNo;
                                    data.ApplyId = item.Code;
                                    data.CurReviewlvl = query.ThisReviewOrder;
                                    data.Systemcode = item.SystemCode;
                                    data.DataType = item.DataType;
                                    data.TxtUserId = requestDto.ThisReviewerId;
                                    await UpdateReviewRoleFun(conn, tran, data);
                                }
                            }
                        }

                        UpdReviewRgtMstEntity mst = new UpdReviewRgtMstEntity();
                        mst.removeMark = VRemoveMark;
                        mst.reviewBranchCode = requestDto.ThisReviewBranchCode;
                        mst.applyNo = query.ApplyNo;
                        mst.userId = requestDto.NextReviewerId;
                        mst.txtUserId = requestDto.ThisReviewerId;
                                                
                        await UpdateReviewRgtMst(conn, tran, mst);

                        ///*寫入權限管理審查結果檔*/
                        await _IAMNCFlowLibRepository.InsertReviewFlowRecord(conn, tran, requestDto);
                        ///*新增權限管理審查流程管控檔*/
                        await _IAMNCFlowLibRepository.UpdateReviewFlowCrtl(conn, tran, requestDto);
                    });
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"SubmitDecide 更新 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 更新IAMNO_REVIEW_ROLE_FUN
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task UpdateReviewRoleFun(OracleConnection connection, OracleTransaction transaction, UpdReviewRoleFunEntity request)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateReviewRoleFun");
            try
            {
                var sql = new StringBuilder();
                sql.AppendLine(" UPDATE IAMNO_REVIEW_ROLE_FUN");
                sql.AppendLine(" SET");
                sql.AppendLine(" TXT_USER_ID = :txtuserid");
                sql.AppendLine(" ,TXT_DATE = SYSDATE");

                switch (request.CurReviewlvl)
                {
                    case "A0":
                        sql.AppendLine(" ,APPLY_REMOVE_MARK = 'Y'");
                        break;
                    case "A1":
                        sql.AppendLine(" ,REVIEW_REMOVE_MARK = 'Y'");
                        break;
                }

                sql.AppendLine(" WHERE APPLY_NO = :applyNo");
                sql.AppendLine(" AND DATA_TYPE = :datatype");
                sql.AppendLine(" AND SYSTEM_CODE = :systemcode");
                sql.AppendLine(" AND RIGHT_ID = :applyid");

                var param = new
                {
                    txtuserid = request.TxtUserId,
                    applyNo = request.ApplyNo,
                    datatype = request.DataType,
                    systemcode = request.Systemcode,
                    applyid = request.ApplyId,
                };

                await connection.ExecuteAsync(sql.ToString(), param, transaction);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB UpdateReviewRoleFun 寫入失敗");
                throw;
            }
        }

        /// <summary>
        /// 更新IAMNO_REVIEW_RGT_MST
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task UpdateReviewRgtMst(OracleConnection connection, OracleTransaction transaction, UpdReviewRgtMstEntity request)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateReviewRgtMst");
            try
            {
                var sql = new StringBuilder();
                sql.AppendLine("UPDATE IAMNO_REVIEW_RGT_MST");
                sql.AppendLine(" SET");
                sql.AppendLine(" TXT_USER_ID = :txtuserid");
                sql.AppendLine(" ,TXT_DATE = SYSDATE");
                sql.AppendLine(" ,REMOVE_MARK = :removemark");
                sql.AppendLine(" ,MGR_USER_ID = :userid");
                sql.AppendLine(" ,MGR_REVIEW_DATE = SYSDATE");
                sql.AppendLine(" WHERE APPLY_NO = :applyno");

                var param = new
                {
                    txtuserid = request.txtUserId,
                    removemark = request.removeMark,
                    userid = request.userId,
                    applyno = request.applyNo
                };

                await connection.ExecuteAsync(sql.ToString(), param, transaction);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB UpdateReviewRgtMst 寫入失敗");
                throw;
            }
        }

        /// <summary>
        /// 更新IAMNO_REVIEW_FLOW_CTRL
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task UpdateReviewFlowCtrl(OracleConnection connection, OracleTransaction transaction, UpdateReviewFlowCtrlEntity request)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateReviewFlowCtrl");
            try
            {
                var sql = new StringBuilder();
                sql.AppendLine("UPDATE IAMNO_REVIEW_FLOW_CTRL");
                sql.AppendLine("SET");
                sql.AppendLine("REVIEW_BRANCH_CODE = :reviewbranchcode,, ");
                sql.AppendLine("REVIEW_MGR_ID = :reviewmgrid,");
                sql.AppendLine("REVIEW_DATE = SYSDATE,");
                sql.AppendLine("REVIEW_ORDER_LEVEL_ID = :revieworderlevelid,");
                sql.AppendLine("REVIEW_STATUS = :reviewstatus,");
                sql.AppendLine("NEXT_REVIEW_ORDER = :nextrevieworder,");
                sql.AppendLine("TXT_SOURCE_ID = 'IAMNC3001S02'");
                sql.AppendLine("TXT_USER_ID = :txtuser,");
                sql.AppendLine("TXT_DATE = SYSDATE");
                sql.AppendLine("WHERE FLOW_PROC_NO = :applyno");

                var param = new List<OracleParameter>
                    {
                        new OracleParameter("reviewbranchcode", request.reviewBranchCode),
                        new OracleParameter("reviewmgrid", request.reviewMgrId),
                        new OracleParameter("revieworderlevelid", request.reviewOrderLevelId),
                        new OracleParameter("reviewstatus", request.reviewStatus),
                        new OracleParameter("nextrevieworder", request.nextReviewOrder),
                        new OracleParameter("txtuser", request.txtUser),
                        new OracleParameter("applyno", request.applyNo)
                    };

                await connection.ExecuteAsync(sql.ToString(), param, transaction);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB UpdateReviewFlowCtrl 寫入失敗");
                throw;
            }
        }
    }
}
