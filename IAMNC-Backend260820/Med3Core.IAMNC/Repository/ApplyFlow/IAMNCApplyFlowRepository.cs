using Dapper;
using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.EF.Helper;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.ApplyFlowDtos;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Domain.Entity.ApplyFlow;
using Med3Core.IAMNC.Domain.Enums;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Diagnostics;
using System.Text;

namespace Med3Core.IAMNC.Repository.ApplyFlow
{
    public partial class IAMNCApplyFlowRepository : IIAMNCApplyFlowRepository
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<IAMNCApplyFlowRepository> _logger;
        private readonly IOracleTracingHelper _oracleTraceHelper;
        private readonly IDictionaryToEntityHelper _entityHelper;
        private readonly ActivitySource OracleDBActivitySource = new ActivitySource("OrcaleDbService");

        public IAMNCApplyFlowRepository(ILogger<IAMNCApplyFlowRepository> logger, IOracleTracingHelper oracleTraceHelper, IDictionaryToEntityHelper entityHelper)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _oracleTraceHelper = oracleTraceHelper ?? throw new ArgumentNullException(nameof(oracleTraceHelper));
            _entityHelper = entityHelper;
        }

        /// <summary>
        /// 依申請單類別，隨機產製申請單受理編號
        /// </summary>
        /// <param name="formType">申請單類別</param>
        /// <param name="applyType">申請類型 Optional="A"：限A/U/D/I</param>
        /// <param name="branchCode">申請分區別</param>
        /// <returns>申請單受理編號</returns>
        /// 備註：申請編號組合公式
        ///       表單類別C(1)+申請類型C(1)+系統日C(8)【YYYYMMDD】+"_"+分區別C(1)+流水號C(8)【不足前補'0'】
        ///       例：AA20170316_000012345 (共 20 Bytes)
        ///           CA20170316_000012346 (共 20 Bytes)
        /// </remarks>
        public async Task<string> GetApplNo(string formType, string applyType, string branchCode)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetApplNo");
                var dict = await _oracleTraceHelper.ExecuteReaderAsync(
                     @"      SELECT :formType
                                 || :applyType
                                 || TO_CHAR(SYSDATE,'yyyymmdd')
                                 || '_'
                                 || :branchCode
                                 || LPAD(IAMNO_APPLY_SEQ_NO.nextval,8,'0') AS APPLYNO
                            FROM DUAL ",
                    new[]
                    {
                        new OracleParameter("formType", formType),
                        new OracleParameter("applyType", applyType),
                        new OracleParameter("branchCode", branchCode)
                    });

                return dict.FirstOrDefault()?["APPLYNO"]?.ToString() ?? string.Empty;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetApplNo failed Message:{ex.Message},Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 取得目前審查流程資訊
        /// </summary>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        public async Task<ApplyCurrentReviewFlowEntity?> GetCurrentReviewOrderFlow(string applyNo)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetCurrentReviewOrderFlow");
                var dict = await _oracleTraceHelper.ExecuteReaderAsync(
                     @"
                            SELECT SUBMIT_USER_ID              
                                 , SUBMIT_OU_ID                
                                 , REVIEW_BRANCH_CODE          
                                 , REVIEW_ORDER                
                                 , REVIEW_MGR_ID
                                 , REVIEW_ORG_LEVEL_ID
                                 , STEP_NO
                                 , NEXT_REVIEW_BRANCH_CODE     
                                 , NEXT_REVIEW_ORDER           
                                 , NEXT_REVIEW_MGR_ID
                                 , NEXT_STEP_NO  
                                 , EXEC_USER_ID
                                 , JOINT_REVIEW_MARK           
		                    FROM IAMNO_REVIEW_FLOW_CTRL
                           WHERE FLOW_PROC_NO = :applyNo ",
                    new[]
                    {
                        new OracleParameter("applyNo", applyNo)
                    });

                return dict.Select(_entityHelper.Convert<ApplyCurrentReviewFlowEntity>).FirstOrDefault();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetCurrentReviewOrderFlow failed Message:{ex.Message},Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 取得申請單審查流程控制資料 2026/8/6
        /// </summary>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        public async Task<ApplyFlowCtrlDto?> GetApplyReviewFlowCtrl(string applyNo)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetApplyReviewFlowCtrl");
                var dictList = await _oracleTraceHelper.ExecuteReaderAsync(
                     @"
                            SELECT APPLY_NO
                                 , SEQ_NO
                                 , FORM_TYPE
                                 , APPLY_TYPE
                                 , GIAM_TO_CDATE(APPLY_DATE) AS APPLY_DATE
                                 , AGENT_BRANCH_CODE
                                 , AGENT_USER_ID
                                 , AGENT_OU_ID
                                 , APPLY_DESC
                                 , MULTI_USER_MARK
                                 , JOINT_TRAIL_MARK
                                 , FLOW_STATUS
                                 , REVIEW_USER_ID
                                 , REVIEW_OU_ID
                                 , REVIEW_BRANCH_CODE
                                 , APPRO_LEVEL
                                 , GIAM_TO_CDATE(REVIEW_DATE) AS REVIEW_DATE
                                 , REVIEW_MARK
                                 , REVIEW_DESC
                                 , EXECURE_MARK
                                 , NEXT_REVIEW_ID
                                 , NEXT_APPRO_LEVEL
                                 , NEXT_OU_ID
                                 , NEXT_BRANCH_CODE
                                 , PROXY_ID
                                 , STEP_NO
                                 , CREATE_USER
                                 , GIAM_TO_CDATE(CREATE_DATE) AS CREATE_DATE
		                    FROM IAMCO_APPLY_FLOW
                           WHERE APPLY_NO = :applyNo ",
                    new[]
                    {
                        new OracleParameter("applyNo", applyNo)
                    });

                if (dictList != null && dictList.Any())
                {
                    var firstDict = dictList.First();
                    
                    // 診斷模式：記錄欄位映射情況（可在正式環境中移除）
                    _nLogger.Debug($"GetApplyReviewFlowCtrl - Dictionary 包含 {firstDict.Count} 個欄位");
                    foreach (var kvp in firstDict.OrderBy(k => k.Key))
                    {
                        var valueStr = kvp.Value?.ToString() ?? "NULL";
                        if (valueStr.Length > 100) valueStr = valueStr.Substring(0, 100) + "...";
                        _nLogger.Debug($"  [{kvp.Key}] = {valueStr}");
                    }
                    
                    // 執行轉換
                    var result = _entityHelper.Convert<ApplyFlowCtrlDto>(firstDict);
                    
                    // 記錄轉換後的結果
                    _nLogger.Debug("GetApplyReviewFlowCtrl - 轉換後的結果:");
                    _nLogger.Debug($"  ApplyNo: {result.ApplyNo}");
                    _nLogger.Debug($"  FormType: {result.FormType}");
                    _nLogger.Debug($"  AgentBranchCode: {result.AgentBranchCode}");
                    _nLogger.Debug($"  AgentUserId: {result.AgentUserId}");
                    _nLogger.Debug($"  JointReveiwMark: {result.JointReveiwMark}");
                    _nLogger.Debug($"  MultiUserMark: {result.MultiUserMark}");
                    _nLogger.Debug($"  NextReviewId: {result.NextReviewId}");
                    _nLogger.Debug($"  NextReviewOuId: {result.NextReviewOuId}");
                    
                    return result;
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetApplyReviewFlowCtrl failed Message:{ex.Message},Inner:{ex.InnerException}");
                throw;
            }
        }
        /// <summary>
        /// 取得申請單審查人員資料 2026/8/6
        /// </summary>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        public async Task<List<ApplyAppliedUsersEntity>> GetApplyReviewUser(string applyNo)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetApplyReviewUser");
                var dict = await _oracleTraceHelper.ExecuteReaderAsync(
                     @"
                            SELECT APPLY_NO
                                 , AP_ID
                                 , USER_ID
                                 , USER_NAME
                               --  , PRSN_ID
                                 , BRANCH_CODE
                                 , OU_ID
                                 , APPRO_LEVEL
                                 , MGR_ID
                                 , USER_EMAIL
                                 , USER_KIND
                                 , PRINTER_GROUP
                                -- , PIN_CODE                                
                                 , GIAM_TO_CDATE(VALID_S_DATE) AS VALID_S_DATE
                                 , GIAM_TO_CDATE(VALID_E_DATE) AS VALID_E_DATE
                                 , WLIST_MARK
                                 , GIAM_TO_CDATE(WLIST_S_DATE) AS WLIST_S_DATE
                                 , GIAM_TO_CDATE(WLIST_E_DATE) AS WLIST_E_DATE
		                    FROM IAMCO_APPLY_USER
                           WHERE APPLY_NO = :applyNo
                        ORDER BY USER_ID ",
                    new[]
                    {
                        new OracleParameter("applyNo", applyNo)
                    });

                return dict.Select(_entityHelper.Convert<ApplyAppliedUsersEntity>).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetApplyReviewUser failed Message:{ex.Message},Inner:{ex.InnerException}");
                return new List<ApplyAppliedUsersEntity>();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        public async Task<ApplyDataDto?> GetApplicationData(string applyNo)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetApplicationData");
                var dict = await _oracleTraceHelper.ExecuteReaderAsync(
                    @"
                        SELECT A.FORM_TYPE                AS FormType
                             , A.APPLY_BRANCH_CODE        AS ApplyBranchCode
                             , A.SUBMIT_BRANCH_CODE       AS SubmitBranchCode 
                             , A.SUBMIT_OU_ID             AS SubmitOuId
                             , A.SUBMIT_USER_ID           AS SubmitterId
                             , B.USER_NAME                AS SubmitterName
                             , A.APPLY_DATE               AS ApplyDate
                             , A.APPLY_DESC               AS ApplyDesc
                             , A.CREATE_DATE              AS CreateDate
                          FROM IAMNO_REVIEW_FLOW_CTRL A
                     LEFT JOIN IAMNO_USER B
                            ON A.Submit_User_Id = B.User_Id
                         WHERE A.FLOW_PROC_NO = :ApplyNo
                           AND ROWNUM = 1 ",
                    new[]
                    {
                        new OracleParameter("applyNo", applyNo)
                    });

                return dict.Select(_entityHelper.Convert<ApplyDataDto>).FirstOrDefault();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetApplicationData failed Message:{ex.Message},Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 查詢審查結果
        /// </summary>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        public async Task<ReviewResult?> GetReviewResult(string applyNo)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetReviewResult");
                var dict = await _oracleTraceHelper.ExecuteReaderAsync(
                    @"
                        SELECT * 
                          FROM ( SELECT A.DECIDE_MARK         AS DecideMark
                                      , PXX.CODE_CNAME        AS DecideName
                                      , TO_DATE(A.REVIEW_DATE) AS ReviewDate
                                      , A.REVIEW_COMMENT        AS ReviewComment
                                   FROM IAMNO_REVIEW_PROC_REC A
                              LEFT JOIN ( SELECT CODE
                                               , CODE_CNAME 
                                            FROM PXXT_CODE
                                           WHERE SUB_SYS = 'IAM'
                                             AND DATA_TYPE = '507'
                                             AND VALID_S_DATE <= SYSDATE
                                             AND VALID_E_DATE >= TRUNC(SYSDATE)
                                        ) PXX ON A.DECIDE_MARK = PXX.CODE
                                  WHERE APPLY_NO = :ApplyNo
                               ORDER BY A.ADD_TIME DESC
                               )
                         WHERE ROWNUM = 1 ",
                    new[]
                    {
                        new OracleParameter("applyNo", applyNo)
                    });

                return dict.Select(_entityHelper.Convert<ReviewResult>).FirstOrDefault();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetReviewResult failed Message:{ex.Message},Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 查詢審查流程紀錄檔 SQL900
        /// </summary>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        public async Task<IEnumerable<ApplyFlowCtrlDto>> GetExmProcLOG(string applyNo)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetExmProcLOG");
                
                _nLogger.Debug($"GetExmProcLOG - ApplyNo: {applyNo}, ReviewOrder: {ReviewFlowKeyEnums.JointReview.GetReviewFlowKey()}");
                
                var dict = await _oracleTraceHelper.ExecuteReaderAsync(@"
                            SELECT
                                M.APPLY_NO
                                , M.SEQ_NO
                                , M.STEP_NO
                                , M.FORM_TYPE
                                , M.APPLY_TYPE
                                , GIAM_TO_CDATE(M.APPLY_DATE) AS APPLY_DATE
                                , M.AGENT_BRANCH_CODE
                                , M.AGENT_USER_ID
                                , M.AGENT_OU_ID
                                , M.APPLY_DESC
                                , M.MULTI_USER_MARK
                                , NVL(M.JOINT_TRAIL_MARK,'N') AS JOINT_TRAIL_MARK
                                , M.FLOW_STATUS
                                , M.REVIEW_USER_ID
                                , M.REVIEW_OU_ID
                                , M.REVIEW_BRANCH_CODE
                                , M.APPRO_LEVEL
                                , GIAM_TO_CDATE(M.REVIEW_DATE) AS REVIEW_DATE 
                                , M.REVIEW_MARK
                                , M.REVIEW_DESC
                                , M.EXECURE_MARK
                                , M.NEXT_REVIEW_ID
                                , M.NEXT_APPRO_LEVEL
                                , M.NEXT_OU_ID
                                , M.NEXT_BRANCH_CODE
                                , M.PROXY_ID
                                , CASE WHEN M.APPRO_LEVEL = :revieworder THEN '' ELSE M.REVIEW_BRANCH_CODE END AS EXEC_BRANCH_CODE
                                , CASE WHEN M.APPRO_LEVEL = :revieworder THEN '' ELSE M.REVIEW_USER_ID END AS EXEC_USER_ID
                                , CASE WHEN M.APPRO_LEVEL = :revieworder THEN '' ELSE NVL(U.USER_NAME, M.REVIEW_USER_ID) END AS EXEC_USER_NAME
                                , CASE WHEN M.APPRO_LEVEL = :revieworder THEN '' ELSE M.REVIEW_OU_ID END AS EXEC_OU_ID
                                , CASE WHEN M.APPRO_LEVEL = :revieworder THEN '' ELSE NVL(O.OU_NAME, M.REVIEW_OU_ID) END AS EXEC_OU_NAME
                                , M.APPRO_LEVEL AS REVIEW_ORDER
                                , CASE WHEN M.APPRO_LEVEL = :revieworder THEN '' ELSE M.REVIEW_USER_ID END AS REVIEW_MGR_ID
                                , CASE WHEN M.APPRO_LEVEL = :revieworder THEN '' ELSE NVL(U.USER_NAME, M.REVIEW_USER_ID) END AS REVIEW_MGR_NAME
                                , NVL(O.OU_NAME, M.REVIEW_OU_ID) AS REVIRW_OU_NAME
                                , M.REVIEW_MARK AS DECIDE_MARK
                                , GIAM_TO_CDATE(M.REVIEW_DATE) || ' ' || TO_CHAR(M.REVIEW_DATE, 'HH24')|| ':' || TO_CHAR(M.REVIEW_DATE, 'MI')|| ':' || TO_CHAR(M.REVIEW_DATE, 'SS') AS ADD_TIME
                                , M.REVIEW_DESC AS REVIEW_COMMENT
                                , NVL(M.JOINT_TRAIL_MARK,'N') AS JOINT_REVIEW_MARK
                            FROM IAMCO_APPLY_FLOW_LOG M
                            LEFT JOIN IAMCO_USER U
                                ON M.REVIEW_BRANCH_CODE = U.BRANCH_CODE
                                AND M.REVIEW_USER_ID = U.USER_ID
                            LEFT JOIN IAMCO_UNIT O
                                ON M.REVIEW_BRANCH_CODE = O.BRANCH_CODE
                                AND M.REVIEW_OU_ID = O.OU_ID
                            WHERE M.APPLY_NO = :applyNo                                 
                            ORDER BY M.SEQ_NO ASC",
                           new[]
                           {
                               new OracleParameter("revieworder", ReviewFlowKeyEnums.JointReview.GetReviewFlowKey()),
                               new OracleParameter("applyNo", applyNo)
                           });
                
                _nLogger.Debug($"GetExmProcLOG - Retrieved {dict.Count()} records");
                
                if (dict.Any())
                {
                    var firstRecord = dict.First();
                   // _nLogger.Debug($"GetExmProcLOG - First record SEQ_NO value: {firstRecord.GetValueOrDefault("SEQ_NO")}, Type: {firstRecord.GetValueOrDefault("SEQ_NO")?.GetType()?.Name}");
                    _nLogger.Debug($"GetExmProcLOG - First record STEP_NO value: {firstRecord.GetValueOrDefault("STEP_NO")}, Type: {firstRecord.GetValueOrDefault("STEP_NO")?.GetType()?.Name}");
                }
                
                
                var result = dict.Select(_entityHelper.Convert<ApplyFlowCtrlDto>).ToList();
                
                _nLogger.Debug($"GetExmProcLOG - Converted {result.Count} entities");
                
                if (result.Any())
                {
                    var firstEntity = result.First();
                    _nLogger.Debug($"GetExmProcLOG - First entity SEQ_NO: {firstEntity.SeqNo}, STEP_NO: {firstEntity.StepNo}");
                }
                
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetExmProcLOG failed Message:{ex.Message},Inner:{ex.InnerException}");
                return Enumerable.Empty<ApplyFlowCtrlDto>();
            }
        }

        /// <summary>
        /// 查詢審查明細檔
        /// </summary>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        public async Task<CurrentReviewFlowEntity?> GetCurrentFlowInfo(string applyNo)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetCurrentFlowInfo");
                string sql = @"
                        SELECT REVIEW_ORDER
                             , REVIEW_MGR_ID
                             , APPLY_TYPE
                             , APPLY_DATE
                             , APPLY_DESC
                             , REVIEW_DATE
                             , REVIEW_ORG_LEVEL_ID
                             , NEXT_REVIEW_ORDER
                             , NEXT_REVIEW_MGR_ID
                             , JOINT_REVIEW_MARK
                          FROM IAMNO_REVIEW_FLOW_CTRL
                          WHERE FLOW_PROC_NO = :applyNo ";

                var dict = await _oracleTraceHelper.ExecuteReaderAsync(sql, new[] { new OracleParameter("applyNo", applyNo) });
                return dict.Select(_entityHelper.Convert<CurrentReviewFlowEntity>).FirstOrDefault();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetCurrentFlowInfo failed Message:{ex.Message},Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 取得節點名稱
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<ApplyPxxtCodeEntity?>> GetReviewOrderName()
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB -GetReviewOrderName");
                var dict = await _oracleTraceHelper.ExecuteReaderAsync(@"
                            SELECT CODE
                                 , CODE_CNAME
                              FROM ICMCO_CODE 
                             WHERE SUB_SYS = 'IAM'
                               AND DATA_TYPE = '990' 		 
                               AND VALID_S_DATE < SYSDATE
                               AND VALID_E_DATE >= TRUNC(SYSDATE)");

                return dict.Select(_entityHelper.Convert<ApplyPxxtCodeEntity>).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetReviewOrderName failed Message:{ex.Message},Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// Flow-SQL110 GetThisFlowUserInformation
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="isSelfQuery"></param>
        /// <returns></returns>
        // isSelfQuery = true ;  查詢該階段審核者(或填表人)的資料
        // isSelfQuery = fasle ; 查詢該階段審核者(或填表人)的主管資料
        public async Task<ApplyExmUserInfoEntity?> GetThisFlowUserInformation(string userId, bool isSelfQuery)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetThisFlowUserInformation");
                var sql = @"
                        SELECT u.USER_ID
                             , u.USER_NAME
                             , u.BRANCH_CODE 
                             , u.OU_ID
                             , unit.OU_NAME
                             , u.APPRO_LEVEL 
                             , u.MGR_ID                             
                             , mgr.USER_NAME AS MGR_NAME  
                             , mgr.APPRO_LEVEL AS MGR_APPROVE_LEVEL
                          FROM IAMCO_USER u
                          LEFT JOIN IAMCO_USER mgr
                            ON u.MGR_ID = mgr.USER_ID
                           AND u.BRANCH_CODE = mgr.BRANCH_CODE
                          LEFT JOIN IAMCO_UNIT unit
                            ON u.OU_ID = unit.OU_ID
                           AND u.BRANCH_CODE = unit.BRANCH_CODE
                         WHERE u.USER_ID = :userId 
                           AND ROWNUM = 1";

                var parameters = new[]
                {
                    new OracleParameter("userId", userId)
                };

                var dict = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters);
                return dict.Select(_entityHelper.Convert<ApplyExmUserInfoEntity>).FirstOrDefault();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetThisFlowUserInformation failed Message:{ex.Message},Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 查詢申請人清單資料檔 SQL110
        /// </summary>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        public async Task<IEnumerable<AppliedUsersEntity>> GetAppliedUsersByKey(string applyNo)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetApplyUsersByKey");
                var dict = await _oracleTraceHelper.ExecuteReaderAsync(
                    @"  SELECT M.BRANCH_CODE
                             , M.USER_ID
                             , NVL(U.USER_NAME,M.USER_ID) USER_NAME
                             , U.OU_ID
                             , NVL(O.OU_NAME,U.OU_ID) OU_NAME
                             , GIAM_TO_CDATE(U.Valid_S_Date) AS Valid_S_Date
                             , GIAM_TO_CDATE(U.Valid_E_Date) AS Valid_E_Date
                          FROM IAMNO_REVIEW_USER_LIST M
                             , IAMNO_USER U
                             , IAMNO_UNIT O
                         WHERE M.APPLY_NO     = :applyNo
                           AND M.BRANCH_CODE  = U.BRANCH_CODE(+)
                           AND M.USER_ID      = U.USER_ID(+)
                           AND U.BRANCH_CODE  = O.BRANCH_CODE(+)
                           AND U.OU_ID        = O.OU_ID(+)
                      ORDER BY USER_ID ",
                    new[]
                    {
                        new OracleParameter("applyNo", applyNo)
                    });

                var result = dict.Select(_entityHelper.Convert<AppliedUsersEntity>);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetThisFlowUserInformation failed Message:{ex.Message},Inner:{ex.InnerException}");
                return Enumerable.Empty<AppliedUsersEntity>();
            }
        }

        /// <summary>
        /// SQL320 SQL910 查詢權限申請明細資料
        /// </summary>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        public async Task<IEnumerable<AppliedRolesEntity>> GetAppliedRolesByKey(string applyNo)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetAppliedRolesByKey");
                var dict = await _oracleTraceHelper.ExecuteReaderAsync
                    (@"  SELECT A.RIGHT_ID 
                              , NVL(B.ROLE_NAME,A.RIGHT_ID) AS ROLE_NAME
                              , 'R' AS ROLE_FUN_TYPE
                              , A.MGR_OU_ID
                              , A.SYSTEM_CODE
                              , ( SELECT 'Y'
                                    FROM IAMNO_REL_ROLE_FUN X
                                    JOIN IAMNO_FUNCTION Y
                                      ON UPPER(X.FUN_ID) LIKE '%' || UPPER(Y.FUN_ID) || '%'
                                     AND Y.FUN_CATEGORY = '1'
                                     AND Y.SENSITIVE_FUN_FLAG = 'Y'
                                   WHERE X.ROLE_ID = A.RIGHT_ID
                                     AND ROWNUM = 1
                                ) AS SENSITIVE_ROLE_MARK
                          FROM IAMNO_REVIEW_ROLE_FUN A
                              , IAMNO_ROLE B
                          WHERE A.FORM_TYPE   = 'U'
                            AND A.APPLY_NO    = :applyNo
                            AND A.RIGHT_ID    = B.ROLE_ID(+) 
                            AND A.SYSTEM_CODE = B.SYSTEM_CODE(+)
                       ORDER BY A.RIGHT_ID ",
                   new[]
                   {
                      new OracleParameter("applyNo", applyNo),
                   });

                var result = dict.Select(_entityHelper.Convert<AppliedRolesEntity>);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetAppliedRolesByKey failed Message:{ex.Message},Inner:{ex.InnerException}");
                return Enumerable.Empty<AppliedRolesEntity>();
            }
        }

        /// <summary>
        /// SQL100 - 查詢審查明細檔
        /// </summary>
        /// <param name="applyNo">申請單號</param>
        /// <returns></returns>
        public async Task<ApplyApplicationDetailEntity?> GetApplicationDetailByKey(string applyNo)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetApplicationDetailByKey");
                var dict = await _oracleTraceHelper.ExecuteReaderAsync
                    (@"      SELECT CTR.APPLY_NO
                                  , CTR.FORM_TYPE
                                  , GIAM_TO_CDATE(CTR.APPLY_DATE) AS APPLY_DATE
                                  , CTR.JOINT_TRAIL_MARK AS JOINT_REVIEW_MARK
                                  , CTR.AGENT_BRANCH_CODE AS SUBMIT_BRANCH_CODE
                                  , CTR.AGENT_USER_ID AS SUBMIT_USER_ID
                                  , CTR.AGENT_OU_ID AS SUBMIT_OU_ID
                                  , CTR.AGENT_BRANCH_CODE AS APPLY_BRANCH_CODE
                                  , CTR.AGENT_USER_ID AS APPLY_USER_ID
                                  , CTR.AGENT_OU_ID AS APPLY_OU_ID
                                  , CTR.APPLY_TYPE
                                  , CTR.APPLY_DESC
                                  , CTR.REVIEW_BRANCH_CODE
                                  , CTR.NEXT_APPRO_LEVEL AS NEXT_REVIEW_ORDER
                                  , CTR.REVIEW_USER_ID AS REVIEW_MGR_ID
                                  , CTR.MULTI_USER_MARK
                                  , CTR.REVIEW_MARK
                                  , CTR.REVIEW_MARK AS DECIDE_MARK
                                  , GIAM_TO_CDATE(CTR.REVIEW_DATE) AS DECIDE_DATE
                                  , GIAM_TO_CDATE(U.VALID_S_DATE) AS SDATE
                                  , GIAM_TO_CDATE(U.VALID_E_DATE) AS EDATE
                                  , '' AS COPY_USER_ID
                                  , '' AS COPY_OU_ID
                                  , '' AS ID_ENABLE
                                  , '' AS RESET_PWD_MARK
                                  , U.USER_ID
                                  , U.USER_NAME
                                  , U.USER_KIND
                                  , U.MGR_ID AS MGR_USER_ID
                                  , '' AS USER_DESC
                                  , U.WLIST_MARK
                                  , U.PRINTER_GROUP
                                  , GIAM_TO_CDATE(U.WLIST_S_DATE) AS WLIST_S_DATE
                                  , GIAM_TO_CDATE(U.WLIST_E_DATE) AS WLIST_E_DATE
                                  , '' AS USER_ROLE_BRANCH_CODE
                                  , '' as CopyType
                               FROM IAMCO_APPLY_FLOW CTR
                                  , IAMCO_APPLY_USER U
                              WHERE CTR.APPLY_NO = :applyNo
                                AND CTR.APPLY_NO = U.APPLY_NO ",
                   new[]
                   {
                       new OracleParameter("applyNo", applyNo),
                   });

                return dict.Select(_entityHelper.Convert<ApplyApplicationDetailEntity>).FirstOrDefault();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetApplicationDetailByKey failed Message:{ex.Message},Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// SQL100 - 查詢審查明細檔By有可會審功能
        /// </summary>
        /// <param name="applyNo">申請單號</param>
        /// <returns></returns>
        public async Task<ApplyApplicationDetailEntity?> GetApplicationDetailByJoint(string applyNo)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetApplicationDetailByKey");
                var dict = await _oracleTraceHelper.ExecuteReaderAsync
                    (@"     SELECT CTR.FLOW_PROC_NO AS APPLY_NO
                                , CTR.FORM_TYPE
                                , GIAM_TO_CDATE(CTR.APPLY_DATE) AS APPLY_DATE
                                , CTR.JOINT_REVIEW_MARK
                                , CTR.SUBMIT_BRANCH_CODE
                                , CTR.SUBMIT_USER_ID
                                , CTR.SUBMIT_OU_ID
                                , CTR.APPLY_BRANCH_CODE
                                , CTR.APPLY_USER_ID
                                , CTR.APPLY_OU_ID
                                , CTR.APPLY_TYPE
                                , CTR.APPLY_DESC
                                , CTR.REVIEW_BRANCH_CODE
                                , CTR.NEXT_REVIEW_ORDER
                                , CTR.REVIEW_MGR_ID
                                , MST.MULTI_USER_MARK
                                , MST.DECIDE_MARK
                                , GIAM_TO_CDATE(MST.DECIDE_DATE) AS DECIDE_DATE
                                , MST.USER_ID
                                , U.USER_NAME
                                , MST.MGR_USER_ID
                                , MST.APPLY_DESC AS MST_DESC
                                , CTR.WLIST_MARK
                                , GIAM_TO_CDATE(CTR.WLIST_S_DATE) AS WLIST_S_DATE
                                , GIAM_TO_CDATE(CTR.WLIST_E_DATE) AS WLIST_E_DATE
                                , ROLE.RIGHT_TYPE
                                , ROLE.MGR_OU_ID
                                , ROLE.RIGHT_ID
                                , ROLE.RIGHT_NAME
                                , ROLE.RIGHT_KIND
                                , ROLE.RIGHT_DESC
                            FROM IAMNO_REVIEW_FLOW_CTRL CTR
                            INNER JOIN IAMNO_REVIEW_RGT_MST MST
                                ON CTR.FLOW_PROC_NO = MST.APPLY_NO
                            LEFT JOIN IAMNO_USER U
                                ON MST.USER_ID = U.USER_ID
                            INNER JOIN IAMNO_REVIEW_ROLE_FUN ROLE
                                ON CTR.FLOW_PROC_NO = ROLE.APPLY_NO
                                AND DATA_TYPE = 'R'
                            WHERE CTR.BUS_CODE = 'IAM'
                                AND CTR.FLOW_PROC_NO = :applyNo ",
                   new[]
                   {
                       new OracleParameter("applyNo", applyNo),
                   });

                return dict.Select(_entityHelper.Convert<ApplyApplicationDetailEntity>).FirstOrDefault();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetApplicationDetailByKey failed Message:{ex.Message},Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 會審人員
        /// </summary>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        public async Task<List<JonintApplyListDto>> GetJonintReviewList(string applyNo)
        {
            using var activity = OracleDBActivitySource.StartActivity("GetJonintReviewList");
            try
            {
                var sql = @"
                        SELECT 
                            A.REVIEW_MGR_ID AS ReviewMgrId
                            ,B.USER_NAME AS ReviewMgrName
                            ,A.REVIEW_BRANCH_CODE AS ReviewBranchCode
                            ,A.REVIEW_OU_ID AS ReviewOuId
                            ,GIAM_TO_CDATE(A.REVIEW_DATE) AS ReviewDate
                            ,A.DECIDE_MARK AS DecideMark
                            ,A.REVIEW_COMMENT AS ReviewComment
                        FROM IAMNO_JOINT_REVIEW_LIST A
                        LEFT JOIN IAMNO_USER B
                        ON A.REVIEW_MGR_ID = B.USER_ID 
                        WHERE APPLY_NO = :applyno
                    ";

                var parameters = new List<OracleParameter>
                {
                    new("applyno", applyNo)
                };

                var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "GetJonintReviewList");

                return dictList.Select(d => _entityHelper.Convert<JonintApplyListDto>(d)).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetJonintReviewList 讀取失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 刪除角色權限申請單
        /// </summary>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        public async Task<int> DeleteApplicationByKey(string applyNo)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-DeleteCustomRolePermissionByKey");
            using (ScopeContext.PushProperty("DeleteCustomRolePermissionByKey", "刪除(自訂)角色權限申請單"))
            {
                try
                {
                    var sqls = new[]
                    {
                        "DELETE FROM IAMNO_REVIEW_PROC_REC WHERE BUS_CODE = 'IAM' AND APPLY_NO = :applyNo",
                        "DELETE FROM IAMNO_REVIEW_FLOW_CTRL WHERE FLOW_PROC_NO = :applyNo",
                        "DELETE FROM IAMNO_REVIEW_USER_LIST WHERE APPLY_NO = :applyNo",
                        "DELETE FROM IAMNO_REVIEW_USER WHERE APPLY_NO = :applyNo",
                        "DELETE FROM IAMNO_REVIEW_ROLE_FUN WHERE APPLY_NO = :applyNo",
                        "DELETE FROM IAMNO_REVIEW_RGT_MST WHERE APPLY_NO = :applyNo",
                    };

                    int totalRows = 0;

                    await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        foreach (var sql in sqls)
                        {
                            totalRows += await conn.ExecuteAsync(sql, new { applyNo }, tran);
                        }
                    });

                    return totalRows;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, "DeleteCustomRolePermissionByKey 刪除失敗, ApplyNo: {ApplyNo}", applyNo);
                    throw;
                }
            }
        }

        /// <summary>
        /// 查詢會審審查主管資料 FLOW-SQL100
        /// </summary>
        /// <param name="ouIdList"></param>
        /// <returns></returns>
        public async Task<IEnumerable<ApplyExmUserInfoEntity>> GetJointReviewManagerData(List<string> ouIdList)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetJointReviewManagerData");
            using (ScopeContext.PushProperty("GetJointReviewManagerData", "查詢會審審查主管資料"))
            {
                try
                {
                    if (!ouIdList.Any())
                    {
                        _nLogger.Warn("會審清單為空");
                        return Enumerable.Empty<ApplyExmUserInfoEntity>();
                    }

                    _nLogger.Info("開始批次查詢: 組織數={Count}", ouIdList.Count);

                    // 並行查詢所有組織
                    var tasks = ouIdList.Select(async ouId =>
                    {
                        try
                        {
                            return await GetManagerWithBranchCode(ouId);
                        }
                        catch (Exception ex)
                        {
                            _nLogger.Error(ex, "查詢會審清單 {OuId} 失敗", ouId);
                            return null;
                        }
                    });

                    var results = await Task.WhenAll(tasks);

                    // 過濾掉失敗的結果
                    var successResults = results.Where(r => r != null).ToList();

                    _nLogger.Info("批次查詢完成: 成功={Success}/{Total}",
                        successResults.Count, ouIdList.Count);

                    return successResults;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, "GetJointReviewManagerData 讀取失敗");
                    throw;
                }
            }
        }

        /// <summary>
        /// 查詢主管及其分區代碼
        /// </summary>
        private async Task<ApplyExmUserInfoEntity> GetManagerWithBranchCode(string ouId)
        {
            try
            {
                // 步驟 1: 查詢主管
                var manager = await GetTopManagerByOuId(ouId);

                if (manager == null)
                {
                    _nLogger.Warn("未找到主管: OuId={OuId}", ouId);
                    return null;
                }

                // 步驟 2: 查詢分區代碼
                var branchCode = await GetBranchCodeByUser(manager.USER_ID, manager.OU_ID);

                if (string.IsNullOrWhiteSpace(branchCode))
                {
                    _nLogger.Warn("未找到分區代碼: UserId={UserId}, OuId={OuId}",
                        manager.USER_ID, manager.OU_ID);
                }

                _nLogger.Info("查詢完成: OuId={OuId}, Manager={Manager}, BranchCode={BranchCode}",
                    ouId, manager.USER_NAME, branchCode);

                return new ApplyExmUserInfoEntity
                {
                    USER_ID = manager.USER_ID,
                    USER_NAME = manager.USER_NAME,
                    //ORG_NAME = manager.HR_OU_NAME,
                    APPRO_LEVEL = manager.APPRO_LEVEL,
                    OU_ID = manager.OU_ID,
                    //HR_OU_NAME = manager.HR_OU_NAME,
                    MGR_ID = manager.MGR_ID,
                    MGR_NAME = manager.MGR_NAME,
                    BRANCH_CODE = branchCode
                };
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "查詢主管與分區代碼失敗: OuId={OuId}", ouId);
                throw;
            }
        }

        /// <summary>
        /// 查詢指定組織的最高層級主管
        /// </summary>
        private async Task<ApplyExmUserInfoEntity> GetTopManagerByOuId(string ouId)
        {
            var sqlBuilder = new StringBuilder();
            sqlBuilder.AppendLine("SELECT *");
            sqlBuilder.AppendLine("FROM (");
            sqlBuilder.AppendLine("    SELECT t.*");
            sqlBuilder.AppendLine("    FROM IAMNO_BPM_USER_ORG t");
            sqlBuilder.AppendLine("    START WITH USER_ID = (");
            sqlBuilder.AppendLine("        SELECT USER_ID");
            sqlBuilder.AppendLine("        FROM (");
            sqlBuilder.AppendLine("            SELECT USER_ID");
            sqlBuilder.AppendLine("            FROM IAMNO_BPM_USER_ORG");
            sqlBuilder.AppendLine("            WHERE HR_OU_ID = :ouId");
            sqlBuilder.AppendLine("            ORDER BY ORG_LEVEL_ID DESC");
            sqlBuilder.AppendLine("        )");
            sqlBuilder.AppendLine("        WHERE ROWNUM = 1");
            sqlBuilder.AppendLine("    )");
            sqlBuilder.AppendLine("    CONNECT BY NOCYCLE PRIOR MGR_ID = USER_ID");
            sqlBuilder.AppendLine(")");
            sqlBuilder.AppendLine("WHERE ORG_LEVEL_ID <= 51");
            sqlBuilder.AppendLine("  AND ROWNUM = 1");

            _nLogger.Debug("查詢主管: OuId={OuId}", ouId);

            var dict = await _oracleTraceHelper.ExecuteReaderAsync(
                sqlBuilder.ToString(),
                new[] { new OracleParameter("ouId", ouId) },
                _nLogger,
                "GetTopManagerByOuId");

            return dict.Select(_entityHelper.Convert<ApplyExmUserInfoEntity>).FirstOrDefault();
        }

        /// <summary>
        /// 查詢使用者的分區代碼
        /// </summary>
        private async Task<string> GetBranchCodeByUser(string userId, string ouId)
        {
            var sqlBuilder = new StringBuilder();
            sqlBuilder.AppendLine("SELECT BRANCH_CODE");
            sqlBuilder.AppendLine("FROM IAMNO_USER");
            sqlBuilder.AppendLine("WHERE USER_ID = :userId");
            sqlBuilder.AppendLine("  AND OU_ID = :ouId");

            _nLogger.Debug("查詢分區代碼: UserId={UserId}, OuId={OuId}", userId, ouId);

            var dict = await _oracleTraceHelper.ExecuteReaderAsync(
                sqlBuilder.ToString(),
                new[]
                {
            new OracleParameter("userId", userId),
            new OracleParameter("ouId", ouId)
                },
                _nLogger,
                "GetBranchCodeByUser");

            return dict.FirstOrDefault()?["BRANCH_CODE"]?.ToString();
        }

        /// <summary>
        /// 查詢會審審查主管分區別 FLOW-SQL100
        /// </summary>
        /// <param name="userList"></param>
        /// <returns></returns>
        public async Task<IEnumerable<ApplyExmUserInfoEntity>> GetJointReviewManagerBranchCode(List<ApplyExmUserInfoEntity> userList)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetJointReviewManagerBranchCode");
            using (ScopeContext.PushProperty("GetJointReviewManagerBranchCode", "查詢會審主管分區別"))
            {
                try
                {
                    // 組合 (USER_ID, HR_OU_ID) 條件
                    var paramList = new List<string>();
                    var parameters = new List<OracleParameter>();
                    for (int i = 0; i < userList.Count; i++)
                    {
                        var user = userList[i];
                        var userIdParam = $"userId{i}";
                        var ouIdParam = $"ouId{i}";
                        paramList.Add($"(USER_ID = :{userIdParam} AND OU_ID = :{ouIdParam})");
                        parameters.Add(new OracleParameter(userIdParam, user.USER_ID));
                        parameters.Add(new OracleParameter(ouIdParam, user.OU_ID));
                    }
                    var whereClause = string.Join(" OR ", paramList);

                    var sql = $@"
                            SELECT BRANCH_CODE
                              FROM IAMNO_USER
                             WHERE {whereClause}";

                    var dict = await _oracleTraceHelper.ExecuteReaderAsync(
                        sql,
                        parameters.ToArray(),
                        _nLogger,
                        "GetJointReviewManagerBranchCode");

                    var branchCodeMap = dict
                        .Where(d => d.ContainsKey("USER_ID") && d.ContainsKey("OU_ID"))
                        .ToDictionary(
                        d => (d["USER_ID"]?.ToString(), d["OU_ID"]?.ToString()),
                        d => d.ContainsKey("BRANCH_CODE") ? d["BRANCH_CODE"]?.ToString() : null
                        );

                    // 將 LoginBranchCode 設回 userList
                    foreach (var user in userList)
                    {
                        if (branchCodeMap.TryGetValue((user.USER_ID, user.OU_ID), out var branchCode))
                        {
                            // 需先在 FlowUserInfoEntity 加上 BRANCH_CODE 屬性
                            user.GetType().GetProperty("BRANCH_CODE")?.SetValue(user, branchCode);
                        }
                    }

                    return userList;
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"GetJointReviewManagerBranchCode 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// SQL100 讀取審查申請單資料
        /// </summary>
        /// <param name="flowprocno"></param>
        /// <returns></returns>
        public async Task<ApplyApplicationDataForEmailDto?> GetReviewApplicationDataForEmail(string flowprocno)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetCurrentReviewOrderFlow");

                var dict = await _oracleTraceHelper.ExecuteReaderAsync(
                     @"                        
                        SELECT A.FORM_TYPE AS FormType,
                               A.APPLY_BRANCH_CODE AS ApplyBranchCode,
                               A.SUBMIT_BRANCH_CODE AS SubmitBranchCode,
                               A.SUBMIT_OU_ID AS SubmitOuId,
                               A.SUBMIT_USER_ID AS SubmitUserId,
                               GIAM_TO_CDATE(A.APPLY_DATE) AS ApplyDate,
                               A.APPLY_DESC AS ApplyDesc,
                               GIAM_TO_CDATE(A.CREATE_DATE) AS CreateDate,
                               B.USER_NAME AS SubmitUserName,
                               B.USER_EMAIL AS Email
                        FROM IAMNO_REVIEW_FLOW_CTRL A
                        LEFT JOIN IAMNO_USER B
                          ON A.SUBMIT_USER_ID = B.USER_ID
                        WHERE a.FLOW_PROC_NO = :flowprocno
                          AND ROWNUM = 1
                        ",
                    new[]
                    {
                        new OracleParameter("flowprocno", flowprocno)
                    });

                return dict.Select(_entityHelper.Convert<ApplyApplicationDataForEmailDto>).FirstOrDefault();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetCurrentReviewOrderFlow failed Message:{ex.Message},Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// SQL110 讀取層級別人員資料
        /// </summary>
        /// <param name="flowprocno"></param>
        /// <returns></returns>
        public async Task<List<ApplyLevelUserDto>?> GetExmLevelUserList(string reviewrole, string reviewlevel, string submitbranchcode, string applybranchcode, string submitouid)
        {
            try
            {
                using var activity = OracleDBActivitySource.StartActivity("OracleDB-GetCurrentReviewOrderFlow");

                var dict = await _oracleTraceHelper.ExecuteReaderAsync(
                     @"                        
                        SELECT DISTINCT 
                            A.USER_ID AS UserId
                            ,B.USER_NAME AS UserName
                            ,B.USER_EMAIL AS Email
                        FROM IAMNO_REL_USER_ROLE A
                        INNER JOIN IAMNO_USER B
                        ON A.BRANCH_CODE = B.BRANCH_CODE
                            AND A.USER_ID = B.USER_ID
                        WHERE A.BRANCH_CODE = DECODE(:reviewlevel, 'A1', :submitbranchcode, :applybranchcode)
                            AND A.ROLE_ID = :reviewrole
                            AND B.OU_ID = DECODE(:reviewlevel, 'A1', :submitouid, B.OU_ID)
                        ORDER BY A.USER_ID
                        ",
                    new[]
                    {
                        new OracleParameter("reviewrole", reviewrole),
                        new OracleParameter("reviewlevel", reviewlevel),
                        new OracleParameter("submitbranchcode", submitbranchcode),
                        new OracleParameter("applybranchcode", applybranchcode),
                        new OracleParameter("submitouid", submitouid)
                    });

                return dict.Select(_entityHelper.Convert<ApplyLevelUserDto>).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"GetCurrentReviewOrderFlow failed Message:{ex.Message},Inner:{ex.InnerException}");
                throw;
            }
        }
    }
}