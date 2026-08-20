using Med3Core.IAMNC.Business.EF.Mappers;
using Med3Core.IAMNC.Business.EF.Mappers.Common;
using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
 
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC2010;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC2020;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.IAMNC1031;
using Med3Core.IAMNC.Business.Queries.IAMNC2010;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Domain.Entity.IAMNC2010;
using Med3Core.IAMNC.Domain.Entity.ReviewFlow;
using Med3Core.IAMNC.Domain.Enums;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Log.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR.Protocol;
using NLog;
using System;
using System.Data;
using System.Diagnostics;
using System.Text;
using static Med3Core.IAMNC.Business.Models.Common.ErrorCodes;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Med3Core.IAMNC.Business.EF.Service
{
    /// <summary>
    /// IAMNC2010N01 使用者功能權利申請服務
    /// </summary>
    /// <remarks>
    /// 此服務負責處理使用者功能權利申請的相關業務邏輯，包含：
    /// 1. 申請單初始化資料準備
    /// 2. 權責角色查詢與驗證
    /// 3. 申請單的新增與提交
    /// 4. 申請類別與片語處理
    /// 5. 使用者資訊查詢與驗證
    /// </remarks>
    public class IAMNC2010N01Service : IIAMNC2010Service
    {
        private readonly IIAMNCFlowLibRepository _IAMNCFlowLibRepository;
        private readonly IIAMNCFlowLibService _IAMNCFlowLib;
        private readonly IIAMCommonService _commonService;
        private readonly IIAMNC2010N01Repository _repository;
        private readonly IIAMCommonRepository _commonRepository;

        private readonly IUserInfoServiceHelper _userInfoServiceHelper;
        private readonly IDateExtentions _dateExtentions;
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private static readonly ActivitySource _activitySource = new("IAMNC2010N01Service");

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="IAMNCFlowLibRepository">IAMNC流程庫資料庫存取介面</param>s
        /// <param name="repository">IAMNC2010N01資料庫存取介面</param>
        /// <param name="commonService">IAM共用服務介面</param>
        /// <param name="IAMNCFlowLib">IAMNC流程庫服務介面</param>
        /// <param name="IAMCommon">IAM共用資料庫存取介面</param>
        /// <param name="userInfoServiceHelper">使用者資訊服務輔助介面</param>
        public IAMNC2010N01Service(IIAMCommonRepository commonRepository, IDateExtentions dateExtentions, IIAMNCFlowLibRepository IAMNCFlowLibRepository, IIAMNC2010N01Repository repository, IIAMCommonService commonService, IIAMNCFlowLibService IAMNCFlowLib, IIAMCommonRepository IAMCommon, IUserInfoServiceHelper userInfoServiceHelper)
        {
            _commonRepository = commonRepository;
            _dateExtentions = dateExtentions;
            _IAMNCFlowLibRepository = IAMNCFlowLibRepository;
            _repository = repository;
            _commonService = commonService;
            _IAMNCFlowLib = IAMNCFlowLib;
            _userInfoServiceHelper = userInfoServiceHelper;
        }

        /// <summary>
        /// 初始化IAMNC2010N01頁面所需資料
        /// </summary>
        /// <param name="loginContext">使用者識別碼</param>
        /// <returns>包含系統代碼列表、分區別列表及登入者資訊的回應物件</returns>
        /// <remarks>
        /// 此方法負責載入頁面初始化所需的基礎資料：
        /// 1. 取得系統代碼列表
        /// 2. 取得分區別列表
        /// 3. 取得登入使用者的資訊
        /// 所有資料會並行查詢以提升效能
        /// </remarks>
        public async Task<ApiResponseVM<IAMNC2010InitDataDto>> InitData(LoginContext loginContext)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-InitData",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("InitData");

                        var systemListTask = _commonService.GetSystemList();
                        var branchCodeListTask = _commonService.GetBranchCodeList();
                        var systemId = "MED3";
                        var roleKindTask = _commonService.GetRoleKindList(systemId);

                        // 取得登入者資訊
                        var userInfoTask = _IAMNCFlowLib.GetThisFlowUserInformation(loginContext.UserId, true);

                        await Task.WhenAll(systemListTask, branchCodeListTask, userInfoTask, roleKindTask);

                        var systemList = await systemListTask;
                        var branchCodeList = await branchCodeListTask;
                        var userInfoResult = await userInfoTask;
                        var roleKindData = await roleKindTask;

                        var roleKindList = roleKindData
                            .Select(x => new OptionDto { Label = x, Value = x })
                            .ToList();

                        var loginUserInfo = FlowUserInfoMapper.MapFrom(userInfoResult);

                        var result = new IAMNC2010InitDataDto
                        {
                            SystemList = systemList,
                            BranchCodeList = branchCodeList,
                            UserInfo = loginUserInfo,
                            RoleKindList = roleKindList
                        };

                        return ApiResponseVM<IAMNC2010InitDataDto>.Ok("Success", result);
                    },
                    "取得 IAMNC Loading 所需資料完成",
                    "取得 IAMNC Loading 所需資料失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "InitData 發生例外: {0}", ex.ToString());
                return ApiResponseVM<IAMNC2010InitDataDto>.Fail("取得 IAMNC Loading 所需資料失敗 : " + ex.ToString());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="systemId"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<List<OptionDto>>> RoleKindGet(string systemId)
        {
            using var activity = _activitySource.StartActivity("Service-RoleKindGet");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-RoleKindGet",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("RoleKindGet");

                        var roleKindData = await _commonService.GetRoleKindList(systemId);
                        if (roleKindData == null)
                        {
                            return ApiResponseVM<List<OptionDto>>.Ok(ErrorCodes.Role.NO_DATA, null);
                        }

                        var result = roleKindData
                            .Select(x => new OptionDto { Label = x, Value = x })
                            .ToList();

                        return ApiResponseVM<List<OptionDto>>.Ok("Success", result);
                    },
                    "取得角色類別所需資料完成",
                    "取得角色類別所需資料失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "RoleKindGet 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 點擊變更建立角色功能權利定義
        /// </summary>
        public async Task<ApiResponseVM<RadioBtnApplyTypeU>> RadioButtonRemoveAction(string systemId, string applyType, string roleKind, string submitOuId)
        {
            using var activity = _activitySource.StartActivity("Service-RadioButtonRemoveAction");

            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                   "Service-RadioButtonRemoveAction",
                   _nLogger,
                   _activitySource,
                   async () =>
                   {
                       _nLogger.Info("RadioButtonRemoveAction");

                       // 讀取權責角色清單資料
                       var authorityRoleListTask = _repository.GetAuthorityRoleList(systemId, roleKind, submitOuId);
                       // 取得單一片語
                       var pharseTask = _commonService.GetPhrase(applyType);

                       await Task.WhenAll(authorityRoleListTask, pharseTask);

                       var authorityRoleData = await authorityRoleListTask;
                       var pharse = await pharseTask;

                       var roleKindOptionList = authorityRoleData
                           .Where(x => !string.IsNullOrWhiteSpace(x.ROLE_KIND))
                           .Select(x => x.ROLE_KIND!)
                           .Distinct()
                           .Select(x => new OptionDto { Value = x, Label = x })
                           .ToList();

                       var authorityRoleList = authorityRoleData
                           .Where(x => !string.IsNullOrWhiteSpace(x.ROLE_ID) && !string.IsNullOrWhiteSpace(x.ROLE_KIND))
                           .Select(x => new RoleOptionDto
                           {
                               Value = x.ROLE_ID,
                               Label = x.ROLE_NAME,
                               RoleKind = x.ROLE_KIND
                           })
                           .ToList();

                       var result = new RadioBtnApplyTypeU
                       {
                           Phase = pharse,
                           RoleKindList = roleKindOptionList,
                           AuthorityRoleList = authorityRoleList
                       };

                       return ApiResponseVM<RadioBtnApplyTypeU>.Ok("Success", result);
                   },
                   "讀取權責角色清單資料與申請原因完成",
                   "讀取權責角色清單資料與申請原因失敗"
               );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "RadioButtonRemoveAction 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 點擊變更建立角色功能權利定義
        /// </summary>
        public async Task<ApiResponseVM<RadioBtnApplyTypeU>> RadioButtonAddAction(string systemId, string applyType)
        {
            using var activity = _activitySource.StartActivity("Service-RadioButtonAddAction");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-RadioButtonAddAction",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("RadioButtonAddAction");

                        if (applyType == "A")
                        {
                            // 取得單一片語
                            var singlePhaseTask = _commonService.GetPhrase(applyType);
                            // 取得角色種類列表
                            var roleKindsTask = _commonService.GetRoleKindList(systemId);
                            // 取得角色

                            await Task.WhenAll(singlePhaseTask, roleKindsTask);

                            var singlePhase = await singlePhaseTask;
                            var roleKindList = await roleKindsTask;

                            if (singlePhase == null)
                            {
                                return ApiResponseVM<RadioBtnApplyTypeU>.Fail(Common.PHASE_NOT_FOUND);
                            }

                            if (roleKindList == null || roleKindList.Count == 0)
                            {
                                return ApiResponseVM<RadioBtnApplyTypeU>.Ok(Role.KIND_NOT_FOUND);
                            }


                            var result = new RadioBtnApplyTypeU
                            {
                                Phase = singlePhase,
                            };

                            return ApiResponseVM<RadioBtnApplyTypeU>.Ok("Success", result);
                        }
                        else
                        {
                            var message = string.Format(Common.TYPE_NOT_SUPPORT, applyType);
                            return ApiResponseVM<RadioBtnApplyTypeU>.Fail(message);
                        }
                    },
                    "RadioButtonAddAction 所需資料完成",
                    "RadioButtonAddAction 所需資料失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "RadioButtonAddAction 發生例外: {0}", ex.ToString());
                throw;
            }
        }


        /// <summary>
        /// 取得首層目錄下拉選單
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <returns></returns>
        /// VB: IAMCommonLib.IAM_GetCodeInfo("$FUNCTION$", "002", SystemId, ...) 
        public async Task<ApiResponseVM<List<OptionDto>>> GetFirstFolders(string systemId)
        {
            using var activity = _activitySource.StartActivity("Service-GetFirstFolders");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetFirstFolders",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        var firstFolders = await _repository.GetFirstFolders(systemId);
                        var result = firstFolders.Select(ff => new OptionDto
                        {
                            Value = ff.FUN_ID,
                            Label = ff.FUN_NAME,
                        }).ToList();

                        return ApiResponseVM<List<OptionDto>>.Ok("成功", result);
                    },
                    "取得首層目錄下拉選單完成",
                    "取得首層目錄下拉選單失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetFirstFolders 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="query"></param>
        /// <param name="loginContext"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<List<FunctionDto>>> GetFunctionsByParent(AvailableFunctionsQuery query, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-GetFunctionsByParent");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetFunctionsByParent",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        // 步驟 1: 查詢功能清單
                        var resultFunctionsList = await GetFunctionsFromRepository(query);

                        // 步驟 2: 查詢角色授權功能（保留以備後用）
                        var authorizedFunctionIds = await GetAuthorizedFunctionIds(query);

                        // 步驟 3: 分區權限過濾
                        resultFunctionsList = FilterFunctionsByBranch(resultFunctionsList, loginContext);

                        // 步驟 4: 查詢組織清單映射
                        var ouMap = await GetOrganizationMap(loginContext.BranchCode);

                        // 步驟 5: 查詢功能按鈕權限
                        var functionButtonMap = await GetFunctionButtonMap(resultFunctionsList, query.SystemId);

                        // 步驟 6: 轉換為 DTO
                        var functionDtos = ConvertToFunctionDtos(resultFunctionsList, loginContext, ouMap, functionButtonMap);

                        return ApiResponseVM<List<FunctionDto>>.Ok("成功", functionDtos);
                    },
                    "取得程式代碼明細完成",
                    "取得程式代碼明細失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetFunctionsByParent 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        #region GetFunctionsByParent 輔助方法

        /// <summary>
        /// 步驟 1: 從 Repository 查詢功能清單
        /// </summary>
        private async Task<List<FunctionEntity>> GetFunctionsFromRepository(AvailableFunctionsQuery query)
        {
            var resultFunctions = await _repository.GetFunctionsByParent(query.SystemId, query.FirstFolderId);
            return resultFunctions.ToList();
        }

        /// <summary>
        /// 步驟 2: 查詢角色已授權的功能 ID 清單
        /// </summary>
        private async Task<HashSet<string>?> GetAuthorizedFunctionIds(AvailableFunctionsQuery query)
        {
            if (string.IsNullOrEmpty(query.RoleId))
            {
                return null;
            }

            var authorizedFunctions = await _repository.GetCurrentRoleFunctionMapping(
                query.SystemId, null, query.RoleId);
            var authorizedFunctionIds = authorizedFunctions.Select(f => f.FUN_ID).ToHashSet();

            _nLogger.Info("角色授權功能查詢: RoleId={RoleId}, 已授權功能數={Count}",
                query.RoleId, authorizedFunctionIds.Count);

            return authorizedFunctionIds;
        }

        /// <summary>
        /// 步驟 3: 根據分區權限過濾功能清單
        /// </summary>
        private List<FunctionEntity> FilterFunctionsByBranch(List<FunctionEntity> functions, LoginContext loginContext)
        {
            var isHeadquarters = string.IsNullOrWhiteSpace(loginContext.BranchCode) || loginContext.BranchCode == "0";

            if (isHeadquarters)
            {
                return FilterHeadquartersFunctions(functions);
            }

            return FilterBranchFunctions(functions, loginContext.BranchCode);
        }

        /// <summary>
        /// 步驟 3.1: 本局人員過濾（排除分區專用功能）
        /// </summary>
        private List<FunctionEntity> FilterHeadquartersFunctions(List<FunctionEntity> functions)
        {
            var beforeCount = functions.Count;
            var filtered = functions.Where(f => f.TARGET_USER_MARK != "B").ToList();

            if (beforeCount != filtered.Count)
            {
                _nLogger.Info("本局人員過濾分區專用功能: 過濾前={Before}, 過濾後={After}, 過濾數={Filtered}",
                    beforeCount, filtered.Count, beforeCount - filtered.Count);
            }

            return filtered;
        }

        /// <summary>
        /// 步驟 3.2: 分區人員過濾（排除本局專用功能及不符合組室別的功能）
        /// </summary>
        private List<FunctionEntity> FilterBranchFunctions(List<FunctionEntity> functions, string branchCode)
        {
            if (!int.TryParse(branchCode, out int branchNum))
            {
                return functions;
            }

            char branchLetter = (char)('A' + branchNum);
            _nLogger.Info("分區代碼轉換: BranchCode={BranchCode}, BranchLetter={BranchLetter}",
                branchCode, branchLetter);

            var beforeCount = functions.Count;
            var filtered = functions.Where(f => IsFunctionValidForBranch(f, branchLetter)).ToList();

            _nLogger.Info("分區權限過濾: BranchCode={BranchCode}, 過濾前={Before}, 過濾後={After}",
                branchCode, beforeCount, filtered.Count);

            return filtered;
        }

        /// <summary>
        /// 步驟 3.3: 檢查功能是否符合分區權限
        /// </summary>
        private bool IsFunctionValidForBranch(FunctionEntity function, char branchLetter)
        {
            // 過濾本局專用功能
            if (function.TARGET_USER_MARK == "H")
            {
                _nLogger.Debug("過濾本局專用功能: FunctionId={FunctionId}", function.FUN_ID);
                return false;
            }

            var ouIds = new[] {
                function.MGR_OU_ID, function.MGR_OU_ID1, function.MGR_OU_ID2,
                function.MGR_OU_ID3, function.MGR_OU_ID4, function.MGR_OU_ID5,
                function.MGR_OU_ID6
            };

            var validOuIds = ouIds.Where(ouId => !string.IsNullOrWhiteSpace(ouId)).ToList();

            // 所有組室別為空，視為通用功能
            if (validOuIds.Count == 0)
            {
                return true;
            }

            // 檢查是否有組室別首字與分區字母相符
            var hasMatchingOu = validOuIds.Any(ouId => ouId![0] == branchLetter);

            if (!hasMatchingOu)
            {
                _nLogger.Debug("過濾不符合分區的功能: FunctionId={FunctionId}, 組室別={OuIds}, 要求首字={RequiredLetter}",
                    function.FUN_ID, string.Join(",", validOuIds), branchLetter);
            }

            return hasMatchingOu;
        }

        /// <summary>
        /// 步驟 4: 查詢組織清單並建立映射字典
        /// </summary>
        private async Task<Dictionary<string, string>> GetOrganizationMap(string branchCode)
        {
            var ouEntities = await _commonService.GetOrganizationList(branchCode);
            var ouMap = ouEntities
                .Where(x => !string.IsNullOrWhiteSpace(x.Value))
                .GroupBy(x => x.Value)
                .ToDictionary(g => g.Key, g => g.First().Label);

            _nLogger.Debug("組織清單載入完成: 數量={Count}", ouMap.Count);
            return ouMap;
        }

        /// <summary>
        /// 步驟 5: 查詢功能按鈕權限映射
        /// </summary>
        private async Task<Dictionary<string, List<ButtonPermissionsDto>>> GetFunctionButtonMap(
            List<FunctionEntity> functions,
            string systemId)
        {
            var functionIds = functions.Select(f => f.FUN_ID).Distinct().ToList();
            var functionButtonDefinitions = await _commonRepository.GetButtonPermissionsByFunctionIds(
                functionIds, systemId);
            var definitionList = functionButtonDefinitions.ToList();

            _nLogger.Info("查詢功能按鈕權限定義: 功能數={FunctionCount}, 定義數={DefinitionCount}",
                functionIds.Count, definitionList.Count);

            return BuildFunctionButtonMap(definitionList);
        }

        /// <summary>
        /// 步驟 5.1: 建立功能按鈕映射字典
        /// </summary>
        private Dictionary<string, List<ButtonPermissionsDto>> BuildFunctionButtonMap(
            List<FunctionEntityDto> definitions)
        {
            var map = new Dictionary<string, List<ButtonPermissionsDto>>();

            foreach (var def in definitions)
            {
                if (string.IsNullOrEmpty(def.PermissionsId) ||
                    string.IsNullOrEmpty(def.PermissionsName))
                {
                    continue;
                }
                char separator = def.PermissionsId.Contains('|') ? '|' : ',';
                var buttonIdArray = def.PermissionsId.Split(separator);
                var buttonNameArray = def.PermissionsName.Split(separator);

                if (buttonIdArray.Length != buttonNameArray.Length)
                {
                    _nLogger.Warn("功能 {FunId} 的按鈕ID與名稱數量不一致", def.FunId);
                    continue;
                }

                var buttonList = new List<ButtonPermissionsDto>();
                for (int i = 0; i < buttonIdArray.Length; i++)
                {
                    buttonList.Add(new ButtonPermissionsDto
                    {
                        PermissionsId = buttonIdArray[i],
                        PermissionsName = buttonNameArray[i],
                        IsChecked = false
                    });
                }

                map[def.FunId] = buttonList;
            }

            _nLogger.Debug("建立功能按鈕映射字典: 數量={Count}", map.Count);
            return map;
        }

        /// <summary>
        /// 步驟 6: 轉換功能清單為 DTO
        /// </summary>
        private List<FunctionDto> ConvertToFunctionDtos(
            List<FunctionEntity> functions,
            LoginContext loginContext,
            Dictionary<string, string> ouMap,
            Dictionary<string, List<ButtonPermissionsDto>> functionButtonMap)
        {
            var isHeadquarters = string.IsNullOrWhiteSpace(loginContext.BranchCode) || loginContext.BranchCode == "0";

            char? branchLetter = null;
            if (!isHeadquarters && int.TryParse(loginContext.BranchCode, out int branchNum))
            {
                branchLetter = (char)('A' + branchNum);
            }

            return functions
                .OrderBy(f => f.FUN_ID)
                .Select(f => ConvertToFunctionDto(f, isHeadquarters, branchLetter, ouMap, functionButtonMap))
                .ToList();
        }

        /// <summary>
        /// 步驟 6.1: 轉換單一功能為 DTO
        /// </summary>
        private FunctionDto ConvertToFunctionDto(
            FunctionEntity function,
            bool isHeadquarters,
            char? branchLetter,
            Dictionary<string, string> ouMap,
            Dictionary<string, List<ButtonPermissionsDto>> functionButtonMap)
        {
            var allOuIds = new[] {
                function.MGR_OU_ID, function.MGR_OU_ID1, function.MGR_OU_ID2,
                function.MGR_OU_ID3, function.MGR_OU_ID4, function.MGR_OU_ID5,
                function.MGR_OU_ID6
            }.Where(ouId => !string.IsNullOrWhiteSpace(ouId)).ToList();

            var filteredOuIds = FilterOuIds(allOuIds, isHeadquarters, branchLetter, function.FUN_ID);
            var mgrOuList = BuildMgrOuList(filteredOuIds, ouMap);

            // 取得該功能的按鈕清單
            var buttonPermissions = functionButtonMap.TryGetValue(function.FUN_ID, out var buttons)
                ? buttons
                : new List<ButtonPermissionsDto>();

            return new FunctionDto
            {
                FunctionId = function.FUN_ID,
                FunctionName = function.FUN_NAME,
                FunctionDesc = function.FUN_DESC,
                IsSensitiveMark = function.IS_SINGLE_AUTH,
                MgrOuList = mgrOuList,
                PermissionsList = buttonPermissions
            };
        }

        /// <summary>
        /// 步驟 6.2: 過濾組室別清單
        /// </summary>
        private List<string> FilterOuIds(
            List<string> allOuIds,
            bool isHeadquarters,
            char? branchLetter,
            string functionId)
        {
            if (isHeadquarters || !branchLetter.HasValue)
            {
                return allOuIds;
            }

            var filtered = allOuIds.Where(ouId => ouId[0] == branchLetter.Value).ToList();

            if (filtered.Count != allOuIds.Count)
            {
                _nLogger.Debug("組室別過濾: FunctionId={FunctionId}, 原始={Original}, 過濾後={Filtered}",
                    functionId, string.Join(",", allOuIds), string.Join(",", filtered));
            }

            return filtered;
        }

        /// <summary>
        /// 步驟 6.3: 建立組室別選項清單
        /// </summary>
        private List<OptionDto> BuildMgrOuList(List<string> ouIds, Dictionary<string, string> ouMap)
        {
            return ouIds.Select(ouId => new OptionDto
            {
                Value = ouId,
                Label = ouMap.TryGetValue(ouId, out var name) ? name : ouId
            }).ToList();
        }

        #endregion

        /// <summary>
        /// 取得以選取的FunIdList對應的所有Btn
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<List<GetFunctionsByPermissionsDto>>> GetSelectedFunBtn(SelectedFunBtnQuery query)
        {
            using var activity = _activitySource.StartActivity("Service-GetSelectedFunBtn");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetSelectedFunBtn",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("開始查詢角色已授權功能的按鈕權限狀態");

                        // 查詢這些功能在 ICMCO_CODE 中定義的所有按鈕權限
                        var functionButtonDefinitions = await _commonRepository.GetButtonPermissionsByFunctionIds(
                            query.SelectedFunList,
                            query.SystemId);
                        var functionButtonDefinitionList = functionButtonDefinitions.ToList();

                        if (functionButtonDefinitionList.Count == 0)
                        {
                            _nLogger.Warn("找不到功能的按鈕權限定義，SystemId={SystemId}, FunctionCount={Count}",
                                query.SystemId, query.SelectedFunList.Count);
                            return ApiResponseVM<List<GetFunctionsByPermissionsDto>>.Ok("找不到程式按鈕權限定義", new List<GetFunctionsByPermissionsDto>());
                        }

                        _nLogger.Info("查詢到功能按鈕權限定義數: {Count}", functionButtonDefinitionList.Count);

                        var functionDtoList = new List<GetFunctionsByPermissionsDto>();

                        foreach (var functionDef in functionButtonDefinitionList)
                        {
                            var functionDto = new GetFunctionsByPermissionsDto
                            {
                                BusCode = functionDef.BusCode,
                                FunId = functionDef.FunId,
                                FunName = functionDef.FunName
                            };

                            // 處理按鈕權限清單(切割文字)
                            if (!string.IsNullOrEmpty(functionDef.PermissionsId) &&
                                !string.IsNullOrEmpty(functionDef.PermissionsName))
                            {
                                char separator = functionDef.PermissionsId.Contains('|') ? '|' : ',';
                                var buttonIdArray = functionDef.PermissionsId.Split(separator);
                                var buttonNameArray = functionDef.PermissionsName.Split(separator);

                                if (buttonIdArray.Length == buttonNameArray.Length)
                                {
                                    var buttonPermissionList = new List<ButtonPermissionsDto>();

                                    for (int i = 0; i < buttonIdArray.Length; i++)
                                    {
                                        var buttonDto = new ButtonPermissionsDto
                                        {
                                            PermissionsId = buttonIdArray[i],
                                            PermissionsName = buttonNameArray[i],
                                            IsChecked = false // 預設為未勾選
                                        };

                                        buttonPermissionList.Add(buttonDto);
                                    }

                                    functionDto.PermissionsList = buttonPermissionList;
                                }
                                else
                                {
                                    _nLogger.Warn("功能 {FunId} 的按鈕ID與名稱數量不一致，IdCount={IdCount}, NameCount={NameCount}",
                                        functionDef.FunId, buttonIdArray.Length, buttonNameArray.Length);
                                }
                            }

                            functionDtoList.Add(functionDto);
                        }

                        _nLogger.Info("處理功能按鈕權限完成，功能數={FunctionCount}, 總按鈕數={ButtonCount}",
                            functionDtoList.Count,
                            functionDtoList.Sum(f => f.PermissionsList?.Count ?? 0));

                        return ApiResponseVM<List<GetFunctionsByPermissionsDto>>.Ok("Success", functionDtoList);
                    },
                    "查詢程式按鈕權限成功",
                    "查詢程式按鈕權限失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetSelectedFunBtn 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 查詢現行角色與功能權利對照檔資料 SQL110
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="roleKind">角色類別，可為 null</param>
        /// <param name="roleId">角色代碼</param>
        /// <returns>角色已授權程式清單</returns>
        /// <remarks>
        /// 此方法查詢指定角色的功能權限對應關係，包含：
        /// 1. 角色識別碼
        /// 2. 功能清單（含功能代碼、名稱、敏感標記等）
        /// 3. 管理分區代碼及管理組織單位資訊
        /// 回傳結果會依角色分組並取得第一筆資料
        /// </remarks>
        public async Task<ApiResponseVM<RoleFunMappingDetailDto>> GetCurrentRoleFunctionMapping(string systemId, string? roleKind, string roleId, LoginContext loginContext)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetCurrentRoleFunctionMapping",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetCurrentRoleFunctionMapping");

                        var entities = await _repository.GetCurrentRoleFunctionMapping(systemId, roleKind, roleId);
                        var ouEntityies = await _commonService.GetOrganizationList(loginContext.BranchCode);

                        var ouMap = ouEntityies.ToDictionary(x => x.Value, x => x.Label);

                        RoleFunMappingDetailDto result;

                        if (entities != null && entities.Count > 0)
                        {
                            var group = entities.GroupBy(e => e.ROLE_ID).FirstOrDefault();
                            if (group != null)
                            {
                                var first = group.First();

                                // 取得所有功能 ID
                                var functionIds = group
                                    .Where(e => !string.IsNullOrEmpty(e.FUN_ID))
                                    .Select(e => e.FUN_ID)
                                    .Distinct()
                                    .ToList();

                                // 查詢按鈕權限映射
                                Dictionary<string, List<ButtonPermissionsDto>> functionButtonMap = new();
                                if (functionIds.Count > 0)
                                {
                                    var functionButtonDefinitions = await _commonRepository.GetButtonPermissionsByFunctionIds(
                                        functionIds, systemId);
                                    var definitionList = functionButtonDefinitions.ToList();

                                    _nLogger.Info("GetCurrentRoleFunctionMapping 查詢按鈕權限: 功能數={FunctionCount}, 定義數={DefinitionCount}",
                                        functionIds.Count, definitionList.Count);

                                    functionButtonMap = BuildFunctionButtonMap(definitionList);
                                }

                                var functions = group
                                    .Where(e => !string.IsNullOrEmpty(e.FUN_ID))
                                    .Select(e =>
                                    {
                                        // 取得該功能的按鈕清單
                                        var buttonPermissions = functionButtonMap.TryGetValue(e.FUN_ID, out var buttons)
                                            ? buttons
                                            : new List<ButtonPermissionsDto>();

                                        return new FunctionPermissionDetail
                                        {
                                            FunctionId = e.FUN_ID,
                                            FunctionName = e.FUN_NAME,
                                            IsSensitive = e.SENSITIVE_FUN_FLAG == "Y",
                                            MgrBranchCode = e.MGR_BRANCH_CODE,
                                            MgrOuId = e.FUN_MGR_OU_ID,
                                            MgrOuName = ouMap.TryGetValue(e.FUN_MGR_OU_ID ?? string.Empty, out string? value)
                                                ? value
                                                : e.FUN_MGR_OU_ID ?? string.Empty,
                                            FunDesc = e.FUN_DESC,
                                            PermissionsList = buttonPermissions
                                        };
                                    }).ToList();

                                result = new RoleFunMappingDetailDto
                                {
                                    RoleId = group.Key,
                                    RoleKind = first.ROLE_KIND ?? string.Empty,
                                    RoleDesc = first.ROLE_DESC ?? string.Empty,
                                    Functions = functions
                                };
                            }
                            else
                            {
                                result = new RoleFunMappingDetailDto
                                {
                                    RoleId = roleId,
                                    RoleKind = roleKind ?? string.Empty,
                                    RoleDesc = string.Empty,
                                    Functions = new List<FunctionPermissionDetail>()
                                };
                            }
                        }
                        else
                        {
                            result = new RoleFunMappingDetailDto
                            {
                                RoleId = roleId,
                                RoleKind = roleKind ?? string.Empty,
                                RoleDesc = string.Empty,
                                Functions = new List<FunctionPermissionDetail>()
                            };
                        }
                        return ApiResponseVM<RoleFunMappingDetailDto>.Ok("Success", result);
                    },
                    "查詢現行角色與功能權利對照檔完成",
                    "查詢現行角色與功能權利對照檔失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetCurrentRoleFunctionMapping 發生例外: {0}", ex.ToString());
                return ApiResponseVM<RoleFunMappingDetailDto>.Fail("GetCurrentRoleFunctionMapping 失敗 : " + ex.ToString());
            }
        }
        #region 舊完整 GetCustomRoleApplication 暫保留參考
        /// <summary>
        /// 查詢自訂角色功能權限申請單資料
        /// </summary>
        /// <param name="query">查詢條件物件，包含申請日期區間、分頁等資訊</param>
        /// <returns>根據查詢結果數量回傳清單或明細的回應物件</returns>
        /// <remarks>
        /// 此方法根據查詢條件查詢申請單資料，處理邏輯如下：
        /// 1. 若查無資料，回傳提示訊息
        /// 2. 若僅有一筆資料，回傳申請單的完整明細資料（含功能清單）
        /// 3. 若有多筆資料，回傳分頁清單資料
        /// 申請日期會自動移除連字符號以符合資料庫格式
        /// </remarks>


#if false

        public async Task<ApiResponseVM<object>> GetCustomRoleApplication(CustomRoleFunPermissionQuery query, LoginContext loginContext)
        {

            
            // just for Swagger Test 2026-5-8   
             loginContext.BranchCode = "1";
             loginContext.UserId = "B110858";


            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetCustomRoleApplication",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetCustomRoleApplication");

                        // 民國轉西元
                        var applySDate = _dateExtentions.ConvertROCToGregorianString(query.ApplySDate);
                        var applyEDate = _dateExtentions.ConvertROCToGregorianString(query.ApplyEDate);

                        if (applySDate == null)
                        {
                            return ApiResponseVM<object>.ValidationFail(Validation.INVALID_SDATE_FORMAT);
                        }

                        if (applyEDate == null)
                        {
                            return ApiResponseVM<object>.ValidationFail(Validation.INVALID_EDATE_FORMAT);
                        }

                        var entity = new ApplicationsQueryEntity()
                        {
                            BranchCode = loginContext.BranchCode,
                            UserId = loginContext.UserId,
                            ApplyType = query.ApplyType,
                            ApplySDate = applySDate,
                            ApplyEDate = applyEDate,
                            ApplyNo = query.ApplyNo,
                            IsApproved = query.IsApproved,
                            PageIndex = query.PageIndex,
                            PageSize = query.PageSize
                        };

                        var entityData = await _repository.GetCustomRoleApplication(entity);
                        var entities = entityData?.Entity?.ToList() ?? new List<ApplicationListEntity>();
                        var totalCount = entityData?.TotalCount ?? 0;

                        if (totalCount == 0 || entities.Count == 0)
                        {
                            return ApiResponseVM<object>.Ok(SuccessCodes.NO_DATA);
                        }
                        else if (totalCount == 1)
                        {
                            // 單筆資料 - 使用 APPLY_NO 取得完整明細
                            var applyNo = entities[0].APPLY_NO;

                            var data = await GetCustomRoleApplicationCore(applyNo);

                            if (data == null)
                            {
                                return ApiResponseVM<object>.Fail(Role.NO_DATA);
                            }

                            var result = new PagedListDto<CustomRoleApplicationDetailDto>
                            {
                                TotalCount = totalCount,
                                PageIndex = query.PageIndex,
                                Items = [data]
                            };

                            return ApiResponseVM<object>.Ok("Success", result);
                        }
                        else
                        {
                            // 多筆資料 - 回傳列表
                            var users = entities.Select(x => new Dictionary<string, object>
                            {
                                { "SUBMIT_USER_ID", x.SUBMIT_USER_ID },
                                { "SUBMIT_OU_ID", x.SUBMIT_OU_ID },
                                { "SUBMIT_BRANCH_CODE", x.SUBMIT_BRANCH_CODE }
                            });

                            var userInfoList = await _userInfoServiceHelper.GetUserInfos(
                                users
                                , row => row.GetStringOrEmpty("SUBMIT_USER_ID")
                                , row => row.GetStringOrEmpty("SUBMIT_OU_ID")
                                , row => row.GetStringOrEmpty("SUBMIT_BRANCH_CODE")
                                , UserInfoMapper.MapForm);

                            // 取得流程階段和核定註記對照表
                            var reviewOrderOptions = await _commonService.GetExmLevelDropdown();
                            var decideMarkOptions = await _IAMNCFlowLib.GetDecideMarkOptions();

                            // 建立對照字典
                            var reviewOrderMap = reviewOrderOptions.ToDictionary(x => x.Value, x => x.Label);
                            var decideMarkMap = decideMarkOptions.ToDictionary(x => x.Value, x => x.Label);

                            // 使用 Mapper 進行資料轉換 (包含日期格式化與代碼對照)
                            var dataList = ApplicationRecordListMapper.MapFrom(
                                entities,
                                userInfoList,
                                reviewOrderMap,
                                decideMarkMap);

                            var result = new PagedListDto<object>
                            {
                                TotalCount = totalCount,
                                PageIndex = query.PageIndex,
                                Items = dataList.ToList<object>()
                            };

                            return ApiResponseVM<object>.Ok("Success", result);
                        }

                    },
                    "查詢申請主檔資料完成",
                    "查詢申請主檔資料失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetCustomRoleApplication 發生例外: {0}", ex.ToString());
                return ApiResponseVM<object>.Fail("GetCustomRoleApplication 失敗 : " + ex.ToString());
            }
        }

#endif
        #endregion

        #region 新 GetCustomRoleApplication 
        /// <summary>
        /// 查詢自訂角色功能權限申請單資料
        /// </summary>
        /// <param name="query">查詢條件物件，包含申請日期區間、分頁等資訊</param>
        /// <returns>根據查詢結果數量回傳清單或明細的回應物件</returns>
        /// <remarks>
        /// 此方法根據查詢條件查詢申請單資料，處理邏輯如下：
        /// 1. 若查無資料，回傳提示訊息
        /// 2. 若僅有一筆資料，回傳申請單的完整明細資料（含功能清單）
        /// 3. 若有多筆資料，回傳分頁清單資料
        /// 申請日期會自動移除連字符號以符合資料庫格式
        /// </remarks>

        public async Task<ApiResponseVM<object>> GetCustomRoleApplication(CustomRoleFunPermissionQuery query, LoginContext loginContext)
        {
            try
            {

                // just for Swagger Test 2026-5-8   
                //loginContext.BranchCode = "1";
                //loginContext.UserId = "B150441";

                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetCustomRoleApplication",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetCustomRoleApplication");

                        // 呼叫獨立出的查詢方法
                        var (entities, totalCount) = await GetCustomRoleData(query, loginContext);


                        if (totalCount == 0)// || entities.Count == 0)
                        {
                            return ApiResponseVM<object>.Ok(SuccessCodes.NO_DATA);
                        }
                        else if (totalCount == 1)
                        {
                            // 單筆資料 - 使用 APPLY_NO 取得完整明細
                            var firstEntity = entities.FirstOrDefault();
                            if (firstEntity==null)
                            {
                                return ApiResponseVM<object>.Fail(Role.NO_DATA);
                            }

                            var applyNo = firstEntity.APPLY_NO;

                            var data = await GetCustomRoleApplicationCore(applyNo);

                            if (data == null)
                            {
                                return ApiResponseVM<object>.Fail(Role.NO_DATA);
                            }

                            var result = new PagedListDto<CustomRoleApplicationDetailDto>
                            {
                                TotalCount = totalCount,
                                PageIndex = query.PageIndex,
                                Items = [data]
                            };

                            return ApiResponseVM<object>.Ok("Success", result);
                        }
                        else
                        {
                            // 多筆資料 - 回傳列表
                            var users = entities.Select(x => new Dictionary<string, object>
                            {
                                { "SUBMIT_USER_ID", x.SUBMIT_USER_ID },
                                { "SUBMIT_OU_ID", x.SUBMIT_OU_ID },
                                { "SUBMIT_BRANCH_CODE", x.SUBMIT_BRANCH_CODE }
                            });

                            var userInfoList = await _userInfoServiceHelper.GetUserInfos(
                                users
                                , row => row.GetStringOrEmpty("SUBMIT_USER_ID")
                                , row => row.GetStringOrEmpty("SUBMIT_OU_ID")
                                , row => row.GetStringOrEmpty("SUBMIT_BRANCH_CODE")
                                , UserInfoMapper.MapForm);

                            // 取得流程階段和核定註記對照表
                            var reviewOrderOptions = await _commonService.GetExmLevelDropdown();
                            var decideMarkOptions = await _IAMNCFlowLib.GetDecideMarkOptions();

                            // 建立對照字典
                            var reviewOrderMap = reviewOrderOptions.ToDictionary(x => x.Value, x => x.Label);
                            var decideMarkMap = decideMarkOptions.ToDictionary(x => x.Value, x => x.Label);

                            // 使用 Mapper 進行資料轉換 (包含日期格式化與代碼對照)
                            var dataList = ApplicationRecordListMapper.MapFrom(
                                entities,
                                userInfoList,
                                reviewOrderMap,
                                decideMarkMap);

                            var result = new PagedListDto<object>
                            {
                                TotalCount = totalCount,
                                PageIndex = query.PageIndex,
                                Items = dataList.ToList<object>()
                            };

                            return ApiResponseVM<object>.Ok("Success", result);
                        }
                    },

                    "查詢申請主檔資料完成",
                    "查詢申請主檔資料失敗"
                );
            }

            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetCustomRoleApplication 發生例外"); 
               return ApiResponseVM<object>.Fail("GetCustomRoleApplication 失敗");
            }

        }

        #endregion

        #region  匯出角色功能權限申請單資料保留
 

        /// Download 匯出角色功能權限申請單資料
        /// </summary>
        /// <param name="query">查詢條件物件，包含申請日期區間、分頁等資訊</param>
        /// <returns>根據查詢結果數量回傳清單或明細的回應物件</returns>
        /// <remarks>
        public async Task<ApiResponseVM<(byte[] Content, string FileName)?>> DownloadCustomRoleApplication(CustomRoleFunPermissionQuery query, LoginContext loginContext)
        {

            // just for Swagger Test 2026-5-8   
            //loginContext.BranchCode = "1";
            //loginContext.UserId = "B110858";

            try
            {
                using var activity = _activitySource.StartActivity("Service-DownloadCustomRoleApplication");

                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                        "DownloadCustomRoleApplication",
                        _nLogger,
                        _activitySource,
                        async () =>
                        {
                            //1. 取得資料
                            var (entities, totalCount) = await GetCustomRoleData(query, loginContext);


                            if (totalCount == 0)
                            {
                                return ApiResponseVM<(byte[] Content, string FileName)?>.Ok("NoData", null);
                            }
                            //準備StreamWriter
                            string datePart = DateTime.Now.ToString("yyyyMMddHHmmss");
                            int nextSeq = 0; // 待 Call UUIDNext
                            string filename = $"MED_{datePart}{nextSeq:D2}.csv";
                            using var ms = new MemoryStream();
                            var encodingWithBom = new UTF8Encoding(true);
                            using (var writer = new StreamWriter(ms, encodingWithBom))
                            {
                                // 轉換為 CSV 內容
                                writer.Write('\uFEFF');//BOM

                                //標題列
                                await writer.WriteLineAsync("申請單號,申請人ID,申請單位,申請日期,狀態");
                                if (totalCount == 1)
                                {


                                }
                                else
                                {

                                    foreach (var item in entities)
                                    {
                                        //對應資料欄位
                                        await writer.WriteLineAsync($"{item.APPLY_NO},{item.SUBMIT_USER_ID},{item.SUBMIT_OU_ID},{item.APPLY_DATE}");
                                    }
                                }
                            }
                            return ApiResponseVM<(byte[] Content, string FileName)?>.Ok("Success", (ms.ToArray(), filename));

                        },
                        "轉檔 CSV 成功",
                        "轉檔 CSV 失敗"
                 );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "DownloadCustomRoleApplication 發生例外");
                throw new Exception("DownloadCustomRoleApplication 失敗", ex);
            }
        }

 
        #endregion
        /// <summary>
        /// 將查詢自訂角色功能權限申請單資料分出來
        /// </summary>
        /// <param name="query">查詢條件物件，包含申請日期區間、分頁等資訊</param>
        /// <returns>根據查詢結果數量回傳清單或明細的回應物件</returns>
        private async Task<(IEnumerable<ApplicationListEntity> Entities, int TotalCount)> GetCustomRoleData(CustomRoleFunPermissionQuery query, LoginContext loginContext)
        {
            // 民國轉西元 [cite: 2]
            var applySDate = _dateExtentions.ConvertROCToGregorianString(query.ApplySDate);
            var applyEDate = _dateExtentions.ConvertROCToGregorianString(query.ApplyEDate);

            if (applySDate == null || applyEDate == null)
            {
                return (new List<ApplicationListEntity>(), 0);
            }

            var entity = new ApplicationsQueryEntity()
            {
                BranchCode = loginContext.BranchCode,               
        
                UserId = loginContext.UserId,
                ApplyType = query.ApplyType,
                        
                ApplySDate = applySDate,
                ApplyEDate = applyEDate,
                ApplyNo = query.ApplyNo,
                IsApproved = query.IsApproved,
                PageIndex = query.PageIndex,                       
                PageSize = query.PageSize
            };

              var entityData = await _repository.GetCustomRoleApplication(entity);  
              var entities = entityData?.Entity?.ToList() ?? new List<ApplicationListEntity>();
              var totalCount = entityData?.TotalCount ?? 0;

            return (entities, totalCount);
        }
        


        /// <summary>
        /// 
        /// </summary>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<CustomRoleApplicationDetailDto>> GetCustomRoleApplicationDetail(string applyNo)
        {
            using var activity = _activitySource.StartActivity("Service-GetCustomRoleApplicationDetail");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetCustomRoleApplicationDetail",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetCustomRoleApplicationDetail");

                        var result = await GetCustomRoleApplicationCore(applyNo);

                        if (result == null)
                        {
                            return ApiResponseVM<CustomRoleApplicationDetailDto>.Fail(RoleFunction.NO_DATA);
                        }

                        return ApiResponseVM<CustomRoleApplicationDetailDto>.Ok("Success", result);
                    },
                    "查詢角色申請功能權限明細資料完成",
                    "查詢角色申請功能權限明細資料失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetCustomRoleApplicationDetail 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 匯出Role 的資料
        /// </summary>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<(byte[] Content, string FileName)?>> DownloadCustomRoleApplicationDetail(string applyNo)
        {
            using var activity = _activitySource.StartActivity("Service-GetCustomRoleApplicationDetail");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-DownloadCustomRoleApplicationDetail",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("DownloadCustomRoleApplicationDetail");

                        CustomRoleApplicationDetailDto result = await GetCustomRoleApplicationCore(applyNo);

                        if (result == null)
                        {
                            return ApiResponseVM<(byte[] Content, string FileName)?>.Ok("NoData", null);
                        }

                        //準備StreamWriter
                        string datePart = DateTime.Now.ToString("yyyyMMddHHmmss");                        
                        string filename = $"IAM2010_{datePart}.csv";
                        using var ms = new MemoryStream();
                        var encodingWithBom = new UTF8Encoding(true);
                        using (var writer = new StreamWriter(ms, encodingWithBom))
                        {
                            // 轉換為 CSV 內容                           
                            writer.Write('\uFEFF');//BOM
 
                            //標題列
                            await writer.WriteLineAsync($"申請單號:{result.ApplyNo},申請日期:{result.ApplyDate}");


                            //對應資料欄位
                            await writer.WriteLineAsync("功能權利代號,功能權利名稱,功能權利敘述,權屬單位");
                            foreach (var item in result.FunctionList) 
                            {
                                if (item.DataTxtMark == "A" )
                                {
                                    string ouid= item.MgrOuId != null && item.MgrOuId.Count > 0 ? item.MgrOuId[0] : string.Empty;
                                 
                                   await writer.WriteLineAsync($"{item.FunctionId},{item.FunctionName},{item.FunctionDesc},{ouid}");
                                   
                                }
                         
                            }
                            await writer.FlushAsync();

                            
                        }
                        return ApiResponseVM<(byte[] Content, string FileName)?>.Ok("Success", (ms.ToArray(), filename));


                    },
                    "匯出角色申請功能權限明細資料完成",
                    "匯出角色申請功能權限明細資料失敗"
                );
            
            
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "DownloadCustomRoleApplicationDetail 發生例外: {0}", ex.ToString());
                throw;
            }
        }



        /// <summary>
        /// 送出自訂角色功能權限申請單
        /// </summary>
        /// <param name="dto">申請單資料傳輸物件，包含表單類型、申請類型等資訊</param>
        /// <returns>包含申請單號及流程順序的回應物件</returns>
        /// <remarks>
        /// 此方法處理申請單的提交流程：
        /// 1. 取得申請單號
        /// 2. 建立審核流程參數
        /// 3. 取得會簽主管資料
        /// 4. 将申請單資料寫入資料庫
        /// 5. 發送審核通知郵件
        /// 若發送郵件失敗，會回傳錯誤訊息
        /// </remarks>
        public async Task<ApiResponseVM<ApprovalSuccessResponse>> SummitCustomRolePermissionRequest(CustomRoleApprovalRequestDto dto)
        {
            using var activity = _activitySource.StartActivity("Service-SummitCustomRolePermissionRequest");
            try
            {
                var roleExists = await _commonService.CheckRoleExists(dto.SystemId, dto.RoleId, dto.AuthOuId);
                // 確認ROLEID是否重複
                if (dto.ApplyType == "A" && roleExists)
                {
                    return ApiResponseVM<ApprovalSuccessResponse>.ValidationFail(Role.DUPLICATE);
                }

                if (dto.ApplyType == "D" && !roleExists)
                {
                    return ApiResponseVM<ApprovalSuccessResponse>.Fail("角色不存在");
                }

                // 取得申請單號
                string applyNo = await _IAMNCFlowLib.GetApplNo(dto.FormType, dto.ApplyType, dto.BranchCode);

                // 建立流程參數
                var reviewflowParam = await _IAMNCFlowLib.BuildReviewFlowParameter(dto, applyNo);

                string sourceId = GetType().Name.Length >= 9 ? GetType().Name.Substring(0, 9) : GetType().Name;
                reviewflowParam.TxtSourseID = sourceId;

                IEnumerable<FlowUserInfoEntity> manegers = new List<FlowUserInfoEntity>();

                if (dto.JointReviewMark)
                {
                    manegers = await _IAMNCFlowLib.GetJointReviewManagerData(dto.JointReviewOuList);
                }

                await _repository.InsertCustomRolePermissionApplication(applyNo, dto, reviewflowParam, manegers);
                string errorMsg = string.Empty;
                // 發信通知
                var result = await _IAMNCFlowLib.SendReviewMail(applyNo, reviewflowParam, errorMsg);

                result = 0;

                if (result != 0)
                {
                    return ApiResponseVM<ApprovalSuccessResponse>.Ok(errorMsg, null);
                }

                var reviewOrderOptions = await _commonService.GetExmLevelDropdown();
                var reviewOrderMap = reviewOrderOptions.ToDictionary(x => x.Value, x => x.Label);

                string? currentFlowOrderName = null;
                if (!string.IsNullOrEmpty(reviewflowParam.ThisReviewOrder))
                {
                    if (reviewOrderMap.TryGetValue(reviewflowParam.ThisReviewOrder, out var orderName))
                    {
                        if (reviewflowParam.ThisReviewOrder == ReviewFlowKeyEnums.Completed.GetReviewFlowKey())
                        {
                            currentFlowOrderName = orderName;
                        }
                        else
                        {
                            if (reviewflowParam.ThisReviewOrder == ReviewFlowKeyEnums.ApplicantSubmit.GetReviewFlowKey())
                            {
                                currentFlowOrderName = orderName + "待確認";
                            }
                            else
                            {
                                currentFlowOrderName = orderName + "審查中";
                            }
                        }
                    }

                    //if (reviewflowParam.ThisReviewOrder == "Z")
                    //{
                    //    currentFlowOrderName = "結束流程";
                    //}
                    //else if (reviewOrderMap.TryGetValue(reviewflowParam.ThisReviewOrder, out var orderName))
                    //{
                    //    if (reviewflowParam.ThisReviewOrder == "A0")
                    //    {
                    //        currentFlowOrderName = orderName + "待確認";
                    //    }
                    //    else
                    //    {
                    //        currentFlowOrderName = orderName + "審查中";
                    //    }
                    //}
                    //else
                    //{
                    //    currentFlowOrderName = string.Empty;
                    //}
                }

                ApprovalSuccessResponse response = new ApprovalSuccessResponse()
                {
                    ApplyNo = applyNo,
                    ThisFlowOrder = reviewflowParam.ThisReviewOrder,
                    ThisFlowOrderName = currentFlowOrderName
                };

                return ApiResponseVM<ApprovalSuccessResponse>.Ok("Success", response);

            }
            catch (Exception ex)
            {
                return ApiResponseVM<ApprovalSuccessResponse>.Fail("送出(自訂)角色申請單失敗 : " + ex.Message);
            }
        }

        /// <summary>
        /// 根據申請單號刪除自訂角色權限申請單
        /// </summary>
        /// <param name="applyNo">申請單號</param>
        /// <returns>包含刪除結果的回應物件（0表示失敗，非0表示成功）</returns>
        /// <remarks>
        /// 此方法透過申請單號刪除申請單資料，會連同相關的明細資料一併刪除
        /// 刪除成功會回傳影響的資料筆數，失敗則回傳0
        /// </remarks>
        public async Task<ApiResponseVM<int>> DeleteCustomRolePermissionByKey(string applyNo)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-DeleteCustomRolePermissionByKey",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("DeleteCustomRolePermissionByKey");
                        var result = await _IAMNCFlowLibRepository.DeleteApplicationByKey(applyNo);

                        if (result != 0)
                        {
                            return ApiResponseVM<int>.Ok("刪除(自訂)角色申請單", result);
                        }
                        else
                        {
                            return ApiResponseVM<int>.Ok("刪除(自訂)角色申請單失敗", result);
                        }
                    },
                    "刪除(自訂)角色申請單成功",
                    "刪除(自訂)角色申請單失敗"
                 );
            }
            catch (Exception ex)
            {
                return ApiResponseVM<int>.Fail("刪除(自訂)角色申請單：" + ex.ToString());
            }
        }

        public async Task<CustomRoleApplicationDetailDto?> GetCustomRoleApplicationCore(string applyNo)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetRoleDetailCore",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetCustomRoleApplicationCore");

                        var data = await _repository.GetCustomRoleApplicationDetail(applyNo);

                        if (data == null)
                        {
                            return null;
                        }

                        var funDetailsTask = _repository.GetCustomRoleApplicationFun(applyNo);                                             
                        var reviewOrderOptionsTask = _commonService.GetExmLevelDropdown();
                        var decideMarkOptionsTask = _IAMNCFlowLib.GetDecideMarkOptions();
                        var jonintReviewOrderListTaks = _IAMNCFlowLib.GetJonintReviewList(applyNo);

                        // 條件式建立會審清單任務
                        Task<IEnumerable<OrganizationEntity>>? jointReviewListTask = null;
                        if (data.JOINT_REVIEW_MARK == "Y")
                        {
                            jointReviewListTask = _IAMNCFlowLibRepository.GetJointReviewListByKey(applyNo);
                        }

                        var tasksToAwait = jointReviewListTask != null
                        ? new Task[] { funDetailsTask, reviewOrderOptionsTask, decideMarkOptionsTask, jointReviewListTask, jonintReviewOrderListTaks }
                        : new Task[] { funDetailsTask, reviewOrderOptionsTask, decideMarkOptionsTask , jonintReviewOrderListTaks };

                        await Task.WhenAll(tasksToAwait);

                        var funDetails = funDetailsTask.Result;
                        var reviewOrderOptions = reviewOrderOptionsTask.Result;
                        var decideMarkOptions = decideMarkOptionsTask.Result;
                        var jointReviewList = jointReviewListTask?.Result ?? Enumerable.Empty<OrganizationEntity>();
                        var jonintReviewOrderList = jonintReviewOrderListTaks?.Result?? new List<JonintReviewListDto>();

                        var organizationList = await _commonService.GetOrganizationList(data.SUBMIT_BRANCH_CODE);
                        foreach (var item in jonintReviewOrderList)
                        {
                            item.ReviewOuName = organizationList.FirstOrDefault(x => x.Value == item.ReviewOuId)?.Label;
                        }

                        // 建立需要查詢的 users 並去重
                        var usersToQuery = new List<(string UserId, string OuId, string Branch)>
                            {
                                (data.SUBMIT_USER_ID, data.SUBMIT_OU_ID, data.SUBMIT_BRANCH_CODE),
                            };

                        // 去除空 userId 並去重後轉成 GetUserInfos 可接受的格式
                        var distinctUsers = usersToQuery
                            .Where(t => !string.IsNullOrWhiteSpace(t.UserId))
                            .Distinct()
                            .Select(t => new Dictionary<string, object>
                            {
                                    { "USER_ID", t.UserId },
                                    { "OU_ID", t.OuId },
                                    { "BRANCH_CODE", t.Branch }
                            })
                            .ToList();

                        var userInfoList = await _userInfoServiceHelper.GetUserInfos(
                              distinctUsers
                            , row => row.GetStringOrEmpty("USER_ID")
                            , row => row.GetStringOrEmpty("OU_ID")
                            , row => row.GetStringOrEmpty("BRANCH_CODE")
                            , UserInfoMapper.MapForm);

                        // 建立對照字典
                        var reviewOrderMap = reviewOrderOptions.ToDictionary(x => x.Value, x => x.Label, StringComparer.OrdinalIgnoreCase);
                        var decideMarkMap = decideMarkOptions.ToDictionary(x => x.Value, x => x.Label, StringComparer.OrdinalIgnoreCase);

                        // 使用 Mapper 進行資料轉換
                        var result = CustomRoleApplicationDetailMapper.MapFrom(
                            data,
                            funDetails,
                            userInfoList,
                            jointReviewList,
                            jonintReviewOrderList,
                            reviewOrderMap,
                            decideMarkMap);

                        return result;
                    },
                    "取得(自訂)角色申請單明細成功",
                    "取得(自訂)角色申請單明細失敗"
                 );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetCustomRoleApplicationCore 發生例外: {0}", ex.ToString());
                throw;
            }
        }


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
                        var functionsEntity = await _commonRepository.GetFunctionsBusCode(systemCode);
                        var functions = functionsEntity.ToList();

                        return ApiResponseVM<IEnumerable<string>>.Ok("Success", functions);
                    },
                    "取得子系統代碼成功",
                    "取得子系統代碼失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetFunctionsBusCode 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 取得程式按鈕權限
        /// </summary>
        /// <param name="query"></param>
        /// <param name="branchCode"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<object>> GetFunctionsByPermissions(GetFunctionsQuery query, string branchCode)
        {
            using var activity = _activitySource.StartActivity("Service-GetFunctionsByPermissions");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetFunctionsByPermissions",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        var functionsEntity = await _commonRepository.GetFunctionsByPermissions(query, branchCode);
                        var functions = functionsEntity.ToList();
                        if (functions.Count == 0)
                        {
                            return ApiResponseVM<object>.Ok("找不到相關資料", new PagedListDto<GetFunctionsByPermissionsDto>());
                        }


                        int totalCount = functions.Count;
                        var pageIndex = query.PageIndex;
                        var pageSize = query.PageSize;
                        var list = functions.Skip((query.PageIndex - 1) * query.PageSize).Take(query.PageSize).ToList();

                        var funlist = new List<GetFunctionsByPermissionsDto>();
                        foreach (var funitem in list)
                        {
                            var fun = new GetFunctionsByPermissionsDto();

                            fun.BusCode = funitem.BusCode;
                            fun.FunId = funitem.FunId;
                            fun.FunName = funitem.FunName;

                            if (!string.IsNullOrEmpty(funitem.PermissionsId) && !string.IsNullOrEmpty(funitem.PermissionsName))
                            {
                                var btnlist = new List<ButtonPermissionsDto>();

                                char separator = funitem.PermissionsId.Contains('|') ? '|' : ',';
                                var btniditem = funitem.PermissionsId.Split(separator);
                                var btnnameitem = funitem.PermissionsName.Split(separator);
                                if (btniditem.Length == btnnameitem.Length)
                                {
                                    for (int i = 0; i < btniditem.Length; i++)
                                    {
                                        var btn = new ButtonPermissionsDto();
                                        btn.PermissionsId = btniditem[i];
                                        btn.PermissionsName = btnnameitem[i];

                                        btnlist.Add(btn);
                                    }

                                    fun.PermissionsList = btnlist;
                                }
                            }

                            funlist.Add(fun);
                        }

                        var result = new PagedListDto<GetFunctionsByPermissionsDto>
                        {
                            TotalCount = totalCount,
                            PageIndex = pageIndex,
                            Items = funlist
                        };

                        return ApiResponseVM<object>.Ok("Success", result);
                    },
                    "取得程式按鈕權限成功",
                    "取得程式按鈕權限失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetImportInitData 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 取得角色申請按鈕權限資料
        /// </summary>
        /// <param name="query.SystemId"></param>
        /// <param name="query.ApplyNo"></param>
        /// <param name="query.FunctionId"></param>
        /// <param name="query.RoleId"></param>
        /// <param name="query.ButtonId"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<IEnumerable<ButtonReviewDto>>> GetButtonReviewInfo(ButtonReviewQuery query)
        {
            using var activity = _activitySource.StartActivity("Service-GetButtonReviewInfo");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetButtonReviewInfo",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {                       
                        var functionsEntity = await _repository.GetButtonReviewInfo(query);
                        var functions = functionsEntity.ToList();

                        return ApiResponseVM<IEnumerable<ButtonReviewDto>>.Ok("Success", functions);
                    },
                    "取得申請角色按鈕權利資料成功",
                    "取得申請角色按鈕權利資料失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetButtonReviewInfo 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 新增角色申請按鈕權限資料
        /// </summary>
        /// <param name="query.SystemId"></param>
        /// <param name="query.ApplyNo"></param>
        /// <param name="query.FunctionId"></param>
        /// <param name="query.RoleId"></param>
        /// <param name="query.ButtonId"></param>
        /// <param name="loginContext"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<bool>> CreateButtonReviewInfo(ButtonReviewDto query, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-CreateButtonReviewInfo");
            try
            {

                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-CreateButtonReviewInfo",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("CreateButtonReviewInfo");

                        if (query == null || string.IsNullOrWhiteSpace(query.ApplyNo) ||
                          string.IsNullOrWhiteSpace(query.ButtonId) || string.IsNullOrWhiteSpace(query.RoleId) ||
                          string.IsNullOrWhiteSpace(query.SystemId) || string.IsNullOrWhiteSpace(query.FunctionId))
                        {
                            return ApiResponseVM<bool>.ValidationFail(ErrorCodes.Function.NO_DATA);
                        }

                        // 檢查button功能是否存在
                        var isExists = await _repository.CheckButtonReviewExists(query); 
                        if (!isExists) // 不存在則新增
                        {
                            query.TxtUserId= loginContext.UserId;
                            var result= await _repository.CreateButtonReviewInfo(query);
                            return ApiResponseVM<bool>.Ok("Success", result);                            
                        }

                        return ApiResponseVM<bool>.Ok("資料已存在", isExists);
                      
                    },
                    "新增角色申請按鈕權限資料完成",
                    "新增角色申請按鈕權限資料失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "CreateButtonReviewInfo 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 刪除角色申請按鈕權限資料
        /// </summary>
        /// <param name="query.SystemId"></param>
        /// <param name="query.ApplyNo"></param>
        /// <param name="query.FunctionId"></param>
        /// <param name="query.RoleId"></param>
        /// <param name="query.ButtonId"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<bool>> DeleteButtonReviewInfo(ButtonReviewDto query)
        {
            using var activity = _activitySource.StartActivity("Service-DeleteFunction");
            try
            {

                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-DeleteButtonReviewInfo",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("DeleteButtonReviewInfo");

                        if (query == null || string.IsNullOrWhiteSpace(query.ApplyNo) ||
                          string.IsNullOrWhiteSpace(query.ButtonId) || string.IsNullOrWhiteSpace(query.RoleId) ||
                          string.IsNullOrWhiteSpace(query.SystemId) || string.IsNullOrWhiteSpace(query.FunctionId))
                        {
                            return ApiResponseVM<bool>.ValidationFail(ErrorCodes.Function.NO_DATA);
                        }

                        // 檢查功能是否存在
                        var isExists = await _repository.CheckButtonReviewExists(query); ;
                        if (isExists)
                        {
                            var result = await _repository.DeleteButtonReviewInfo(query);
                            return ApiResponseVM<bool>.Ok("Success", result);
                           
                        }
                        return ApiResponseVM<bool>.Ok("資料不存在", isExists);
                      
                    },
                    "刪除角色申請按鈕權限資料完成",
                    "刪除角色申請按鈕權限資料失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "DeleteButtonReviewInfo 發生例外: {0}", ex.ToString());
                throw;
            }
        }
    }
}