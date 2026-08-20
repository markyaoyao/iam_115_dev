using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.EF.Helper;
using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.ApplyFlowDtos;
using Med3Core.IAMNC.Domain.Entity.IAMNC1050;
using Med3Core.IAMNC.Infrastructure.Helpers;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using Oracle.ManagedDataAccess.Client;
using System.Diagnostics;
using System.Text;

namespace Med3Core.IAMNC.Repository
{
    public class IAMNC3031N01Repository : IIAMNC3031N01Repository
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly ILogger<IAMNC3031N01Repository> _logger;
        private readonly IOracleTracingHelper _oracleTraceHelper;
        private readonly IIAMNCApplyFlowRepository _IAMNCFlowLibRepository;
        private readonly IIAMNC1050Service _IAMNC1050Service;
        private readonly ActivitySource OracleDBActivitySource = new ActivitySource("OrcaleDbService");
        private readonly IDateExtentions _dateExtentions;
        private readonly IKmsRepository _kmsRepository;

        public IAMNC3031N01Repository(IIAMNCApplyFlowRepository IAMNCApplyFlowRepository, IIAMNC1050Service IAMNC1050Service, ILogger<IAMNC3031N01Repository> logger, IOracleTracingHelper oracleTraceHelper, IDateExtentions dateExtentions, IKmsRepository kmsRepository)
        {
            _IAMNCFlowLibRepository = IAMNCApplyFlowRepository;
            _logger = logger;
            _oracleTraceHelper = oracleTraceHelper;
            _dateExtentions = dateExtentions;
            _kmsRepository = kmsRepository;
            _IAMNC1050Service= IAMNC1050Service;
        }

        /// <summary>
        /// 送出使用者帳號新增異動審查結果
        /// </summary>
        /// <param name="requestDto"></param>
        /// <param name="systemId"></param>
        /// <param name="selectedRoleList"></param>
        /// <returns></returns>
        public async Task<bool> UserAccountReviewDetailDecision(ApplyFlowCtrlDto requestDto, ApplyFlowCtrlDto entity , string loginUserId)
        {
            using var activity = OracleDBActivitySource.StartActivity("OracleDB-UserAccountReviewDetailDecision");
            using (ScopeContext.PushProperty("UserAccountReviewDetailDecision", "送出使用者帳號新增異動審查結果"))
            {
                try
                {
                    return await _oracleTraceHelper.ExecuteTransactionAsync(async (conn, tran) =>
                    {
                        // entity.CREATE_DATE 已經是西元年 yyyyMMdd 格式，直接轉換為 DateTime
                        requestDto.CreateDate = !string.IsNullOrEmpty(entity.CreateDate) ? UtilityHelper.ConvertRocToAd(entity.CreateDate) : null;
                           ;
                        requestDto.CreateUser = entity.CreateUser;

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
 