using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using System.Diagnostics;

namespace Med3Core.IAMNC.Repository
{
    public class IAMNC3020N01Repository : IIAMNC3020N01Repository
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<IAMNC3020N01Repository> _logger;
        private readonly IOracleTracingHelper _oracleTraceHelper;
        private readonly IIAMNCFlowLibRepository _IAMNCFlowLibRepository;
        private readonly ActivitySource OracleDBActivitySource = new ActivitySource("OrcaleDbService");

        public IAMNC3020N01Repository(IIAMNCFlowLibRepository IAMNCFlowLibRepository, ILogger<IAMNC3020N01Repository> logger, IOracleTracingHelper oracleTraceHelper)
        {
            _IAMNCFlowLibRepository = IAMNCFlowLibRepository;
            _logger = logger;
            _oracleTraceHelper = oracleTraceHelper;
        }

        /// <summary>
        /// 送出角色權限申請結果
        /// </summary>
        /// <param name="requestDto"></param>
        /// <param name="systemId"></param>
        /// <param name="selectedRoleList"></param>
        /// <returns></returns>
        public async Task<bool> SubmitPermissionReviewDecision(ReviewFlowCtrl requestDto, string systemId, List<AppliedUsersEntity> appliedUsers, List<string> selectedRoleList)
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
                        await _IAMNCFlowLibRepository.UpdateReviewRgtMst(conn, tran, requestDto.ApplyNo, requestDto.LoginUserId, requestDto.DecideMark);

                        // 同意呈上
                        if (requestDto.DecideMark == "1" && requestDto.SendHigherApproval == "Y")
                        {
                            await _IAMNCFlowLibRepository.DeleteRelUserRole(conn, tran, systemId, requestDto.UserRoleBranchCode, appliedUsers, selectedRoleList);

                            if (requestDto.ApplyType == "A")
                            {
                                await _IAMNCFlowLibRepository.InsertRelUserRole(conn, tran, systemId, requestDto.UserRoleBranchCode, requestDto.SubmitterId, appliedUsers, selectedRoleList);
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
    }
}