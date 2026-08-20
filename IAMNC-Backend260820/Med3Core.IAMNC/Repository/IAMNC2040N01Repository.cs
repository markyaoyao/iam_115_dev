using Dapper;
using Med3Core.IAMNC.Business.EF.Helper;
using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.IAMNC2040;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using Oracle.ManagedDataAccess.Client;
using System.Diagnostics;

namespace Med3Core.IAMNC.Repository
{
    public class IAMNC2040N01Repository : IIAMNC2040N01Repository
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<IAMNC2040N01Repository> _logger;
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
        public IAMNC2040N01Repository(IIAMNCFlowLibRepository IAMNCFlowLibRepository, ILogger<IAMNC2040N01Repository> logger, IOracleTracingHelper oracleTraceHelper, IDictionaryToEntityHelper entityHelper, IDateExtentions dateExtentions)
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
        /// <param name="data"></param>
        /// <returns></returns>
        public async Task<List<PersonnelExtensionOfPeriodEntity>> GetPersonnelExtensionOfPeriod(PersonnelExtensionOfPeriodQuery data)
        {
            using var activity = OracleDBActivitySource.StartActivity("GetPersonnelExtensionOfPeriod");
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
                            GIAM_TO_CDATE(U.SDATE) AS SDate,
                            GIAM_TO_CDATE(U.EDATE) AS EDate,
                            M.SUBMIT_USER_ID AS SubmitUserId,
                            M.SUBMIT_BRANCH_CODE AS SubmitBranchCode,
                            M.SUBMIT_OU_ID AS SubmitOuId,
                            M.SUBMIT_ORG_LEVEL_ID AS SubmitOrgLevelId,
                            M.NEXT_REVIEW_ORDER AS ReviewStatus,
                            GIAM_TO_CDATE(M.APPLY_DATE) AS ApplyDate,
                            GIAM_TO_CDATE(U.DECIDE_DATE) AS DecideDate,
                            U.DECIDE_MARK AS DecideMark
                        FROM IAMNO_REVIEW_FLOW_CTRL M ,IAMNO_REVIEW_USER U
                        WHERE M.FORM_TYPE    = 'E'
                          AND M.BUS_CODE      = 'IAM'
                          AND M.FLOW_PROC_NO = U.APPLY_NO
                          AND M.APPLY_BRANCH_CODE  = :branchcode
                          AND M.SUBMIT_USER_ID = :loginuserid
                    ";

                var parameters = new List<OracleParameter>
                {
                    new("branchcode",    data.BranchCode),
                    new("loginuserid",  data.loginUserId)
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
                    // 單號前綴比對：LIKE :appl_no（以參數加上 %）
                    sql += "  AND M.FLOW_PROC_NO LIKE :appl_no";
                    parameters.Add(new OracleParameter("appl_no", data.ApplyNo + "%"));
                }

                // 與範例一致，預設僅取「尚未核定」；若 IncludeDecided=false 則加上限制
                if (!data.IncludeDecided)
                {
                    sql += "  AND U.DECIDE_DATE IS NULL";
                }

                sql += @" ORDER BY M.APPLY_DATE, M.FLOW_PROC_NO";

                var dictList = await _oracleTraceHelper.ExecuteReaderAsync(sql, parameters, _nLogger, "GetPersonnelExtensionOfPeriod");

                return dictList.Select(d => _entityHelper.Convert<PersonnelExtensionOfPeriodEntity>(d)).ToList();
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                _logger.LogError(ex,
                    $"GetPersonnelExtensionOfPeriod 讀取失敗 Message:{ex}, Inner:{ex.InnerException}");
                throw;
            }
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="applyNo"></param>
        /// <param name="request"></param>
        /// <param name="reviewFlow"></param>
        /// <returns></returns>
        public async Task<bool> InsertPersonnelExtensionOfPeriod(string applyNo, PersonnelExtensionOfPeriodRequsetDto request, ReviewFlowCtrl reviewFlow)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertCustomRolePermissionApplication");
            using (ScopeContext.PushProperty("InsertCustomRolePermissionApplication", "新增(自訂)角色權限申請單"))
            {
                try
                {
                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        await InsertReviewUser(conn, tran, applyNo, request);
                        await InsertReviewUserList(conn, tran, applyNo, request);

                        /*寫入權限管理審查結果檔*/
                        await _IAMNCFlowLibRepository.InsertReviewFlowRecord(conn, tran, reviewFlow);
                        /*新增權限管理審查流程管控檔*/
                        await _IAMNCFlowLibRepository.InsertReviewFlowCrtl(conn, tran, reviewFlow);
                    });
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"InsertCustomRolePermissionApplication 讀取失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        public async Task InsertReviewUser(OracleConnection connection, OracleTransaction transaction, string applyNo, PersonnelExtensionOfPeriodRequsetDto request)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertReviewUser");
            try
            {
                var sql = @"
                        INSERT INTO IAMNO_REVIEW_USER
                                ( APPLY_NO
                                , FORM_TYPE
                                , APPLY_TYPE
                                , APPLY_DATE
                                , MULTI_USER_MARK
                                , BRANCH_CODE
                                , USER_ID
                                , OU_ID
                                , SDATE
                                , EDATE
                                , ADD_TIME
                                , TXT_DATE
                                , TXT_USER_ID
                            ) VALUES (
                                 :ApplyNo             
                               , :FormType      
                               , :ApplyType        
                               , trunc(SYSDATE)      
                               , :MutiUserMark                 
                               , :SubmitterBranchCode          
                               , :SelectedUserIds        
                               , :SelectedUserOuId          
                               , :SDate
                               , :EDate
                               , SYSDATE
                               , SYSDATE
                               , :gLoginUserID       
                            ) ";

                // 定義 param 變數
                var param = new
                {
                    ApplyNo = applyNo,
                    FormType = request.FormType,
                    ApplyType = request.ApplyType,
                    MutiUserMark = request.MultiUserMark ? 'Y' : 'N',
                    SubmitterBranchCode = request.SubmitBranchCode,
                    SelectedUserIds = request.MultiUserMark ? request.SelectedUsersId.First() : request.ApplyerId,
                    SelectedUserOuId = request.ApplyerOuId,
                    SDate = _dateExtentions.ConverToGregorianYear(request.SDate),
                    EDate = _dateExtentions.ConverToGregorianYear(request.EDate),
                    gLoginUserID = request.SubmitterId
                };

                await connection.ExecuteAsync(sql, param, transaction);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB InsertReviewUser 寫入失敗");
                throw;
            }
        }

        /// <summary>
        /// 新增事前審查申請項目記錄檔
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <param name="applyNo">申請單號</param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task InsertReviewUserList(OracleConnection connection, OracleTransaction transaction, string applyNo, PersonnelExtensionOfPeriodRequsetDto request)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-InsertReviewUserList");
            try
            {
                var sql = @"
                        INSERT INTO IAMNO_REVIEW_USER_LIST (
                                    APPLY_NO
                                  , FORM_TYPE
                                  , SYSTEM_CODE
                                  , BRANCH_CODE
                                  , USER_ID
                                  , MAIN_USER_MARK
                                  , ADD_TIME
                                  , TXT_DATE
                                  , TXT_USER_ID
                         ) VALUES (
                                    :ApplyNo                -- 申請表單編號
                                  , :FormType          -- 申請表單類別
                                  , :SystemId         -- 應用系統 
                                  , :SubmitBranchCode         --填表人原屬分區別
                                  , :SelectUserId                   -- :已選取使用者代號[i]
                                  , :tmpIsMainUserMark     -- ? main_user_mark 是否為主要申請者，預設N-否 ?
                                  , SYSDATE
                                  , SYSDATE
                                  , :gLoginUserID     -- :登入者Id ? 填表人id? :IACGVarLib.gLoginUserID
                              ) ";

                if (request.MultiUserMark)
                {
                    var insertParams = new List<object>();
                    for (int i = 0; i < request.SelectedUsersId.Count; i++)
                    {
                        insertParams.Add(new
                        {
                            ApplyNo = applyNo,
                            FormType = request.FormType,
                            SystemId = request.SystemId,
                            SubmitBranchCode = request.SubmitBranchCode,
                            SelectUserId = request.SelectedUsersId[i],
                            tmpIsMainUserMark = request.SelectedUsersId[i] == request.SubmitterId ? 'Y' : 'N',
                            gLoginUserID = request.SubmitterId,
                        });
                    }
                    await connection.ExecuteAsync(sql, insertParams, transaction);
                }
                else
                {
                    var param = new
                    {
                        ApplyNo = applyNo,
                        FormType = request.FormType,
                        SystemId = request.SystemId,
                        SubmitBranchCode = request.SubmitBranchCode,
                        SelectUserId = request.ApplyerId,
                        tmpIsMainUserMark = 'N',
                        gLoginUserID = request.SubmitterId,

                    };

                    await connection.ExecuteAsync(sql, param, transaction);
                }
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB InsertReviewUserList 新增事前審查申請項目記錄檔失敗");
                throw;
            }
        }
    }
}
