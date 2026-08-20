using Med3Core.IAMNC.Business.EF.Helper;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using Oracle.ManagedDataAccess.Client;
using System.Diagnostics;
using System.Text;

namespace Med3Core.IAMNC.Repository
{
    /// <summary>
    /// IAMNC3000N01 待審查列表資料存取層
    /// </summary>
    /// <remarks>
    /// 此資料存取層負責處理待審查列表相關的資料庫操作，包含：
    /// 1. 查詢分區別代碼資料
    /// 2. 查詢申請表單類別代碼資料
    /// 3. 查詢審查級別代碼資料
    /// 4. 查詢待審查申請單列表（含一般審查及會簽審查）
    /// 所有資料庫操作皆透過 Oracle Tracing Helper 執行，並記錄 Activity 追蹤
    /// </remarks>
    public class IAMNC3000N01Repository : IIAMNC3000N01Repository
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<IAMNC3000N01Repository> _logger;
        private readonly IOracleTracingHelper _oracleTraceHelper;
        private readonly IDictionaryToEntityHelper _entityHelper;
        private readonly ActivitySource OracleDBActivitySource = new ActivitySource("OrcaleDbService");

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="logger">日誌記錄器介面</param>
        /// <param name="oracleTraceHelper">Oracle追蹤輔助介面</param>
        /// <param name="entityHelper">字典轉實體輔助介面</param>
        public IAMNC3000N01Repository(ILogger<IAMNC3000N01Repository> logger, IOracleTracingHelper oracleTraceHelper, IDictionaryToEntityHelper entityHelper)
        {
            _logger = logger;
            _oracleTraceHelper = oracleTraceHelper;
            _entityHelper = entityHelper;
        }

        /// <summary>
        /// 查詢待審查申請單列表 (Spec.SQL100)
        /// </summary>
        /// <param name="query">查詢條件物件，包含分區代碼、表單類別、申請日期區間及分頁參數</param>
        /// <param name="loginUserId">目前登入使用者的員工代號</param>
        /// <returns>
        /// 分頁後的待審查記錄字典集合，每筆資料包含 TOTAL_COUNT 欄位記錄符合條件的總筆數；
        /// 發生例外時回傳空集合
        /// </returns>
        /// <remarks>
        /// 此方法分兩階段執行：
        /// 第一階段：使用 UNION 合併兩種待審查情況，計算符合條件的不重複申請單總筆數
        /// 第二階段：使用相同 UNION 邏輯查詢分頁資料，並將總筆數嵌入每筆結果
        /// 
        /// 兩種待審查情況：
        /// 1. 一般審查：從 IAMNO_REVIEW_FLOW_CTRL 及 IAMNO_REVIEW_PROC_REC 查詢，
        ///    NEXT_REVIEW_ORDER NOT IN ('AX','Z')
        /// 2. 會簽審查：額外聯查 IAMNO_JOINT_REVIEW_LIST，
        ///    NEXT_REVIEW_ORDER = 'AX'
        /// 
        /// 支援以下查詢條件：
        /// - 表單類別（可選，但排除 'B' 類型）
        /// - 分區代碼（'A' 表示全部分區，其他值則篩選 SUBMIT_BRANCH_CODE）
        /// - 申請日期區間（必填，民國年格式，內部自動轉換為西元年）
        /// 
        /// 其他過濾條件：
        /// - BUS_CODE = 'IAM'
        /// - 僅顯示最新的審查意見記錄（IAMNO_REVIEW_PROC_REC 取 MAX(ADD_TIME)）
        /// - 審查者為登入使用者本人或其有效期間內的代理人
        /// 
        /// 結果依表單類別、分區代碼、申請日期、申請單號排序
        /// </remarks>
        public async Task<IEnumerable<Dictionary<string, object>>> GetPendingReviewList(PendingReviewRecordQuery query, string loginUserId)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetPendingReviewList");

                loginUserId = "B110805";  // 此為SWAGGER 測試用，實際使用時應從參數取得

                // ========== 日期參數預處理 ==========
                string applySDate = UtilityHelper.ConvertRocToAd(query.ApplySDate) ?? "19000101";
                string applyEDate = (UtilityHelper.ConvertRocToAd(query.ApplyEDate) ?? "29991231") + " 235959";

                object formTypeValue = string.IsNullOrWhiteSpace(query.FormType) ? (object)DBNull.Value : query.FormType;
                object branchCodeValue = string.IsNullOrWhiteSpace(query.BranchCode) ? (object)DBNull.Value : query.BranchCode;

                // ========== 第一步:查詢總筆數 ==========
                var countSqlBuilder = new StringBuilder();
                var countParameters = new List<OracleParameter>();

                countSqlBuilder.AppendLine("SELECT COUNT(DISTINCT X.FLOW_PROC_NO) AS TOTAL_COUNT");
                countSqlBuilder.AppendLine("FROM (");

                // 一般審查（排除會簽）
                countSqlBuilder.AppendLine("  SELECT A.FLOW_PROC_NO");
                countSqlBuilder.AppendLine("  FROM IAMNO_REVIEW_FLOW_CTRL A");
                countSqlBuilder.AppendLine("  LEFT JOIN IAMNO_DELEGATE D");
                countSqlBuilder.AppendLine("    ON A.NEXT_REVIEW_ORDER = D.REVIEW_ORDER");
                countSqlBuilder.AppendLine("   AND A.NEXT_REVIEW_MGR_ID = D.REVIEW_USER_ID");
                countSqlBuilder.AppendLine("   AND D.AGENT_USER_ID = :LoginUserId1");
                countSqlBuilder.AppendLine("   AND SYSDATE BETWEEN D.VALID_S_DATE AND D.VALID_E_DATE");
                countSqlBuilder.AppendLine("  WHERE A.BUS_CODE = 'IAM'");
                countSqlBuilder.AppendLine("    AND A.FORM_TYPE <> 'B'");
                countSqlBuilder.AppendLine("    AND (:formType1 IS NULL OR :formType2 = '' OR A.FORM_TYPE = :formType3)");

                if (query.BranchCode != "A")
                {
                    countSqlBuilder.AppendLine("    AND A.SUBMIT_BRANCH_CODE = :submitBranchCode1");
                }

                countSqlBuilder.AppendLine("    AND A.APPLY_DATE BETWEEN TO_DATE(:applySDate1,'yyyyMMdd') AND TO_DATE(:applyEDate1,'yyyyMMddHH24MISS')");
                countSqlBuilder.AppendLine("    AND A.NEXT_REVIEW_ORDER NOT IN ('AX','Z')");
                countSqlBuilder.AppendLine("    AND (A.NEXT_REVIEW_MGR_ID = :LoginUserId2 OR D.AGENT_USER_ID IS NOT NULL)");

                countSqlBuilder.AppendLine("  UNION");

                // 會簽審查
                countSqlBuilder.AppendLine("  SELECT A.FLOW_PROC_NO");
                countSqlBuilder.AppendLine("  FROM IAMNO_REVIEW_FLOW_CTRL A");
                countSqlBuilder.AppendLine("  INNER JOIN IAMNO_JOINT_REVIEW_LIST C");
                countSqlBuilder.AppendLine("    ON A.FLOW_PROC_NO = C.APPLY_NO");
                countSqlBuilder.AppendLine("   AND A.FORM_TYPE = C.FORM_TYPE");
                countSqlBuilder.AppendLine("   AND A.NEXT_REVIEW_ORDER = C.REVIEW_ORDER");
                countSqlBuilder.AppendLine("   AND C.REVIEW_DATE IS NULL");
                countSqlBuilder.AppendLine("  LEFT JOIN IAMNO_DELEGATE D");
                countSqlBuilder.AppendLine("    ON D.REVIEW_ORDER = 'AX'");
                countSqlBuilder.AppendLine("   AND D.REVIEW_USER_ID = C.REVIEW_MGR_ID");
                countSqlBuilder.AppendLine("   AND D.AGENT_USER_ID = :LoginUserId3");
                countSqlBuilder.AppendLine("   AND SYSDATE BETWEEN D.VALID_S_DATE AND D.VALID_E_DATE");
                countSqlBuilder.AppendLine("  WHERE A.BUS_CODE = 'IAM'");
                countSqlBuilder.AppendLine("    AND A.FORM_TYPE <> 'B'");
                countSqlBuilder.AppendLine("    AND (:formType4 IS NULL OR :formType5 = '' OR A.FORM_TYPE = :formType6)");

                if (query.BranchCode != "A")
                {
                    countSqlBuilder.AppendLine("    AND A.SUBMIT_BRANCH_CODE = :submitBranchCode2");
                }

                countSqlBuilder.AppendLine("    AND A.APPLY_DATE BETWEEN TO_DATE(:applySDate2,'yyyyMMdd') AND TO_DATE(:applyEDate2,'yyyyMMddHH24MISS')");
                countSqlBuilder.AppendLine("    AND A.NEXT_REVIEW_ORDER = 'AX'");
                countSqlBuilder.AppendLine("    AND (C.REVIEW_MGR_ID = :LoginUserId4 OR D.AGENT_USER_ID IS NOT NULL)");

                countSqlBuilder.AppendLine(") X");

                // 組裝 COUNT 查詢參數
                countParameters.Add(new OracleParameter("LoginUserId1", loginUserId));
                countParameters.Add(new OracleParameter("formType1", formTypeValue));
                countParameters.Add(new OracleParameter("formType2", formTypeValue));
                countParameters.Add(new OracleParameter("formType3", formTypeValue));

                if (query.BranchCode != "A")
                {
                    countParameters.Add(new OracleParameter("submitBranchCode1", branchCodeValue));
                }

                countParameters.Add(new OracleParameter("applySDate1", applySDate));
                countParameters.Add(new OracleParameter("applyEDate1", applyEDate));
                countParameters.Add(new OracleParameter("LoginUserId2", loginUserId));

                countParameters.Add(new OracleParameter("LoginUserId3", loginUserId));
                countParameters.Add(new OracleParameter("formType4", formTypeValue));
                countParameters.Add(new OracleParameter("formType5", formTypeValue));
                countParameters.Add(new OracleParameter("formType6", formTypeValue));

                if (query.BranchCode != "A")
                {
                    countParameters.Add(new OracleParameter("submitBranchCode2", branchCodeValue));
                }

                countParameters.Add(new OracleParameter("applySDate2", applySDate));
                countParameters.Add(new OracleParameter("applyEDate2", applyEDate));
                countParameters.Add(new OracleParameter("LoginUserId4", loginUserId));

                // 執行 COUNT 查詢
                var countResult = await _oracleTraceHelper.ExecuteReaderAsync(countSqlBuilder.ToString(), countParameters);
                int totalCount = 0;

                if (countResult != null && countResult.Any())
                {
                    var firstRow = countResult.First();
                    if (firstRow.ContainsKey("TOTAL_COUNT"))
                    {
                        totalCount = Convert.ToInt32(firstRow["TOTAL_COUNT"]);
                    }
                }

                _nLogger.Debug("查詢到總筆數: {TotalCount}", totalCount);

                // ========== 第二步:查詢分頁資料 ==========
                var sqlBuilder = new StringBuilder();
                var parameters = new List<OracleParameter>();

                sqlBuilder.AppendLine("SELECT DISTINCT");
                sqlBuilder.AppendLine("  X.FORM_TYPE,");
                sqlBuilder.AppendLine("  X.FLOW_PROC_NO,");
                sqlBuilder.AppendLine("  X.APPLY_DATE,");
                sqlBuilder.AppendLine("  X.SUBMIT_BRANCH_CODE,");
                sqlBuilder.AppendLine("  X.SUBMIT_USER_ID,");
                sqlBuilder.AppendLine("  X.SUBMIT_OU_ID,");
                sqlBuilder.AppendLine("  X.APPLY_TYPE,");
                sqlBuilder.AppendLine("  X.NEXT_REVIEW_ORDER,");
                sqlBuilder.AppendLine("  X.APPLY_NO,");
                sqlBuilder.AppendLine("  X.REVIEW_BRANCH_CODE,");
                sqlBuilder.AppendLine("  X.REVIEW_MGR_ID,");
                sqlBuilder.AppendLine("  X.MULTI_USER_MARK,");
                sqlBuilder.AppendLine("  X.NEXT_REVIEW_BRANCH_CODE,");
                sqlBuilder.AppendLine("  X.NEXT_REVIEW_MGR_ID,");
                sqlBuilder.AppendLine("  X.NEXT_STEP_NO,");
                sqlBuilder.AppendLine("  X.AUTH_OU_ID,");
                sqlBuilder.AppendLine("  X.REVIEW_COMMENT,");
                sqlBuilder.AppendLine("  X.AGENT_MARK,");
                sqlBuilder.AppendLine("  X.AGENT_USER_ID,");
                sqlBuilder.AppendLine($"  {totalCount} AS TOTAL_COUNT");  // ⭐ 將總筆數加入每一筆資料中
                sqlBuilder.AppendLine("FROM (");

                // ========== 一般審查（排除會簽）==========
                sqlBuilder.AppendLine("  SELECT");
                sqlBuilder.AppendLine("    A.FORM_TYPE,");
                sqlBuilder.AppendLine("    A.FLOW_PROC_NO,");
                sqlBuilder.AppendLine("    A.APPLY_DATE,");
                sqlBuilder.AppendLine("    A.SUBMIT_BRANCH_CODE,");
                sqlBuilder.AppendLine("    A.SUBMIT_USER_ID,");
                sqlBuilder.AppendLine("    A.SUBMIT_OU_ID,");
                sqlBuilder.AppendLine("    A.APPLY_TYPE,");
                sqlBuilder.AppendLine("    A.NEXT_REVIEW_ORDER,");
                sqlBuilder.AppendLine("    A.FLOW_PROC_NO AS APPLY_NO,");
                sqlBuilder.AppendLine("    A.REVIEW_BRANCH_CODE,");
                sqlBuilder.AppendLine("    A.REVIEW_MGR_ID,");
                sqlBuilder.AppendLine("    A.MULTI_USER_MARK,");
                sqlBuilder.AppendLine("    A.NEXT_REVIEW_BRANCH_CODE,");
                sqlBuilder.AppendLine("    A.NEXT_REVIEW_MGR_ID,");
                sqlBuilder.AppendLine("    A.NEXT_STEP_NO,");
                sqlBuilder.AppendLine("    NULL AS AUTH_OU_ID,");
                sqlBuilder.AppendLine("    B.REVIEW_COMMENT,");
                sqlBuilder.AppendLine("    DECODE(A.NEXT_REVIEW_MGR_ID, :LoginUserId, 'N', 'Y') AS AGENT_MARK,");
                sqlBuilder.AppendLine("    D.AGENT_USER_ID");
                sqlBuilder.AppendLine("  FROM IAMNO_REVIEW_FLOW_CTRL A");
                sqlBuilder.AppendLine("  LEFT JOIN IAMNO_DELEGATE D");
                sqlBuilder.AppendLine("    ON A.NEXT_REVIEW_ORDER = D.REVIEW_ORDER");
                sqlBuilder.AppendLine("   AND A.NEXT_REVIEW_MGR_ID = D.REVIEW_USER_ID");
                sqlBuilder.AppendLine("   AND D.AGENT_USER_ID = :LoginUserId");
                sqlBuilder.AppendLine("   AND SYSDATE BETWEEN D.VALID_S_DATE AND D.VALID_E_DATE");
                sqlBuilder.AppendLine("  INNER JOIN IAMNO_REVIEW_PROC_REC B");
                sqlBuilder.AppendLine("    ON A.FLOW_PROC_NO = B.APPLY_NO");
                sqlBuilder.AppendLine("   AND (B.APPLY_NO, B.ADD_TIME) = (");
                sqlBuilder.AppendLine("      SELECT APPLY_NO, MAX(ADD_TIME)");
                sqlBuilder.AppendLine("      FROM IAMNO_REVIEW_PROC_REC");
                sqlBuilder.AppendLine("      WHERE APPLY_NO = B.APPLY_NO");
                sqlBuilder.AppendLine("      GROUP BY APPLY_NO");
                sqlBuilder.AppendLine("    )");
                sqlBuilder.AppendLine("  WHERE A.BUS_CODE = 'IAM'");
                sqlBuilder.AppendLine("    AND A.FORM_TYPE <> 'B'");
                sqlBuilder.AppendLine("    AND (:formType IS NULL OR :formType = '' OR A.FORM_TYPE = :formType)");

                if (query.BranchCode != "A")
                {
                    sqlBuilder.AppendLine("    AND A.SUBMIT_BRANCH_CODE = :submitBranchCode");
                }

                sqlBuilder.AppendLine("    AND A.APPLY_DATE BETWEEN TO_DATE(:applySDate,'yyyyMMdd') AND TO_DATE(:applyEDate,'yyyyMMddHH24MISS')");
                sqlBuilder.AppendLine("    AND A.NEXT_REVIEW_ORDER NOT IN ('AX','Z')");
                sqlBuilder.AppendLine("    AND (A.NEXT_REVIEW_MGR_ID = :LoginUserId OR D.AGENT_USER_ID IS NOT NULL)");

                sqlBuilder.AppendLine("  UNION");

                // ========== 會簽審查 ==========
                sqlBuilder.AppendLine("  SELECT");
                sqlBuilder.AppendLine("    A.FORM_TYPE,");
                sqlBuilder.AppendLine("    A.FLOW_PROC_NO,");
                sqlBuilder.AppendLine("    A.APPLY_DATE,");
                sqlBuilder.AppendLine("    A.SUBMIT_BRANCH_CODE,");
                sqlBuilder.AppendLine("    A.SUBMIT_USER_ID,");
                sqlBuilder.AppendLine("    A.SUBMIT_OU_ID,");
                sqlBuilder.AppendLine("    A.APPLY_TYPE,");
                sqlBuilder.AppendLine("    'AX' AS NEXT_REVIEW_ORDER,");
                sqlBuilder.AppendLine("    A.FLOW_PROC_NO AS APPLY_NO,");
                sqlBuilder.AppendLine("    A.REVIEW_BRANCH_CODE,");
                sqlBuilder.AppendLine("    A.REVIEW_MGR_ID,");
                sqlBuilder.AppendLine("    A.MULTI_USER_MARK,");
                sqlBuilder.AppendLine("    C.REVIEW_BRANCH_CODE AS NEXT_REVIEW_BRANCH_CODE,");
                sqlBuilder.AppendLine("    C.REVIEW_MGR_ID AS NEXT_REVIEW_MGR_ID,");
                sqlBuilder.AppendLine("    A.NEXT_STEP_NO,");
                sqlBuilder.AppendLine("    C.AUTH_OU_ID,");
                sqlBuilder.AppendLine("    NULL AS REVIEW_COMMENT,");
                sqlBuilder.AppendLine("    DECODE(C.REVIEW_MGR_ID, :LoginUserId, 'N', 'Y') AS AGENT_MARK,");
                sqlBuilder.AppendLine("    D.AGENT_USER_ID");
                sqlBuilder.AppendLine("  FROM IAMNO_REVIEW_FLOW_CTRL A");
                sqlBuilder.AppendLine("  INNER JOIN IAMNO_JOINT_REVIEW_LIST C");
                sqlBuilder.AppendLine("    ON A.FLOW_PROC_NO = C.APPLY_NO");
                sqlBuilder.AppendLine("   AND A.FORM_TYPE = C.FORM_TYPE");
                sqlBuilder.AppendLine("   AND A.NEXT_REVIEW_ORDER = C.REVIEW_ORDER");
                sqlBuilder.AppendLine("   AND C.REVIEW_DATE IS NULL");
                sqlBuilder.AppendLine("  LEFT JOIN IAMNO_DELEGATE D");
                sqlBuilder.AppendLine("    ON D.REVIEW_ORDER = 'AX'");
                sqlBuilder.AppendLine("   AND D.REVIEW_USER_ID = C.REVIEW_MGR_ID");
                sqlBuilder.AppendLine("   AND D.AGENT_USER_ID = :LoginUserId");
                sqlBuilder.AppendLine("   AND SYSDATE BETWEEN D.VALID_S_DATE AND D.VALID_E_DATE");
                sqlBuilder.AppendLine("  WHERE A.BUS_CODE = 'IAM'");
                sqlBuilder.AppendLine("    AND A.FORM_TYPE <> 'B'");
                sqlBuilder.AppendLine("    AND (:formType IS NULL OR :formType = '' OR A.FORM_TYPE = :formType)");

                if (query.BranchCode != "A")
                {
                    sqlBuilder.AppendLine("    AND A.SUBMIT_BRANCH_CODE = :submitBranchCode");
                }

                sqlBuilder.AppendLine("    AND A.APPLY_DATE BETWEEN TO_DATE(:applySDate,'yyyyMMdd') AND TO_DATE(:applyEDate,'yyyyMMddHH24MISS')");
                sqlBuilder.AppendLine("    AND A.NEXT_REVIEW_ORDER = 'AX'");
                sqlBuilder.AppendLine("    AND (C.REVIEW_MGR_ID = :LoginUserId OR D.AGENT_USER_ID IS NOT NULL)");

                sqlBuilder.AppendLine(") X");
                sqlBuilder.AppendLine("ORDER BY");
                sqlBuilder.AppendLine("  X.FORM_TYPE,");
                sqlBuilder.AppendLine("  X.SUBMIT_BRANCH_CODE,");
                sqlBuilder.AppendLine("  X.APPLY_DATE,");
                sqlBuilder.AppendLine("  X.FLOW_PROC_NO");
                sqlBuilder.AppendLine("OFFSET :offsetRows ROWS FETCH NEXT :pageSize ROWS ONLY");

                // ========== 組裝分頁查詢參數 ==========
                int offsetRows = (query.PageIndex - 1) * query.PageSize;

                // 一般審查的參數
                parameters.Add(new OracleParameter("LoginUserId", loginUserId));
                parameters.Add(new OracleParameter("LoginUserId", loginUserId));
                parameters.Add(new OracleParameter("formType", formTypeValue));
                parameters.Add(new OracleParameter("formType", formTypeValue));
                parameters.Add(new OracleParameter("formType", formTypeValue));

                if (query.BranchCode != "A")
                {
                    parameters.Add(new OracleParameter("submitBranchCode", branchCodeValue));
                }

                parameters.Add(new OracleParameter("applySDate", applySDate));
                parameters.Add(new OracleParameter("applyEDate", applyEDate));
                parameters.Add(new OracleParameter("LoginUserId", loginUserId));

                // 會簽審查的參數
                parameters.Add(new OracleParameter("LoginUserId", loginUserId));
                parameters.Add(new OracleParameter("LoginUserId", loginUserId));
                parameters.Add(new OracleParameter("formType", formTypeValue));
                parameters.Add(new OracleParameter("formType", formTypeValue));
                parameters.Add(new OracleParameter("formType", formTypeValue));

                if (query.BranchCode != "A")
                {
                    parameters.Add(new OracleParameter("submitBranchCode", branchCodeValue));
                }

                parameters.Add(new OracleParameter("applySDate", applySDate));
                parameters.Add(new OracleParameter("applyEDate", applyEDate));
                parameters.Add(new OracleParameter("LoginUserId", loginUserId));

                // 分頁參數
                parameters.Add(new OracleParameter("offsetRows", offsetRows));
                parameters.Add(new OracleParameter("pageSize", query.PageSize));

                _nLogger.Debug(
                    "查詢待審清單: LoginUserId={LoginUserId}, FormType={FormType}, BranchCode={BranchCode}, DateRange={DateRange}, TotalCount={TotalCount}",
                    loginUserId,
                    query.FormType ?? "全部",
                    query.BranchCode ?? "全部",
                    $"{query.ApplySDate}~{query.ApplyEDate}",
                    totalCount);

                return await _oracleTraceHelper.ExecuteReaderAsync(sqlBuilder.ToString(), parameters);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetPendingReviewList failed Message:{ex.Message},Inner:{ex.InnerException}");
                return Enumerable.Empty<Dictionary<string, object>>();
            }
        }
        /// <summary>
        /// 查詢待審查申請單列表新的程序及 IAMCO_APPLY_FLOW TABLE 
        /// </summary>
        /// <param name="query">查詢條件物件，包含分區代碼、表單類別、申請日期區間及分頁參數</param>
        /// <param name="loginUserId">目前登入使用者的員工代號</param>
        /// <returns>
        /// 分頁後的待審查記錄字典集合，每筆資料包含 TOTAL_COUNT 欄位記錄符合條件的總筆數；
        /// 發生例外時回傳空集合
        /// </returns>
        /// <remarks>
        /// 此方法分兩階段執行：
        /// 第一階段：使用 UNION 合併兩種待審查情況，計算符合條件的不重複申請單總筆數
        /// 第二階段：使用相同 UNION 邏輯查詢分頁資料，並將總筆數嵌入每筆結果
        /// 
        /// 兩種待審查情況：
        /// 1. 一般審查：從 IAMCO_APPLY_FLOW 查詢，
        ///    NEXT_APPRO_LEVEL NOT IN ('AX','Z')
        /// 2. 會簽審查：額外聯查 IAMNO_JOINT_REVIEW_LIST，
        ///    NEXT_APPRO_LEVEL = 'AX'
        /// 
        /// 支援以下查詢條件：
        /// - 表單類別（可選，但排除 'B' 類型）
        /// - 分區代碼（'A' 表示全部分區，其他值則篩選 AGENT_BRANCH_CODE）
        /// - 申請日期區間（必填，民國年格式，內部自動轉換為西元年）
        /// 
        /// 其他過濾條件：
        /// - 審查者為登入使用者本人或其有效期間內的代理人
        /// 
        /// 結果依表單類別、分區代碼、申請日期、申請單號排序
        /// </remarks>
        public async Task<IEnumerable<Dictionary<string, object>>> GetPendingApplyList(PendingReviewRecordQuery query, string loginUserId)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetPendingApplyList");

                //loginUserId = "B110805";  // 此為SWAGGER 測試用，實際使用時應從參數取得

                // ========== 日期參數預處理 ==========
                string applySDate = UtilityHelper.ConvertRocToAd(query.ApplySDate) ?? "19000101";
                string applyEDate = (UtilityHelper.ConvertRocToAd(query.ApplyEDate) ?? "29991231") + " 235959";

                object formTypeValue = string.IsNullOrWhiteSpace(query.FormType) ? (object)DBNull.Value : query.FormType;
                object branchCodeValue = string.IsNullOrWhiteSpace(query.BranchCode) ? (object)DBNull.Value : query.BranchCode;

                // ========== 第一步:查詢總筆數 ==========
                var countSqlBuilder = new StringBuilder();
                var countParameters = new List<OracleParameter>();

                countSqlBuilder.AppendLine("SELECT COUNT(DISTINCT X.APPLY_NO) AS TOTAL_COUNT");
                countSqlBuilder.AppendLine("FROM (");

                // 一般審查（排除會簽）
                countSqlBuilder.AppendLine("  SELECT A.APPLY_NO");
                countSqlBuilder.AppendLine("  FROM IAMCO_APPLY_FLOW A");
                countSqlBuilder.AppendLine("  LEFT JOIN IAMNO_DELEGATE D");
                countSqlBuilder.AppendLine("    ON A.NEXT_APPRO_LEVEL = D.REVIEW_ORDER");
                countSqlBuilder.AppendLine("   AND A.NEXT_REVIEW_ID = D.REVIEW_USER_ID");
                countSqlBuilder.AppendLine("   AND D.AGENT_USER_ID = :LoginUserId1");
                countSqlBuilder.AppendLine("   AND SYSDATE BETWEEN D.VALID_S_DATE AND D.VALID_E_DATE");
                countSqlBuilder.AppendLine("  WHERE A.FORM_TYPE <> 'B'");
                countSqlBuilder.AppendLine("    AND A.FLOW_STATUS <> '9'");
                countSqlBuilder.AppendLine("    AND (:formType1 IS NULL OR A.FORM_TYPE = :formType1)");

                if (query.BranchCode != "A")
                {
               // countSqlBuilder.AppendLine("    AND A.AGENT_BRANCH_CODE = :submitBranchCode1");
                }

                countSqlBuilder.AppendLine("    AND A.CREATE_DATE BETWEEN TO_DATE(:applySDate1,'yyyyMMdd') AND TO_DATE(:applyEDate1,'yyyyMMddHH24MISS')");
                countSqlBuilder.AppendLine("    AND A.NEXT_APPRO_LEVEL NOT IN ('AX','Z')");
                countSqlBuilder.AppendLine("    AND (A.NEXT_REVIEW_ID = :LoginUserId2 OR D.AGENT_USER_ID IS NOT NULL)");

                countSqlBuilder.AppendLine("  UNION");

                // 會簽審查
                countSqlBuilder.AppendLine("  SELECT A.APPLY_NO");
                countSqlBuilder.AppendLine("  FROM IAMCO_APPLY_FLOW A");
                countSqlBuilder.AppendLine("  INNER JOIN IAMNO_JOINT_REVIEW_LIST C");
                countSqlBuilder.AppendLine("    ON A.APPLY_NO = C.APPLY_NO");
                countSqlBuilder.AppendLine("   AND A.FORM_TYPE = C.FORM_TYPE");
                countSqlBuilder.AppendLine("   AND A.NEXT_APPRO_LEVEL = C.REVIEW_ORDER");
                countSqlBuilder.AppendLine("   AND C.REVIEW_DATE IS NULL");
                countSqlBuilder.AppendLine("  LEFT JOIN IAMNO_DELEGATE D");
                countSqlBuilder.AppendLine("    ON D.REVIEW_ORDER = 'AX'");
                countSqlBuilder.AppendLine("   AND D.REVIEW_USER_ID = C.REVIEW_MGR_ID");
                countSqlBuilder.AppendLine("   AND D.AGENT_USER_ID = :LoginUserId3");
                countSqlBuilder.AppendLine("   AND SYSDATE BETWEEN D.VALID_S_DATE AND D.VALID_E_DATE");
                countSqlBuilder.AppendLine("  WHERE A.FORM_TYPE <> 'B'");
                countSqlBuilder.AppendLine("    AND A.FLOW_STATUS <> '9'");
                countSqlBuilder.AppendLine("    AND (:formType2 IS NULL OR A.FORM_TYPE = :formType2)");

            //    if (query.BranchCode != "A")
            //    {
            //    countSqlBuilder.AppendLine("    AND A.AGENT_BRANCH_CODE = :submitBranchCode2");
            //    }

                countSqlBuilder.AppendLine("    AND A.CREATE_DATE BETWEEN TO_DATE(:applySDate2,'yyyyMMdd') AND TO_DATE(:applyEDate2,'yyyyMMddHH24MISS')");
                countSqlBuilder.AppendLine("    AND A.NEXT_APPRO_LEVEL = 'AX'");
                countSqlBuilder.AppendLine("    AND (C.REVIEW_MGR_ID = :LoginUserId4 OR D.AGENT_USER_ID IS NOT NULL)");

                countSqlBuilder.AppendLine(") X");

                // 組裝 COUNT 查詢參數
                countParameters.Add(new OracleParameter("LoginUserId1", loginUserId));
                countParameters.Add(new OracleParameter("formType1", formTypeValue));

              //  if (query.BranchCode != "A")
              //  {
              //      countParameters.Add(new OracleParameter("submitBranchCode1", branchCodeValue));
              //  }

                countParameters.Add(new OracleParameter("applySDate1", applySDate));
                countParameters.Add(new OracleParameter("applyEDate1", applyEDate));
                countParameters.Add(new OracleParameter("LoginUserId2", loginUserId));

                countParameters.Add(new OracleParameter("LoginUserId3", loginUserId));
                countParameters.Add(new OracleParameter("formType2", formTypeValue));

              //  if (query.BranchCode != "A")
              //  {
              //      countParameters.Add(new OracleParameter("submitBranchCode2", branchCodeValue));
              //  }

                countParameters.Add(new OracleParameter("applySDate2", applySDate));
                countParameters.Add(new OracleParameter("applyEDate2", applyEDate));
                countParameters.Add(new OracleParameter("LoginUserId4", loginUserId));

                // 執行 COUNT 查詢
                var countResult = await _oracleTraceHelper.ExecuteReaderAsync(countSqlBuilder.ToString(), countParameters);
                int totalCount = 0;

                if (countResult != null && countResult.Any())
                {
                    var firstRow = countResult.First();
                    if (firstRow.ContainsKey("TOTAL_COUNT"))
                    {
                        totalCount = Convert.ToInt32(firstRow["TOTAL_COUNT"]);
                    }
                }

                _nLogger.Debug("查詢到總筆數: {TotalCount}", totalCount);

                // ========== 第二步:查詢分頁資料 ==========
                var sqlBuilder = new StringBuilder();
                var parameters = new List<OracleParameter>();

                sqlBuilder.AppendLine("SELECT DISTINCT");
                sqlBuilder.AppendLine("  X.FORM_TYPE,");
                sqlBuilder.AppendLine("  X.APPLY_NO,");
                sqlBuilder.AppendLine("  X.CREATE_DATE,");
                // sqlBuilder.AppendLine("  X.AGENT_BRANCH_CODE,");
                // sqlBuilder.AppendLine("  X.AGENT_USER_ID,");
                // sqlBuilder.AppendLine("  X.AGENT_OU_ID,");
                sqlBuilder.AppendLine("  X.APPLY_TYPE,");
                sqlBuilder.AppendLine("  X.NEXT_APPRO_LEVEL,");
                sqlBuilder.AppendLine("  X.REVIEW_BRANCH_CODE,");
                sqlBuilder.AppendLine("  X.REVIEW_USER_ID,");
                sqlBuilder.AppendLine("  X.MULTI_USER_MARK,");
                sqlBuilder.AppendLine("  X.NEXT_BRANCH_CODE,");
                sqlBuilder.AppendLine("  X.NEXT_REVIEW_ID,");
                sqlBuilder.AppendLine("  X.AUTH_OU_ID,");
                sqlBuilder.AppendLine("  X.REVIEW_COMMENT,");
                sqlBuilder.AppendLine("  X.AGENT_MARK,");
                sqlBuilder.AppendLine("  X.PROXY_ID,");
                sqlBuilder.AppendLine($"  {totalCount} AS TOTAL_COUNT");
                sqlBuilder.AppendLine("FROM (");

                // ========== 一般審查（排除會簽）==========
                sqlBuilder.AppendLine("  SELECT");
                sqlBuilder.AppendLine("    A.FORM_TYPE,");
                sqlBuilder.AppendLine("    A.APPLY_NO,");
                sqlBuilder.AppendLine("    A.CREATE_DATE,");
                // sqlBuilder.AppendLine("    A.AGENT_BRANCH_CODE,");
                // sqlBuilder.AppendLine("    A.AGENT_USER_ID,");
                // sqlBuilder.AppendLine("    A.AGENT_OU_ID,");
                sqlBuilder.AppendLine("    A.APPLY_TYPE,");
                sqlBuilder.AppendLine("    A.NEXT_APPRO_LEVEL,");
                sqlBuilder.AppendLine("    A.REVIEW_BRANCH_CODE,");
                sqlBuilder.AppendLine("    A.REVIEW_USER_ID,");
                sqlBuilder.AppendLine("    A.MULTI_USER_MARK,");
                sqlBuilder.AppendLine("    A.NEXT_BRANCH_CODE,");
                sqlBuilder.AppendLine("    A.NEXT_REVIEW_ID,");
                sqlBuilder.AppendLine("    NULL AS AUTH_OU_ID,");
                sqlBuilder.AppendLine("    A.REVIEW_DESC AS REVIEW_COMMENT,");
                sqlBuilder.AppendLine("    DECODE(A.NEXT_REVIEW_ID, :LoginUserId, 'N', 'Y') AS AGENT_MARK,");
                sqlBuilder.AppendLine("    A.PROXY_ID");
                sqlBuilder.AppendLine("  FROM IAMCO_APPLY_FLOW A");
                sqlBuilder.AppendLine("  LEFT JOIN IAMNO_DELEGATE D");
                sqlBuilder.AppendLine("    ON A.NEXT_APPRO_LEVEL = D.REVIEW_ORDER");
                sqlBuilder.AppendLine("   AND A.NEXT_REVIEW_ID = D.REVIEW_USER_ID");
                sqlBuilder.AppendLine("   AND D.AGENT_USER_ID = :LoginUserId");
                sqlBuilder.AppendLine("   AND SYSDATE BETWEEN D.VALID_S_DATE AND D.VALID_E_DATE");
                sqlBuilder.AppendLine("  WHERE A.FORM_TYPE <> 'B'");
                sqlBuilder.AppendLine("    AND A.FLOW_STATUS <> '9'");
                sqlBuilder.AppendLine("    AND (:formType IS NULL OR A.FORM_TYPE = :formType)");

              //  if (query.BranchCode != "A")
              //  {
              //  sqlBuilder.AppendLine("    AND A.AGENT_BRANCH_CODE = :submitBranchCode");
              //  }

                sqlBuilder.AppendLine("    AND A.CREATE_DATE BETWEEN TO_DATE(:applySDate,'yyyyMMdd') AND TO_DATE(:applyEDate,'yyyyMMddHH24MISS')");
                sqlBuilder.AppendLine("    AND A.NEXT_APPRO_LEVEL NOT IN ('AX','Z')");
                sqlBuilder.AppendLine("    AND (A.NEXT_REVIEW_ID = :LoginUserId OR D.AGENT_USER_ID IS NOT NULL)");

                sqlBuilder.AppendLine("  UNION");

                // ========== 會簽審查 ==========
                sqlBuilder.AppendLine("  SELECT");
                sqlBuilder.AppendLine("    A.FORM_TYPE,");
                sqlBuilder.AppendLine("    A.APPLY_NO,");
                sqlBuilder.AppendLine("    A.CREATE_DATE,");
                // sqlBuilder.AppendLine("    A.AGENT_BRANCH_CODE,");
                // sqlBuilder.AppendLine("    A.AGENT_USER_ID,");
                // sqlBuilder.AppendLine("    A.AGENT_OU_ID,");
                sqlBuilder.AppendLine("    A.APPLY_TYPE,");
                sqlBuilder.AppendLine("    'AX' AS NEXT_APPRO_LEVEL,");
                sqlBuilder.AppendLine("    A.REVIEW_BRANCH_CODE,");
                sqlBuilder.AppendLine("    A.REVIEW_USER_ID,");
                sqlBuilder.AppendLine("    A.MULTI_USER_MARK,");
                sqlBuilder.AppendLine("    C.REVIEW_BRANCH_CODE AS NEXT_BRANCH_CODE,");
                sqlBuilder.AppendLine("    C.REVIEW_MGR_ID AS NEXT_REVIEW_ID,");
                sqlBuilder.AppendLine("    C.AUTH_OU_ID,");
                sqlBuilder.AppendLine("    NULL AS REVIEW_COMMENT,");
                sqlBuilder.AppendLine("    DECODE(C.REVIEW_MGR_ID, :LoginUserId, 'N', 'Y') AS AGENT_MARK,");
                sqlBuilder.AppendLine("    D.AGENT_USER_ID AS PROXY_ID");
                sqlBuilder.AppendLine("  FROM IAMCO_APPLY_FLOW A");
                sqlBuilder.AppendLine("  INNER JOIN IAMNO_JOINT_REVIEW_LIST C");
                sqlBuilder.AppendLine("    ON A.APPLY_NO = C.APPLY_NO");
                sqlBuilder.AppendLine("   AND A.FORM_TYPE = C.FORM_TYPE");
                sqlBuilder.AppendLine("   AND A.NEXT_APPRO_LEVEL = C.REVIEW_ORDER");
                sqlBuilder.AppendLine("   AND C.REVIEW_DATE IS NULL");
                sqlBuilder.AppendLine("  LEFT JOIN IAMNO_DELEGATE D");
                sqlBuilder.AppendLine("    ON D.REVIEW_ORDER = 'AX'");
                sqlBuilder.AppendLine("   AND D.REVIEW_USER_ID = C.REVIEW_MGR_ID");
                sqlBuilder.AppendLine("   AND D.AGENT_USER_ID = :LoginUserId");
                sqlBuilder.AppendLine("   AND SYSDATE BETWEEN D.VALID_S_DATE AND D.VALID_E_DATE");
                sqlBuilder.AppendLine("  WHERE A.FORM_TYPE <> 'B'");
                sqlBuilder.AppendLine("    AND A.FLOW_STATUS <> '9'");
                sqlBuilder.AppendLine("    AND (:formType IS NULL OR A.FORM_TYPE = :formType)");

             //   if (query.BranchCode != "A")
             //   {
             //       sqlBuilder.AppendLine("    AND A.AGENT_BRANCH_CODE = :submitBranchCode");
             //   }

                sqlBuilder.AppendLine("    AND A.CREATE_DATE BETWEEN TO_DATE(:applySDate,'yyyyMMdd') AND TO_DATE(:applyEDate,'yyyyMMddHH24MISS')");
                sqlBuilder.AppendLine("    AND A.NEXT_APPRO_LEVEL = 'AX'");
                sqlBuilder.AppendLine("    AND (C.REVIEW_MGR_ID = :LoginUserId OR D.AGENT_USER_ID IS NOT NULL)");

                sqlBuilder.AppendLine(") X");
                sqlBuilder.AppendLine("ORDER BY");
                sqlBuilder.AppendLine("  X.FORM_TYPE,");
                // sqlBuilder.AppendLine("  X.AGENT_BRANCH_CODE,");
                sqlBuilder.AppendLine("  X.CREATE_DATE,");
                sqlBuilder.AppendLine("  X.APPLY_NO");
                sqlBuilder.AppendLine("OFFSET :offsetRows ROWS FETCH NEXT :pageSize ROWS ONLY");

                // ========== 組裝分頁查詢參數 ==========
                int offsetRows = (query.PageIndex - 1) * query.PageSize;

                // 一般審查的參數
                parameters.Add(new OracleParameter("LoginUserId", loginUserId));
                parameters.Add(new OracleParameter("LoginUserId", loginUserId));
                parameters.Add(new OracleParameter("formType", formTypeValue));

             //   if (query.BranchCode != "A")
             //   {
             //       parameters.Add(new OracleParameter("submitBranchCode", branchCodeValue));
             //   }

                parameters.Add(new OracleParameter("applySDate", applySDate));
                parameters.Add(new OracleParameter("applyEDate", applyEDate));
                parameters.Add(new OracleParameter("LoginUserId", loginUserId));

                // 會簽審查的參數
                parameters.Add(new OracleParameter("LoginUserId", loginUserId));
                parameters.Add(new OracleParameter("LoginUserId", loginUserId));
                parameters.Add(new OracleParameter("formType", formTypeValue));

             //   if (query.BranchCode != "A")
             //   {
              //      parameters.Add(new OracleParameter("submitBranchCode", branchCodeValue));
              //  }

                parameters.Add(new OracleParameter("applySDate", applySDate));
                parameters.Add(new OracleParameter("applyEDate", applyEDate));
                parameters.Add(new OracleParameter("LoginUserId", loginUserId));

                // 分頁參數
                parameters.Add(new OracleParameter("offsetRows", offsetRows));
                parameters.Add(new OracleParameter("pageSize", query.PageSize));

                _nLogger.Debug(
                    "查詢待審清單: LoginUserId={LoginUserId}, FormType={FormType}, BranchCode={BranchCode}, DateRange={DateRange}, TotalCount={TotalCount}",
                    loginUserId,
                    query.FormType ?? "全部",
                    query.BranchCode ?? "全部",
                    $"{query.ApplySDate}~{query.ApplyEDate}",
                    totalCount);

                return await _oracleTraceHelper.ExecuteReaderAsync(sqlBuilder.ToString(), parameters);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetPendingApplyList failed Message:{ex.Message},Inner:{ex.InnerException}");
                return Enumerable.Empty<Dictionary<string, object>>();
            }
        }
    }
}
