using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Infrastructure.Helpers;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using System.Diagnostics;

namespace Med3Core.IAMNC.Repository
{
    public class IAMNC3030N01Repository : IIAMNC3030N01Repository
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<IAMNC3020N01Repository> _logger;
        private readonly IOracleTracingHelper _oracleTraceHelper;
        private readonly IIAMNCFlowLibRepository _IAMNCFlowLibRepository;
        private readonly ActivitySource OracleDBActivitySource = new ActivitySource("OrcaleDbService");
        private readonly IDateExtentions _dateExtentions;
        private readonly IKmsRepository _kmsRepository;

        public IAMNC3030N01Repository(IIAMNCFlowLibRepository IAMNCFlowLibRepository, ILogger<IAMNC3020N01Repository> logger, IOracleTracingHelper oracleTraceHelper, IDateExtentions dateExtentions, IKmsRepository kmsRepository)
        {
            _IAMNCFlowLibRepository = IAMNCFlowLibRepository;
            _logger = logger;
            _oracleTraceHelper = oracleTraceHelper;
            _dateExtentions = dateExtentions;
            _kmsRepository = kmsRepository;
        }

        /// <summary>
        /// 送出使用者帳號新增異動審查結果
        /// </summary>
        /// <param name="requestDto"></param>
        /// <param name="systemId"></param>
        /// <param name="selectedRoleList"></param>
        /// <returns></returns>
        public async Task<bool> UserAccountReviewDetailDecision(ReviewFlowCtrl requestDto, ApplicationDetailEntity entity, string loginUserId)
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
                        await _IAMNCFlowLibRepository.UpdateReviewRgtMst(conn, tran, requestDto.ApplyNo, requestDto.LoginUserId, requestDto.DecideMark);

                        // 如果同意且決行的話 (代表審查階層為B1)
                        if (requestDto.DecideMark == "1" && requestDto.SendHigherApproval == "Y")
                        {
                            //加密
                            string defaultPassword = (entity.USER_KIND == "0" || entity.USER_KIND == "1") ? string.Empty : entity.USER_ID.Trim();

                            var salt = HashHelper.GenerateSalt(); // 初次密碼設定同帳號

                            var passwordHash = HashHelper.ComputeSha256Hash(defaultPassword, salt);

                            entity.PASSWORD = passwordHash;

                            //轉西元
                            if (!string.IsNullOrEmpty(entity.SDATE))
                                entity.SDATE_GregorianYear = _dateExtentions.ConverToGregorianYear(entity.SDATE);

                            if (!string.IsNullOrEmpty(entity.EDATE))
                                entity.EDATE_GregorianYear = _dateExtentions.ConverToGregorianYear(entity.EDATE);

                            if (!string.IsNullOrEmpty(entity.WLIST_S_DATE))
                                entity.WLIST_S_DATE_GregorianYear = _dateExtentions.ConverToGregorianYear(entity.WLIST_S_DATE);

                            if (!string.IsNullOrEmpty(entity.WLIST_E_DATE))
                                entity.WLIST_E_DATE_GregorianYear = _dateExtentions.ConverToGregorianYear(entity.WLIST_E_DATE);

                            // 如果申請類別為新增
                            if (requestDto.ApplyType == "A")
                            {
                                // 新增使用者資料
                                await _IAMNCFlowLibRepository.InsertUser(conn, tran, entity, loginUserId);
                            }
                            else
                            {
                                // 更新使用者資料
                                await _IAMNCFlowLibRepository.UpdateUser(conn, tran, entity, loginUserId);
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
                    activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                    _logger.LogError(ex, $"UserAccountReviewDetailDecision 寫入失敗 Message:{ex.ToString()}, Inner:{ex.InnerException}");
                    throw;
                }
            }
        }

    }
}