using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1030;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.IAMNC1030;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Log.Common.Logging;
using NLog;
using System.Diagnostics;
using System.Text;
using static Med3Core.IAMNC.Business.Models.Common.ErrorCodes;

namespace Med3Core.IAMNC.Business.EF.Service
{
    /// <summary>
    /// IAMNC1030N01 角色管理服務
    /// </summary>
    /// <remarks>
    /// 此服務負責處理角色資料管理的相關業務邏輯，包含：
    /// 1. 角色資料的查詢、新增、修改、刪除
    /// 2. 角色功能權限管理
    /// 3. 角色使用者關聯管理
    /// 4. 角色類型管理
    /// 5. 資料驗證與重複性檢查
    /// </remarks>
    public class IAMNC1030N01Service : IIAMNC1030Service
    {
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly IDateExtentions _dateExtentions;
        private readonly IIAMNC1010N01Repository _iAMNC1010Repository;
        private readonly ILogger<IAMNC1030N01Service> _logger;
        private readonly IIAMNC1030N01Repository _repository;
        private readonly IIAMCommonService _commonService;
        private static readonly ActivitySource _activitySource = new("IAMNC1030N01Service");

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="commonService">IAM共用服務介面</param>
        /// <param name="logger">日誌記錄器</param>
        /// <param name="repository">IAMNC1030N01資料庫存取介面</param>
        public IAMNC1030N01Service(IDateExtentions dateExtentions, IIAMCommonService commonService, ILogger<IAMNC1030N01Service> logger, IIAMNC1030N01Repository repository
            , IIAMNC1010N01Repository iAMNC1010Repository)
        {
            _dateExtentions = dateExtentions;
            _commonService = commonService;
            _iAMNC1010Repository = iAMNC1010Repository;
            _logger = logger;
            _repository = repository;
        }

        #region 初始化與基礎資料
        /// <summary>
        /// 初始化
        /// </summary>
        /// <returns>初始化資料 (系統清單)</returns>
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

                        // 下拉選單系統下拉選單 
                        var systemListTask = _commonService.GetSystemList();
                        // 分區別
                        var branchCodeListTask = _commonService.GetBranchCodeList();

                        // 取得組織單位清單
                        var organizationListTask = _commonService.GetOrganizationList(loginContext.BranchCode);
                        // 使用者資訊（畫面查詢要用登入者的 OuId，比照 IAMNC1020）
                        var userInfoTask = _commonService.GetUserInfo(loginContext.UserId, loginContext.BranchCode);

                        await Task.WhenAll(systemListTask, branchCodeListTask, organizationListTask, userInfoTask);

                        var systemList = await systemListTask;
                        var branchCodeList = await branchCodeListTask;

                        var result = new UserPermissionApply
                        {
                            SystemList = systemList,
                            BranchCodeList = branchCodeList,
                            OrganizationList = await organizationListTask,
                            UserInfo = await userInfoTask,
                        };

                        return ApiResponseVM<UserPermissionApply>.Ok("Success", result);
                    },
                    "IAMNC1030 Loading 所需資料完成",
                    "IAMNC1030 Loading 所需資料失敗"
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

        #region 角色查詢

        /// <summary>
        /// 查詢角色清單 (含分頁)
        /// </summary>
        public async Task<ApiResponseVM<object>> QueryRoles(RoleSearchQuery query, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-QueryRoles");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-QueryRoles",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("QueryRoles");

                        var entityData = await _repository.QueryRoles(query, loginContext);
                        var entities = entityData.Entity?.ToList() ?? new List<QyeryResult1030Dto>();
                        var totalCount = entityData.TotalCount;

                        if (totalCount == 0 || entities.Count == 0)
                        {
                            return ApiResponseVM<object>.Ok(SuccessCodes.NO_DATA);
                        }
                        else if (totalCount == 1 && entities.Count == 1)
                        {
                            var entity = entities.First();
                            var roleId = entity.RoleId;

                            if (entity == null)
                            {
                                return ApiResponseVM<object>.Fail(ErrorCodes.Role.NO_DATA);
                            }

                            var result = new PagedListDto<QyeryResult1030Dto>
                            {
                                TotalCount = totalCount,
                                PageIndex = query.PageIndex,
                                Items = [entity]
                            };

                            return ApiResponseVM<object>.Ok("Success", result);
                        }
                        else
                        {
                            var result = new PagedListDto<QyeryResult1030Dto>
                            {
                                TotalCount = totalCount,
                                PageIndex = query.PageIndex,
                                Items = entities
                            };
                            return ApiResponseVM<object>.Ok("Success", result);
                        }
                    },
                    "讀取角色列表成功",
                    "讀取角色列表失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "QueryRoles 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        ///  取得單筆角色明細資料
        /// </summary>
        /// <param name="apId">系統代碼</param>
        /// <param name="roleId">角色代碼</param>
        /// <param name="ouId">組室別</param>
        /// <param name="roleType">角色類型</param>
        /// <returns>角色明細資料</returns>
        public async Task<ApiResponseVM<object>> GetRoleDetail(string apId, string roleId, string ouId, string roleType)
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

                        var result = await _repository.GetRoleById(apId, roleId, ouId, roleType);
                        if (result == null)
                        {
                            return ApiResponseVM<object>.Ok(SuccessCodes.NO_DATA);
                        }

                        return ApiResponseVM<object>.Ok("Success", result);
                    },
                    "取得單筆角色明細資料成功",
                    "取得單筆角色明細資料失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                var safeSystemId = apId?.Replace(Environment.NewLine, "") ?? string.Empty;
                var safeRoleId = roleId?.Replace(Environment.NewLine, "") ?? string.Empty;
                _nLogger.Error(ex, "GetRoleDetail 發生錯誤 - SystemId: {SystemId}, RoleId: {RoleId}", safeSystemId, safeRoleId);
                throw;
            }
        }

        #endregion

        #region 角色新增/修改

        /// <summary>
        /// 新增角色
        /// </summary>
        /// <param name="query">角色資料</param>
        /// <param name="loginContext">登入者上下文</param>
        /// <returns>ApiResponseVM 格式的響應</returns>
        public async Task<ApiResponseVM<object>> InsertRole(IAMNC1030AddDto query, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-InsertRole");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-InsertRole",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("InsertRole - ApId: {0}, RoleId: {1}, RoleType: {2}, OuId: {3}", query.ApId, query.RoleId, query.RoleType, query.OuId);

                        #region 驗證
                        // 驗證必填欄位
                        if (string.IsNullOrWhiteSpace(query.ApId))
                        {
                            return ApiResponseVM<object>.ValidationFail(Validation.REQUIRED_SYSTEM);
                        }

                        if (string.IsNullOrWhiteSpace(query.RoleId))
                        {
                            return ApiResponseVM<object>.ValidationFail(Validation.REQUIRED_ROLE);
                        }
                        #endregion

                        var roleExists = await _repository.CheckRoleExists(query.ApId, query.RoleId, query.OuId, query.RoleType);
                        if (roleExists)
                        {
                            return ApiResponseVM<object>.ValidationFail(ErrorCodes.Role.DUPLICATE);
                        }

                        var result = await _repository.CreateRole(query, loginContext);

                        if (result > 0)
                        {
                            var data = await _repository.GetRoleById(query.ApId, query.RoleId, query.OuId, query.RoleType);
                            return ApiResponseVM<object>.Ok("Success", data);
                        }

                        return ApiResponseVM<object>.ValidationFail(ErrorCodes.Role.INSERT_FAILED, BUSINESS_ERROR);

                    },
                    "角色新增成功",
                    "角色新增失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                var safeSystemId = query.ApId?.Replace(Environment.NewLine, "") ?? string.Empty;
                var safeRoleId = query.RoleId?.Replace(Environment.NewLine, "") ?? string.Empty;
                _nLogger.Error(ex, "InsertRole 發生錯誤 - SystemId: {SystemId}, RoleId: {RoleId}", safeSystemId, safeRoleId);
                throw;
            }
        }

        /// <summary>
        /// 更正角色
        /// </summary>
        public async Task<ApiResponseVM<object>> UpdateRole(IAMNC1030AddDto query, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-UpdateRole");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-UpdateRole",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("UpdateRole - ApId: {0}, RoleId: {1}, RoleType: {2}, OuId: {3}", query.ApId, query.RoleId, query.RoleType, query.OuId);

                        #region 驗證
                        // 驗證必填欄位
                        if (string.IsNullOrWhiteSpace(query.ApId))
                        {
                            return ApiResponseVM<object>.ValidationFail(Validation.REQUIRED_SYSTEM);
                        }

                        if (string.IsNullOrWhiteSpace(query.RoleId))
                        {
                            return ApiResponseVM<object>.ValidationFail(Validation.REQUIRED_ROLE);
                        }

                        if (string.IsNullOrWhiteSpace(query.RoleType))
                        {
                            return ApiResponseVM<object>.ValidationFail(Common.REQUIRED_FIELD);
                        }

                        if (string.IsNullOrWhiteSpace(query.OuId))
                        {
                            return ApiResponseVM<object>.ValidationFail(Common.REQUIRED_FIELD);
                        }
                        #endregion                       

                        // 先找出舊資料
                        var existingRole = await _repository.GetRoleById(query.ApId, query.RoleId, query.OuId, query.RoleType);

                        // 要更新的角色是否存在(拿舊資料的條件)
                        var roleExists = await _repository.CheckRoleExists(existingRole.ApId, existingRole.RoleId, existingRole.OuId, existingRole.RoleType);
                        if (roleExists)
                        {
                            var result = await _repository.UpdateRole(query, new IAMNC1030AddDto() 
                            { 
                                ApId = existingRole.ApId,
                                RoleId = existingRole.RoleId,
                                RoleName = existingRole.RoleName,
                                RoleType = existingRole.RoleType,
                                RoleDesc = existingRole.RoleDesc,
                                OuId = existingRole.OuId,
                                BranchCode = existingRole.BranchCode,

                            }, loginContext);

                            if (result > 0)
                            {
                                var data = await _repository.GetRoleById(query.ApId, query.RoleId, query.OuId, query.RoleType);
                                return ApiResponseVM<object>.Ok("Success", data);
                            }
                            return ApiResponseVM<object>.ValidationFail(ErrorCodes.Role.UPDATE_FAILED, BUSINESS_ERROR);
                        }
                        else
                        {
                            return ApiResponseVM<object>.ValidationFail(ErrorCodes.Role.NOT_FOUND);
                        }
                    },
                    "角色更新成功",
                    "角色更新失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                var safeApId = query.ApId?.Replace(Environment.NewLine, "") ?? string.Empty;
                var safeRoleId = query.RoleId?.Replace(Environment.NewLine, "") ?? string.Empty;
                _nLogger.Error(ex, "UpdateRole 發生錯誤 - safeApId: {safeApId}, RoleId: {RoleId}", safeApId, safeRoleId);
                throw;
            }
        }

        #endregion

        #region 角色刪除

        /// <summary>
        /// 刪除角色 (含關聯資料)
        /// </summary>
        /// <param name="deleteDto">系統代碼</param>
        /// <param name="loginContext">登入者上下文</param>
        /// <returns>刪除結果 (含刪除的關聯資料數量)</returns>
        /// <remarks>
        /// 對應 VB.NET: IAMI1030S01.aspx.vb cmdDel_Click → cmdDummyDel_Click
        /// </remarks>
        public async Task<ApiResponseVM<object>> DeleteRole(IAMNC1030AddDto deleteDto, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-DeleteRole");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-DeleteRole",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info($"DeleteRole - ApId: {deleteDto.ApId}, RoleId: {deleteDto.RoleId}, RoleType: {deleteDto.RoleType}, OuId:{deleteDto.OuId} LoginUserId: {loginContext.UserId}");

                        #region 驗證
                        // 驗證必填欄位
                        if (string.IsNullOrWhiteSpace(deleteDto.ApId))
                        {
                            return ApiResponseVM<object>.ValidationFail(Validation.REQUIRED_SYSTEM);
                        }

                        if (string.IsNullOrWhiteSpace(deleteDto.RoleId))
                        {
                            return ApiResponseVM<object>.ValidationFail(Validation.REQUIRED_ROLE);
                        }

                        if (string.IsNullOrWhiteSpace(deleteDto.RoleType))
                        {
                            return ApiResponseVM<object>.ValidationFail(Common.REQUIRED_FIELD);
                        }

                        if (string.IsNullOrWhiteSpace(deleteDto.OuId))
                        {
                            return ApiResponseVM<object>.ValidationFail(Common.REQUIRED_FIELD);
                        }
                        #endregion

                        // 2. 檢查角色是否存在
                        var roleExists = await _repository.CheckRoleExists(deleteDto.ApId, deleteDto.RoleId, deleteDto.OuId, deleteDto.RoleType);
                        if (!roleExists)
                        {
                            return ApiResponseVM<object>.NotFound(ErrorCodes.Role.NOT_FOUND);
                        }

                        // 3. 查詢關聯資料數量
                        var usrRolCount = await _repository.GetUserRoleCount(deleteDto.ApId, deleteDto.RoleId);

                        if (usrRolCount > 0)
                        {
                            return ApiResponseVM<object>.ValidationFail(ErrorCodes.Role.DELETE_FAILED, $@"{deleteDto.RoleId} 有 {usrRolCount} 個使用者在使用，不可刪除");
                        }

                        var result = await _repository.DeleteRelatedRoleData(deleteDto.ApId, deleteDto.RoleId, deleteDto.OuId, deleteDto.RoleType, loginContext);
                        if (result)
                        {
                            return ApiResponseVM<object>.Ok("Success", true);
                        }

                        return ApiResponseVM<object>.ValidationFail(ErrorCodes.Role.DELETE_FAILED, BUSINESS_ERROR);
                    },
                    "角色與關聯資料刪除成功",
                    "角色與關聯資料刪除失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                var safeSystemId = deleteDto.ApId?.Replace(Environment.NewLine, "") ?? string.Empty;
                var safeRoleId = deleteDto.RoleId?.Replace(Environment.NewLine, "") ?? string.Empty;
                _nLogger.Error(ex, "DeleteRole 發生錯誤 - ApId: {ApId}, RoleId: {RoleId}", safeSystemId, safeRoleId);
                throw;
            }
        }

        /// <summary>
        /// 取得刪除資訊 (刪除前確認)
        /// 對應 VB: IAMI1030S01.aspx AccessDB_Bef_Del_Cnt
        /// SQL-007: 查詢角色功能對照數量
        /// SQL-008: 查詢使用者角色對照數量
        /// </summary>
        /// <param name="apId">系統代碼</param>
        /// <param name="roleId">角色代碼</param>
        /// <returns>刪除資訊 (關聯的功能數量、使用者數量)</returns>
        /// <remarks>
        /// 此方法應在刪除前呼叫，供前端顯示確認對話框
        /// VB 流程:
        /// 1. 查詢角色功能對照數量 (IAMI_REL_ROL_FUN)
        /// 2. 查詢使用者角色對照數量 (IAMI_REL_USR_ROL)
        /// 3. 回傳數量給前端顯示 confirm 訊息
        /// </remarks>
        //public async Task<ApiResponseVM<bool>> GetDeleteInfo(string apId, string roleId)
        //{
        //    using var activity = _activitySource.StartActivity("Service-GetDeleteInfo");
        //    try
        //    {
        //        return await TraceHelper.Log_RunWithTracingAndLogAsync(
        //            "Service-GetDeleteInfo",
        //            _nLogger,
        //            _activitySource,
        //            async () =>
        //            {
        //                _nLogger.Info($"GetDeleteInfo - ApId: {apId}, RoleId: {roleId}");

        //                // 1. 驗證必填欄位
        //                if (string.IsNullOrWhiteSpace(apId))
        //                {
        //                    return ApiResponseVM<bool>.ValidationFail(Validation.REQUIRED_SYSTEM);
        //                }

        //                if (string.IsNullOrWhiteSpace(roleId))
        //                {
        //                    return ApiResponseVM<bool>.ValidationFail(Validation.REQUIRED_ROLE);
        //                }

        //                // 2. 檢查角色是否存在
        //                var exists = await _commonService.CheckRoleExists(apId, roleId);
        //                if (!exists)
        //                {
        //                    return ApiResponseVM<bool>.NotFound(ErrorCodes.Role.NOT_FOUND);
        //                }

        //                // 3. 查詢關聯資料數量 (對應 VB 的 AccessDB_Bef_Del_Cnt)
        //                var roleFunCount = await _repository.GetRoleFunctionCount(apId, roleId);
        //                var usrRolCount = await _repository.GetUserRoleCount(apId, roleId);

        //                _nLogger.Info($"GetDeleteInfo - RoleFunctionCount: {roleFunCount}, UserRoleCount: {usrRolCount}");

        //                // 4. 組裝回傳資料
        //                //var deleteInfo = new DeleteInfoDto
        //                //{
        //                //    SystemId = systemId,
        //                //    RoleId = roleId,
        //                //    RoleFunctionCount = roleFunCount,
        //                //    UserRoleCount = usrRolCount
        //                //};

        //                return ApiResponseVM<bool>.Ok("Success", true);
        //            });
        //    }
        //    catch (Exception ex)
        //    {
        //        activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
        //        var safeApId = apId?.Replace(Environment.NewLine, "") ?? string.Empty;
        //        var safeRoleId = roleId?.Replace(Environment.NewLine, "") ?? string.Empty;
        //        _nLogger.Error(ex, "GetDeleteInfo 發生錯誤 - ApId: {ApId}, RoleId: {RoleId}", safeApId, safeRoleId);
        //        throw;
        //    }
        //}

        #endregion

        #region 批次匯入角色

        /// <summary>
        /// 批次匯入角色（統一 API，含驗證和匯入）
        /// </summary>
        /// <param name="query">匯入查詢物件</param>
        /// <returns>匯入結果（包含驗證資料和匯入狀態）</returns>
        /// <remarks>
        /// 對應 VB.NET: IAMI1030S01.aspx.vb cmdOKS04_Click → IAMI1030IMPORT
        /// 
        /// CSV 格式: 系統,角色代號,角色名稱,角色類別,角色說明
        /// 
        /// 參考 IAMNC1031 實作模式:
        /// 1. 驗證並解析 CSV
        /// 2. 驗證失敗直接返回
        /// 3. 驗證通過後執行批次匯入
        /// 4. 使用 Transaction 確保資料一致性
        /// </remarks>
        public async Task<ApiResponseVM<ImportRoleResultWithDataDto>> ImportRoles(ImportRoleQuery query, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-ImportRoles");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-ImportRoles",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info($"1030 ImportRoles -RoleType: {query.RoleType}, OuId: {query.OuId}, FileName: {query.File.FileName}, LoginUserId: {loginContext.UserId}");

                        #region 基本驗證
                        if (string.IsNullOrWhiteSpace(query.RoleType))
                        {
                            return ApiResponseVM<ImportRoleResultWithDataDto>.ValidationFail(Common.REQUIRED_FIELD);
                        }

                        if (string.IsNullOrWhiteSpace(query.OuId))
                        {
                            return ApiResponseVM<ImportRoleResultWithDataDto>.ValidationFail(Common.REQUIRED_FIELD);
                        }

                        if (query.RoleType == "2")
                        {
                            return ApiResponseVM<ImportRoleResultWithDataDto>.ValidationFail("只有系統角色才可匯入");
                        }

                        // 檢查檔案副檔名是否為 CSV
                        if (!query.File.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                        {
                            return ApiResponseVM<ImportRoleResultWithDataDto>.ValidationFail("匯入檔案副檔名不是csv，更正後再重新執行匯入處理");
                        }
                        #endregion

                        // ========== 步驟 1: 解析 CSV ==========
                        var validateResult = await ValidateAndParseImportRoleFile(query);

                        // ========== 步驟 2: 驗證失敗，直接返回 ==========
                        if (!validateResult.IsValid)
                        {
                            _nLogger.Warn("1030 匯入檔案驗證失敗: {ErrorMessage}", string.Join(", ", validateResult.ErrorMsgs));


                            return ApiResponseVM<ImportRoleResultWithDataDto>.Fail(validateResult.IsValid.ToString(), validateResult);
                        }

                        var importList = validateResult.ImportList;
                        _nLogger.Info("驗證通過，資料統計: {TotalRows} 筆, 角色: {TotalRoles} 個",
                            validateResult.TotalRows,
                            validateResult.TotalRoles);

                        // ========== 步驟 3: 驗證通過後寫入資料庫 ==========
                        _nLogger.Info("開始執行批次匯入，準備寫入資料庫");
                        var errowRow = await _repository.ImportRoles(importList, query, loginContext);

                        if (errowRow)
                        {
                            _nLogger.Info("批次匯入成功，共處理 {importCount} 筆資料", importList.Count);
                            return ApiResponseVM<ImportRoleResultWithDataDto>.Ok("Success");
                        }

                        return ApiResponseVM<ImportRoleResultWithDataDto>.Fail("匯入失敗");
                    },
                    "批次匯入角色完成",
                    "批次匯入角色失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "ImportRoles 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        #endregion

        #region Private Helper Methods for Import

        /// <summary>
        /// 驗證並解析匯入檔案
        /// 統整驗證和解析邏輯，避免重複處理，採用「收集所有錯誤」模式
        /// </summary>
        /// <param name="dto">驗證查詢物件</param>
        /// <returns>包含驗證結果和解析後資料的完整結果</returns>
        /// <remarks>
        /// 對應 VB: cmdOKS04_Click 驗證邏輯
        /// </remarks>
        private async Task<ImportRoleResultWithDataDto> ValidateAndParseImportRoleFile(ImportRoleQuery dto)
        {
            using var activity = _activitySource.StartActivity("Service-ValidateAndParseImportRoleFile");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-ValidateAndParseImportRoleFile",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Debug("1030 開始驗證匯入檔案，FileName={FileName}",
                            dto.File.FileName);

                        var errors = new List<string>();
                        List<ImportRoleRowDto>? importList = null;

                        // 解析 CSV 內容（只有在副檔名正確時才解析）
                        var csvDtoList = await ParseRoleCsvContent(dto.File, dto.OuId);

                        // 驗證沒有通過，直接返回錯誤訊息
                        if (!csvDtoList.IsValid)
                        {
                            return csvDtoList;
                        }

                        int GetNextCsvErrorRowNumber() => csvDtoList.ErrorMsgs.Any()
                            ? csvDtoList.ErrorMsgs.Max(x => x.RowNumber) + 1
                            : 1;

                        if (csvDtoList.ImportList.Count == 0)
                        {
                            csvDtoList.ErrorMsgs.Add(new ImportErrorMessageDto
                            {
                                RowNumber = GetNextCsvErrorRowNumber(),
                                ErrorMessage = $"CSV 檔案無有效資料"
                            });

                            _nLogger.Warn("CSV 檔案無有效資料");
                        }
                        else
                        {
                            _nLogger.Debug("CSV 解析成功，資料筆數: {Count}", csvDtoList.ImportList.Count);
                        }

                        // 驗證成功，返回解析後的資料和統計資訊
                        var uniqueRolesCount = csvDtoList.ImportList.Select(x => x.RoleId).Distinct().Count();

                        csvDtoList.TotalRoles = uniqueRolesCount;

                        _nLogger.Info("檔案驗證成功，資料筆數: {DataCount}, 角色數: {RoleCount}",
                             csvDtoList.ImportList.Count, csvDtoList.TotalRoles);

                        return csvDtoList;
                    });
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "ValidateAndParseImportRoleFile 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 解析角色 CSV 內容
        /// 對應 VB: cmdOKS04_Click CSV 解析邏輯
        /// </summary>
        /// <param name="file">CSV 檔案</param>
        /// <param name="OuId"></param>
        /// <returns>解析後的匯入資料清單</returns>
        private async Task<ImportRoleResultWithDataDto> ParseRoleCsvContent(IFormFile file, string OuId)
        {
            using var activity = _activitySource.StartActivity("Service-ValidateAndParseImportRoleFile");
            try
            {
                using var stream = file.OpenReadStream();
                using var reader = new StreamReader(stream, Encoding.UTF8);

                var csvContent = await reader.ReadToEndAsync();

                // 回傳最後解析結果，包含驗證結果、錯誤訊息、匯入資料清單和統計資訊
                var result = new ImportRoleResultWithDataDto
                {
                    ImportList = new List<ImportRoleRowDto>()
                };

                // 錯誤訊息清單，用於收集每一行的錯誤訊息
                var errorList = new List<ImportErrorMessageDto>();

                using var stringReader = new StringReader(csvContent);

                int GetNextErrorRowNumber() => errorList.Any()
                    ? errorList.Max(x => x.RowNumber) + 1
                    : 1;

                var headerLine = stringReader.ReadLine();
                if (string.IsNullOrWhiteSpace(headerLine))
                {
                    throw new Exception(CsvValidation.TITLE_EMPTY);
                }

                var headers = headerLine.Split(',');
                if (headers.Length < 4)
                {
                    errorList.Add(new ImportErrorMessageDto
                    {
                        RowNumber = 1,
                        ErrorMessage = "CSV檔格式錯誤，格式應為系統代號,角色代號,角色名稱,角色說明"
                    });
                }

                string? line;
                int lineNumber = 1;
                int RowNumber = 1;
                string errMsg = null;

                while ((line = stringReader.ReadLine()) != null)
                {
                    errMsg = null;

                    lineNumber++;

                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    var cells = line.Split(',');
                    if (cells.Length < 4)
                    {
                        RowNumber++;
                        errorList.Add(new ImportErrorMessageDto
                        {
                            RowNumber = GetNextErrorRowNumber(),
                            ErrorMessage = $"第{lineNumber}筆欄位數不符"
                        });

                        errMsg = $"第{lineNumber}筆欄位數不符";
                        _logger.LogError(errMsg);

                        continue;
                    }

                    var apId = cells[0].Trim();
                    var roleId = cells[1].Trim();
                    var roleName = cells[2].Trim();
                    var roleDesc = cells[3].Trim();

                    if (string.IsNullOrWhiteSpace(apId))
                    {
                        errorList.Add(new ImportErrorMessageDto
                        {
                            RowNumber = GetNextErrorRowNumber(),
                            ErrorMessage = $"第{lineNumber}筆系統代號為必填欄位"
                        });

                        errMsg = $"第{lineNumber}筆系統代號為必填欄位";
                        _logger.LogError(errMsg);
                    }

                    // 檢查應用系統是否存在，應該要存在
                    var isExists = await _iAMNC1010Repository.CheckFunctionExists(apId);
                    if (!isExists)
                    {
                        errorList.Add(new ImportErrorMessageDto
                        {
                            RowNumber = GetNextErrorRowNumber(),
                            ErrorMessage = $"第{lineNumber}筆系統代號不存在"
                        });

                        errMsg = $"第{lineNumber}筆系統代號不存在";
                        _logger.LogError(errMsg);
                    }

                    if (string.IsNullOrWhiteSpace(roleId))
                    {
                        errorList.Add(new ImportErrorMessageDto
                        {
                            RowNumber = GetNextErrorRowNumber(),
                            ErrorMessage = $"第{lineNumber}筆角色代號為必填欄位"
                        });

                        errMsg = $"第{lineNumber}筆角色代號為必填欄位";
                        _logger.LogError(errMsg);
                    }

                    if (string.IsNullOrWhiteSpace(roleName))
                    {
                        errorList.Add(new ImportErrorMessageDto
                        {
                            RowNumber = GetNextErrorRowNumber(),
                            ErrorMessage = $"第{lineNumber}筆角色名稱為必填欄位"
                        });

                        errMsg = $"第{lineNumber}筆角色名稱為必填欄位";
                        _logger.LogError(errMsg);
                    }

                    // 檢查角色是否存在
                    var roleExists = await _repository.CheckRoleExists(apId, roleId, OuId, "1");

                    if (roleExists)
                    {
                        errorList.Add(new ImportErrorMessageDto
                        {
                            RowNumber = GetNextErrorRowNumber(),
                            ErrorMessage = $"第{lineNumber}筆{ErrorCodes.Role.DUPLICATE}"
                        });

                        errMsg = $"第{lineNumber}筆{ErrorCodes.Role.DUPLICATE}";
                        _logger.LogError(errMsg);
                    }

                    // 如果沒有錯誤訊息，將資料加入匯入清單
                    if (string.IsNullOrEmpty(errMsg))
                    {
                        result.ImportList.Add(new ImportRoleRowDto
                        {
                            ApId = apId,
                            RoleId = roleId,
                            RoleName = roleName,
                            RoleDesc = string.IsNullOrWhiteSpace(roleDesc) ? null : roleDesc,
                        });
                    }
                }

                if (result.ImportList.Count > 0)
                {
                    // 驗證角色代碼是否重複（同一檔案內）
                    var duplicateRoles = result.ImportList
                        .GroupBy(x => x.RoleId)
                        .Where(g => g.Count() > 1)
                        .Select(g => g.Key)
                        .ToList();

                    if (duplicateRoles.Count != 0)
                    {
                        errorList.Add(new ImportErrorMessageDto
                        {
                            RowNumber = GetNextErrorRowNumber(),
                            ErrorMessage = $"CSV 檔案中有重複的角色代碼: {string.Join(", ", duplicateRoles)}"
                        });

                        errMsg = $"CSV 檔案中有重複的角色代碼: {string.Join(", ", duplicateRoles)}";
                        _logger.LogError(errMsg);
                    }
                }

                if (errorList.Any())
                {
                    return new ImportRoleResultWithDataDto
                    {
                        IsValid = false,
                        IsImported = false,
                        ErrorMsgs = errorList,
                        ImportList = new List<ImportRoleRowDto>()
                    };
                }

                return new ImportRoleResultWithDataDto
                {
                    IsValid = true,
                    IsImported = false,
                    ErrorMsgs = errorList,
                    ImportList = result.ImportList,
                };
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "ParseRoleCsvContent 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        #endregion

        #region 對應人員查詢

        /// <summary>
        /// 查詢角色對應人員清單
        /// </summary>
        /// <param name="query"></param>
        /// <param name="loginContext">登入者上下文資訊 (包含使用者代碼與分區代碼)</param>
        /// <returns>角色對應人員的查詢結果</returns>
        /// <remarks>
        /// 對應 VB.NET 程式: IAM\IAMUserControl\IAMUserControl002.ascx.vb
        /// 函數: QuerySearchRole
        /// - 若 BranchCode 有值，則只查詢該分區的資料
        /// - 若 BranchCode 為 null 或空字串，則查詢所有分區的資料
        /// </remarks>
        public async Task<ApiResponseVM<object>> GetRoleUsersMapping(RoleSearchQuery query, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-GetRoleUsersMapping");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetRoleUsersMapping",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info($"GetRoleUsersMapping: ApId={query.ApId}, RoleId={query.RoleId}, OuId={query.OuId}, RoleType={query.RoleType}");

                        #region 驗證
                        // 驗證必填欄位
                        if (string.IsNullOrWhiteSpace(query.ApId))
                        {
                            return ApiResponseVM<object>.ValidationFail(Validation.REQUIRED_SYSTEM);
                        }

                        if (string.IsNullOrWhiteSpace(query.RoleId))
                        {
                            return ApiResponseVM<object>.ValidationFail(Validation.REQUIRED_ROLE);
                        }

                        if (string.IsNullOrWhiteSpace(query.RoleType))
                        {
                            return ApiResponseVM<object>.ValidationFail(Common.REQUIRED_FIELD);
                        }

                        if (string.IsNullOrWhiteSpace(query.OuId))
                        {
                            return ApiResponseVM<object>.ValidationFail(Common.REQUIRED_FIELD);
                        }
                        #endregion

                        var users = await _repository.GetRoleUsersMapping(query, loginContext);
                        if (users == null || !users.Any())
                        {
                            return ApiResponseVM<object>.Ok(ErrorCodes.Role.USER_NOT_FOUND);
                        }

                        return ApiResponseVM<object>.Ok("Sucess", users.ToList());
                    },
                    "查詢角色對應人員完成",
                    "查詢角色對應人員失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetRoleUsersMapping 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        #endregion

        /// <summary>
        /// 匯出範本 CSV 檔案
        /// </summary>
        /// <returns></returns>
        public async Task<ExportFileDto> ExportRolesCsv()
        {
            using var ms = new MemoryStream(); // UTF-8 + BOM
            using (var writer = new StreamWriter(ms, new UTF8Encoding(true), leaveOpen: true))
            {
                // 標題
                writer.WriteLine("系統代號,角色代號,角色名稱,角色類型,角色說明"); 
                
                await writer.FlushAsync(); 
            } 
            return new ExportFileDto { 
                FileName = $"1030_{DateTime.Now:yyyyMMddHHmmss}.csv",
                FileBytes = ms.ToArray() 
            };
        }

        /// <summary>
        /// 科別列表
        /// </summary>
        public async Task<ApiResponseVM<List<OptionDto>>> GetOrganization(string branchCode)
        {
            using var activity = _activitySource.StartActivity("Service-1030-GetOrganization");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-1030-GetOrganization",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        try
                        {
                            // 取得組織單位清單
                            _nLogger.Info("1030-GetOrganization - 準備取得組織單位清單，BranchCode={branchCode}", branchCode);
                            var organizationListTask = _commonService.GetOrganizationList(branchCode);

                            await Task.WhenAll(organizationListTask);

                            var organizationList = await organizationListTask;

                            _nLogger.Info("1030-GetOrganization - 成功建立回應物件");
                            return ApiResponseVM<List<OptionDto>>.Ok("Success", organizationList);
                        }
                        catch (Exception innerEx)
                        {
                            _nLogger.Error(innerEx, "1030-GetOrganization - 內部執行發生錯誤: {Message}", innerEx.Message);
                            throw;
                        }
                    },
                    "IAMNC1030 GetOrganization 所需資料完成",
                    "IAMNC1030 GetOrganization 所需資料失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "1030-GetOrganization 發生例外: {0}", ex.ToString());
                throw;
            }
        }
    }
}
