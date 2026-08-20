using Dapper;
using Med3Core.IAMNC.Business.EF.Helper;
using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.ApplyFlowDtos;
using Med3Core.IAMNC.Business.Queries.IAMNC2060;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using Oracle.ManagedDataAccess.Client;
using System.Diagnostics;
using System.Text;

namespace Med3Core.IAMNC.Repository
{
    public class IAMNC2060N01Repository : IIAMNC2060N01Repository
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<IAMNC2050N01Repository> _logger;
        private readonly IOracleTracingHelper _oracleTraceHelper;
        private readonly IDictionaryToEntityHelper _entityHelper;
        private readonly ActivitySource OracleDBActivitySource = new ActivitySource("OrcaleDbService");
        private readonly IIAMNCApplyFlowRepository _IAMNCFlowLibRepository;
        private readonly IDateExtentions _dateExtentions;

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="IAMNCFlowLibRepository">IAMNC流程庫資料存取介面</param>
        /// <param name="logger">日誌記錄器介面</param>
        /// <param name="oracleTraceHelper">Oracle追蹤輔助介面</param>
        /// <param name="entityHelper">字典轉實體輔助介面</param>
        public IAMNC2060N01Repository(IIAMNCApplyFlowRepository IAMNCFlowLibRepository, ILogger<IAMNC2050N01Repository> logger, IOracleTracingHelper oracleTraceHelper, IDictionaryToEntityHelper entityHelper, IDateExtentions dateExtentions)
        {
            _IAMNCFlowLibRepository = IAMNCFlowLibRepository;
            _logger = logger;
            _oracleTraceHelper = oracleTraceHelper;
            _entityHelper = entityHelper;
            _dateExtentions = dateExtentions;
        }

        /// <summary>
        /// 讀取申請資料(SQL200)
        /// </summary>
        /// <param name="branchCode"></param>
        /// <param name="applNoLike"></param>
        /// <param name="applSDate"></param>
        /// <param name="applEDate"></param>
        /// <param name="includeDecided"></param>
        /// <param name="loginUserId"></param>
        /// <returns></returns>
        public async Task<List<UserAccountRecoveryApplicationnEntity>> GetUserAccountRecoveryApplication(UserAccountRecoveryApplicationQuery data)
        {
            using var activity = OracleDBActivitySource.StartActivity("GetUserAccountRecoveryApplication");
            try
            {
                var sql = @"
                        SELECT
                            M.FLOW_PROC_NO AS ApplyNo,
                            M.FORM_TYPE AS FormType,
                            M.APPLY_TYPE AS ApplyType,
                            U.USER_ID AS ApplyUserId,
                            U.USER_NAME AS ApplyUserName,
                            M.APPLY_BRANCH_CODE AS ApplyBranchCode,
                            U.OU_ID AS ApplyOuId,
                            M.APPLY_DESC AS ApplyDesc,
                            M.SUBMIT_USER_ID AS SubmitUserId,
                            M.SUBMIT_BRANCH_CODE AS SubmitBranchCode,
                            M.SUBMIT_OU_ID AS SubmitOuId,
                            M.SUBMIT_ORG_LEVEL_ID AS SubmitOrgLevelId,
                            M.NEXT_REVIEW_ORDER AS ReviewStatus,
                            GIAM_TO_CDATE(M.APPLY_DATE) AS ApplyDate,
                            GIAM_TO_CDATE(U.DECIDE_DATE) AS DecideDate,
                            U.DECIDE_MARK AS DecideMark,
                            U.COPY_OU_ID AS CopyOuId,
                            U.COPY_USER_ID AS CopyUsrId,
                            U.ID_ENABLE AS IdEnable
                        FROM IAMNO_REVIEW_FLOW_CTRL M, IAMNO_REVIEW_USER U
                        WHERE M.FLOW_PROC_NO = U.APPLY_NO
                            AND M.FORM_TYPE = 'R'
                            AND M.BUS_CODE = 'IAM'
                            AND M.APPLY_BRANCH_CODE = :branchcode
                            AND M.SUBMIT_USER_ID = :loginuserid
                    ";

                var parameters = new List<OracleParameter>
                {
                    new("branchcode", data.BranchCode),
                    new("loginuserid", data.loginUserId)
                };

                if (!string.IsNullOrWhiteSpace(data.ApplySDate))
                {
                    sql += "  AND M.APPLY_DATE >= :sdate";
                    parameters.Add(new OracleParameter("sdate", _dateExtentions.ConverToGregorianYear(data.ApplySDate)));
                }

                if (!string.IsNullOrWhiteSpace(data.ApplyEDate))
                {
                    sql += "  AND M.APPLY_DATE <= :edate";
                    parameters.Add(new OracleParameter("edate", _dateExtentions.ConverToGregorianYear(data.ApplyEDate)));
                }

                if (!string.IsNullOrWhiteSpace(data.ApplyNo))
                {
                    sql += "  AND M.FLOW_PROC_NO LIKE :applyno";
                    parameters.Add(new OracleParameter("applyno", data.ApplyNo + "%"));
                }

                if (!data.IncludeDecided)
                {
                    sql += "  AND U.DECIDE_DATE IS NULL";
                }

                sql += @"   ORDER BY M.APPLY_DATE, M.FLOW_PROC_NO";

                var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "GetUserAccountRecoveryApplication");

                return dictList.Select(dict => _entityHelper.Convert<UserAccountRecoveryApplicationnEntity>(dict)).ToList();
            }
            catch (Exception ex)
            {

                activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                _logger.LogError(ex, $"GetUserAccountRecoveryApplication 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="applyNo"></param>
        /// <param name="request"></param>
        /// <param name="applyFlowCtrl"></param>
        /// <returns></returns>
        public async Task<bool> InseApplyAcctResetChangeApplication(string applyNo, ApplyAcctResetApplyInsertDto request, ApplyFlowCtrlDto applyFlowCtrl)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InserCopyPermissions");
            using (ScopeContext.PushProperty("InserCopyPermissions", "新增複製他人權限申請單"))
            {
                try
                {
                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        //寫入ApplyAcctResetLog
                        await InsertApplyAcctResetLog(conn, tran, applyNo, request);

                        //寫入ApplyAcctReset
                        await InsertApplyAcctReset(conn, tran, applyNo, request);

                        /*寫入權限管理審查結果檔*/
                        await _IAMNCFlowLibRepository.InsertReviewFlowRecord(conn, tran, applyFlowCtrl);
                        /*新增權限管理審查流程管控檔*/
                        await _IAMNCFlowLibRepository.InsertReviewFlowCrtl(conn, tran, applyFlowCtrl);
                    });
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"InserCopyPermissions 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        private async Task InsertApplyAcctResetLog(OracleConnection connection, OracleTransaction transaction, string applyNo, ApplyAcctResetApplyInsertDto request)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertExamUser");

            try
            {
                string sql = @"
                    INSERT INTO IAMCO_APPLY_ACCT_RESET_LOG
                           ( APPLY_NO
                           , AP_ID
                           , USER_ID
                           , UN_LOCK                                         
                           , EXT_ACCOUT
                           , VALID_S_DATE
                           , VALID_E_DATE
                           , EXT_LOGIN
                           , LOGIN_S_DATE
                           , LOGIN_E_DATE
                           , CREATE_USER
                           , CREATE_DATE
                           , TXT_USER
                           , TXT_DATE
                           , TXT_MARK
                           , LOG_USER
                           , LOG_DATE)
                    VALUES ( :ApplyNo
                           , :ApId
                           , :UserId
                           , :UnLock                        
                           , :ExtAccount                                          
                           , TO_DATE(:ValidSDate, 'YYYYMMDD')
                           , TO_DATE(:ValidEDate, 'YYYYMMDD')
                           , :ExtLogin
                           ,  CASE WHEN :ExtLogin IS NULL THEN NULL ELSE TO_DATE(:LoginSDate, 'YYYYMMDD') END
                           ,  CASE WHEN :ExtLogin IS NULL THEN NULL ELSE TO_DATE(:LoginEDate, 'YYYYMMDD') END
                           , :TxtUserId
                           , SYSDATE                                                                             
                           , :TxtUserId
                           , SYSDATE
                           , :TxtMark
                           , :TxtUserId
                           , SYSDATE )";

                var parameters = new
                {
                    ApplyNo = applyNo,
                    ApId = request.ApplyAcctReset.ApId,
                    UserId = string.Join(';',request.ApplyAcctReset.UserId),
                    UnLock = request.ApplyAcctReset.UnLock,
                    ExtAccount = request.ApplyAcctReset.ExtAccount,
                    //所有日期使用ConvertROCToGregorianString 才不會報錯
                    ValidSDate = !string.IsNullOrWhiteSpace(request.ApplyAcctReset.ValidSDate)
                               ? _dateExtentions.ConvertROCToGregorianString(request.ApplyAcctReset.ValidSDate)
                               : (object?)DBNull.Value,
                    ValidEDate = !string.IsNullOrWhiteSpace(request.ApplyAcctReset.ValidEDate)
                        ? _dateExtentions.ConvertROCToGregorianString(request.ApplyAcctReset.ValidEDate)
                        : (object?)DBNull.Value,
                    ExtLogin = request.ApplyAcctReset.ExtLogin,
                    LoginSDate = request.ApplyAcctReset.ExtLogin == "Y" && !string.IsNullOrWhiteSpace(request.ApplyAcctReset.LoginSDate)
                        ? _dateExtentions.ConvertROCToGregorianString(request.ApplyAcctReset.LoginSDate)
                        : (object?)DBNull.Value,
                    LoginEDate = request.ApplyAcctReset.ExtLogin == "Y" && !string.IsNullOrWhiteSpace(request.ApplyAcctReset.LoginEDate)
                        ? _dateExtentions.ConvertROCToGregorianString(request.ApplyAcctReset.LoginEDate)
                        : (object?)DBNull.Value,
                    TxtUserId = request.CreateUser,
                    TxtMark = "U"
                };


                await connection.ExecuteAsync(sql, parameters, transaction);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB InsertReviewUser 寫入失敗");
                throw;
            }
        }

        private async Task InsertApplyAcctReset(OracleConnection connection, OracleTransaction transaction, string applyNo, ApplyAcctResetApplyInsertDto request)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertExamUser");

            try
            {
                string sql = @"
                    INSERT INTO IAMCO_APPLY_ACCT_RESET
                           ( APPLY_NO
                           , AP_ID
                           , USER_ID
                           , UN_LOCK                                         
                           , EXT_ACCOUT
                           , VALID_S_DATE
                           , VALID_E_DATE
                           , EXT_LOGIN
                           , LOGIN_S_DATE
                           , LOGIN_E_DATE
                           , CREATE_USER
                           , CREATE_DATE
                           , TXT_USER
                           , TXT_DATE)
                    VALUES ( :ApplyNo
                           , :ApId
                           , :UserId
                           , :UnLock                        
                           , :ExtAccount                                          
                           , TO_DATE(:ValidSDate, 'YYYYMMDD')
                           , TO_DATE(:ValidEDate, 'YYYYMMDD')
                           , :ExtLogin
                           ,  CASE WHEN :ExtLogin IS NULL THEN NULL ELSE TO_DATE(:LoginSDate, 'YYYYMMDD') END
                           ,  CASE WHEN :ExtLogin IS NULL THEN NULL ELSE TO_DATE(:LoginEDate, 'YYYYMMDD') END
                           , :TxtUserId
                           , SYSDATE                                                                             
                           , :TxtUserId
                           , SYSDATE)";

                var parameters = new
                {
                    ApplyNo = applyNo,
                    ApId = request.ApplyAcctReset.ApId,
                    UserId = string.Join(';', request.ApplyAcctReset.UserId),
                    UnLock = request.ApplyAcctReset.UnLock,
                    ExtAccount = request.ApplyAcctReset.ExtAccount,
                    //所有日期使用ConvertROCToGregorianString 才不會報錯
                    ValidSDate = !string.IsNullOrWhiteSpace(request.ApplyAcctReset.ValidSDate)
                               ? _dateExtentions.ConvertROCToGregorianString(request.ApplyAcctReset.ValidSDate)
                               : (object?)DBNull.Value,
                    ValidEDate = !string.IsNullOrWhiteSpace(request.ApplyAcctReset.ValidEDate)
                        ? _dateExtentions.ConvertROCToGregorianString(request.ApplyAcctReset.ValidEDate)
                        : (object?)DBNull.Value,
                    ExtLogin = request.ApplyAcctReset.ExtLogin,
                    LoginSDate = request.ApplyAcctReset.ExtLogin == "Y" && !string.IsNullOrWhiteSpace(request.ApplyAcctReset.LoginSDate)
                        ? _dateExtentions.ConvertROCToGregorianString(request.ApplyAcctReset.LoginSDate)
                        : (object?)DBNull.Value,
                    LoginEDate = request.ApplyAcctReset.ExtLogin == "Y" && !string.IsNullOrWhiteSpace(request.ApplyAcctReset.LoginEDate)
                        ? _dateExtentions.ConvertROCToGregorianString(request.ApplyAcctReset.LoginEDate)
                        : (object?)DBNull.Value,
                    TxtUserId = request.CreateUser
                };


                await connection.ExecuteAsync(sql, parameters, transaction);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB InsertReviewUser 寫入失敗");
                throw;
            }
        }

        /// <summary>
        /// 確認申請單使用者是否存在
        /// </summary>
        /// <param name="userId">登入者代碼</param>
        /// <returns>使用者名稱（若不存在則回傳null）</returns>
        /// <remarks>
        /// 從IAMNO_USER表查詢使用者資料，用於驗證使用者是否存在
        /// </remarks>
        public async Task<string?> CheckApplyUserIdExist(string userId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-CheckApplyUserIdExist");
            using (ScopeContext.PushProperty("CheckApplyUserIdExist", "確認使用者是否存在"))
            {
                try
                {
                    var parameters = new List<OracleParameter>
                    {
                        new OracleParameter("userId", "%"+userId+"%"),
                    };

                    var sql = new StringBuilder();
                    sql.AppendLine("SELECT COUNT(*)");
                    sql.AppendLine("  FROM IAMCO_APPLY_ACCT_RESET a");
                    sql.AppendLine(" WHERE a.USER_ID like (:userId)");
                    sql.AppendLine("   AND EXISTS (");
                    sql.AppendLine("       SELECT 1");
                    sql.AppendLine("         FROM IAMCO_APPLY_FLOW F");
                    sql.AppendLine("        WHERE F.APPLY_NO = a.APPLY_NO");
                    sql.AppendLine("          AND F.FLOW_STATUS != '9'");
                    sql.AppendLine("   )");
                    sql.AppendLine("   AND ROWNUM = 1");


                    var result = await _oracleTraceHelper.ExecuteScalarAsync(sql.ToString(), parameters);
                    return result.ToString();
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _nLogger.Error(ex, $"CheckApplyUserIdExist 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }
    }
}
