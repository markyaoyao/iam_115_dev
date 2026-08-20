using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.Common;
using Med3Core.IAMNC.Business.Queries.IAMNC4030;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Infrastructure.Helpers;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.IEACC1101.Common;
using Med3Core.IEACC1101.Common.Business.Models;
using Med3Core.IEACC1101.Common.Business.Queries;
using Med3Core.Log.Common.Logging;
using MongoDB.Driver;
using NLog;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json;
using static Med3Core.IAMNC.Business.Models.Common.ErrorCodes;

namespace Med3Core.IAMNC.Business.EF.Service
{
    public class IAMCommonService : IIAMCommonService
    {
        private readonly IIAMCommonRepository _repository;
        private readonly IPxxtCodeRepository _pxxtCodeRepository;
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private static readonly ActivitySource _activitySource = new("IAMCommonService");
        private readonly IIAMNCFlowLibService _IAMNCFlowLib;
        private readonly IUserInfoServiceHelper _userInfoServiceHelper;
        private readonly FileAccessManagerFactory _managerFactory;
        private readonly IWebHostEnvironment _env;

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="repository">IAM共用資料庫存取層介面</param>
        /// <param name="IAMNCFlowLib">IAMNC流程庫服務介面</param>
        /// <param name="userInfoServiceHelper">使用者資訊服務輔助介面</param>
        public IAMCommonService(IPxxtCodeRepository pxxtCodeRepository, IIAMCommonRepository repository, IIAMNCFlowLibService IAMNCFlowLib, IUserInfoServiceHelper userInfoServiceHelper, FileAccessManagerFactory managerFactory, IWebHostEnvironment env)
        {
            _pxxtCodeRepository = pxxtCodeRepository;
            _repository = repository;
            _IAMNCFlowLib = IAMNCFlowLib;
            _userInfoServiceHelper = userInfoServiceHelper;
            _managerFactory = managerFactory;
            _env = env;
        }

        /// 讀取使用者帳戶原則資料
        /// <summary></summary>
        /// <param name="policyId"></param>
        /// <returns></returns>
        public async Task<UserPolicyEntity?> GetUserPolicList(string policyId)
        {
            using var activity = _activitySource.StartActivity("Service-CheckFunctionPermission");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                   "Service-GetUserPolicList",
                   _nLogger,
                   _activitySource,
                   async () =>
                   {
                       _nLogger.Info("GetUserPolicList");
                       return await _repository.GetUserPolicList(policyId);
                   },
                   "完成讀取使用者帳戶原則資料資料成功",
                   "確認讀取使用者帳戶原則資料發生失敗"
               );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "確認讀取使用者帳戶原則資料發生失敗 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 確認申請單號是否存在
        /// </summary>
        /// <param name="applyNo">申請單號</param>
        /// <returns>true(存在)/false(不存在)</returns>
        public async Task<bool> CheckApplyNo(string applyNo)
        {
            return await TraceHelper.Log_RunWithTracingAndLogAsync(
               "Service-CheckApplyNo",
               _nLogger,
               _activitySource,
               async () =>
               {
                   _nLogger.Info("CheckApplyNo");

                   var result = await _repository.CheckApplyNo(applyNo);
                   if (result > 0)
                   {
                       return true;
                   }

                   return false;
               },
               "確認申請單號是否存在成功",
               "確認申請單號是否存在發生失敗"
           );
        }

        /// <summary>
        /// 檢查使用者是否擁有指定功能的權限
        /// </summary>
        /// <param name="functionId">功能代碼</param>
        /// <param name="loginUserId">登入者代碼</param>
        /// <param name="loginBranchCode">登入者分區別</param>
        /// <param name="systemId">系統代碼（選填，預設為"MED3"）</param>
        /// <returns>true(有權限)/false(無權限)</returns>
        public async Task<bool> CheckFunctionPermission(string functionId, string loginUserId, string loginBranchCode, string? systemId = null)
        {
            using var activity = _activitySource.StartActivity("Service-CheckFunctionPermission");
            if (string.IsNullOrEmpty(loginBranchCode)) return false;
            if (string.IsNullOrEmpty(loginUserId)) return false;
            if (string.IsNullOrEmpty(functionId)) return false;

            // 若未傳入系統代碼，預設為 MED3
            if (string.IsNullOrWhiteSpace(systemId))
            {
                systemId = "MED3";
            }

            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-CheckFunctionPermission",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info($"CheckFunctionPermission - SystemId={systemId}, FunctionId={functionId}, UserId={loginUserId}, BranchCode={loginBranchCode}");

                        //先驗證使用者是否存在（對應 IAM_LoadingUser）
                        var userExists = await CheckUserIdExist(loginUserId, loginBranchCode);
                        if (string.IsNullOrEmpty(userExists))
                        {
                            _nLogger.Warn($"User not found: UserId={loginUserId}, BranchCode={loginBranchCode}");
                            return false;
                        }

                        // 檢查權限（對應 IAM_CheckFunction）
                        // 使用外層的 systemId 參數，不再重複宣告
                        var hasPermission = await CheckUserFuncionPermission(systemId, functionId, loginUserId, loginBranchCode);

                        return hasPermission;
                    },
                    "檢查使用者是否擁有指定功能權限成功",
                    "檢查使用者是否擁有指定功能權限失敗"
                    );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "檢查使用者是否擁有指定功能權限 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 檢查指定使用者（依系統、分區、使用者代碼）是否擁有指定功能的權限（包含角色授權與直接授權）
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="functionId">功能代碼</param>
        /// <param name="loginUserId">登入者代碼</param>
        /// <param name="loginBranchCode">登入者分區別</param>
        /// <returns>true(有權限)/false(無權限)</returns>
        /// <remarks>
        /// IAM_CheckFunction
        /// 用途說明：
        /// 本功能用於判斷某個使用者是否有權限執行某個功能，會同時檢查
        /// 1.	使用者是否因為所屬角色而擁有該功能權限
        /// 2.	使用者是否被直接授權該功能權限
        /// 只要任一條件成立，即視為有權限。
        /// </remarks>
        private async Task<bool> CheckUserFuncionPermission(string systemId, string functionId, string loginUserId, string loginBranchCode)
        {
            using var activity = _activitySource.StartActivity("Service-CheckUserFuncionPermission");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-CheckUserFuncionPermission",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("CheckUserFuncionPermission");
                        return await _repository.CheckUserFuncionPermission(systemId, functionId, loginUserId, loginBranchCode);
                    },
                    "檢查使用者是否擁有指定功能權限成功",
                    "檢查使用者是否擁有指定功能權限失敗"
                    );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "檢查使用者是否擁有指定功能權限 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 確認使用者是否存在（對應 IAM_LoadingUser）
        /// </summary>
        /// <param name="userId">使用者代碼</param>
        /// <param name="branchCode">分區別</param>
        /// <returns>存在/ return UserName /不存在 return String.Empty</returns>
        public async Task<string?> CheckUserIdExist(string userId, string branchCode)
        {
            using var activity = _activitySource.StartActivity("Service-CheckUserIdExist");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-CheckUserIdExist",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("CheckUserIdExist");
                        return await _repository.CheckUserIdExist(userId, branchCode);
                    },
                    "檢查使用者是否擁有指定功能權限成功",
                    "檢查使用者是否擁有指定功能權限失敗"
                    );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "確認使用者是否存在 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 確認使用者是否存在（對應 IAM_LoadingUser）
        /// </summary>
        /// <param name="userId">使用者代碼</param>
        /// <param name="branchCode">分區別</param>
        /// <returns>存在/ return UserName /不存在 return String.Empty</returns>
        public async Task<GetUserInfoEntity?> QueryUserInfo(string userId, string branchCode)
        {
            using var activity = _activitySource.StartActivity("Service-QueryUserInfo");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-QueryUserInfo",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("QueryUserInfo");
                        return await _repository.QueryUserInfo(userId, branchCode);
                    },
                    "取得使用者相關資料成功",
                    "取得使用者相關資料失敗"
                    );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "取得使用者相關資料 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 確認使用者是否存在（只抓UserId）
        /// </summary>
        /// <param name="userId">使用者代碼</param>
        /// <returns>存在/ return UserName /不存在 return String.Empty</returns>
        public async Task<GetUserInfoEntity?> QueryUserInfoByUserId(string userId)
        {
            using var activity = _activitySource.StartActivity("Service-QueryUserInfoByUserId");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-QueryUserInfoByUserId",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("QueryUserInfo");
                        return await _repository.QueryUserInfoByUserId(userId);
                    },
                    "取得使用者相關資料成功",
                    "取得使用者相關資料失敗"
                    );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "取得使用者相關資料 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 確認使用者與其主管是否存在於BPM
        /// </summary>
        /// <param name="userId">使用者代碼</param>
        /// <returns>API回應結果，包含驗證成功或失敗訊息</returns>
        /// <remarks>
        /// 此方法會檢查兩項：
        /// 1. 使用者本身是否存在於BPM流程審查階層表
        /// 2. 使用者的主管是否存在於BPM流程審查階層表
        /// 只有當兩者都存在時，才會回傳成功
        /// </remarks>
        public async Task<string?> CheckUserAndManager(string userId)
        {
            using var activity = _activitySource.StartActivity("Service-CheckUserAndManager");
            try
            {
                // 查詢使用者本身
                var user = await _IAMNCFlowLib.GetThisFlowUserInformation(userId, true);
                if (user == null)
                {
                    return "BPM流程審查階層表查無填表人資料，請查明後再處理!";
                }

                // 查詢主管
                var manager = await _IAMNCFlowLib.GetThisFlowUserInformation(userId, false);
                if (manager == null)
                {
                    return "查無填表人BPM流程審查主管資料，請查明後再處理!";
                }

                return string.Empty;
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "確認使用者與其主管是否存在於BPM 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 取得系統列表
        /// </summary>
        /// <returns>系統選項清單（包含系統代碼與名稱）</returns>
        public async Task<List<OptionDto>> GetSystemList()
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetSystemList",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetSystemList");
                        var data = await _repository.GetSystemList();

                        var result = data?
                        .Select(x => new OptionDto
                        {
                            Value = x.AP_ID,
                            Label = x.AP_NAME
                        })
                        .ToList() ?? new List<OptionDto>();

                        return result;
                    },
                    "取得系統列表完成",
                    "取得系統列表失敗"
                );
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 取得系統詳細資訊
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <returns>系統實體資料，若不存在則回傳null</returns>
        public async Task<SystemEntity?> GetSystemDetail(string systemId)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetSystemDetail",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetSystemDetail");
                        return await _repository.GetSystemDetail(systemId);
                    },
                    "取得系統詳細資訊完成",
                    "取得系統詳細資訊失敗"
                );
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 取得分區別列表
        /// </summary>
        /// <returns>分區別選項清單（包含分區代碼與名稱）</returns>
        /// <remarks>
        /// 從PXXT系統查詢分區別資料（SubSys="PXX", DataType="908"）
        /// </remarks>
        public async Task<List<OptionDto>> GetBranchCodeList()
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetBranchCodeList",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        //Todo: PXX 908 也是分區碼，但先用IAM試試看
                        //var temp = await _repository.tempPxxtCode("PXX", "908");
                        //return temp?.Select(x => new OptionDto
                        //{
                        //    Value = x.CODE,
                        //    Label = x.CODE_CNAME
                        //}).ToList() ?? new List<OptionDto>();
                        var pxxtCodesEntities = await _pxxtCodeRepository.GetPxxtCodesAsync("IAM", "527");

                        return pxxtCodesEntities?.Select(x => new OptionDto
                        {
                            Value = x.CODE,
                            Label = x.CODE_CNAME
                        }).ToList() ?? new List<OptionDto>();
                    },
                    "取得分區別列表完成",
                    "取得分區別列表失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "呼叫GetPxxtCode API失敗");
                throw;
                //try
                //{
                //    var temp = await _repository.tempPxxtCode("PXX", ["908"]);
                //    var result = temp?.Select(x => new OptionDto
                //    {
                //        Value = x.CODE,
                //        Label = x.CODE_CNAME
                //    }).ToList() ?? new List<OptionDto>();

                //    return result;
                //}
                //catch (Exception dbEx)
                //{
                //    _nLogger.Error(dbEx, "從資料庫查詢失敗");
                //    return new List<OptionDto>();
                //}
            }
        }

        /// <summary>
        /// 取得使用者類別
        /// </summary>
        /// <returns>使用者類別清單</returns>
        /// <remarks>
        /// 從PXXT系統查詢使用者類別清單（SubSys="IAM", DataType="004"）
        /// </remarks>
        public async Task<List<OptionDto>> GetUserKindList()
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetUserKindList",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        //var temp = await _repository.tempPxxtCode("IAM", "004");
                        //return temp?.Select(x => new OptionDto
                        //{
                        //    Value = x.CODE,
                        //    Label = x.CODE_CNAME
                        //}).ToList() ?? new List<OptionDto>();

                        var pxxtCodesEntities = await _pxxtCodeRepository.GetPxxtCodesAsync("IAM", "004");

                        return pxxtCodesEntities?
                        .Select(x => new OptionDto
                        {
                            Value = x.CODE,
                            Label = x.CODE_CNAME
                        }).ToList() ?? new List<OptionDto>();
                    },
                    "取得使用者類別完成",
                    "取得使用者類別失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetUserKindList 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 取得組室別類別
        /// </summary>
        /// <returns>使用者類別清單</returns>
        /// <remarks>
        /// 從PXXT系統查詢使用者類別清單（SubSys="IAM", DataType="002"）
        /// </remarks>
        public async Task<List<OptionDto>> GetOrganizationTypeList(string systemId = null)
        {
            using var activity = _activitySource.StartActivity("Service-GetOrganizationTypeList");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetOrgTypeList",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        //var temp = await _repository.tempPxxtCode("IAM", "002");
                        //return temp?.Select(x => new OptionDto
                        //{
                        //    Value = x.CODE,
                        //    Label = x.CODE_CNAME
                        //}).ToList() ?? new List<OptionDto>();

                        var organizationTypeEntity = await _pxxtCodeRepository.GetPxxtCodesAsync("IAM", "002");

                        return organizationTypeEntity?
                        // .Where(x=>x.CODE !="2")  //不要有2-組室 2026/6/24
                        .Select(x => new OptionDto
                        {                            
                            Value = x.CODE,
                            Label = x.CODE_CNAME
                        }).ToList() ?? new List<OptionDto>();
                    },
                    "取得組室別類別完成",
                    "取得組室別類別失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetUserKindList 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 取得審查級別下拉選單資料
        /// </summary>
        /// <returns></returns>
        public async Task<List<OptionDto>> GetExmLevelDropdown()
        {
            using var activity = _activitySource.StartActivity("Service-GetExmLevelDropdown");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetExmLevelDropdown",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        //var temp = await _repository.tempPxxtCode("IAM", "990");
                        //return temp?.Select(x => new OptionDto
                        //{
                        //    Value = x.CODE,
                        //    Label = x.CODE_CNAME
                        //}).ToList() ?? new List<OptionDto>();

                        var pxxtCodesEntities = await _pxxtCodeRepository.GetPxxtCodesAsync("IAM", "990");

                        var opList = new List<OptionDto>();
                        opList = pxxtCodesEntities?.Select(x => new OptionDto
                        {
                            Value = x.CODE,
                            Label = x.CODE_CNAME
                        }).ToList() ?? new List<OptionDto>();

                        opList.Add(new OptionDto
                        {
                            Value = "Z",
                            Label = "結束流程"
                        });

                        return opList;
                    },
                    "取得審查級別下拉選單資料完成",
                    "取得審查級別下拉選單資料失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetExmLevelDropdown 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 取得申請表單類別下拉選單資料
        /// </summary>
        /// <returns></returns>
        public async Task<List<OptionDto>> GetFormTypeDropdown()
        {
            using var activity = _activitySource.StartActivity("Service-GetFormTypeDropdown");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetFormTypeDropdown",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        //var temp = await _repository.tempPxxtCode("IAM", "510");
                        //return temp?.Select(x => new OptionDto
                        //{
                        //    Value = x.CODE,
                        //    Label = x.CODE_CNAME
                        //}).ToList() ?? new List<OptionDto>();
                        var pxxtCodesEntities = await _pxxtCodeRepository.GetPxxtCodesAsync("IAM", "510");

                        return pxxtCodesEntities?.Select(x => new OptionDto
                        {
                            Value = x.CODE,
                            Label = x.CODE_CNAME
                        }).ToList() ?? new List<OptionDto>();
                    },
                    "取得申請表單類別下拉選單資料完成",
                    "取得申請表單類別下拉選單資料失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetFormTypeDropdown 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 確認系統代碼是否存在
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <returns>true(存在)/false(不存在)</returns>
        public async Task<bool> CheckSystemIdExists(string systemId)
        {
            using var activity = _activitySource.StartActivity("Service-CheckSystemIdExists");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-CheckSystemIdExists",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("CheckSystemIdExists");

                        return await _repository.CheckSystemIdExists(systemId);
                    },
                    "確認系統代碼是否存在完成",
                    "確認系統代碼是否存在失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "CheckSystemIdExists 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 確認申請單是否可刪除
        /// </summary>
        /// <param name="applyNo">申請單號碼</param>
        /// <returns>包含是否可刪除及錯誤訊息的元組</returns>
        /// <remarks>
        /// 判斷邏輯：
        /// 1. 查無申請單流程資料 → 無法刪除
        /// 2. 流程已進入審查階段 (REVIEW_ORDER != "A0" 或 NEXT_REVIEW_ORDER == "Z") → 無法刪除
        /// 3. 流程尚未進入審查階段 (REVIEW_ORDER == "A0" 且 NEXT_REVIEW_ORDER != "Z") → 可刪除
        /// </remarks>
        public async Task<(bool CanDelete, string ErrorMsg)> CheckApplicationDeletable(string applyNo)
        {
            using var activity = _activitySource.StartActivity("Service-CheckApplicationDeletable");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-CheckApplicationDeletable",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("CheckApplicationDeletable");
                        var data = await _repository.GetApplicationLastReview(applyNo);

                        // 狀況1：查無資料
                        if (data == null)
                        {
                            return (false, "查無申請單流程資料，無法刪除");
                        }

                        var reviewOrder = data.REVIEW_ORDER?.ToString();
                        var nextReviewOrder = data.NEXT_REVIEW_ORDER?.ToString();

                        // 狀況2：有資料但無法刪除
                        if (!(reviewOrder == "A0" && nextReviewOrder != "Z"))
                        {
                            return (false, "流程已進入審查階段，禁止刪除");
                        }

                        // 狀況3：有資料且可刪除
                        return (true, string.Empty);
                    },
                    "確認申請單是否可刪除完成",
                    "確認申請單是否可刪除失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "CheckApplicationDeletable 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 取得專案角色類別
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <returns>角色類別清單，若無資料則回傳null</returns>
        public async Task<List<string>?> GetRoleKindList(string systemId)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetRoleKindList",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetRoleKindList");
                        var data = await _repository.GetRoleKinds(systemId);

                        if (data.Any())
                        {
                            return data.ToList();
                        }

                        return null;
                    },
                    "取得專案角色類別完成",
                    "取得專案角色類別發生失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetRoleKindList 發生例外: {0}", ex.ToString());
                throw;

            }
        }

        /// <summary>
        /// 取得單一片語
        /// </summary>
        /// <param name="applyType">申請類型</param>
        /// <returns>片語選項（若無符合條件則回傳空物件）</returns>
        /// <remarks>
        /// 從IAM系統的523片語代碼中，根據申請類型篩選並回傳第一筆符合條件的片語
        /// </remarks>
        public async Task<OptionDto?> GetPhrase(string applyType)
        {
            using var activity = _activitySource.StartActivity("Service-GetPhrase");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetPhrase",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetPhrase");
                        //string sysSub = "IAM";
                        //string[] dataType = { "523" };
                        //var entities = await _apiService.PxxtCodeQry(sysSub, dataType);
                        //var options = FilterPhraseOptions(entities, applyType);
                        //return options.FirstOrDefault() ?? new OptionDto();

                        //var temp = await _repository.tempPxxtCode("IAM", "523");


                        var temp = await _pxxtCodeRepository.GetPxxtCodesAsync("IAM", "523");

                        return FilterPhraseOptions(temp, applyType).FirstOrDefault();

                        //return temp?
                        //    .Where(x => x.CODE != null &&
                        //                x.CODE.Length >= 2 &&
                        //                x.CODE[1] == applyType.First())
                        //    .Select(x => new OptionDto
                        //    {
                        //        Value = x.CODE,
                        //        Label = x.CODE_CNAME
                        //    })
                        //    .FirstOrDefault();
                    },
                    "取得單一片語完成",
                    "取得單一片語失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetPhrase 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 取得片語列表
        /// </summary>
        /// <param name="applyType">申請類型</param>
        /// <returns>符合申請類型的片語選項清單</returns>
        /// <remarks>
        /// 從IAM系統的523片語代碼中，根據申請類型篩選出所有符合條件的片語
        /// </remarks>
        public async Task<List<OptionDto>?> GetPhraseList(string applyType)
        {
            using var activity = _activitySource.StartActivity("Service-GetPhraseList");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetPhraseList",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetPhraseList");
                        //var temp = await _repository.tempPxxtCode("IAM", "523");
                        var temp = await _pxxtCodeRepository.GetPxxtCodesAsync("IAM", "523");
                        return temp?.Where(x => x.CODE != null && x.CODE.Length >= 2 && x.CODE[1] == applyType.First())
                        .Select(x => new OptionDto
                        {
                            Value = x.CODE,
                            Label = x.CODE_CNAME
                        })
                        .ToList();
                    },
                    "取得片語列表完成",
                    "取得片語列表失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetPhraseList 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 取得功能階層結構資料
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="includeRoot">是否包含根節點，預設為false</param>
        /// <returns>功能實體集合</returns>
        public async Task<IEnumerable<FunctionEntity?>> GetFunctionHierarchyData(string systemId, bool includeRoot = false)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetFunctionHierarchyData",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetFunctionHierarchyData, SystemId={SystemId}, IncludeRoot={IncludeRoot}",
                            systemId, includeRoot);
                        return await _repository.GetFunctionHierarchyData(systemId, includeRoot);
                    },
                    "取得功能階層資料完成",
                    "取得功能階層資料失敗"
                );
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 確認功能權利是否存在
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="functionId">功能權利代碼</param>
        /// <returns>true(存在)/false(不存在)</returns>
        public async Task<bool> CheckFunctionExists(string systemId, string functionId)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-CheckFunctionExists",
                    _nLogger,
                        _activitySource,
                        async () =>
                        {
                            _nLogger.Info("CheckFunctionExists");

                            return await _repository.CheckFunctionExists(systemId, functionId);
                        },
                        "確認功能權利是否存在完成",
                        "確認功能權利是否存在失敗"
                    );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "CheckFunctionExists 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 確認角色是否存在
        /// </summary>
        /// <param name="apId">系統代碼</param>
        /// <param name="roleId">角色代碼</param>
        /// <param name="ouId">組室別代碼</param>
        /// <returns>true(存在)/false(不存在)</returns>
        public async Task<bool> CheckRoleExists(string apId, string roleId, string ouId)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-CheckRoleExists",
                    _nLogger,
                        _activitySource,
                        async () =>
                        {
                            _nLogger.Info("CheckRoleExists");

                            return await _repository.CheckRoleExists(apId, roleId, ouId);
                        },
                        "確認角色是否存在完成",
                        "確認角色是否存在失敗"
                    );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "CheckRoleExists 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 確認角色功能是否存在
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="roleId">角色代碼</param>
        /// <param name="functionId">功能代碼</param>
        /// <returns>true(存在)/false(不存在)</returns>
        public async Task<bool> CheckRoleFunctionExists(string systemId, string roleId, string functionId)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-CheckRoleFunctionExists",
                    _nLogger,
                        _activitySource,
                        async () =>
                        {
                            _nLogger.Info("CheckRoleFunctionExists");

                            return await _repository.CheckRoleFunctionExists(systemId, roleId, functionId);
                        },
                        "確認角色功能是否存在",
                        "確認角色功能是否存在"
                    );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "CheckRoleFunctionExists 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 取得組室別列表
        /// </summary>
        /// <param name="branchCode">分區別代碼</param>
        /// <returns>所有組室別代碼與名稱，若無資料則回傳空陣列</returns>
        public async Task<List<OptionDto>> GetOrganizationList(string branchCode)
        {
            using var activity = _activitySource.StartActivity("Service-GetSystemInfo");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetOrganizationList",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetOrganizationList");
                        var data = await _repository.GetOrganizationList(branchCode);

                        var result = data?
                        .Select(x => new OptionDto
                        {
                            Value = x.OU_ID,
                            Label = x.OU_NAME
                        })
                        .ToList() ?? new List<OptionDto>();

                        return result;
                    },
                    "取得組室別列表完成",
                    "取得組室別列表失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetOrganizationList 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 取得組織單位選擇列表
        /// </summary>
        /// <param name="branchCode">分區別代碼</param>
        /// <returns>所有組室別代碼與名稱，若無資料則回傳空陣列</returns>
        public async Task<List<OptionDto>> GetSelectOuList(string branchCode, string ouId)
        {
            using var activity = _activitySource.StartActivity("Service-GetSystemInfo");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetSelectOuList",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetSelectOuList");
                        var data = await _repository.GetSelectOuList(branchCode, ouId);

                        var result = data?
                        .Select(x => new OptionDto
                        {
                            Value = x.OU_ID,
                            Label = x.OU_NAME
                        })
                        .ToList() ?? new List<OptionDto>();

                        return result;
                    },
                    "取得組織單位選擇列表完成",
                    "取得組織單位選擇列表失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetSelectOuList 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 取得主管列表
        /// </summary>
        /// <param name="branchCode">分區別代碼</param>
        /// <param name="ouId">組織單位代碼</param>
        /// <returns>主管列表，若無資料則回傳空陣列</returns>
        public async Task<ApiResponseVM<List<MgrInfoEntity>>> GetSupervisorList(string branchCode, string? ouId)
        {
            using var activity = _activitySource.StartActivity("Service-GetSupervisorList");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetSupervisorList",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetSupervisorList");
                        var data = await _repository.GetSupervisorList(branchCode, ouId);
                        return ApiResponseVM<List<MgrInfoEntity>>.Ok("Success", data);
                    },
                    "取得主管列表完成",
                    "取得主管列表失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetSupervisorList 發生例外: {0}", ex.ToString());
                throw;
            }
        }
        /// <summary>
        /// 取得已選取使用者列表
        /// </summary>
        /// <param name="branchCode">申請單號</param>
        /// <returns>所有已選取使用者代碼與名稱，若無資料則回傳空陣列</returns>
        public async Task<List<SelectedUserListEntity>> GetSelectedUserList(string applyNo)
        {
            using var activity = _activitySource.StartActivity("Service-GetSelectedUserList");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetSelectedUserList",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetSelectedUserList");
                        var result = await _repository.GetSelectedUserList(applyNo);

                        return result;
                    },
                    "取得已選取使用者列表完成",
                    "取得已選取使用者列表失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetSelectedUserList 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 上傳檔案
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<CreateFileResponse>> UploadFiles(CreateFileQuery query)
        {
            try
            {
                string errorMsg = string.Empty;
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-UploadFiles",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("Service-UploadFiles");

                        var manager = await _managerFactory.CreateFileAccessManagerAsync();

                        //本機無法實作 先註解
                        CreateFileResponse response = await manager.CreateFile(query);
                        if (response.RtnCode != "00")
                        {
                            errorMsg = $"檔案上載失敗，錯誤代碼：{response.RtnCode} {response.Message}";
                            _nLogger.Error(errorMsg);
                            return ApiResponseVM<CreateFileResponse>.Fail(errorMsg);
                        }

                        return ApiResponseVM<CreateFileResponse>.Ok("Success", response);
                    },
                    "上載檔案成功",
                    "上載檔案失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "Service-UploadFiles 發生例外: {0}", ex.ToString());
                return ApiResponseVM<CreateFileResponse>.Fail("Service-UploadFiles : " + ex.ToString());
            }
        }

        /// <summary>
        /// 下載檔案
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<GetFileResponse>> GetFiles(FileDownloadQuery query)
        {
            try
            {
                string errorMsg = string.Empty;
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetFiles",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("Service-GetFiles");

                        var manager = await _managerFactory.CreateFileAccessManagerAsync();

                        GetFileResponse response = await manager.GetFile(query);
                        if (response.RtnCode != "00")
                        {
                            errorMsg = $"檔案下載失敗，錯誤代碼：{response.RtnCode}";
                            _nLogger.Error(errorMsg);
                            return ApiResponseVM<GetFileResponse>.Fail(errorMsg);
                        }

                        return ApiResponseVM<GetFileResponse>.Ok("Success", response);
                    },
                    "下載檔案成功",
                    "下載檔案失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "Service-GetFiles 發生例外: {0}", ex.ToString());
                return ApiResponseVM<GetFileResponse>.Fail("Service-GetFiles : " + ex.ToString());
            }
        }

        /// <summary>
        /// 取得使用者同單位人員列表
        /// </summary>
        /// <param name="orgBranchCode">資料所在分區別</param>
        /// <param name="orgOuId">使用者隸屬單位</param>
        /// <param name="branchCode">填表人原屬分區別代號</param>
        /// <param name="userId">查詢使用者代號</param>
        /// <param name="searchMethod">查詢使用者方式</param>
        /// <returns></returns>
        public async Task<List<UserWithOrgIdDto>> GetUsersOfSameUnitByUnit(string orgBranchCode, List<string> orgOuId, string? branchCode = null, string? userId = null, string? searchMethod = null)
        {
            using var activity = _activitySource.StartActivity("Service-GetUsersOfSameUnitByUnit");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetUsersOfSameUnitByUnit",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetUsersOfSameUnitByUnit");
                        var request = new UsersOfSameUnitByQuery
                        {
                            branchCode = branchCode,
                            orgOuID = orgOuId,
                            submitBranchCode = orgBranchCode,
                            userId = userId,
                            searchMethod = searchMethod
                        };
                        var data = await _repository.GetUsersOfSameUnitByUnit(request);

                        var result = data?
                        .Select(x => new UserWithOrgIdDto
                        {
                            OuId = x.OU_ID,
                            UserId = x.USER_ID,
                            UserName = x.USER_NAME
                        })
                        .ToList() ?? new List<UserWithOrgIdDto>();

                        return result;
                    },
                    "取得使用者同單位人員列表完成",
                    "取得使用者同單位人員列表失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetUsersOfSameUnitByUnit 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 取得醫療子系統列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<OptionDto>> GetSystemCodeList()
        {
            using var activity = _activitySource.StartActivity("Service-GetSystemCodeList");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetBranchCodeList",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        //var temp = await _repository.tempPxxtCode("PXX", "986");
                        //return temp?.Select(x => new OptionDto
                        //{
                        //    Value = x.CODE,
                        //    Label = x.CODE_CNAME
                        //}).ToList() ?? new List<OptionDto>();

                        var pxxtCodesEntities = await _pxxtCodeRepository.GetPxxtCodesAsync("PXX", "986");
                        return pxxtCodesEntities?.Select(x => new OptionDto
                        {
                            Value = x.CODE,
                            Label = x.CODE_CNAME
                        }).ToList() ?? new List<OptionDto>();
                    },
                    "取得醫療子系統列表成功",
                    "取得醫療子系統列表失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetSystemCodeList 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 取得作業代碼列表
        /// </summary>
        /// <param name="syscode">子系統代號</param>
        /// <returns></returns>
        public async Task<List<OptionDto>> GetProcCodeList(string busCode)
        {
            using var activity = _activitySource.StartActivity("Service-GetProcCodeList");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetProcCodeList",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        var procCodeEntityies = await _repository.GetSubFunction(busCode);

                        return procCodeEntityies?.Select(x => new OptionDto
                        {
                            Value = x.FUN_ID,
                            Label = x.FUN_NAME
                        }).ToList() ?? new List<OptionDto>();
                    },
                    "取得作業代碼列表完成",
                    "取得作業代碼列表失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetProcCodeList 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 查詢使用者已授權的角色和功能
        /// 對應VB功能: IAMICommonLib.QueryIamiRelUsrRol
        /// </summary>
        /// <param name="query">已授權查詢參數</param>
        /// <returns>使用者資訊和授權項目</returns>
        public async Task<AuthorizedRoleFunUserDto> GetAuthorizedRoleFunUser(AuthorizedRoleFunQuery query)
        {
            using var activity = _activitySource.StartActivity("Service-GetAuthorizedRoleFunUser");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetAuthorizedRoleFunUser",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info($"GetAuthorizedRoleFunUser - BranchCode: {query.BranchCode}, UserId: {query.UserIds}, " +
                                     $"OuId: {query.OuIds}, SystemId: {query.SystemId}, IdEnable: {query.IdEnable}, EDate: {query.EDate}");


                        //var userInfoTask = _repository.GetUserInfo(query.UserIds, query.OuIds, query.BranchCode);
                        var authorizedItems = await _repository.QueryAuthorizedItems(query);
                        var appliedItemsBySystem = authorizedItems.GroupBy(r => r.SYSTEM_CODE)
                        .Select(systemGroup => new AuthorizedItemDto
                        {
                            SystemId = systemGroup.Key,
                            Roles = systemGroup
                            .Where(r => r.ROLE_FUN_TYPE == "R")
                            .Select(r => new OptionDto
                            {
                                Value = r.CODE,
                                Label = r.CNAME
                            }).ToList(),
                            Functions = systemGroup.Where(r => r.ROLE_FUN_TYPE == "F").Select(r => new OptionDto
                            {
                                Value = r.CODE,
                                Label = r.CNAME
                            })
                            .ToList()
                        })
                        .OrderBy(s => s.SystemId)
                        .ToList();

                        var result = new AuthorizedRoleFunUserDto()
                        {
                            AuthorizedItems = appliedItemsBySystem,
                        };

                        _nLogger.Info($"QueryAuthorizedRoleFun - 完成查詢");

                        return result;
                    });
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, $"QueryAuthorizedRoleFun 失敗 - BranchCode: {query.BranchCode}, UserId: {query.UserIds}");
                throw;
            }
        }

        /// <summary>
        /// 取得完整審查流程資訊
        /// </summary>
        /// <param name="applyNo">申請單編號</param>
        /// <returns></returns>
        public async Task<ApiResponseVM<List<ReviewStepDto>>> GetFullReviewFlowByKey(string applyNo)
        {
            using var activity = _activitySource.StartActivity("Service-GetFullReviewFlowByKey");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                   "Service-GetFullReviewFlowByKey",
                   _nLogger,
                   _activitySource,
                   async () =>
                   {
                       _nLogger.Info("GetFullReviewFlowByKey");
                       var data = await _IAMNCFlowLib.GetFullReviewFlowByKey(applyNo);

                       if (data == null)
                       {
                           return ApiResponseVM<List<ReviewStepDto>>.Ok("查無相關流程", null);
                       }

                       return ApiResponseVM<List<ReviewStepDto>>.Ok("Success", data);
                   },
                   "完成取得完整審查流程資訊成功",
                   "取得完整審查流程資訊發生失敗"
               );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetFullReviewFlowByKey 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// tempPxxtCode（對應 IAM_LoadingUser）
        /// </summary>
        public async Task<List<OptionDto>?> tempPxxtCode(string subSys, string dataType, string? code = null)
        {
            using var activity = _activitySource.StartActivity("Service-tempPxxtCode");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-tempPxxtCode",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("tempPxxtCode");
                        var temp = await _repository.tempPxxtCode(subSys, dataType, code);
                        return temp?.Select(x => new OptionDto
                        {
                            Value = x.CODE,
                            Label = x.CODE_CNAME
                        }).ToList() ?? new List<OptionDto>();
                    },
                    "tempPxxtCode成功",
                    "tempPxxtCode失敗"
                    );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "tempPxxtCode 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// tempPxxtCode（對應 IAM_LoadingUser）
        /// </summary>
        public async Task<List<OptionDto>?> GetPxxtCode(string subSys, string dataType, string? code = null)
        {
            using var activity = _activitySource.StartActivity("Service-GetPxxtCode");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetPxxtCode",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetPxxtCode");
                        var temp = await _pxxtCodeRepository.GetPxxtCodesAsync(subSys, dataType);

                        if (!string.IsNullOrEmpty(code))
                            temp = temp.Where(x => x.CODE == code).ToList();

                        return temp?.Select(x => new OptionDto
                        {
                            Value = x.CODE,
                            Label = x.CODE_CNAME
                        }).ToList() ?? new List<OptionDto>();
                    },
                    "GetPxxtCode成功",
                    "GetPxxtCode失敗"
                    );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetPxxtCode 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// ChangeAllPwdDefault
        /// </summary>
        /// <returns></returns>
        public string HashPassword(string userId)
        {
            using var activity = _activitySource.StartActivity("Service-HashPassword");
            try
            {
                var salt = HashHelper.GenerateSalt();
                return HashHelper.ComputeSha256Hash(userId ?? string.Empty, salt);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "HashPassword 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 取得使用者同單位人員列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<UserWithOrgIdDto>> GetUsersOfSameUnitByUnit(UsersOfSameUnitByQuery query)
        {
            using var activity = _activitySource.StartActivity("Service-GetUsersOfSameUnitByUnit");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetUsersOfSameUnitByUnit",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetUsersOfSameUnitByUnit");
                        var data = await _repository.GetUsersOfSameUnitByUnit(query);

                        var result = data?
                        .Select(x => new UserWithOrgIdDto
                        {
                            OuId = x.OU_ID,
                            UserId = x.USER_ID,
                            UserName = x.USER_NAME
                        })
                        .ToList() ?? new List<UserWithOrgIdDto>();

                        return result;
                    },
                    "取得使用者同單位人員列表完成",
                    "取得使用者同單位人員列表失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetUsersOfSameUnitByUnit 發生例外: {0}", ex.ToString());
                throw;
            }
        }


        /// <summary>
        /// 取得使用者資料
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="ouId"></param>
        /// <param name="branchCode"></param>
        /// <returns></returns>
        public async Task<UserWithOrgIdDto?> GetUserInfo(string userId, string? branchCode, string? ouId)
        {
            using var activity = _activitySource.StartActivity("Service-GetUserInfo");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetUserInfo",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetUserInfo");
                        var data = await _repository.GetUserInfo(userId, branchCode, ouId);

                        if (data != null)
                        {
                            var result = new UserWithOrgIdDto
                            {
                                BranchCode = data.BRANCH_CODE,
                                UserId = data.USER_ID,
                                UserName = data.USER_NAME,
                                OuId = data.OU_ID,
                                OuName = data.OU_NAME
                            };

                            return result;
                        }
                        return null;
                    },
                    "取得使用者資料完成",
                    "取得使用者資料失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetUserInfo 發生例外: {0}", ex.ToString());
                throw;
            }
        }


        /// <summary>
        /// 取得所有角色列表
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <returns></returns>
        public async Task<List<RoleOptionDto>?> GetRoleList(string systemId)
        {
            using var activity = _activitySource.StartActivity("Service-GetRoleList");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetRoleList",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetRoleList");
                        var roleEnties = await _repository.GetRoles(systemId);

                        if (roleEnties != null || roleEnties.Any())
                        {
                            var result = roleEnties.Select(rt => new RoleOptionDto
                            {
                                Value = rt.ROLE_ID,
                                Label = rt.ROLE_NAME,
                                RoleKind = rt.ROLE_KIND
                            }).ToList();

                            return result;
                        }
                        return null;
                    },
                    "取得所有角色成功",
                    "取得所有角色失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetRoleList 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 取得使用者角色列表
        /// </summary>
        /// <param name="userId">使用者代碼</param>
        /// <param name="branchCode">分區別代碼</param>
        /// <returns></returns>
        public async Task<ApiResponseVM<List<RoleOptionDto>>> GetRoleListById(string userId, string branchCode)
        {
            using var activity = _activitySource.StartActivity("Service-GetRoleListById");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetRoleListById",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetRoleListById - UserId: {UserId}, BranchCode: {BranchCode}", userId, branchCode);
                        var roleEntities = await _repository.GetRoleListById(userId, branchCode);

                        if (roleEntities != null && roleEntities.Any())
                        {
                            var result = roleEntities.Select(rt => new RoleOptionDto
                            {
                                Value = rt.AP_ID,
                                Label = rt.ROLE_ID,
                                RoleKind  = rt.ROLE_KIND
                            }).ToList();

                            return ApiResponseVM<List<RoleOptionDto>>.Ok("Success", result);
                        }
                        return ApiResponseVM<List<RoleOptionDto>>.Ok("查無角色資料", new List<RoleOptionDto>());
                    },
                    "取得使用者角色列表成功",
                    "取得使用者角色列表失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetRoleListById 發生例外 - UserId: {UserId}, BranchCode: {BranchCode}, Error: {Error}", userId, branchCode, ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 取得系統預設角色
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <returns></returns>
        public async Task<List<RoleOptionDto>?> GetDefaultRoles(string systemId)
        {
            using var activity = _activitySource.StartActivity("Service-GetDefaultRoles");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetDefaultRoles",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetDefaultRoles");
                        var roleEnties = await _repository.GetDefaultRoles(systemId);

                        if (roleEnties != null || roleEnties.Any())
                        {
                            var result = roleEnties.Select(rt => new RoleOptionDto
                            {
                                Value = rt.ROLE_ID,
                                Label = rt.ROLE_NAME,
                                RoleKind = rt.ROLE_KIND
                            }).ToList();

                            return result;
                        }
                        return null;
                    },
                    "取得系統預設角色成功",
                    "取得系統預設角色失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetDefaultRoles 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 取得角色明細
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <returns></returns>
        public async Task<List<RoleDetailOptionDto>?> GetRoleDetail(string systemId, string roleKind, string roleId, string branchCode)
        {
            using var activity = _activitySource.StartActivity("Service-GetRoleDetail");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                            "Service-GetRoleDetail",
                            _nLogger,
                            _activitySource,
                            async () =>
                            {
                                _nLogger.Info("GetRoleDetail");
                                var roleEnties = await _repository.GetRoles(systemId, roleKind, roleId);

                                if (roleEnties != null && roleEnties.Any())
                                {
                                    var result = new List<RoleDetailOptionDto>();
                                    var orgList = (await _repository.GetOrganizationList(branchCode)).ToList();

                                    foreach (var rt in roleEnties)
                                    {
                                        string? mgrOuName = null;
                                        if (!string.IsNullOrEmpty(rt.MGR_OU_ID))
                                        {
                                            mgrOuName = orgList.FirstOrDefault(o => o.OU_ID == rt.MGR_OU_ID)?.OU_NAME ?? "";
                                        }

                                        string? createOuName = null;
                                        string? createOuId = null;
                                        if (!string.IsNullOrEmpty(rt.CREATE_USER_ID))
                                        {
                                            // 先查詢 user 的 OU_ID
                                            var userInfo = await _repository.GetUserInfo(rt.CREATE_USER_ID, branchCode, null);
                                            createOuId = userInfo?.OU_ID;
                                            if (!string.IsNullOrEmpty(createOuId))
                                            {
                                                createOuName = orgList.FirstOrDefault(o => o.OU_ID == createOuId)?.OU_NAME ?? "";
                                            }
                                        }

                                        result.Add(new RoleDetailOptionDto
                                        {
                                            Value = rt.ROLE_ID,
                                            Label = rt.ROLE_NAME,
                                            RoleKind = rt.ROLE_KIND,
                                            RoleDesc = rt.ROLE_DESC,
                                            MgrOuId = rt.MGR_OU_ID,
                                            MgrOuName = mgrOuName,
                                            CreateOuId = rt.CREATE_USER_ID,
                                            CreateOuName = createOuName
                                        });
                                    }
                                    return result;
                                }
                                return null;
                            },
                            "取得所有角色明細成功",
                            "取得所有角色明細失敗"
                        );
                //using var activity = _activitySource.StartActivity("Service-GetRoleDetail");
                //try
                //{
                //    return await TraceHelper.Log_RunWithTracingAndLogAsync(
                //        "Service-GetRoleDetail",
                //        _nLogger,
                //        _activitySource,
                //        async () =>
                //        {
                //            _nLogger.Info("GetRoleDetail");
                //            var roleEnties = await _repository.GetRoles(systemId);


                //            if (roleEnties != null || roleEnties.Any())
                //            {
                //                var ouMapping = (await _repository.GetOrganizationList(branchCode)).ToList();
                //                var result = roleEnties.Select(rt =>
                //                {
                //                    string? mgrOuName = null;
                //                    if (!string.IsNullOrEmpty(rt.MGR_OU_ID))
                //                    {
                //                        mgrOuName = ouMapping.FirstOrDefault(o => o.OU_ID == rt.MGR_OU_ID)?.OU_NAME ?? "";
                //                    }

                //                    string? createOuName = null;
                //                    if (!string.IsNullOrEmpty(rt.CREATE_USER_ID))
                //                    {
                //                        // 這裡假設 GetUserInfo 是 async 並回傳 UserWithOrgIdDto
                //                        var userInfo = await GetUserInfo(rt.CREATE_USER_ID, branchCode);
                //                        createOuName = userInfo?.OuName ?? "";
                //                    }
                //                    return new RoleDetailOptionDto
                //                    {
                //                        Value = rt.ROLE_ID,
                //                        Label = rt.ROLE_NAME,
                //                        RoleKind = rt.ROLE_KIND,
                //                        RoleDesc = rt.ROLE_DESC,
                //                        //MgrOuId = rt.MGR_OU_ID,
                //                        //MgrOuName = 
                //                        CreateOuId = rt.CREATE_USER_ID,
                //                        CreateOuName
                //                    };
                //                }).ToList();

                //                return result;
                //            }
                //            return null;
                //        },
                //        "取得所有角色明細成功",
                //        "取得所有角色明細失敗"
                //    );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetRoleList 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 篩選片語選項
        /// </summary>
        /// <param name="entities">PxxtCode實體清單</param>
        /// <param name="applyType">申請類型</param>
        /// <returns>篩選後的選項清單</returns>
        /// <remarks>
        /// 根據申請類型篩選符合條件的片語選項，條件包括：
        /// 1. CODE長度至少3碼
        /// 2. 第1碼必須為'0'或轉換後的表單類型首碼
        /// 3. 第2碼必須為申請類型
        /// 4. 第3、4碼必須為"00"
        /// </remarks>
        private List<OptionDto> FilterPhraseOptions(List<PxxtCodeEntity> entities, string applyType)
        {
            string convFormType = FormTypeHelper.ToConvFormType(applyType);
            return entities
                .Where(x =>
                    (x.CODE != null) &&
                    (x.CODE.Length >= 3) &&
                    (new[] { '0', convFormType[0] }.Contains(x.CODE[0])) &&
                    (x.CODE[1].ToString() == applyType) &&
                    (x.CODE.Substring(2, 2) == "00")
                )
                .OrderByDescending(x => x.CODE)
                .Select(x => new OptionDto
                {
                    Value = x.CODE ?? string.Empty,
                    Label = x.CODE_CNAME ?? string.Empty
                })
                .ToList();
        }

        /// <summary>
        /// 取得主管
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<ApplySupervisorInfoEntity?> GetApplicantSupervisor(string userId)
        {
            using var activity = _activitySource.StartActivity("Service-ApplicantSupervisorInfoEntity");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-ApplicantSupervisorInfoEntity",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("ApplicantSupervisorInfoEntity");
                        var result = await _repository.GetApplicantSupervisor(userId);

                        if (result != null)
                        {
                            if (!string.IsNullOrEmpty(result.MgrId))
                            {
                                return result;
                            }
                            else
                            {
                                return null;
                            }
                        }
                        return null;
                    },
                    "取得使用者資料完成",
                    "取得使用者資料失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetUserInfo 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 取得Router資訊
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<List<RouterInfoByChildrenDto>>> GetRouterInfo(LoginUserInfoQuery query)
        {
            using var activity = _activitySource.StartActivity("Service-RouterInfoByChildrenDto");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-RouterInfoByChildrenDto", 
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("RouterInfoByChildrenDto");

                        var funtionsList = await _repository.GetLoginUserFuntionInfo(query, "1");
                        var permissionsList = await _repository.GetButtonPermissionInfo(query, "1");

                        var childrenList = new List<RouterInfoByChildrenDto>();
                        foreach (var item in funtionsList)
                        {
                            var KeepAlive = false;
                            var ModuleCode = "";

                            var permissionsInfo = permissionsList.Where(x => x.FunId.StartsWith(item.FunId)).ToList();

                            var component = item.FunId;

                            if (component.Length > 3)
                            {
                                if (component.Substring(item.FunId.Length - 3, 1) == "S")
                                {
                                    component = component.Substring(0, item.FunId.Length - 3);
                                }
                            }

                            childrenList.Add(CreateChildren(
                                item.SysCode,
                                item.RoleId,
                                item.FunId,
                                component + item.PrgPath,
                                item.FunId,
                                item.FunName,
                                KeepAlive,
                                item.FunVisible == "Y" ? true : false,
                                ModuleCode,
                                permissionsInfo));
                        }

                        List<RouterInfoByChildrenDto> sortedChildrenList = childrenList.OrderBy(c => c.RoleId)
                                                                                       .ThenBy(c => c.Name).ToList(); 
                        
                        
                        return ApiResponseVM<List<RouterInfoByChildrenDto>>.Ok("Success", sortedChildrenList);
                    },
                    "取得Router資訊完成",
                    "取得Router資料失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "RouterInfoByChildrenDto 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        // <summary>
        /// 取得Role Function 資訊
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<List<RouterInfoByChildrenDto>>> GetRoleFunctionInfo(LoginUserInfoQuery query)
        {
            using var activity = _activitySource.StartActivity("Service-RouterInfoByChildrenDto");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-RouterInfoByChildrenDto",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                    _nLogger.Info("RouterInfoByChildrenDto");

                    var funtionsList = await _repository.GetLoginUserFuntionInfo(query, "1");
                        List<ButtonPermissionInfoDto> permissionsInfo = new List<ButtonPermissionInfoDto>();  //await _repository.GetButtonPermissionInfo(query, "1");

                    var childrenList = new List<RouterInfoByChildrenDto>();
                    foreach (var item in funtionsList)
                    {
                        var KeepAlive = false;
                        var ModuleCode = "";

                        //var permissionsInfo = permissionsList.Where(x => x.FunId.StartsWith(item.FunId)).ToList();

                        var component = item.FunId;

                        if (component.Length > 3)
                        {
                            if (component.Substring(item.FunId.Length - 3, 1) == "S")
                            {
                                component = component.Substring(0, item.FunId.Length - 3);
                            }
                        }

                        childrenList.Add(CreateChildren(
                            item.SysCode,
                            item.RoleId,
                            item.FunId,
                            component + item.PrgPath,
                            item.FunId,
                            item.FunName,
                            KeepAlive,
                            item.FunVisible == "Y" ? true : false,
                            ModuleCode,
                            permissionsInfo));
                        }

                        List<RouterInfoByChildrenDto> sortedChildrenList = childrenList.OrderBy(c => c.RoleId)
                                                                                       .ThenBy(c => c.Name).ToList();


                        return ApiResponseVM<List<RouterInfoByChildrenDto>>.Ok("Success", sortedChildrenList);
                    },
                    "取得Router資訊完成",
                    "取得Router資料失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "RouterInfoByChildrenDto 發生例外: {0}", ex.ToString());
                throw;
            }
        }


        /// <summary>
        /// 取得Router資訊
        /// </summary>
        /// <param name ="roleId"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<List<RoleFunBtnInfoDto>>> GetRoleInfoByRoleId(string roleId)
        {
            using var activity = _activitySource.StartActivity("Service-GetRoleInfoByRoleId");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetRoleInfoByRoleId",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetRoleInfoByRoleId");

                        var funtionsList = await _repository.GetFuntionInfoByRoleId(roleId, "1");
                        var permissionsList = await _repository.GetButtonPermissionInfoByRoleId(roleId, "1");

                        var childrenList = new List<RoleFunBtnInfoDto>();
                        foreach (var item in funtionsList)
                        {

                            var SysCode = "IAM";

                            var permissionsInfo = permissionsList.Where(x => x.FunId.StartsWith(item.FunId)).ToList();

                            var funId = item.FunId;
                            
                            var component = item.FunId;

                            if (component.Length > 3)
                            {
                                if (component.Substring(item.FunId.Length - 3, 1) == "S")
                                {
                                    component = component.Substring(0, item.FunId.Length - 3);
                                }
                            }

                        childrenList.Add(CreateRoleFunBtnInfo(                                
                                item.FunId,
                                item.FunName,
                                component + item.PrgPath,
                                item.FunId,
                                item.FunName,                              
                                item.FunVisible == "Y",                                
                                permissionsInfo));
                        }

                        return ApiResponseVM<List<RoleFunBtnInfoDto>>.Ok("Success", childrenList);
                    },
                    "取得Role資訊完成",
                    "取得Role資料失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetRoleInfoByRoleId 發生例外: {0}", ex.ToString());
                throw;
            }
        }



        /// <summary>
        /// Router結構組成
        /// </summary>
        /// <param name="roleId"></param>
        /// <param name="path"></param>
        /// <param name="component"></param>
        /// <param name="name"></param>
        /// <param name="title"></param>
        /// <param name="keepAlive"></param>
        /// <param name="hideInMenu"></param>
        /// <param name="moduleCode"></param>
        /// <param name="permissionsData"></param>
        /// <returns></returns>
        private static RouterInfoByChildrenDto CreateChildren(
            string sysCode,
            string roleId,
            string path,
            string component,
            string name,
            string title,
            bool keepAlive,
            bool hideInMenu,
            string? moduleCode,
            List<ButtonPermissionInfoDto>? permissionsData
            )
        {
            try
            {
                var list = new List<string>();
                foreach (var item in permissionsData)
                {
                    list.Add(item.BtnId);
                }

                return new RouterInfoByChildrenDto
                {
                    SysCode = sysCode,
                    RoleId = roleId,
                    Path = path,
                    Component = component,
                    Name = name,
                    Meta = new MetaInfoDto
                    {
                        Title = title,
                        KeepAlive = keepAlive,
                        HideInMenu = hideInMenu,
                        ModuleCode = moduleCode,
                        PermissionsInfo = list
                    }
                };
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "CreateChildren 發生例外: {0}", ex.ToString());
                throw;
            }
        }


        // <summary>
        /// RoleFunBtnInfo結構組成
        /// </summary>
        /// <param name="funId"></param>
        /// <param name="path"></param>
        /// <param name="component"></param>
        /// <param name="name"></param>
        /// <param name="title"></param>
        /// <param name="keepAlive"></param>
        /// <param name="visible"></param>
        /// <param name="moduleCode"></param>
        /// <param name="permissionsData"></param>
        /// <returns></returns>
        private static RoleFunBtnInfoDto CreateRoleFunBtnInfo(
            string sysCode,
            string funId,
            string name,
            string path,
            string type,                          
            bool visible,           
            List<ButtonPermissionInfoDto>? permissionsData
            )
        {
            try
            {
                var list = new List<string>();
                foreach (var item in permissionsData)
                {
                    list.Add(item.BtnId);
                }

                return new RoleFunBtnInfoDto
                {
                    SysCode = sysCode,
                    FunId = funId,
                    Name = name,
                    Type = type,
                    PrgPath = path,
                    Visiable = visible ? "Y" : "N",
                    PermissionsInfo = list
                };
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "CreateRoleFunBtnInfo 發生例外: {0}", ex.ToString());
                throw;
            }
        }


        /// <summary>
        /// 取得檔案內容
        /// </summary>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        /// <exception cref="FileNotFoundException"></exception>
        private RouterInfoOptions LoadRouterInfo()
        {
            try
            {
                var pathFromEnv = Environment.GetEnvironmentVariable("RouterFilePath");
                if (string.IsNullOrWhiteSpace(pathFromEnv))
                {
                    throw new InvalidOperationException("Environment variable 'RouterFilePath' is null or empty.");
                }

                var basePath = Path.IsPathRooted(pathFromEnv) ? pathFromEnv : Path.Combine(_env.ContentRootPath, pathFromEnv);

                var filePath = Path.Combine(basePath, "routerSetting.json");

                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException($"routerSetting.json not found. FullPath = {filePath}", filePath);
                }

                var json = File.ReadAllText(filePath);
                var dict = JsonSerializer.Deserialize<Dictionary<string, RouterModuleInfo>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();

                return new RouterInfoOptions { RouterInfo = dict };
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// 取得印表機群組
        /// </summary>
        /// <returns>分區別選項清單（包含分區代碼與名稱）</returns>
        /// <remarks>
        /// 從PXXT系統查詢分區別資料（SubSys="PXX", DataType="908"）
        /// </remarks>
        public async Task<List<OptionDto>> GetPrinterGroupList(string branchCode)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetBranchCodeList",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        //var temp = await _repository.tempPxxtCode("PXX", "908");
                        //return temp?.Select(x => new OptionDto
                        //{
                        //    Value = x.CODE,
                        //    Label = x.CODE_CNAME
                        //}).ToList() ?? new List<OptionDto>();

                        //Todo: 這邊檢查看要不要使用"IRS" "101"
                        var pxxtCodesEntities = await _pxxtCodeRepository.GetPxxtCodesAsync("IAM", "998");

                        var list = pxxtCodesEntities.Where(x => x.BRANCH_CODE == branchCode).ToList();

                        return list?.Select(x => new OptionDto
                        {
                            Value = x.CODE ,
                            Label = x.CODE_CNAME
                        }).ToList() ?? new List<OptionDto>();
                    },
                    "取得印表機群組完成",
                    "取得印表機群組失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "呼叫GetPxxtCode API失敗");
                throw;
                //try
                //{
                //    var temp = await _repository.tempPxxtCode("PXX", ["908"]);
                //    var result = temp?.Select(x => new OptionDto
                //    {
                //        Value = x.CODE,
                //        Label = x.CODE_CNAME
                //    }).ToList() ?? new List<OptionDto>();

                //    return result;
                //}
                //catch (Exception dbEx)
                //{
                //    _nLogger.Error(dbEx, "從資料庫查詢失敗");
                //    return new List<OptionDto>();
                //}
            }
        }

        /// <summary>
        /// 取得子系統代號
        /// </summary>
        /// <param name="systemCode">系統代碼</param>
        /// <returns></returns>
        public async Task<ApiResponseVM<IEnumerable<string>>> GetFunctionsBusCode(string systemCode)
        {
            using var activity = _activitySource.StartActivity("Service-GetFunctionsBusCode");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetFunctionsBusCode",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        var functionsEntity = await _repository.GetFunctionsBusCode(systemCode);
                        var functions = functionsEntity.ToList();

                        return ApiResponseVM<IEnumerable<string>>.Ok("Success", functions);
                    },
                    "取得子系統代號成功",
                    "取得子系統代號失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetFunctionsBusCode 發生例外: {0}", ex.ToString());
                throw;
            }
        }

         


    }
}
