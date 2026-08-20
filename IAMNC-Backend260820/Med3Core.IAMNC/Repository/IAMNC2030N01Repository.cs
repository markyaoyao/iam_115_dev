using Dapper;
using Med3Core.IAMNC.Business.EF.Helper;
using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Business.Queries.IAMNC2030;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Domain.Entity.IAMNC2030;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Log.Common.Logging;
using Med3Core.Oth.Common.Interfaces;
using Med3Core.Oth.Common.OracleTracing.Tracing;
using NLog;
using Oracle.ManagedDataAccess.Client;
using System.Diagnostics;
using System.Globalization;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Med3Core.IAMNC.Repository
{
    public class IAMNC2030N01Repository : IIAMNC2030N01Repository
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<IAMNC2030N01Repository> _logger;
        private readonly IOracleTracingHelper _oracleTraceHelper;
        private readonly IDictionaryToEntityHelper _entityHelper;
        private readonly ActivitySource OracleDBActivitySource = new ActivitySource("OrcaleDbService");
        private readonly IIAMNCFlowLibRepository _IAMNCFlowLibRepository;
        private readonly IDateExtentions _dateExtentions;

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="IAMNCFlowLibRepository">IAMNC流程庫資料存取介面</param>
        /// <param name="logger">日誌記錄器介面</param>
        /// <param name="oracleTraceHelper">Oracle追蹤輔助介面</param>
        /// <param name="entityHelper">字典轉實體輔助介面</param>
        public IAMNC2030N01Repository(IIAMNCFlowLibRepository IAMNCFlowLibRepository, ILogger<IAMNC2030N01Repository> logger, IOracleTracingHelper oracleTraceHelper, IDictionaryToEntityHelper entityHelper, IDateExtentions dateExtentions)
        {
            _IAMNCFlowLibRepository = IAMNCFlowLibRepository;
            _logger = logger;
            _oracleTraceHelper = oracleTraceHelper;
            _entityHelper = entityHelper;
            _dateExtentions = dateExtentions;
        }

        /// <summary>
        /// 取使用者資料檔讀(SQL001)
        /// (檢查申請之使用者帳號是否存在使用者檔案，若查詢到資料則顯示"申請之使用者帳號已存在使用者檔案中"錯誤訊息。)
        /// </summary>
        /// <param name="branchcode"></param>
        /// <param name="userid"></param>
        /// <returns></returns>
        public async Task<List<UserAccounInfoEntity>> GetUserAccounInfo(string branchcode, string userid)
        {
            using var activity = OracleDBActivitySource.StartActivity("GetUserAccounInfo ");
            try
            {
                var sql = @"
                        Select 
                            USR_ID as UserId
                            ,USR_NAME as UserName
                            ,OU_ID as OuId
                            ,USR_KIND as UsrKind
                            ,MGR_USR_ID as MgrUsrId
                            ,SDATE as SDate
                            ,EDATE as EDate
                            ,USR_DESC as UserDesc
                            ,WLIST_MARK as WlistMark
                            ,WLIST_S_DATE as WlistSDate
                            ,WLIST_E_DATE as WlistEDate
                        From IAMNO_USER
                        WHERE BRANCH_CODE = :branchcode
                            AND USR_ID = :usrid";

                var parameters = new List<OracleParameter>
                {
                    new("branchcode", branchcode),
                    new("usrid", userid)
                };

                var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "GetUserAccounInfo ");

                return dictList.Select(d => _entityHelper.Convert<UserAccounInfoEntity>(d)).ToList();
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                _logger.LogError(ex, $"GetUserAccounInfo  讀取失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 讀取申請資料(SQL200)
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public async Task<List<UserAccountChangeApplicationEntity>> GetUserAccountChangeApplication(UserAccountChangeApplicationQuery data)
        {
            using var activity = OracleDBActivitySource.StartActivity("GetUserAccountChangeApplication ");
            try
            {
                var sql = @"
                        SELECT 
                            M.FLOW_PROC_NO AS ApplyNo
                            ,M.FORM_TYPE AS FormType
                            ,M.APPLY_TYPE AS ApplyType
                            ,U.USER_ID AS ApplyUserId
                            ,U.USER_NAME AS ApplyUserName
                            ,M.APPLY_BRANCH_CODE AS ApplyBranchCode
                            ,U.OU_ID AS ApplyOuId
                            ,M.APPLY_DESC AS ApplyDesc
                            ,M.SUBMIT_USER_ID AS SubmitterId
                            ,M.SUBMIT_BRANCH_CODE AS SubmitterBranchCode
                            ,M.SUBMIT_OU_ID AS SubmitterOuId
                            ,M.SUBMIT_ORG_LEVEL_ID AS SubmitterOrgLevelId
                            ,M.NEXT_REVIEW_ORDER as FlowStatus
                            ,GIAM_TO_CDATE(M.APPLY_DATE) AS ApplyDate
                            ,GIAM_TO_CDATE(U.decide_date) AS DecideDate
                            ,U.decide_mark AS DecideMark
                            ,GIAM_TO_CDATE(U.SDATE) AS SDate
                            ,GIAM_TO_CDATE(U.EDATE) AS EDate
                            ,M.MULTI_USER_MARK AS MultiUserMark
                            ,U.USER_KIND AS UserKind
                            ,U.MGR_USER_ID AS MgrUserId
                            ,MSG.USER_NAME AS MgrUserName
                            ,U.USER_DESC AS UserDesc
                            ,U.reset_pwd_mark AS ResetPwdMark
                            ,U.WLIST_MARK AS WListMark
                            ,GIAM_TO_CDATE(U.WLIST_S_DATE) AS WListSDate
                            ,GIAM_TO_CDATE(U.WLIST_E_DATE) AS WListEDate
                            ,U.PRINTER_GROUP AS PrinterGroup
                        FROM IAMNO_REVIEW_FLOW_CTRL M ,IAMNO_REVIEW_USER U
                        LEFT JOIN IAMNO_USER MSG
                            ON MSG.USER_ID = U.MGR_USER_ID
                        WHERE M.form_type = 'A'
                          AND M.BUS_CODE = 'IAM'
                          AND M.FLOW_PROC_NO = u.APPLY_NO
                          AND M.APPLY_BRANCH_CODE   = :branch_code
                          AND M.SUBMIT_USER_ID  = :login_user_id
                                ";

                var parameters = new List<OracleParameter>
                {
                    new("branch_code",    data.BranchCode),
                    new("login_user_id",  data.LoginUserId)
                };

                // 申請日期起
                if (!string.IsNullOrWhiteSpace(data.ApplStartDate))
                {
                    sql += "  AND M.APPLY_DATE >= :appl_sdate";
                    parameters.Add(new OracleParameter("appl_sdate", _dateExtentions.ConverToGregorianYear(data.ApplStartDate)));
                }

                // 申請日期迄
                if (!string.IsNullOrWhiteSpace(data.ApplEndDate))
                {
                    sql += "  AND M.APPLY_DATE <= :appl_edate";
                    parameters.Add(new OracleParameter("appl_edate", _dateExtentions.ConverToGregorianYear(data.ApplEndDate)));
                }

                // 申請單號（前綴模糊）
                if (!string.IsNullOrWhiteSpace(data.ApplNo))
                {
                    sql += "  AND M.FLOW_PROC_NO LIKE :appl_no";
                    parameters.Add(new OracleParameter("appl_no", data.ApplNo + "%"));
                }

                // 不包含已核定資料（對應原本 Not chkdecide）
                if (!(data.IncludeDecided ?? false))
                {
                    sql += "  AND U.decide_date IS NULL";
                }

                sql += @" ORDER BY M.APPLY_DATE, M.FLOW_PROC_NO";

                var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "GetUserAccountChangeApplication");

                return dictList.Select(d => _entityHelper.Convert<UserAccountChangeApplicationEntity>(d)).ToList();
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                _logger.LogError(ex,
                    $"GetUserAccountChangeApplication  讀取失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 新增複製他人權限申請
        /// </summary>
        /// <param name="applyNo"></param>
        /// <param name="request"></param>
        /// <param name="reviewFlow"></param>
        /// <returns></returns>
        public async Task<bool> InserUserAccountChangeApplication(string applyNo, UserAccountChangeApplicationInsertDto request, ReviewFlowCtrl reviewFlow)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InserCopyPermissions");
            using (ScopeContext.PushProperty("InserCopyPermissions", "新增複製他人權限申請單"))
            {
                try
                {
                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        //SQLF110
                        await InsertReviewUser(conn, tran, applyNo, request);

                        /*寫入權限管理審查結果檔*/
                        await _IAMNCFlowLibRepository.InsertReviewFlowRecord(conn, tran, reviewFlow);
                        /*新增權限管理審查流程管控檔*/
                        await _IAMNCFlowLibRepository.InsertReviewFlowCrtl(conn, tran, reviewFlow);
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

        private async Task InsertReviewUser(OracleConnection connection, OracleTransaction transaction, string applyNo, UserAccountChangeApplicationInsertDto request)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertExamUser");

            try
            {
                string sql = @"
                                    INSERT INTO IAMNO_REVIEW_USER
                                           ( APPLY_NO
                                           , FORM_TYPE
                                           , APPLY_TYPE
                                           , APPLY_DATE
                                           , MULTI_USER_MARK
                                           , BRANCH_CODE
                                           , USER_ID
                                           , USER_NAME
                                           , OU_ID
                                           , USER_KIND
                                           , SDATE
                                           , EDATE
                                           , USER_DESC
                                           , ADD_TIME
                                           , TXT_DATE
                                           , TXT_USER_ID
                                           , RESET_PWD_MARK
                                           , WLIST_MARK
                                           , WLIST_S_DATE
                                           , WLIST_E_DATE
                                           , PRINTER_GROUP)";

                sql += @" VALUES ( :ApplyNo
                                           , :FormType
                                           , :ApplyType
                                           , TRUNC(SYSDATE)
                                           , :MultiUsrMark
                                           , :BranchCode
                                           , :UserId
                                           , :UserName
                                           , :OuId
                                           , :UserKind
                                           , :SDate
                                           , :EDate
                                           , :UserDesc
                                           , SYSDATE
                                           , SYSDATE
                                           , :TxtUserId
                                           , :ResetPwdMark
                                           , :WhiteListMark 
                                           , :WListSDate
                                           , :WListEDate
                                           , :PrinterGroup)";

                var parameters = new
                {
                    ApplyNo = applyNo,
                    FormType = request.FormType,
                    ApplyType = request.ApplyType,
                    MultiUsrMark = (request.MultiUserMark == true ? "Y" : "N"),
                    BranchCode = request.BranchCode,
                    UserId = request.ApplyerId,
                    UserName = request.ApplyerName,
                    OuId = request.OuId,
                    UserKind = request.UserKind,
                    SDate = _dateExtentions.ConverToGregorianYear(request.SDate),
                    EDate = _dateExtentions.ConverToGregorianYear(request.EDate),
                    UserDesc = request.ApplyDesc,
                    TxtUserId = request.SubmitterId,
                    ResetPwdMark = (request.ResetPwdMark == true ? "Y" : "N"),
                    WhiteListMark = request.WListMark,
                    WListSDate = request.WListMark == "Y" ? _dateExtentions.ConverToGregorianYear(request.WListSDate) : null,
                    WListEDate = request.WListMark == "Y" ? _dateExtentions.ConverToGregorianYear(request.WListEDate) : null,
                    PrinterGroup = request.PrinterGroup ?? (object?)DBNull.Value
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
    }
}
