using Amazon.Runtime.Internal;
using Amazon.S3.Model;
using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC4030;
using Med3Core.IAMNC.Business.Queries.IAMNC4030;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Log.Common.Logging;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using System.Diagnostics;

namespace Med3Core.IAMNC.Business.EF.Service
{
    public class IAMNC4030N01Service : IIAMNC4030Service
    {
        private readonly IIAMNCFlowLibRepository _IAMNCFlowLibRepository;
        private readonly IIAMNCFlowLibService _IAMNCFlowLib;
        private readonly IIAMCommonService _commonService;
        private readonly IUserInfoServiceHelper _userInfoServiceHelper;
        private readonly IIAMNC4030N01Repository _repository;
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private static readonly ActivitySource _activitySource = new("IAMNC2030N01Service");
        private readonly IKmsRepository _kmsRepository;
        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="commonService">IAM共用服務介面</param>
        /// <param name="IAMNCFlowLibRepository">IAMNC流程庫資料庫存取介面</param>
        /// <param name="IAMCommonService">IAM共用服務介面</param>
        /// <param name="IAMNCFlowLib">IAMNC流程庫服務介面</param>
        /// <param name="IAMCommon">IAM共用資料庫存取介面</param>
        /// <param name="repository">IAMNC2020N01資料庫存取介面</param>
        /// <param name="oracleContext">Oracle資料庫連線</param>
        /// <param name="userInfoServiceHelper">使用者資訊服務輔助介面</param>
        public IAMNC4030N01Service(IIAMCommonService commonService, IIAMNCFlowLibRepository IAMNCFlowLibRepository, IIAMCommonService IAMCommonService, IIAMNCFlowLibService IAMNCFlowLib, IIAMCommonRepository IAMCommon, IIAMNC4030N01Repository repository, IOracleDbContext oracleContext, IUserInfoServiceHelper userInfoServiceHelper, IKmsRepository kmsRepository)
        {
            _commonService = commonService;
            _IAMNCFlowLibRepository = IAMNCFlowLibRepository;
            _IAMNCFlowLib = IAMNCFlowLib;
            _repository = repository;
            _userInfoServiceHelper = userInfoServiceHelper;
            _kmsRepository = kmsRepository;
        }

        /// 讀取使用者帳戶原則資料
        /// <summary></summary>
        /// <returns></returns>
        public async Task<ApiResponseVM<IAMNC4030InitDataDto>> InitData()
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                   "Service-InitData",
                   _nLogger,
                   _activitySource,
                   async () =>
                   {
                       try
                       {
                           var apId = "IAM";

                           _nLogger.Info("InitData");
                           var systemListTask = _commonService.GetSystemList();

                           var ruleLWODEntityTask = _repository.GetRuleLWOD();

                           var ruleAcctEntityTask = _repository.FindRuleAcct(apId);

                           _nLogger.Info("InitData - 開始並行執行所有查詢");
                           await Task.WhenAll(systemListTask, ruleLWODEntityTask, ruleAcctEntityTask);
                           _nLogger.Info("InitData - 所有查詢執行完成");

                           var systemList = await systemListTask;
                           _nLogger.Info("InitData - systemList 結果: {IsNull}", systemList == null ? "null" : "not null");

                           var ruleLWODEntity = await ruleLWODEntityTask;
                           _nLogger.Info("InitData - ruleLWODEntity  結果: {IsNull}", ruleLWODEntity == null ? "null" : "not null");

                           var ruleAcctEntity = await ruleAcctEntityTask;
                           _nLogger.Info("InitData - ruleAcctEntity  結果: {IsNull}", ruleAcctEntity == null ? "null" : "not null");

                           var getRuleLwodDto = GetRuleLwodDto.Make(ruleLWODEntity);

                           var getRuleAcctDto = GetRuleAcctDto.Make(ruleAcctEntity);

                           var iamSystem = systemList.FirstOrDefault(x => x.Value == "IAM");

                           if (iamSystem != null)
                           {
                               systemList.Remove(iamSystem);
                               systemList.Insert(0, iamSystem);
                           }

                           var result = new IAMNC4030InitDataDto()
                           {
                               SystemList = systemList,
                               RuleLwod = getRuleLwodDto,
                               RuleAcct = getRuleAcctDto
                           };

                           _nLogger.Info("InitData - 成功建立回應物件");
                           return ApiResponseVM<IAMNC4030InitDataDto>.Ok("Success", result);
                       }
                       catch (Exception innerEx)
                       {
                           _nLogger.Error(innerEx, "InitData - 內部執行發生錯誤: {Message}", innerEx.Message);
                           throw;
                       }
                   },
                   "完成讀取使用者帳戶原則資料資料成功",
                   "確認讀取使用者帳戶原則資料發生失敗"
               );
            }
            catch (Exception ex)
            {
                return ApiResponseVM<IAMNC4030InitDataDto>.Fail($"讀取使用者帳戶原則資料時發生失敗：" + ex.Message);
            }
        }

        /// 讀取密碼原則資料
        /// <summary></summary>
        /// <returns></returns>
        public async Task<ApiResponseVM<GetRuleLwodDto>> GetRuleLWOD()
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                   "Service-GetRuleLWOD",
                   _nLogger,
                   _activitySource,
                   async () =>
                   {
                       _nLogger.Info("GetRuleLWOD");
                       var ruleLWODEntity = await _repository.GetRuleLWOD();

                       if (ruleLWODEntity == null)
                       {
                           return ApiResponseVM<GetRuleLwodDto>.Ok(ErrorCodes.System.NO_DATA);
                       }

                       var getRuleLowdDto = GetRuleLwodDto.Make(ruleLWODEntity);


                       return ApiResponseVM<GetRuleLwodDto>.Ok("Success", getRuleLowdDto);
                   },
                   "完成讀取密碼原則資料資料成功",
                   "確認讀取密碼原則資料發生失敗"
               );
            }
            catch (Exception ex)
            {
                return ApiResponseVM<GetRuleLwodDto>.Fail($"讀取密碼原則資料時發生失敗：" + ex.Message);
            }
        }

        public async Task<ApiResponseVM<string>> UpdateRuleLWOD(UpdateRuleLWODQueries request, LoginContext loginContext)
        {
            try
            {
                if (request.Lwod.Length < request.PassMinLen && request.PassMinLen > 0)
                {
                    return ApiResponseVM<string>.Fail("預設密碼不可小於設定值");
                }

                var updateResult = await _repository.UpdateRuleLWOD(request, loginContext.UserId);

                var ruleLWODEntity = await _repository.GetRuleLWOD();

                var insertLogResult = await _repository.InsertRuleLWODLog(ruleLWODEntity);

                if (updateResult && insertLogResult)
                {
                    return ApiResponseVM<string>.Ok("Success", "更新成功");
                }

                if (insertLogResult)
                {
                    return ApiResponseVM<string>.Fail("Log寫入失敗");
                }

                return ApiResponseVM<string>.Fail("更新失敗");
            }
            catch (Exception ex)
            {
                return ApiResponseVM<string>.Fail("更新失敗 : " + ex.Message);
            }
        }

        public async Task<ApiResponseVM<GetRuleAcctDto>> GetRuleAcct(string apId)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                   "Service-GetRuleAcct",
                   _nLogger,
                   _activitySource,
                   async () =>
                   {
                       _nLogger.Info("GetRuleAcct");

                       if (string.IsNullOrEmpty(apId))
                       {
                           apId = "IAM";
                       }

                       var ruleAcctEntity = await _repository.FindRuleAcct(apId);

                       if (ruleAcctEntity == null)
                       {
                           return ApiResponseVM<GetRuleAcctDto>.Ok(ErrorCodes.System.NO_DATA);
                       }

                       var getRuleAcctDto = GetRuleAcctDto.Make(ruleAcctEntity);

                       return ApiResponseVM<GetRuleAcctDto>.Ok("Success", getRuleAcctDto);
                   },
                   "完成讀取帳號與期限原則資料資料成功",
                   "確認讀取帳號與期限原則資料發生失敗"
               );
            }
            catch (Exception ex)
            {
                return ApiResponseVM<GetRuleAcctDto>.Fail($"讀取帳號與期限原則資料時發生失敗：" + ex.Message);
            }
        }

        public async Task<ApiResponseVM<string>> SummitRuleAcct(UpdateRuleAcctQueries request, LoginContext loginContext)
        {
            try
            {
                const string UpdateMark = "U";
                const string InsertMark = "I";

                if (request.ApIds.Length == 1 && request.ApIds[0] == "ALL")
                {
                    var systemList = await _commonService.GetSystemList();

                    var apIdArray = systemList.Select(x => x.Value).ToArray();

                    request.ApIds = apIdArray;
                }

                var oldRuleAccts = await _repository.GetRuleAcct(request.ApIds);

                var updateApIdArray = oldRuleAccts.Select(x => x.AP_ID).ToArray();

                var updateResult = false;

                var InsertUpdateLogResult = false;

                if (oldRuleAccts.Count > 0)
                {
                    var updateRequest = UpdateRuleAcctQueries.Make(request, updateApIdArray);

                    updateResult = await _repository.UpdateRuleAcct(updateRequest, loginContext.UserId);

                    var newUpdateRuleAcct = await _repository.GetRuleAcct(updateApIdArray);

                    InsertUpdateLogResult = await _repository.InsertRuleAcctLog(newUpdateRuleAcct, UpdateMark);

                }
                else
                {
                    updateResult = true;
                    InsertUpdateLogResult = true;
                }

                var insertApIdArray = request.ApIds.Except(updateApIdArray).ToArray();

                var insertResult = false;
                var InsertLogResult = false;

                if (insertApIdArray.Length > 0)
                {
                    var insertRequest = UpdateRuleAcctQueries.Make(request, insertApIdArray);

                    insertResult = await _repository.InsertRuleAcct(insertRequest, loginContext.UserId);

                    var newInsertRuleAcct = await _repository.GetRuleAcct(insertApIdArray);

                    InsertLogResult = await _repository.InsertRuleAcctLog(newInsertRuleAcct, InsertMark);
                }
                else
                {
                    insertResult = true;
                    InsertLogResult = true;
                }

                if (updateResult && insertResult && InsertUpdateLogResult && InsertLogResult)
                {
                    return ApiResponseVM<string>.Ok("更新成功");
                }

                if (!InsertLogResult || !InsertUpdateLogResult)
                {
                    return ApiResponseVM<string>.Fail("Log寫入失敗");
                }

                return ApiResponseVM<string>.Fail("更新失敗");
            }
            catch (Exception ex)
            {
                return ApiResponseVM<string>.Fail("更新失敗 : " + ex.Message);
            }
        }
    }
}
