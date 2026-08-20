using Dapper;
using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Business.Queries.IAMNC2040;
using Med3Core.IAMNC.Infrastructure;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using Oracle.ManagedDataAccess.Client;
using System.Diagnostics;
using static Med3Core.IAMNC.Business.Models.Common.ErrorCodes;

namespace Med3Core.IAMNC.Repository
{
    public class IAMNC3040N01Repository : IIAMNC3040N01Repository
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<IAMNC3040N01Repository> _logger;
        private readonly IOracleTracingHelper _oracleTraceHelper;
        private readonly IIAMNCFlowLibRepository _IAMNCFlowLibRepository;
        private readonly ActivitySource OracleDBActivitySource = new ActivitySource("OrcaleDbService");
        private readonly IDateExtentions _dateExtentions;

        public IAMNC3040N01Repository(IIAMNCFlowLibRepository IAMNCFlowLibRepository, ILogger<IAMNC3040N01Repository> logger, IOracleTracingHelper oracleTraceHelper, IDateExtentions dateExtentions)
        {
            _IAMNCFlowLibRepository = IAMNCFlowLibRepository;
            _logger = logger;
            _oracleTraceHelper = oracleTraceHelper;
            _dateExtentions = dateExtentions;
        }


        /// <summary>
        /// 送出人員延長使用期限申請結果
        /// </summary>
        /// <param name="requestDto"></param>
        /// <param name="systemId"></param>
        /// <param name="selectedRoleList"></param>
        /// <returns></returns>
        public async Task<bool> SubmitPersonnelExtensionOfPeriodDecision(ReviewFlowCtrl requestDto, ApplicationDetailEntity entity, List<string> selectedUserList)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-SubmitPermissionReviewDecision");
            using (ScopeContext.PushProperty("SubmitPermissionReviewDecision", "送出角色權限申請結果"))
            {
                try
                {
                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        // 更新主檔 SQL200
                        await _IAMNCFlowLibRepository.UpdateReviewUser(conn, tran, requestDto.ApplyNo, requestDto.LoginUserId, requestDto.DecideMark);

                        // 同意呈上
                        if (requestDto.DecideMark == "1" && requestDto.SendHigherApproval == "Y")
                        {
                            if (requestDto.ApplyType == "A")
                            {
                                await UpdateUser(conn, tran, entity, requestDto.LoginUserId, selectedUserList);
                            }
                        }

                        ///*寫入權限管理審查結果檔*/
                        await _IAMNCFlowLibRepository.InsertReviewFlowRecord(conn, tran, requestDto);
                        ///*新增權限管理審查流程管控檔*/
                        await _IAMNCFlowLibRepository.UpdateReviewFlowCrtl(conn, tran, requestDto);
                    });
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _logger.LogError(ex, $"SubmitPermissionReviewDecision 寫入失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        /// <summary>
        /// 更新IAMI_USER 起訖日
        /// </summary>
        /// <param name="transaction"></param>
        /// <param name="reviewFlowCtrl"></param>
        /// <returns></returns>
        public async Task UpdateUser(OracleConnection connection, OracleTransaction transaction, ApplicationDetailEntity entity, string LoginUserId, List<string> selectedUserList)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateUser");
            try
            {
                var sql = @"    UPDATE IAMNO_USER 
                                SET                                    
                                    VALID_S_DATE = :validSDate
                                    , VALID_E_DATE = :validEDate
                                    , TXT_DATE = sysdate
                                    , TXT_USER_ID = :procUserID
                                WHERE  USER_ID = :userId";

                // 定義 param 變數
                var paramList = selectedUserList.Select(x => new
                {
                    validSDate = _dateExtentions.ConverToGregorianYear(entity.SDATE),
                    validEDate = _dateExtentions.ConverToGregorianYear(entity.EDATE),
                    procUserID = LoginUserId,
                    userId = x
                });

                await connection.ExecuteAsync(sql, paramList, transaction);
            }
            catch (Exception ex)
            {
                //activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "OracleDB UpdateUser 更新 IAMNO_USER 失敗");
                throw;
            }

        }
    }
}
