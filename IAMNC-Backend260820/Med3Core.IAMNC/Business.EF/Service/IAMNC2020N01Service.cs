using Med3Core.IAMNC.Business.EF.Mappers;
using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC2020;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.Common;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Log.Common.Logging;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using System.Diagnostics;
using static Med3Core.IAMNC.Business.Models.Common.ErrorCodes;

namespace Med3Core.IAMNC.Business.EF.Service
{
    /// <summary>
    /// IAMNC2020N01 使用者角色授權申請服務
    /// </summary>
    /// <remarks>
    /// 此服務負責處理使用者角色授權申請的相關業務邏輯，包含：
    /// 1. 使用者資訊驗證
    /// 2. 角色權限查詢與管理
    /// 3. 申請單的建立、查詢、修改與刪除
    /// </remarks>
    public partial class IAMNC2020N01Service : IIAMNC2020Service
    {
        private readonly IIAMNCFlowLibRepository _IAMNCFlowLibRepository;
        private readonly IIAMNCFlowLibService _IAMNCFlowLib;
        private readonly IIAMCommonService _commonService;
        private readonly IUserInfoServiceHelper _userInfoServiceHelper;
        private readonly IIAMNC2020N01Repository _repository;
        private readonly IDateExtentions _dateExtentions;

        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private static readonly ActivitySource _activitySource = new("IAMNC2020N01Service");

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
        public IAMNC2020N01Service(IDateExtentions dateExtentions, IIAMCommonService commonService, IIAMNCFlowLibRepository IAMNCFlowLibRepository, IIAMCommonService IAMCommonService, IIAMNCFlowLibService IAMNCFlowLib, IIAMCommonRepository IAMCommon, IIAMNC2020N01Repository repository, IOracleDbContext oracleContext, IUserInfoServiceHelper userInfoServiceHelper)
        {
            _dateExtentions = dateExtentions;
            _commonService = commonService;
            _IAMNCFlowLibRepository = IAMNCFlowLibRepository;
            _IAMNCFlowLib = IAMNCFlowLib;
            _repository = repository;
            _userInfoServiceHelper = userInfoServiceHelper;
        }

        #region 初始化

        /// <summary>
        /// 初始化頁面資料
        /// </summary>
        public async Task<ApiResponseVM<UserPermissionApply>> InitData(LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-InitData");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-InitData",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("InitData");

                        // 分區別下拉選單
                        var branchCodeListTask = _commonService.GetBranchCodeList();
                        // 取得系統列表
                        var systemListTask = _commonService.GetSystemList();

                        var loginUserInfoTask = _IAMNCFlowLib.GetThisFlowUserInformation(loginContext.UserId, true);

                        await Task.WhenAll(branchCodeListTask, systemListTask, loginUserInfoTask);

                        var branchCodeList = await branchCodeListTask;
                        var systemList = await systemListTask;
                        var loginUserData = await loginUserInfoTask;

                        if (loginUserData == null)
                        {
                            return ApiResponseVM<UserPermissionApply>.NotFound("查無填表人資料，請查明後再處理!");
                        }

                        var loginUserInfo = FlowUserInfoMapper.MapFrom(loginUserData);

                        var result = new UserPermissionApply()
                        {
                            BranchCodeList = branchCodeList,
                            SystemList = systemList,
                            UserInfo = loginUserInfo
                        };

                        return ApiResponseVM<UserPermissionApply>.Ok("Success", result);
                    },
                    "IAMNC2020 Loading 所需資料完成",
                    "IAMNC2020 Loading 所需資料失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "InitData 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        #endregion

        /// <summary>
        /// 取得同單位使用者
        /// </summary>
        public async Task<ApiResponseVM<List<UserWithOrgIdDto>>> GetUsersOfSameUnitByUnit(UsersOfSameUnitQuery query)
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

                        var request = new UsersOfSameUnitByQuery()
                        {
                            branchCode = query.BranchCode,
                            orgOuID = new List<string> { query.OrgOuId },
                            submitBranchCode = query.OrgBranchCode,
                            userId = query.UserId,
                        };

                        var usersOfSameUnit = await _commonService.GetUsersOfSameUnitByUnit(request);
                        if (usersOfSameUnit == null || usersOfSameUnit.Count() == 0)
                        {
                            return ApiResponseVM<List<UserWithOrgIdDto>>.Ok("查無相關資料", null);
                        }

                        return ApiResponseVM<List<UserWithOrgIdDto>>.Ok("Success", usersOfSameUnit);
                    },
                    "取得同單位使用者資料完成",
                    "取得同單位使用者資料失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetUsersOfSameUnitByUnit 發生例外: {0}", ex.ToString());
                throw;
            }
        }


        #region RadioButtonAction

        /// <summary>
        /// 點擊使用按鈕
        /// </summary>
        public async Task<ApiResponseVM<RadioBtnApplyTypeA>> RadioButtonActionTypeA(ButtonActionQuery query)
        {
            using var activity = _activitySource.StartActivity("Service-RadioButtonActionTypeA");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-RadioButtonActionTypeA",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("RadioButtonActionTypeA");

                        if (query.ApplyType == "A")
                        {
                            // 取得單一片語
                            var singlePhaseTask = _commonService.GetPhrase(query.ApplyType);
                            // 取得角色類別
                            var roleKindsTask = _commonService.GetRoleKindList(query.SystemId);
                            // 取得角色列表
                            var userRoleMappingTask = _repository.GetUserRoleMapping(query.BranchCode, query.UserId, query.OuId, query.SystemId);

                            await Task.WhenAll(singlePhaseTask, roleKindsTask, userRoleMappingTask);

                            var singlePhase = await singlePhaseTask;
                            var roleKindList = await roleKindsTask;
                            var userRoleMappingData = await userRoleMappingTask;

                            if (singlePhase == null)
                            {
                                return ApiResponseVM<RadioBtnApplyTypeA>.Fail(Common.PHASE_NOT_FOUND);
                            }

                            if (roleKindList == null || roleKindList.Count == 0)
                            {
                                return ApiResponseVM<RadioBtnApplyTypeA>.Ok(Role.KIND_NOT_FOUND);
                            }

                            if (userRoleMappingData == null || !userRoleMappingData.Any())
                            {
                                return ApiResponseVM<RadioBtnApplyTypeA>.Fail(User.ROLE_NOT_FOUND);
                            }

                            bool blLimitMark = true;
                            var userRoleMappingList = UserRoleListMapper.MapFrom(userRoleMappingData, blLimitMark);

                            var result = new RadioBtnApplyTypeA
                            {
                                Phase = singlePhase,
                                RoleKindList = roleKindList,
                                UserRoleMappingList = userRoleMappingList
                            };

                            return ApiResponseVM<RadioBtnApplyTypeA>.Ok("Success", result);
                        }
                        else
                        {
                            var message = string.Format(Common.TYPE_NOT_SUPPORT, query.ApplyType);
                            return ApiResponseVM<RadioBtnApplyTypeA>.Fail(message);
                        }
                    },
                    "RadioButtonActionTypeA 所需資料完成",
                    "RadioButtonActionTypeA 所需資料失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "RadioButtonAction 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        public async Task<ApiResponseVM<RadioBtnApplyTypeD>> RadioButtonActionTypeD(ButtonActionQuery query)
        {
            using var activity = _activitySource.StartActivity("Service-RadioButtonActionTypeD");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-RadioButtonActionTypeD",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("RadioButtonActionTypeD");

                        if (query.ApplyType == "D")
                        {
                            // 取得單一片語
                            var singlePhaseTask = _commonService.GetPhrase(query.ApplyType);


                            if (string.IsNullOrEmpty(query.SystemId))
                            {
                                return ApiResponseVM<RadioBtnApplyTypeD>.ValidationFail(Validation.REQUIRED_SYSTEM);
                            }

                            if (string.IsNullOrEmpty(query.BranchCode))
                            {
                                return ApiResponseVM<RadioBtnApplyTypeD>.ValidationFail(Validation.REQUIRED_BRANCH_CODE);
                            }

                            if (string.IsNullOrEmpty(query.UserId))
                            {
                                return ApiResponseVM<RadioBtnApplyTypeD>.ValidationFail(Validation.REQUIRED_USER_ID);
                            }

                            // 取得使用已授權角色
                            var authorizedRolesTask = _repository.GetAuthorizedRoles(query.SystemId, query.BranchCode, query.UserId);


                            await Task.WhenAll(singlePhaseTask, authorizedRolesTask);

                            var singlePhase = await singlePhaseTask;
                            var authorizedRolesData = await authorizedRolesTask;

                            var authorizedRoles = AuthorizedRolesMapper.MapFrom(authorizedRolesData);

                            if (singlePhase == null)
                            {
                                return ApiResponseVM<RadioBtnApplyTypeD>.Fail(Common.PHASE_NOT_FOUND);
                            }

                            var result = new RadioBtnApplyTypeD() { Phase = singlePhase };


                            if (authorizedRolesData == null || !authorizedRolesData.Any())
                            {
                                return ApiResponseVM<RadioBtnApplyTypeD>.Ok(SuccessCodes.ROLE_NOT_FOUND, result);
                            }

                            result.AuthorizedRoles = authorizedRoles;

                            return ApiResponseVM<RadioBtnApplyTypeD>.Ok("Success", result);
                        }
                        else
                        {
                            var message = string.Format(Common.TYPE_NOT_SUPPORT, query.ApplyType);
                            return ApiResponseVM<RadioBtnApplyTypeD>.Fail(message);
                        }
                    },
                    "RadioButtonActionTypeD 所需資料完成",
                    "RadioButtonActionTypeD 所需資料失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "RadioButtonActionTypeD 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        #endregion

        /// <summary>
        /// 取得片語列表
        /// </summary>
        /// <param name="applyType">申請類型</param>
        /// <returns>符合申請類型的片語選項清單</returns>
        /// <remarks>
        /// 從IAM系統的523片語代碼中，根據申請類型篩選出所有符合條件的片語
        /// </remarks>
        public async Task<ApiResponseVM<List<OptionDto>>> GetPhraseList(string applyType)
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

                        var phraseList = await _commonService.GetPhraseList(applyType);
                        if (phraseList == null || phraseList.Count == 0)
                        {
                            return ApiResponseVM<List<OptionDto>>.Fail(Common.PHASE_NOT_FOUND);
                        }

                        return ApiResponseVM<List<OptionDto>>.Ok("Success", phraseList);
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
        /// 取得使用者已授權的角色
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="branchCode">分區別代碼</param>
        /// <param name="userId">使用者代碼</param>
        /// <returns>API回應結果，包含已授權角色清單</returns>
        /// <remarks>
        /// 查詢指定使用者在特定系統和分區下已被授權的所有角色
        /// </remarks>
        public async Task<ApiResponseVM<List<AuthorizedRolesDto>>> GetAuthorizedRoles(string systemId, string branchCode, string userId)
        {
            using var activity = _activitySource.StartActivity("Service-GetAuthorizedRoles");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetAuthorizedRoles",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetAuthorizedRoles");
                        var data = await _repository.GetAuthorizedRoles(systemId, branchCode, userId);

                        if (data == null)
                        {
                            return ApiResponseVM<List<AuthorizedRolesDto>>.Ok("找不到使用者已授權之角色", null);
                        }

                        var result = AuthorizedRolesMapper.MapFrom(data);

                        return ApiResponseVM<List<AuthorizedRolesDto>>.Ok("Success", result);
                    },
                    "取得使用者已授權角色資料完成",
                    "取得使用者已授權角色資料發生失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetAuthorizedRoles 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 取得角色與權利對照
        /// </summary>
        /// <param name="query">角色功能對應查詢條件</param>
        /// <returns>API回應結果，包含角色功能對應清單</returns>
        /// <remarks>
        /// 查詢指定條件下的角色與功能權利對應關係
        /// </remarks>
        public async Task<ApiResponseVM<List<RoleFunMappingDto>>> GetRoleFunctionMapping(RoleFunMappingQuery query)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetRoleFunctionMapping",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetRoleFunctionMapping");
                        var data = await _repository.GetRoleFunctionMapping(query);

                        if (data == null)
                        {
                            return ApiResponseVM<List<RoleFunMappingDto>>.Ok("找不到相關資料", null);
                        }

                        var result = RoleFunctionMapper.MapFrom(data);
                        return ApiResponseVM<List<RoleFunMappingDto>>.Ok("Success", result);
                    },
                    "取得角色與權利對照資料完成",
                    "取得角色與權利對照資料發生失敗"
                );
            }
            catch (Exception ex)
            {
                return ApiResponseVM<List<RoleFunMappingDto>>.Fail("取得角色與權利對照資料發生失敗 : " + ex.Message);
            }
        }

        /// <summary>
        /// 取得申請角色之功能權利
        /// </summary>
        /// <param name="query">角色功能對應查詢條件</param>
        /// <returns>API回應結果，包含功能權限清單</returns>
        /// <remarks>
        /// 根據角色查詢該角色擁有的所有功能權限
        /// </remarks>
        public async Task<ApiResponseVM<List<FunctionPermissionDto>>> GetFunctionPermission(RoleFunMappingQuery query)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetFunctionPermission",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetFunctionPermission");
                        var data = await _repository.GetFunctionPermission(query);

                        if (data == null || !data.Any())
                        {
                            return ApiResponseVM<List<FunctionPermissionDto>>.Ok("找不到相關資料", null);
                        }

                        var result = FunctionPermissionMapper.MapFrom(data);

                        return ApiResponseVM<List<FunctionPermissionDto>>.Ok("Success", result);
                    },
                    "取得申請角色之功能權利資料完成",
                    "取得申請角色之功能權利資料發生失敗"
                );
            }
            catch (Exception ex)
            {
                return ApiResponseVM<List<FunctionPermissionDto>>.Fail("取得申請角色之功能權利資料完成 : " + ex.Message);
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
                return (false, $"檢查申請單是否可刪除時發生例外：{ex.Message}");
            }
        }

        /// <summary>
        /// 刪除申請單
        /// </summary>
        /// <param name="applyNo">申請單號碼</param>
        /// <returns>API回應結果，包含刪除影響的資料筆數</returns>
        /// <remarks>
        /// 根據申請單號碼刪除申請單資料，包含主檔和相關明細資料
        /// </remarks>
        public async Task<ApiResponseVM<int>> DeleteApplicationByKey(string applyNo)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-DeleteApplicationByKey",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("DeleteApplicationByKey");
                        var result = await _IAMNCFlowLibRepository.DeleteApplicationByKey(applyNo);

                        if (result != 0)
                        {
                            return ApiResponseVM<int>.Ok("刪除申請單成功", result);
                        }
                        else
                        {
                            return ApiResponseVM<int>.Ok("未刪除任何申請單", result);
                        }
                    },
                    "刪除申請單完成",
                    "刪除申請單失敗"
                 );
            }
            catch (Exception ex)
            {
                return ApiResponseVM<int>.Fail("刪除申請單時發生失敗：" + ex.Message);
            }
        }

        /// <summary>
        /// 取得使用者組織單位下拉選單
        /// </summary>
        public async Task<ApiResponseVM<List<OptionDto>>> GetSelectOuList(LoginContext loginContext, string ouId)
        {
            using var activity = _activitySource.StartActivity("Service-GetSelectOuList");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetSelectOuList",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetSelectOuList");

                        var SelectOuList = await _commonService.GetSelectOuList(loginContext.BranchCode, ouId);
                        return ApiResponseVM<List<OptionDto>>.Ok("Success", SelectOuList);
                    },
                    "取得使用者組織單位下拉選單所需資料完成",
                    "取得使用者組織單位下拉選單所需資料失敗"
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
        /// 取得角色已授權之功能權限與角色
        /// </summary>
        /// <param name="query">系統代碼</param>
        /// <returns>API回應結果，包含已授權角色清單</returns>
        public async Task<ApiResponseVM<AuthorizedRoleFunUserDto>> GetAuthorizedRoleFunUser(AuthorizedRoleFunQuery query)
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
                        _nLogger.Info("GetAuthorizedRoleFunUser");
                        var result = await _commonService.GetAuthorizedRoleFunUser(query);

                        if (result == null)
                        {
                            return ApiResponseVM<AuthorizedRoleFunUserDto>.Ok(SuccessCodes.NO_DATA, null);
                        }

                        return ApiResponseVM<AuthorizedRoleFunUserDto>.Ok("Success", result);
                    },
                    "取得角色已授權之功能權限與角色成功",
                    "取得角色已授權之功能權限與角色失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetAuthorizedRoleFunUser 發生例外: {0}", ex.ToString());
                throw;
            }
        }
    }
}