using Dapper;
using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Business.Queries.IAMNC2060;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using Oracle.ManagedDataAccess.Client;
using System.Diagnostics;
using System.Text;
using static Med3Core.IAMNC.Business.Models.Common.ErrorCodes;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Med3Core.IAMNC.Repository
{
    public class IAMNC3060N01Repository : IIAMNC3060N01Repository
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<IAMNC3060N01Repository> _logger;
        private readonly IOracleTracingHelper _oracleTraceHelper;
        private readonly IIAMNCFlowLibRepository _IAMNCFlowLibRepository;
        private readonly IIAMCommonRepository _common;
        private readonly ActivitySource OracleDBActivitySource = new ActivitySource("OrcaleDbService");
        private readonly IDateExtentions _dateExtentions;

        public IAMNC3060N01Repository(IIAMNCFlowLibRepository IAMNCFlowLibRepository, IIAMCommonRepository common, ILogger<IAMNC3060N01Repository> logger, IOracleTracingHelper oracleTraceHelper, IDateExtentions dateExtentions)
        {
            _IAMNCFlowLibRepository = IAMNCFlowLibRepository;
            _common = common;
            _logger = logger;
            _oracleTraceHelper = oracleTraceHelper;
            _dateExtentions = dateExtentions;
        }

        /// <summary>
        /// 送出使用者帳號申請恢復使用審查結果
        /// </summary>
        /// <param name="requestDto"></param>
        /// <param name="systemId"></param>
        /// <param name="selectedRoleList"></param>
        /// <returns></returns>
        public async Task<bool> UserAccountRecoveryDetailDecision(ReviewFlowCtrl requestDto, ApplicationDetailEntity entity, List<string> selectedUserList)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UserAccountReviewDetailDecision");
            using (ScopeContext.PushProperty("UserAccountReviewDetailDecision", "送出使用者帳號新增異動審查結果"))
            {
                try
                {
                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {

                        // 更新主檔 SQL200
                        await _IAMNCFlowLibRepository.UpdateReviewUser(conn, tran, requestDto.ApplyNo, requestDto.LoginUserId, requestDto.DecideMark);


                        // 如果同意且決行的話 (代表審查階層為B1)
                        if (requestDto.DecideMark == "1" && requestDto.SendHigherApproval == "Y")
                        {
                            await UpdateIamnoUser(conn, tran, entity, selectedUserList, requestDto.LoginUserId);
                        }

                        ///*寫入權限管理審查結果檔*/
                        await _IAMNCFlowLibRepository.InsertReviewFlowRecord(conn, tran, requestDto);
                        ///*新增權限管理審查流程管控檔*/
                        await _IAMNCFlowLibRepository.UpdateReviewFlowCrtl(conn, tran, requestDto);
                    });
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"UserAccountReviewDetailDecision 寫入失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

        public async Task UpdateIamnoUser(OracleConnection connection, OracleTransaction transaction, ApplicationDetailEntity entity, List<string> selectedUserList, string LoginUserId)
        {

            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UpdateUser");
            try
            {
                foreach (var user in selectedUserList)
                {
                    var userinfo = await _common.GetUserInfo(user, entity.REVIEW_BRANCH_CODE, null);

                    if (userinfo.ID_LOCK_STATE != "A")
                    {
                        var sql = @"    
                                    UPDATE IAMCO_USER
                                    SET                                  
                                        ID_ENABLE = :idEnable      
                                        ,TXT_DATE = SYSDATE               
                                        ,TXT_USER_ID = :loginUserID   
                                    WHERE BRANCH_CODE = :branchCode
                                    AND USER_ID = :UserID";

                        // 定義 param 變數
                        var paramList = new
                        {
                            idEnable = entity.ID_ENABLE,
                            loginUserID = LoginUserId,
                            branchCode = entity.REVIEW_BRANCH_CODE,
                            UserID = user
                        };

                        await connection.ExecuteAsync(sql, paramList, transaction);
                    }
                    else
                    {
                        var sql = @"    
                                    UPDATE IAMCO_USER
                                    SET                                  
                                         ID_ENABLE = :idEnable    
                                        ,ID_LOCK_STATE = NULL
                                        ,LAST_SUCCLOGIN = SYSDATE
                                        ,NONCON_FAULT = 0           
                                        ,TXT_DATE = SYSDATE               
                                        ,TXT_USER_ID = :loginUserID   
                                    WHERE BRANCH_CODE = :branchCode
                                        AND USER_ID = :UserID";

                        // 定義 param 變數
                        var paramList = new
                        {
                            idEnable = entity.ID_ENABLE,
                            loginUserID = LoginUserId,
                            branchCode = entity.REVIEW_BRANCH_CODE,
                            UserID = user
                        };

                        await connection.ExecuteAsync(sql, paramList, transaction);
                    }
                }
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
