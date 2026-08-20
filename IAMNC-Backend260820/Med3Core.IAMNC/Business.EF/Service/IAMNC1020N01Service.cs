using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1020;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Infrastructure.Extensions;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Log.Common.Logging;
using NLog;
using System.Diagnostics;
using System.Text;
using static Med3Core.IAMNC.Business.Models.Common.ErrorCodes;


namespace Med3Core.IAMNC.Business.EF.Service
{
    public class IAMNC1020N01Service : IIAMNC1020Service
    {
        private readonly IDateExtentions _dateExtentions;
        private readonly IIAMNC1020N01Repository _repository;
        private readonly IIAMNC1010N01Repository _iAMNC1010Repository;
        private readonly IIAMCommonService _commonService;
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private static readonly ActivitySource _activitySource = new("IAMNC1020N01Service");

        public IAMNC1020N01Service(IDateExtentions dateExtentions, IIAMCommonService commonService, IIAMNC1020N01Repository repository
        , IIAMNC1010N01Repository iAMNC1010Repository)
        {
            _dateExtentions = dateExtentions;
            _commonService = commonService;
            _repository = repository;
            _iAMNC1010Repository = iAMNC1010Repository;
        }

        /// <summary>
        /// 取得IAMNC1020S01 初始化資料
        /// </summary>
        /// <returns>初始化資料</returns>
        public async Task<ApiResponseVM<IAMNC1020InitDataDto>> InitData(LoginContext loginContext)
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

                        var result = new IAMNC1020InitDataDto();

                        // 系統下拉選單
                        var systemListTask = _commonService.GetSystemList();
                        // 分區別
                        var branchCodeListTask = _commonService.GetBranchCodeList();

                        //遠端呼叫註記下拉選單(cboRemoteCallFlag)
                        //使用對象註記下拉選單(cboTargetUserMark)
                        string subSys = "IAM";

                        var cboRemoteCallFlagTask = _commonService.GetPxxtCode(subSys, "003");
                        var cboTargetUserMarkTask = _commonService.GetPxxtCode(subSys, "005");

                        // 使用者資訊
                        var userInfoTask = _commonService.GetUserInfo(loginContext.UserId, loginContext.BranchCode);
                        // 取得組織單位清單
                        var organizationListTask = _commonService.GetOrganizationList(loginContext.BranchCode);

                        await Task.WhenAll(systemListTask, cboRemoteCallFlagTask, cboTargetUserMarkTask, userInfoTask, branchCodeListTask, organizationListTask);

                        var systemList = await systemListTask;
                        var cboRemoteCallFlag = await cboRemoteCallFlagTask;
                        var cboTargetUserMark = await cboTargetUserMarkTask;
                        var userInfo = await userInfoTask;
                        var branchCodeData = await branchCodeListTask;
                        var branchCodeList = branchCodeData.Where(x => x.Value != "A").ToList();
                        var organizationList = await organizationListTask; // 2026-5-6 增加科別

                        List<BranchOuId> branchOuOptions = new List<BranchOuId>();

                        // 分區別組室別
                        // 若有分區別，平行取得各分區的組室清單
                        Dictionary<string, List<OptionDto>> branchOrgMap = null;
                        if (branchCodeList != null || branchCodeList.Count > 0)
                        {

                            var ouOptionTasks = branchCodeList
                            .Select(item => _commonService.GetOrganizationList(item.Value))
                            .ToList();

                            var ouResults = await Task.WhenAll(ouOptionTasks);
                            // 對應結果到 BranchOuId DTO
                            for (int i = 0; i < branchCodeList.Count; i++)
                            {
                                var branchCode = branchCodeList[i].Value;
                                var branchName = branchCodeList[i].Label;
                                var ouList = ouResults[i] ?? new List<OptionDto>();
                                branchOuOptions.Add(new BranchOuId
                                {
                                    BranchCode = branchCode,
                                    BranchName = branchName,
                                    OuOptions = ouList
                                });
                            }
                        }

                        // 直接設定到專用 DTO 的屬性
                        result.SystemList = systemList ?? new List<OptionDto>();
                        result.RemoteCallFlag = cboRemoteCallFlag ?? new List<OptionDto>();
                        result.TargetUserMark = cboTargetUserMark ?? new List<OptionDto>();
                        result.UserInfo = userInfo;
                        result.BranchOuOptions = branchOuOptions;
                        result.OrganizationList = organizationList ?? new List<OptionDto>();  //2026-5-11 

                        return ApiResponseVM<IAMNC1020InitDataDto>.Ok("Success", result);
                    },
                    "IAMNC1020 Loading 所需資料完成",
                    "IAMNC1020 Loading 所需資料失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "InitData 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 取得功能權利清單
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<object>> GetFunctions(FunctionSearchQuery query)
        {
            using var activity = _activitySource.StartActivity("Service-GetFunctions");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetFunctions",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetFunctions");

                        var entityData = await _repository.GetFunctions(query);
                        var entities = entityData.Entity?.ToList() ?? new List<FunEntity>();
                        var totalCount = entityData.TotalCount;

                        if (totalCount == 0 || entities.Count == 0)
                        {
                            return ApiResponseVM<object>.Ok(ErrorCodes.Function.NO_DATA);
                        }
                        else if (totalCount == 1 && entities.Count == 1)
                        {
                            var entity = entities.FirstOrDefault();

                            var data = await GetFunctionDetailCore(entity.AP_ID, entity.FUN_ID);

                            var result = new PagedListDto<FunctionSearchDetailDto>
                            {
                                TotalCount = totalCount,
                                PageIndex = query.PageIndex,
                                Items = [data]
                            };

                            return ApiResponseVM<object>.Ok("Success", result);
                        }
                        else
                        {
                            var data = entities.Select(e => new FunctionSearchDto
                            {
                                FunctionId = e.FUN_ID,
                                FunctionName = e.FUN_NAME,
                                SortOrder = e.SORT_ORDER?.ToString() ?? "",
                                IsVisible = e.IS_VISIBLE == "Y",
                                RemoteCallFlag = e.REMOTE_CALL ?? "",
                                TargetUserMark = e.USED_BY ?? ""
                            }).ToList();

                            var result = new PagedListDto<FunctionSearchDto>
                            {
                                TotalCount = totalCount,
                                PageIndex = query.PageIndex,
                                Items = data
                            };

                            return ApiResponseVM<object>.Ok("Success", result);
                        }
                    },
                    "取得功能權利清單成功",
                    "取得功能權利清單失敗"
                );

            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetFunctions 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        public async Task<ApiResponseVM<FunctionSearchDetailDto>> GetFunctionDetail(string systemId, string functionId)
        {
            using var activity = _activitySource.StartActivity("Service-GetFunctionDetail");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetFunctionDetail",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetFunctionDetail");

                        var result = await GetFunctionDetailCore(systemId, functionId);

                        if (result == null)
                        {
                            return ApiResponseVM<FunctionSearchDetailDto>.Ok(Function.NO_DATA);
                        }

                        return ApiResponseVM<FunctionSearchDetailDto>.Ok("suscces", result);
                    },
                    "確認系統代碼是否存在完成",
                    "確認系統代碼是否存在失敗"
                    );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetFunctionDetail 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        private async Task<FunctionSearchDetailDto?> GetFunctionDetailCore(string systemId, string roleId)
        {
            var entity = await _repository.GetFunctionDetail(systemId, roleId);
            if (entity == null) return null;

            // 查詢父功能名稱
            string parentFunctionName = string.Empty;
            if (!string.IsNullOrEmpty(entity.PARENT_FUN_ID))
            {
                parentFunctionName = await _repository.GetParentFunctionName(systemId, entity.PARENT_FUN_ID);
            }

            // 查詢功能按鍵清單（IAMCO_FUN_BTN）
            var buttons = await _repository.GetFunctionButtons(systemId, roleId);

            // 先查異動人員名稱
            var createUserInfo = await _commonService.GetUserInfo(entity.CREATE_USER, null);
            var modifyUserInfo = await _commonService.GetUserInfo(entity.TXT_USER, null);

            var data = new FunctionSearchDetailDto()
            {
                SystemId = entity.AP_ID,
                FunctionId = entity.FUN_ID,
                FunctionName = entity.FUN_NAME,
                FunctionDesc = entity.FUN_DESC,
                FunctionPath = entity.FUN_PATH,
                ParentFunctionId = entity.PARENT_FUN_ID,
                ParentFunctionName = parentFunctionName,
                IsVisible = entity.IS_VISIBLE ?? "Y",
                IsSingleAuth = entity.IS_SINGLE_AUTH ?? "N",
                SortOrder = entity.SORT_ORDER ?? "",
                RemoteCallFlag = entity.REMOTE_CALL ?? "",
                RemoteBusCode = entity.REMOTE_SUB_SYS ?? "",
                RemoteFunCode = entity.REMOTE_FUN_ID ?? "",

                TargetUserMark = entity.USED_BY ?? "",
                BusCode = entity.SUB_SYS ?? "",
                FunCategory = "",  // IAMCO_FUN 無對應欄位 TODO(待確認#2)
                IsAuthFunction = entity.HasAuthOu() ? "Y" : "N",  // 由 MGR_OU_ID0~6 推導 TODO(待確認#2)
                CreateDate = _dateExtentions.ConvertToROCDateString(entity.CREATE_DATE),
                CreateUserId = string.IsNullOrEmpty(createUserInfo?.UserName) ? entity.CREATE_USER : $"{entity.CREATE_USER}-{createUserInfo.UserName}",

                OuId = entity.OU_ID,
                AuditType = entity.AUDIT_TYPE,
                AuditLevel = entity.AUDIT_LEVEL,
                AuditReason = entity.AUDIT_REASON,
                TxtDate = _dateExtentions.ConvertToROCDateString(entity.TXT_DATE),
                TxtUserId = string.IsNullOrEmpty(modifyUserInfo?.UserName) ? entity.TXT_USER : $"{entity.TXT_USER}-{modifyUserInfo.UserName}",

                Expand1 = entity.AUDIT_EXPAND1,
                Expand2 = entity.AUDIT_EXPAND2,
                Expand3 = entity.AUDIT_EXPAND3,

                Buttons = buttons.Select(b => new FunctionButtonDto
                {
                    BtnId = b.BTN_ID,
                    BtnName = b.BTN_NAME,
                    SortOrder = b.SORT_ORDER ?? ""
                }).ToList()
            };

            if (data.IsAuthFunction == "Y")
            {
                data.MgrOuIdList = entity.ToBranchOuList();
            }

            return data;
        }

        /// <summary>
        /// 由 Submit Query 組出 IAMCO_FUN Entity（新增/更正共用）
        /// </summary>
        private static FunEntity BuildFunEntity(FunctionSubmitQuery query, LoginContext loginContext)
        {
            var entity = new FunEntity()
            {
                AP_ID = query.SystemId,
                FUN_ID = query.FunctionId,
                FUN_NAME = query.FunctionName,
                FUN_PATH = query.FunctionPath ?? "",
                PARENT_FUN_ID = query.ParentFunctionId,
                FUN_DESC = query.FunctionDesc,
                OU_ID = query.OuId,
                USED_BY = query.TargetUserMark,
                IS_SINGLE_AUTH = "N",  // 畫面不顯示，一律存 N（SA 2026-08-18 指示）
                IS_VISIBLE = query.IsVisible,
                REMOTE_CALL = query.RemoteCallFlag,
                REMOTE_SUB_SYS = query.RemoteBusCode,
                REMOTE_FUN_ID = query.RemoteFunCode,
                SORT_ORDER = string.IsNullOrEmpty(query.SortOrder) ? null : query.SortOrder,
                AUDIT_TYPE = string.IsNullOrEmpty(query.AuditType) ? "0" : query.AuditType,
                AUDIT_LEVEL = query.AuditType != "0" ? query.AuditLevel : null,
                AUDIT_REASON = query.AuditReason,
                AUDIT_EXPAND1 = query.Expand1,
                AUDIT_EXPAND2 = query.Expand2,
                AUDIT_EXPAND3 = query.Expand3,
                SUB_SYS = query.BusCode,  // 非必填（SA 2026-08-18 指示）
                MGR_DATA = "N",  // 畫面不顯示，一律存 N（SA 2026-08-18 指示）
                TXT_USER = loginContext.UserId
            };

            // 權責設定作業：畫面 radio 為「是」時寫入 MGR_OU_ID0~6 TODO(待確認#2)
            if (query.IsAuthFunction == "Y")
            {
                FunEntityExtensions.MapToEntity(query.MgrOuIdList ?? new List<string>(), entity);
            }

            return entity;
        }

        /// <summary>
        /// 檢查功能代碼是否存在（IAMCO_FUN；提供 Controller 刪除前檢查使用）
        /// </summary>
        public async Task<bool> CheckFunctionExists(string systemId, string functionId)
        {
            return await _repository.CheckFunExists(systemId, functionId);
        }

        /// <summary>
        /// 新增功能權利
        /// </summary>
        /// <param name="query"></param>
        /// <param name="loginContext"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<bool>> CreateFunction(FunctionSubmitQuery query, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-CreateFunction");

            // just for Swagger Test 2026-5-12
            //loginContext.BranchCode = "1";
            //loginContext.UserId = "B110858";

            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-CreateFunction",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("CreateFunction");

                        #region 基本驗證
                        if (string.IsNullOrWhiteSpace(query.SystemId))
                        {
                            return ApiResponseVM<bool>.ValidationFail(Common.REQUIRED_FIELD);
                        }

                        if (string.IsNullOrWhiteSpace(query.FunctionId))
                        {
                            return ApiResponseVM<bool>.ValidationFail(Common.REQUIRED_FIELD);
                        }

                        if (string.IsNullOrWhiteSpace(query.FunctionName))
                        {
                            return ApiResponseVM<bool>.ValidationFail(Common.REQUIRED_FIELD);
                        }

                        if (string.IsNullOrWhiteSpace(query.FunctionPath))
                        {
                            return ApiResponseVM<bool>.ValidationFail(Common.REQUIRED_FIELD);
                        }

                        if (string.IsNullOrWhiteSpace(query.ParentFunctionId))
                        {
                            return ApiResponseVM<bool>.ValidationFail(Common.REQUIRED_FIELD);
                        }

                        if (string.IsNullOrWhiteSpace(query.AuditType))
                        {
                            return ApiResponseVM<bool>.ValidationFail(Common.REQUIRED_FIELD);
                        }

                        // 檢查功能是否已存在（IAMCO_FUN）
                        var isExists = await _repository.CheckFunExists(query.SystemId, query.FunctionId);
                        if (isExists)
                        {
                            return ApiResponseVM<bool>.ValidationFail(Function.DUPLICATE);
                        }

                        // 同仁稽核型態: 1-留Log(原因預設)、2-留Log(留原因)、3-留Log(不留原因)，以下欄位必填
                        if (query.AuditType != "0")
                        {
                            if (string.IsNullOrWhiteSpace(query.AuditLevel))
                            {
                                return ApiResponseVM<bool>.ValidationFail(Common.REQUIRED_FIELD);
                            }

                            if (string.IsNullOrWhiteSpace(query.AuditReason))
                            {
                                return ApiResponseVM<bool>.ValidationFail(Common.REQUIRED_FIELD);
                            }

                            if (string.IsNullOrWhiteSpace(query.Expand1))
                            {
                                return ApiResponseVM<bool>.ValidationFail(Common.REQUIRED_FIELD);
                            }

                            if (string.IsNullOrWhiteSpace(query.Expand2))
                            {
                                return ApiResponseVM<bool>.ValidationFail(Common.REQUIRED_FIELD);
                            }

                            if (string.IsNullOrWhiteSpace(query.Expand3))
                            {
                                return ApiResponseVM<bool>.ValidationFail(Common.REQUIRED_FIELD);
                            }
                        }

                        if (string.IsNullOrWhiteSpace(query.IsVisible))
                        {
                            return ApiResponseVM<bool>.ValidationFail(Common.REQUIRED_FIELD);
                        }
                        #endregion

                        var entity = BuildFunEntity(query, loginContext);
                        entity.CREATE_USER = loginContext.UserId;

                        var result = await _repository.CreateFunction(entity, loginContext.UserId);
                        if (result)
                        {
                            return ApiResponseVM<bool>.Ok("Success", result);
                        }

                        return ApiResponseVM<bool>.ValidationFail(ErrorCodes.Function.INSERT_FAILED, BUSINESS_ERROR);
                    },
                    "新增功能權利完成",
                    "新增功能權利失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "CreateFunction 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 更新功能權利
        /// </summary>
        /// <param name="query"></param>
        /// <param name="loginContext"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<bool>> UpdateFunction(FunctionSubmitQuery query, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-UpdateFunction");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-UpdateFunction",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("UpdateFunction");

                        // 檢查功能是否存在（IAMCO_FUN）
                        var isExists = await _repository.CheckFunExists(query.SystemId, query.FunctionId);
                        if (!isExists)
                        {
                            return ApiResponseVM<bool>.NotFound(ErrorCodes.Function.NOT_FOUND);
                        }

                        var updateEntity = BuildFunEntity(query, loginContext);

                        // 功能按鍵清單（null 表示此次不異動按鍵）
                        var buttons = query.Buttons?
                            .Where(b => !string.IsNullOrWhiteSpace(b.BtnId))
                            .Select(b => new FunBtnEntity
                            {
                                AP_ID = query.SystemId,
                                FUN_ID = query.FunctionId,
                                BTN_ID = b.BtnId.Trim(),
                                BTN_NAME = b.BtnName?.Trim() ?? "",
                                SORT_ORDER = b.SortOrder?.Trim() ?? ""
                            })
                            .ToList();

                        var result = await _repository.UpdateFunction(updateEntity, buttons, loginContext.UserId);
                        if (result)
                        {
                            return ApiResponseVM<bool>.Ok("Success", result);
                        }

                        return ApiResponseVM<bool>.ValidationFail(ErrorCodes.Function.UPDATE_FAILED, BUSINESS_ERROR);
                    },
                    "更新功能權利完成",
                    "更新功能權利失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "UpdateFunction 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 刪除功能權利
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="functionId">功能權利代碼</param>
        /// <param name="loginContext"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<bool>> DeleteFunction(string systemId, string functionId, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-DeleteFunction");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-DeleteFunction",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("DeleteFunction");

                        // 檢查功能是否存在（IAMCO_FUN）
                        var isExists = await _repository.CheckFunExists(systemId, functionId);
                        if (!isExists)
                        {
                            return ApiResponseVM<bool>.NotFound(ErrorCodes.Function.NOT_FOUND);
                        }

                        var functionsToDelete = await _repository.CheckBeforeDelete(systemId, functionId);

                        if (!functionsToDelete.Any())
                        {
                            return ApiResponseVM<bool>.Ok(ErrorCodes.Function.DELETE_NO_DATA);
                        }

                        // 2. 準備刪除順序（按 LEVEL 反序，先刪深層的）
                        var functionIds = functionsToDelete
                            .OrderByDescending(f => f.LEVEL) // 使用資料庫的 LEVEL
                            .Select(f => f.FUN_ID)
                            .ToList();

                        var result = await _repository.DeleteAllRelativeFunctions(systemId, functionIds, loginContext.UserId);

                        if (result)
                        {
                            return ApiResponseVM<bool>.Ok("Success", result);
                        }

                        return ApiResponseVM<bool>.ValidationFail(ErrorCodes.Function.DELETE_FAILED, BUSINESS_ERROR);
                    },
                    "刪除系統代碼完成",
                    "刪除系統代碼失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "DeleteFunction 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 檢查刪除功能權利影響
        /// </summary>
        /// <param name="userId">使用者代碼</param>
        /// <returns></returns>
        public async Task<ApiResponseVM<CheckDeletePreviewDto>> CheckBeforeDelete(string systemId, string functionId)
        {
            using var activity = _activitySource.StartActivity("Service-CheckBeforeDelete");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-CheckBeforeDelete",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("CheckBeforeDelete");

                        var functionsToDelete = await _repository.CheckBeforeDelete(systemId, functionId);

                        if (!functionsToDelete.Any())
                        {
                            return ApiResponseVM<CheckDeletePreviewDto>.NotFound(ErrorCodes.Function.NO_DATA);
                        }

                        var deleteItems = functionsToDelete.Select(f => new FunctionDeleteItemDto
                        {
                            FunctionId = f.FUN_ID,
                            FunctionName = f.FUN_NAME,
                            FunctionDesc = f.FUN_DESC,
                            FunctionPrgPath = f.FUN_PATH,
                            RemoteCallFlag = f.REMOTE_CALL == "Y",
                            Level = f.LEVEL ?? "0",
                            IsLeaf = false
                        }).ToList();

                        var result = new CheckDeletePreviewDto
                        {
                            FunctionsToDelete = deleteItems,
                            TotalCount = deleteItems.Count
                        };

                        return ApiResponseVM<CheckDeletePreviewDto>.Ok("success", result); ;
                    },
                        "刪除影響檢查完成",
                        "刪除影響檢查失敗"
                    );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "CheckBeforeDelete 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 驗證父功能代號是否存在
        /// 參考 VB.NET: IAMI1020S01.aspx.vb 的 txtPaFunID_TextChanged 方法 (第820-842行)
        /// </summary>
        public async Task<ApiResponseVM<ParentFunctionValidationDto>> CheckParentFunctionExists(string systemId, string parentFunctionId)
        {
            using var activity = _activitySource.StartActivity("Service-CheckParentFunctionExists");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-CheckParentFunctionExists",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        if (string.IsNullOrWhiteSpace(parentFunctionId))
                        {
                            return ApiResponseVM<ParentFunctionValidationDto>.ValidationFail(Validation.REQUIRED_PARENT_FUNCTION);
                        }

                        _nLogger.Info($"CheckParentFunctionExists - SystemId: {systemId}, ParentFunctionId: {parentFunctionId}");

                        var result = new ParentFunctionValidationDto
                        {
                            SystemId = systemId,
                            ParentFunctionId = parentFunctionId,
                        };

                        // 查詢父功能是否存在
                        var parentFunction = await _repository.CheckParentFunctionExists(systemId, parentFunctionId);

                        if (parentFunction != null)
                        {
                            result.ParentFunctionName = parentFunction.FUN_NAME ?? string.Empty;
                            result.ParentFunctionDesc = parentFunction.FUN_DESC ?? string.Empty;
                        }
                        else
                        {
                            return ApiResponseVM<ParentFunctionValidationDto>.Ok(ErrorCodes.Function.PARENT_FUN_NOT_FOUND);
                        }

                        return ApiResponseVM<ParentFunctionValidationDto>.Ok("Success", result);
                    }
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "CheckParentFunctionExists 發生例外: {0}", ex.ToString());
                throw;
            }
        }


        #region 父功能查詢資料+TreeView 組成邏輯-之後要刪掉
        /// <summary>
        /// 獲取父功能查詢資料 - 對應VB: IAMI1020S04
        /// 改用 GetParentFunctions02
        /// </summary>
        /// <param name="systemId">系統代號</param>
        /// <returns>父功能查詢結果</returns>
        public async Task<ApiResponseVM<Med3Core.IAMNC.Business.ViewModel.ParentFunctionDto>> GetParentFunctions(string systemId)
        {
            using var activity = _activitySource.StartActivity("GetParentFunctions");
            try
            {
                if (string.IsNullOrWhiteSpace(systemId))
                {
                    return ApiResponseVM<Med3Core.IAMNC.Business.ViewModel.ParentFunctionDto>.ValidationFail(Validation.REQUIRED_SYSTEM);
                }

                var isExists = await _commonService.CheckSystemIdExists(systemId);
                if (!isExists)
                {
                    return ApiResponseVM<Med3Core.IAMNC.Business.ViewModel.ParentFunctionDto>.NotFound(ErrorCodes.System.NOT_FOUND);
                }

                // Step 2: 獲取首層目錄選項
                var parentOptions = await _repository.GetFirstFolderOptions(systemId);
                var parentOptionList = parentOptions.Select(x => new OptionDto
                {
                    Value = x.FUN_ID,
                    Label = x.FUN_NAME
                }).ToList();

                // Step 3: 取得系統資訊
                // TODO(待確認#6)：共用層讀舊表 IAMNO_APPLICATION，1010 新增的系統（僅存在 IAMCO_APP）會查不到
                var systemInfo = await _commonService.GetSystemDetail(systemId);
                var systemName = systemInfo?.SYSTEM_NAME ?? "";

                // 預設傳入 "ROOT"，只顯示根節點，不展開子樹 (對應VB: cboFirstFolder.SelectedValue = "ROOT")
                var treeData = await GetFunctionTreeView(systemId, "ROOT");

                var result = new Med3Core.IAMNC.Business.ViewModel.ParentFunctionDto
                {
                    SystemId = systemId,
                    SystemName = systemName,
                    ParentOptions = parentOptionList,
                    RootNode = treeData.Data?.RootNode ?? new Med3Core.IAMNC.Business.ViewModel.FunctionTreeNodeDto(),
                    TotalNodes = treeData.Data?.TotalNodes ?? 0
                };

                _nLogger.Info($"GetParentFunctions 成功: SystemId={systemId}, ParentOptions={parentOptionList.Count}");

                return ApiResponseVM<Med3Core.IAMNC.Business.ViewModel.ParentFunctionDto>.Ok("success", result);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                _nLogger.Error(ex, $"GetParentFunctions 發生例外: SystemId={systemId}, Error={ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 獲取功能樹狀結構
        /// </summary>
        /// <param name="systemId">系統代號</param>
        /// <param name="firstFolderId">首層目錄ID (可選)</param>
        /// <returns>功能樹狀結構</returns>
        /// 對應VB: LoadTreeView + getTreeNode
        public async Task<ApiResponseVM<Med3Core.IAMNC.Business.ViewModel.FunctionTreeViewDto>> GetFunctionTreeView(string systemId, string? firstFolderId = null)
        {
            using var activity = _activitySource.StartActivity("Service-GetFunctionTreeView");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetFunctionTreeView",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetFunctionTreeView");

                        // TODO(待確認#6)：共用層讀舊表 IAMNO_APPLICATION，1010 新增的系統（僅存在 IAMCO_APP）會查不到
                        var systemInfo = await _commonService.GetSystemDetail(systemId);
                        if (systemInfo == null)
                        {
                            return ApiResponseVM<Med3Core.IAMNC.Business.ViewModel.FunctionTreeViewDto>.NotFound(ErrorCodes.System.NOT_FOUND);
                        }

                        // 改讀 IAMCO_FUN（共用層 GetFunctionHierarchyData 仍讀舊表，不可動）
                        var functions = await _repository.GetFunctionHierarchyData(systemId);

                        if (!functions.Any())
                        {
                            var emptyResult = new Med3Core.IAMNC.Business.ViewModel.FunctionTreeViewDto
                            {
                                SystemId = systemId,
                                SystemName = systemInfo.SYSTEM_NAME,
                                RootNode = new Med3Core.IAMNC.Business.ViewModel.FunctionTreeNodeDto(),
                                TotalNodes = 0
                            };
                            return ApiResponseVM<Med3Core.IAMNC.Business.ViewModel.FunctionTreeViewDto>.Ok(ErrorCodes.Function.NO_DATA);
                        }

                        // 建構樹狀結構 (對應VB: getTreeNode遞迴邏輯)
                        var rootNode = BuildFunctionTree(functions, "ROOT", firstFolderId, systemInfo.SYSTEM_NAME);
                        var totalNodes = CountTreeNodes(rootNode);

                        var result = new Med3Core.IAMNC.Business.ViewModel.FunctionTreeViewDto
                        {
                            SystemId = systemId,
                            SystemName = systemInfo.SYSTEM_NAME,
                            RootNode = rootNode,
                            TotalNodes = totalNodes
                        };
                        return ApiResponseVM<Med3Core.IAMNC.Business.ViewModel.FunctionTreeViewDto>.Ok("Success", result);
                    },
                    "獲取功能樹狀結構完成",
                    "獲取功能樹狀結構失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetFunctionTreeView 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 建構功能樹狀結構 - 對應VB: getTreeNode遞迴方法
        /// </summary>
        /// <param name="functions">所有功能資料</param>
        /// <param name="parentId">父節點ID</param>
        /// <param name="firstFolderId">首層目錄過濾ID</param>
        /// <param name="systemName">系統名稱</param>
        /// <returns>樹狀節點</returns>
        private Med3Core.IAMNC.Business.ViewModel.FunctionTreeNodeDto BuildFunctionTree(IEnumerable<FunEntity> functions, string parentId, string? firstFolderId, string systemName)
        {
            var rootNode = new Med3Core.IAMNC.Business.ViewModel.FunctionTreeNodeDto();
            if (parentId == "ROOT")
            {
                // 對應VB邏輯：當 firstFolderId == "ROOT" 時，只顯示根節點，不展開子樹
                if (firstFolderId == "ROOT")
                {
                    // VB: ElseIf cboFirstFolder.SelectedValue = "ROOT" Then
                    //     thisNode.Text = cboApList.SelectedItem.Text.ToString.Replace("-", "") & "-" & "ROOT"
                    //     tvMenu.Nodes.Add(thisNode)
                    rootNode.FunctionId = "ROOT";
                    rootNode.FunctionName = "ROOT";
                    rootNode.Text = $"{systemName}-ROOT";
                    rootNode.ParentFunctionId = "";
                    rootNode.IsLeaf = false;
                    rootNode.Children = new List<Med3Core.IAMNC.Business.ViewModel.FunctionTreeNodeDto>(); // 空子節點
                    return rootNode;
                }

                // 如果指定了 firstFolderId（且不是 ROOT），直接返回該節點作為根節點
                if (!string.IsNullOrEmpty(firstFolderId) && firstFolderId != "ROOT")
                {
                    // VB: If cboFirstFolder.SelectedValue <> "" Then
                    //     rootRows = dt.Select(" PARENT_FUN_ID = 'ROOT' AND FUN_ID ='" & cboFirstFolder.SelectedValue.ToString & "'")
                    //     For idx As Integer = 0 To rootRows.Count - 1
                    //         tmpNode = getTreeNode(...)
                    //         tvMenu.Nodes.Add(tmpNode)  // ← 直接加入 tmpNode，不加入 rootNode

                    var targetFunction = functions.FirstOrDefault(f => f.FUN_ID == firstFolderId);
                    if (targetFunction != null)
                    {
                        // 直接返回指定節點作為根節點（不包裝在 ROOT 下）
                        return BuildFunctionTreeRecursive(functions, targetFunction) ?? new Med3Core.IAMNC.Business.ViewModel.FunctionTreeNodeDto();
                    }

                    // 如果找不到指定的 firstFolderId，返回空節點
                    return new Med3Core.IAMNC.Business.ViewModel.FunctionTreeNodeDto
                    {
                        FunctionId = "",
                        FunctionName = "查無此功能",
                        Text = "查無此功能",
                        IsLeaf = true,
                        Children = new List<Med3Core.IAMNC.Business.ViewModel.FunctionTreeNodeDto>()
                    };
                }

                // 未指定 firstFolderId（或為 null/空字串），顯示完整樹（ROOT + 所有第一層子節點）
                rootNode.FunctionId = "ROOT";
                rootNode.FunctionName = "ROOT";
                rootNode.Text = $"{systemName}-ROOT";
                rootNode.ParentFunctionId = "";
                rootNode.IsLeaf = false;

                // 找出根節點的所有子節點
                var rootChildren = functions.Where(f => f.PARENT_FUN_ID == "ROOT")
                                          .OrderBy(f => f.SORT_ORDER)
                                          .ThenBy(f => f.FUN_ID)
                                          .ToList();

                foreach (var child in rootChildren)
                {
                    var childNode = BuildFunctionTreeRecursive(functions, child);
                    if (childNode != null)
                    {
                        rootNode.Children.Add(childNode);
                    }
                }
            }

            return rootNode;
        }

        /// <summary>
        /// 遞迴建構功能樹節點 - 對應VB: getTreeNode的遞迴邏輯
        /// </summary>
        /// <param name="functions">所有功能資料</param>
        /// <param name="currentFunction">當前功能</param>
        /// <returns>樹狀節點</returns>
        private Med3Core.IAMNC.Business.ViewModel.FunctionTreeNodeDto? BuildFunctionTreeRecursive(IEnumerable<FunEntity> functions, FunEntity currentFunction)
        {
            if (currentFunction == null) return null;

            var node = new Med3Core.IAMNC.Business.ViewModel.FunctionTreeNodeDto
            {
                FunctionId = currentFunction.FUN_ID,
                ParentFunctionId = currentFunction.PARENT_FUN_ID,
                FunctionName = currentFunction.FUN_NAME,
                FunctionDesc = currentFunction.FUN_DESC,
                PrgPath = currentFunction.FUN_PATH,
                RemoteCallFlag = currentFunction.REMOTE_CALL,
                SortOrder = currentFunction.SORT_ORDER,
                Text = $"{currentFunction.FUN_NAME}-{currentFunction.FUN_ID}", // 對應VB: funName & "-" & key
                IsLeaf = false,
                Children = new List<Med3Core.IAMNC.Business.ViewModel.FunctionTreeNodeDto>()
            };

            // 找出子節點 (對應VB: foundRows = inDt.Select("PARENT_FUN_ID = '" & key & "' "))
            var children = functions.Where(f => f.PARENT_FUN_ID == currentFunction.FUN_ID)
                                  .OrderBy(f => f.SORT_ORDER)
                                  .ThenBy(f => f.FUN_ID)
                                  .ToList();

            if (children.Any())
            {
                // 有子節點，遞迴處理 (對應VB: For idx As Integer = 0 To foundRows.Count - 1)
                foreach (var child in children)
                {
                    var childNode = BuildFunctionTreeRecursive(functions, child);
                    if (childNode != null)
                    {
                        node.Children.Add(childNode);
                    }
                }
                node.IsLeaf = false;
            }
            else
            {
                node.IsLeaf = true;
                node.Children = new List<Med3Core.IAMNC.Business.ViewModel.FunctionTreeNodeDto>();
            }

            return node;
        }

        /// <summary>
        /// 計算樹狀結構總節點數
        /// </summary>
        /// <param name="node">根節點</param>
        /// <returns>總節點數</returns>
        private int CountTreeNodes(Med3Core.IAMNC.Business.ViewModel.FunctionTreeNodeDto node)
        {
            if (node == null) return 0;

            int count = 1; // 當前節點
            foreach (var child in node.Children)
            {
                count += CountTreeNodes(child);
            }
            return count;
        }

        #endregion

        #region 父功能查詢資料+TreeView 組成邏輯
        /// <summary>
        /// 改用 GetParentFunctions02
        /// </summary>
        /// <param name="apId">系統代號</param>
        /// <returns>父功能查詢結果</returns>
        public async Task<ApiResponseVM<Med3Core.IAMNC.Business.Models.Dtos.IAMNC1020.ParentFunctionDto>> GetParentFunctions02(string apId)
        {
            using var activity = _activitySource.StartActivity("GetParentFunctions");
            try
            {
                var selectedApId = string.IsNullOrWhiteSpace(apId)
                    ? "MED3"
                    : apId.Trim().ToUpperInvariant();

                // Step 1: 下拉選單系統下拉選單 
                var systemListTask = _commonService.GetSystemList();
                await Task.WhenAll(systemListTask);
                var systemList = await systemListTask;

                var selectedSystem = systemList.FirstOrDefault(x =>
                    string.Equals(x.Value, selectedApId, StringComparison.OrdinalIgnoreCase));

                if (selectedSystem == null)
                {
                    return ApiResponseVM<Med3Core.IAMNC.Business.Models.Dtos.IAMNC1020.ParentFunctionDto>.NotFound(ErrorCodes.System.NOT_FOUND);
                }

                var functions = (await _repository.GetFunctionHierarchyData(selectedApId)).ToList();
                var rootNode = BuildParentFunctionTree(selectedApId, functions);
                var totalNodes = CountParentFunctionTreeNodes(rootNode);

                var result = new Med3Core.IAMNC.Business.Models.Dtos.IAMNC1020.ParentFunctionDto
                {
                    ApId = selectedApId,
                    ApName = selectedSystem.Label ?? selectedApId,
                    ApList = systemList,
                    ParentOptions = systemList,
                    RootNode = rootNode,
                    TotalNodes = totalNodes
                };

                _nLogger.Info($"GetParentFunctions02 成功: ApId={selectedApId}, SystemCount={systemList.Count}, TotalNodes={totalNodes}");

                return ApiResponseVM<Med3Core.IAMNC.Business.Models.Dtos.IAMNC1020.ParentFunctionDto>.Ok("success", result);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                _nLogger.Error(ex, $"GetParentFunctions02 發生例外: ApId={apId}, Error={ex.Message}");
                throw;
            }
        }

        private Med3Core.IAMNC.Business.Models.Dtos.IAMNC1020.FunctionTreeNodeDto BuildParentFunctionTree(
            string apId,
            IEnumerable<FunEntity> functions)
        {
            var functionList = functions.ToList();

            var rootNode = new Med3Core.IAMNC.Business.Models.Dtos.IAMNC1020.FunctionTreeNodeDto
            {
                FunctionId = apId,
                FunctionName = apId,
                ParentFunctionId = string.Empty,
                Text = apId,
                IsLeaf = !functionList.Any(),
                Children = new List<Med3Core.IAMNC.Business.Models.Dtos.IAMNC1020.FunctionTreeNodeDto>()
            };

            var rootChildren = functionList
                .Where(x => string.Equals(x.PARENT_FUN_ID, "ROOT", StringComparison.OrdinalIgnoreCase))
                .OrderBy(x => x.SORT_ORDER)
                .ThenBy(x => x.FUN_ID)
                .ToList();

            foreach (var child in rootChildren)
            {
                rootNode.Children.Add(BuildParentFunctionTreeNode(functionList, child));
            }

            rootNode.IsLeaf = rootNode.Children.Count == 0;

            return rootNode;
        }

        private Med3Core.IAMNC.Business.Models.Dtos.IAMNC1020.FunctionTreeNodeDto BuildParentFunctionTreeNode(
            IReadOnlyCollection<FunEntity> functions,
            FunEntity currentFunction)
        {
            var node = new Med3Core.IAMNC.Business.Models.Dtos.IAMNC1020.FunctionTreeNodeDto
            {
                FunctionId = currentFunction.FUN_ID,
                ParentFunctionId = currentFunction.PARENT_FUN_ID,
                FunctionName = currentFunction.FUN_NAME,
                FunctionDesc = currentFunction.FUN_DESC,
                PrgPath = currentFunction.FUN_PATH,
                SortOrder = currentFunction.SORT_ORDER,
                Text = $"{currentFunction.FUN_NAME}_{currentFunction.FUN_ID}",
                Children = new List<Med3Core.IAMNC.Business.Models.Dtos.IAMNC1020.FunctionTreeNodeDto>()
            };

            var children = functions
                .Where(x => string.Equals(x.PARENT_FUN_ID, currentFunction.FUN_ID, StringComparison.OrdinalIgnoreCase))
                .OrderBy(x => x.SORT_ORDER)
                .ThenBy(x => x.FUN_ID)
                .ToList();

            foreach (var child in children)
            {
                node.Children.Add(BuildParentFunctionTreeNode(functions, child));
            }

            node.IsLeaf = node.Children.Count == 0;

            return node;
        }

        private int CountParentFunctionTreeNodes(Med3Core.IAMNC.Business.Models.Dtos.IAMNC1020.FunctionTreeNodeDto? node)
        {
            if (node == null)
            {
                return 0;
            }

            return 1 + node.Children.Sum(CountParentFunctionTreeNodes);
        }
        #endregion


        /// <summary>
        /// 解析 CSV 檔案
        /// 參考 VB.NET: 第635-645行 - CSV解析邏輯
        /// </summary>
        private async Task<List<CsvRecordDto>> ParseCsvFileAsync(IFormFile csvFile)
        {
            var records = new List<CsvRecordDto>();
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            using (var reader = new StreamReader(
                    csvFile.OpenReadStream(),
                    System.Text.Encoding.GetEncoding("Big5"),       // Big5 編碼
                    detectEncodingFromByteOrderMarks: true))         // 有 BOM 則自動偵測
            {
                // 讀取標題行
                var headerLine = await reader.ReadLineAsync();
                if (string.IsNullOrEmpty(headerLine))
                {
                    throw new InvalidOperationException(CsvValidation.TITLE_EMPTY);
                }

                var headers = headerLine.Split(',');

                // 驗證欄位數量
                if (headers.Length < 13)
                {
                    throw new InvalidOperationException(CsvValidation.FORMAT_ERROR);
                }

                // 逐行讀取資料
                string line;
                while ((line = await reader.ReadLineAsync()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    var fields = line.Split(',');

                    if (fields.Length < 13)
                        throw new InvalidOperationException($"資料行欄位數不足: {line}");

                    records.Add(new CsvRecordDto
                    {
                        SystemId = fields[0].Trim(),
                        BusCode = fields[1].Trim(),
                        FunctionId = fields[2].Trim(),
                        FunctionName = fields[3].Trim(),
                        FunCategory = fields[4].Trim(),
                        FunctionVisible = fields[5].Trim(),
                        ProgramPath = fields[6].Trim(),
                        ParentFunctionId = fields[7].Trim(),
                        SortOrder = fields[8].Trim(),
                        TargetUserMark = fields[9].Trim(),
                        RemoteCallFlag = fields[10].Trim(),
                        IsSingleAuth = fields[11].Trim(),
                        FunDesc = fields[12].Trim()
                    });
                }
            }

            return records;
        }

        /// <summary>
        /// 驗證單筆記錄
        /// 參考 VB.NET: 第648-744行 - 資料驗證邏輯
        /// </summary>
        private (bool IsValid, List<string> Errors) ValidateRecord(
            CsvRecordDto record,
            int rowNumber,
            string expectedSystemId,
            HashSet<string> existingFunctions,
            HashSet<string> parentFunctionIds)
        {
            var errors = new List<string>();

            // 參考 VB.NET: 第649-655行 - 系統驗證
            if (string.IsNullOrEmpty(record.SystemId))
            {
                errors.Add($"第{rowNumber}筆系統為必要條件");
            }
            else if (record.SystemId != expectedSystemId)
            {
                errors.Add($"第{rowNumber}筆系統錯誤");
            }

            // 子系統代碼驗證
            if (string.IsNullOrEmpty(record.BusCode))
            {
                errors.Add($"第{rowNumber}筆子系統代碼為必要條件");
            }

            // 參考 VB.NET: 第656-659行 - 程式功能名稱驗證
            if (string.IsNullOrEmpty(record.FunctionName))
            {
                errors.Add($"第{rowNumber}筆程式功能名稱為必要條件");
            }

            // 程式功能類別驗證
            if (string.IsNullOrEmpty(record.FunCategory))
            {
                errors.Add($"第{rowNumber}筆程式功能類別為必要條件");
            }
            else if (record.FunCategory != "1" && record.FunCategory != "3" && record.FunCategory.ToUpper() != "X")
            {
                errors.Add($"第{rowNumber}筆程式功能類別僅能為1,3,X");
            }

            // 參考 VB.NET: 第660-666行 - 顯示與否驗證
            if (string.IsNullOrEmpty(record.FunctionVisible))
            {
                errors.Add($"第{rowNumber}筆顯示與否為必要條件");
            }
            else if (record.FunctionVisible.ToUpper() != "Y" && record.FunctionVisible.ToUpper() != "N")
            {
                errors.Add($"第{rowNumber}筆顯示與否只能為Y/N");
            }
            else if (record.FunCategory == "3" && record.FunctionVisible.ToUpper() != "N")
            {
                errors.Add($"第{rowNumber}筆當程式類別為3時，顯示與否只能為N");
            }

            // 參考 VB.NET: 第667-670行 - 父程式功能代號驗證
            if (string.IsNullOrEmpty(record.ParentFunctionId))
            {
                errors.Add($"第{rowNumber}筆父程式功能代號為必要條件");
            }

            // 參考 VB.NET: 第671-675行 - 使用對象註記驗證
            if (!string.IsNullOrEmpty(record.TargetUserMark) &&
                record.TargetUserMark.ToUpper() != "H" &&
                record.TargetUserMark.ToUpper() != "B")
            {
                errors.Add($"第{rowNumber}筆使用對象註記只能為H/B/空白");
            }

            // 參考 VB.NET: 第676-679行 - 遠端呼叫註記驗證
            if (!string.IsNullOrEmpty(record.RemoteCallFlag) && record.RemoteCallFlag.Length != 2)
            {
                errors.Add($"第{rowNumber}筆遠端呼叫註記長度為2碼");
            }

            // 參考 VB.NET: 第680-684行 - 單一授權驗證
            if (!string.IsNullOrEmpty(record.IsSingleAuth) &&
                record.IsSingleAuth.ToUpper() != "Y" &&
                record.IsSingleAuth.ToUpper() != "N")
            {
                errors.Add($"第{rowNumber}筆單一授權只能為Y/N");
            }

            // 參考 VB.NET: 第685-692行 - 程式功能代號驗證
            if (string.IsNullOrEmpty(record.FunctionId))
            {
                errors.Add($"第{rowNumber}筆程式功能代號為必要條件");
            }
            else
            {
                // 參考 VB.NET: 第693-697行 - MED2系統長度檢查
                if (record.SystemId == "MED3" && record.FunctionId.Length < 8)
                {
                    errors.Add($"第{rowNumber}筆系統為MED3程式功能代號長度需大於8");
                }

                // 參考 VB.NET: 第717-722行 - 重複檢查
                var functionKey = $"{record.SystemId}_{record.FunctionId}";
                if (existingFunctions.Contains(functionKey))
                {
                    errors.Add($"第{rowNumber}筆程式功能代號重複");
                }
                else
                {
                    existingFunctions.Add(functionKey);
                }

                // 收集父功能代號供後續檢查
                if (!string.IsNullOrEmpty(record.ParentFunctionId))
                {
                    parentFunctionIds.Add(record.ParentFunctionId);
                }
            }

            return (errors.Count == 0, errors);
        }

        /// <summary>
        /// 取得所有現有功能代號
        /// 參考 VB.NET: 第698-716行 - 功能代號重複檢查邏輯
        /// </summary>
        private async Task<HashSet<string>> GetAllExistingFunctions(string systemId)
        {
            try
            {
                var functions = await _repository.GetFunctionsBySystem(systemId);
                return functions.Select(f => $"{f.SYSTEM_CODE}_{f.FUN_ID}").ToHashSet();
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetAllExistingFunctions 發生例外");
                return new HashSet<string>();
            }
        }

        /// <summary>
        /// 將 CSV 記錄轉換為 Entity
        /// 參考 VB.NET: 第745-758行 - DataRow 組成邏輯
        /// </summary>
        private static FunctionEntity MapToFunctionEntity(CsvRecordDto record, string userId)
        {
            return new FunctionEntity
            {
                SYSTEM_CODE = record.SystemId,
                BUS_CODE = record.BusCode,
                FUN_ID = record.FunctionId,
                FUN_NAME = record.FunctionName,
                FUN_CATEGORY = record.FunCategory.ToUpper(),
                FUN_VISIBLE = record.FunctionVisible.ToUpper(),
                PRG_PATH = record.ProgramPath,
                PARENT_FUN_ID = record.ParentFunctionId,
                SORT_ORDER = string.IsNullOrEmpty(record.SortOrder) ? null : record.SortOrder,
                TARGET_USER_MARK = record.TargetUserMark.ToUpper(),
                REMOTE_CALL_FLAG = record.RemoteCallFlag.ToUpper(),
                IS_SINGLE_AUTH = string.IsNullOrEmpty(record.IsSingleAuth) ? "N" : record.IsSingleAuth.ToUpper(),
                FUN_DESC = record.FunDesc,
                TXT_USER_ID = userId,
                CREATE_USER_ID = userId
            };
        }


        /// <summary>
        /// 查詢使用特定功能的角色清單
        /// 對應 VB.NET: QueryROLSelectedFun 方法
        /// </summary>
        /// <param name="systemId">系統代號</param>
        /// <param name="functionId">功能代號</param>
        /// <returns>使用該功能的角色清單</returns>
        public async Task<ApiResponseVM<List<RoleByFunctionDto>>> GetRolesByFunction(string systemId, string functionId)
        {
            using var activity = _activitySource.StartActivity("GetRolesByFunction");
            try
            {
                var roleData = await _repository.GetRolesByFunction(systemId, functionId);
                var roleList = roleData.Select(r => new RoleByFunctionDto
                {
                    RoleId = r.ROLE_ID,
                    RoleName = r.ROLE_NAME,
                    SystemId = r.SYSTEM_CODE,
                    FunctionId = r.FUN_ID
                }).ToList();

                return ApiResponseVM<List<RoleByFunctionDto>>.Ok(
                    $"查詢成功，找到 {roleList.Count} 個使用功能 {functionId} 的角色",
                    roleList);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                _nLogger.Error(ex, $"GetRolesByFunction 發生例外: SystemId={systemId}, FunctionId={functionId}, Error={ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 獲取程式路徑清單 - 與TreeView整合，因為資料來源相同
        /// </summary>
        /// <param name="systemId">系統代號</param>
        /// <returns>程式路徑清單</returns>
        /// 【程式路徑查詢服務】- 對應 VB: cmdOpenFun_Click  
        public async Task<ApiResponseVM<List<ProgramPathItemDto>>> GetProgramPaths(string systemId)
        {
            using var activity = _activitySource.StartActivity("GetProgramPaths");
            try
            {
                if (string.IsNullOrWhiteSpace(systemId))
                {
                    var errorMsg = ApiResponseVM<object>.ValidationFail(Validation.REQUIRED_SYSTEM);
                }

                var pathData = await _repository.GetProgramPaths(systemId);
                var result = pathData.Select(p => new ProgramPathItemDto
                {
                    FunctionId = p.FUN_ID,
                    FunName = p.FUN_NAME,
                    PrgPath = p.FUN_PATH,
                    ParentPath = p.PARENT_FUN_ID,
                    FullPath = string.IsNullOrEmpty(p.FUN_PATH) ? "" : p.FUN_PATH
                }).ToList();

                return ApiResponseVM<List<ProgramPathItemDto>>.Ok("Success", result);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                _nLogger.Error(ex, $"GetProgramPaths 發生例外: SystemId={systemId}, Error={ex.Message}");
                throw;
            }
        }

        #region CSV 匯入資料
        /// <summary>
        /// 從 CSV 檔案匯入功能權限資料
        /// </summary>
        public async Task<ApiResponseVM<Import1020ResultWithDataDto>> ImportFunctionsFromCsv(CsvImportQuery query, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-ImportFunctionsFromCsv");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-ImportFunctionsFromCsv",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info($"1020 ImportFunctionsFromCsv -ApId: {query.ApId}, ImportOption: {query.ImportOption}, FileName: {query.File.FileName}, LoginUserId: {loginContext.UserId}");

                        #region 基本驗證
                        if (string.IsNullOrWhiteSpace(query.ImportOption))
                        {
                            return ApiResponseVM<Import1020ResultWithDataDto>.ValidationFail(Common.REQUIRED_FIELD);
                        }

                        // 檢查檔案副檔名是否為 CSV
                        if (!query.File.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                        {
                            return ApiResponseVM<Import1020ResultWithDataDto>.ValidationFail("匯入檔案副檔名不是csv，更正後再重新執行匯入處理");
                        }
                        #endregion

                        // ========== 步驟 1: 解析 CSV ==========
                        var validateResult = await ValidateAndParseImportFile(query);

                        // ========== 步驟 2: 驗證失敗，直接返回 ==========
                        if (!validateResult.IsValid)
                        {
                            _nLogger.Warn("1030 匯入檔案驗證失敗: {ErrorMessage}", string.Join(", ", validateResult.ErrorMsgs));
                            return ApiResponseVM<Import1020ResultWithDataDto>.Fail(validateResult.IsValid.ToString(), validateResult);
                        }

                        var importList = validateResult.TotalRows;
                        _nLogger.Info($@"驗證通過，匯入的種類是: {query.ImportOption}");
                        _nLogger.Info("驗證通過，資料統計: {TotalRows} 筆", validateResult.TotalRows);

                        var importFunList = validateResult.ImportFunList;
                        var importFunBtnList = validateResult.ImportBtnList;
                        var errowRow = false;

                        // ========== 步驟 3: 驗證通過後寫入資料庫 ==========
                        _nLogger.Info("開始執行批次匯入，準備寫入資料庫");

                        if (query.ImportOption == "1")
                        {
                            _nLogger.Info($@"匯入選項為 1，執行程式功能(IAMCO_FUN)的匯入; 資料有 {importFunList.Count} 筆");

                            if (importFunList.Count == 0)
                            {
                                _nLogger.Info($@"匯入選項為 1，無筆數，不執行匯入處理");
                                return ApiResponseVM<Import1020ResultWithDataDto>.Fail("無資料匯入", validateResult);
                            }

                            errowRow = await _repository.ImportFunFromCSV(importFunList, loginContext);
                        }
                        else if (query.ImportOption == "2")
                        {
                            _nLogger.Info($@"匯入選項為 2，執行程式對應按鈕功能(IAMCO_FUN_BTN)匯入; 資料有 {importFunBtnList.Count} 筆");

                            if (importFunBtnList.Count == 0)
                            {
                                _nLogger.Info($@"匯入選項為 2，無筆數，不執行匯入處理");
                                return ApiResponseVM<Import1020ResultWithDataDto>.Fail("無資料匯入", validateResult);
                            }

                            errowRow = await _repository.ImportFunBtnFromCSV(importFunBtnList, loginContext);
                        }

                        if (errowRow)
                        {
                            _nLogger.Info("批次匯入成功，共處理 {importCount} 筆資料", validateResult.TotalRows);
                            return ApiResponseVM<Import1020ResultWithDataDto>.Ok("Success");
                        }

                        return ApiResponseVM<Import1020ResultWithDataDto>.Fail("匯入失敗");
                    },
                    "1020 批次匯入程式功能完成",
                    "1020 批次匯入程式功能失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "ImportFunctionsFromCsv 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        #region Private Helper Methods for Import
        /// <summary>
        /// 驗證並解析匯入檔案
        /// 統整驗證和解析邏輯，避免重複處理，採用「收集所有錯誤」模式
        /// </summary>
        /// <param name="dto">驗證查詢物件</param>
        /// <returns>包含驗證結果和解析後資料的完整結果</returns>
        private async Task<Import1020ResultWithDataDto> ValidateAndParseImportFile(CsvImportQuery dto)
        {
            using var activity = _activitySource.StartActivity("Service-1020-ValidateAndParseImportFile");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                  "Service-ValidateAndParseImportFile",
                  _nLogger,
                  _activitySource,
                  async () =>
                  {
                      _nLogger.Debug("1020 開始驗證匯入檔案，FileName={FileName}",
                          dto.File.FileName);

                      var errors = new List<string>();
                      List<FunEntity>? importFunList = null;
                      List<FunBtnEntity>? importFunBtnList = null;

                      // 解析 CSV 內容（只有在副檔名正確時才解析）
                      var csvDtoList = await ParseCsvContent(dto.File, dto);

                      // 驗證沒有通過，直接返回錯誤訊息
                      if (!csvDtoList.IsValid)
                      {
                          return csvDtoList;
                      }

                      int GetNextCsvErrorRowNumber() => csvDtoList.ErrorMsgs.Any() ? csvDtoList.ErrorMsgs.Max(x => x.RowNumber) + 1 : 1;

                      // 根據不同的匯入選項，執行不同的匯入邏輯
                      if (dto.ImportOption == "1")
                      {
                          if (csvDtoList.ImportFunList.Count == 0)
                          {
                              csvDtoList.ErrorMsgs.Add(new ImportErrorMessageDto
                              {
                                  RowNumber = GetNextCsvErrorRowNumber(),
                                  ErrorMessage = $"CSV 檔案(程式功能)無有效資料"
                              });

                              _nLogger.Warn("CSV 檔案(程式功能)無有效資料");
                          }
                          else
                          {
                              _nLogger.Debug("CSV 檔案(程式功能)解析成功，資料筆數: {Count}", csvDtoList.ImportFunList.Count);
                          }

                          csvDtoList.TotalRows = csvDtoList.ImportFunList.Count;

                          _nLogger.Info("檔案驗證成功，資料筆數: {DataCount}, ", csvDtoList.TotalRows);
                      }
                      else if (dto.ImportOption == "2")
                      {
                        if (csvDtoList.ImportBtnList.Count == 0)
                        {
                            csvDtoList.ErrorMsgs.Add(new ImportErrorMessageDto
                            {
                                RowNumber = GetNextCsvErrorRowNumber(),
                                ErrorMessage = $"CSV 檔案(程式對應按鈕)無有效資料"
                            });

                            _nLogger.Warn("CSV 檔案(程式對應按鈕)無有效資料");
                        }
                        else
                        {
                            _nLogger.Debug("CSV 檔案(程式對應按鈕)解析成功，資料筆數: {Count}", csvDtoList.ImportBtnList.Count);
                        }

                          csvDtoList.TotalRows = csvDtoList.ImportBtnList.Count;

                          _nLogger.Info("檔案驗證成功，資料筆數: {DataCount}, ", csvDtoList.TotalRows);
                      }
                     
                      return csvDtoList;
                  });
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "1020 ValidateAndParseImportFile 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 解析 CSV 內容
        /// 第二列是標題列
        /// 第四列是資料列，從第四列開始才是實際的匯入資料
        /// </summary>
        /// <param name="file">CSV 檔案</param>
        /// <returns>解析後的匯入資料清單</returns>
        private async Task<Import1020ResultWithDataDto> ParseCsvContent(IFormFile file, CsvImportQuery dto)
        {
            using var activity = _activitySource.StartActivity("Service-1020-ParseCsvContent");
            try
            {
                #region 預設參數
                using var stream = file.OpenReadStream();
                using var reader = new StreamReader(stream, Encoding.UTF8);

                var csvContent = await reader.ReadToEndAsync();

                // 回傳最後解析結果，包含驗證結果、錯誤訊息、匯入資料清單和統計資訊
                var result = new Import1020ResultWithDataDto
                {
                    ImportFunList = new List<FunEntity>(),
                    ImportBtnList = new List<FunBtnEntity>(),
                };

                // 錯誤訊息清單，用於收集每一行的錯誤訊息
                var errorList = new List<ImportErrorMessageDto>();

                using var stringReader = new StringReader(csvContent);

                int GetNextErrorRowNumber() => errorList.Any() ? errorList.Max(x => x.RowNumber) + 1 : 1;

                string? line;
                // 第幾列
                int lineNumber = 3;
                // 回傳錯誤訊息的序號
                int RowNumber = 1;
                // 錯誤訊息
                string errMsg = null;
                #endregion

                var firstLine = stringReader.ReadLine();  // 第1列(說明)
                var headerLine = stringReader.ReadLine(); // 第2列(標題)
                var thirdLine = stringReader.ReadLine(); // 第3列(範本)

                if (string.IsNullOrWhiteSpace(headerLine))
                {
                    throw new Exception(CsvValidation.TITLE_EMPTY);
                }

                // 根據不同的匯入選項，執行不同的匯入邏輯
                if (dto.ImportOption == "1")
                {
                    #region 匯入 = 1.程式功能

                    var headers = headerLine.Split(',');
                    if (headers.Length < 27)
                    {
                        errorList.Add(new ImportErrorMessageDto
                        {
                            RowNumber = 1,
                            ErrorMessage = "CSV檔格式錯誤，格式應為*應用系統代號,*程式功能代號,*程式功能名稱,*程式功能路徑,*父功能代號(上一層),*同仁稽核型態,程式功能說明,需求單位代碼,暑本部之權責單位代碼,臺北業務組之權屬單位代碼,北區業務組之權屬單位代碼,中區業務組之權屬單位代碼,南區業務組之權屬單位代碼,高屏業務組之權屬單位代碼,東區業務組之權屬單位代碼,使用對象註記,是否為可單一授權功能,是否顯示功能選單,遠端程式呼叫介面,遠端系統代碼,遠端功能代碼,排序,稽核層級,稽核預設原因,稽核擴充欄位一,稽核擴充欄位二,稽核擴充欄位三,子系統代號"
                        });
                    }

                    while ((line = stringReader.ReadLine()) != null)
                    {
                        errMsg = null;

                        lineNumber++;

                        if (string.IsNullOrWhiteSpace(line))
                        {
                            continue;
                        }

                        var cells = line.Split(',');
                        if (cells.Length < 27)
                        {
                            RowNumber++;
                            errorList.Add(new ImportErrorMessageDto
                            {
                                RowNumber = GetNextErrorRowNumber(),
                                ErrorMessage = $"第{lineNumber}筆欄位數不符"
                            });

                            errMsg = $"第{lineNumber}筆欄位數不符";
                            _nLogger.Error(errMsg);

                            continue;
                        }

                        #region 取得每個欄位的值
                        // 前6個欄位為必填欄位，後面欄位為選填欄位
                        var apId = cells[0].Trim();
                        var funId = cells[1].Trim();
                        var funName = cells[2].Trim();
                        var funPath = cells[3].Trim();
                        var parentFunId = cells[4].Trim();
                        var auditType = cells[5].Trim();

                        // 以下欄位為選填欄位
                        var funDesc = cells[6].Trim();
                        var ouId = cells[7].Trim();
                        var mgrOuId0 = cells[8].Trim();
                        var mgrOuId1 = cells[9].Trim();
                        var mgrOuId2 = cells[10].Trim();
                        var mgrOuId3 = cells[11].Trim();
                        var mgrOuId4 = cells[12].Trim();
                        var mgrOuId5 = cells[13].Trim();
                        var mgrOuId6 = cells[14].Trim();
                        var usedBy = cells[15].Trim();
                        var isSingleAuth = cells[16].Trim();
                        var isVisible = cells[17].Trim();
                        var remoteCall = cells[18].Trim();
                        var remoteSubSys = cells[19].Trim();
                        var remoteFunId = cells[20].Trim();
                        var sortOrder = cells[21].Trim();                        
                        var auditLevel = cells[22].Trim();
                        var auditReason = cells[23].Trim();
                        var auditExpand1 = cells[24].Trim();
                        var auditExpand2 = cells[25].Trim();
                        var auditExpand3 = cells[26].Trim();
                        var subSys = cells[27].Trim();
                        #endregion

                        #region 驗證每一列
                        if (string.IsNullOrWhiteSpace(apId))
                        {
                            errMsg = $"第{lineNumber}筆系統代號為必填欄位";
                            errorList.Add(new ImportErrorMessageDto
                            {
                                RowNumber = GetNextErrorRowNumber(),
                                ErrorMessage = errMsg
                            });

                            _nLogger.Error(errMsg);
                        }

                        // 檢查應用系統是否存在，應該要存在
                        var isExists = await _iAMNC1010Repository.CheckFunctionExists(apId);
                        if (!isExists)
                        {
                            errMsg = $"第{lineNumber}筆系統代號不存在";
                            errorList.Add(new ImportErrorMessageDto
                            {
                                RowNumber = GetNextErrorRowNumber(),
                                ErrorMessage = errMsg
                            });

                            _nLogger.Error(errMsg);
                        }

                        if (string.IsNullOrWhiteSpace(funId))
                        {
                            errMsg = $"第{lineNumber}筆程式功能代號為必填欄位";
                            errorList.Add(new ImportErrorMessageDto
                            {
                                RowNumber = GetNextErrorRowNumber(),
                                ErrorMessage = errMsg
                            });

                            _nLogger.Error(errMsg);
                        }

                        // 檢查程式功能是否存在，不可重複
                        isExists = await CheckFunctionExists(apId, funId);
                        if (isExists)
                        {
                            errMsg = $"第{lineNumber}筆程式功能已存在，不可重複";
                            errorList.Add(new ImportErrorMessageDto
                            {
                                RowNumber = GetNextErrorRowNumber(),
                                ErrorMessage = errMsg
                            });

                            _nLogger.Error(errMsg);
                        }

                        if (string.IsNullOrWhiteSpace(funName))
                        {
                            errMsg = $"第{lineNumber}筆程式功能名稱為必填欄位";
                            errorList.Add(new ImportErrorMessageDto
                            {
                                RowNumber = GetNextErrorRowNumber(),
                                ErrorMessage = errMsg
                            });

                            _nLogger.Error(errMsg);
                        }

                        if (string.IsNullOrWhiteSpace(funPath))
                        {
                            errMsg = $"第{lineNumber}筆程式功能路徑為必填欄位";
                            errorList.Add(new ImportErrorMessageDto
                            {
                                RowNumber = GetNextErrorRowNumber(),
                                ErrorMessage = errMsg
                            });

                            _nLogger.Error(errMsg);
                        }

                        if (string.IsNullOrWhiteSpace(parentFunId))
                        {
                            errMsg = $"第{lineNumber}筆父功能代號(上一層)為必填欄位";
                            errorList.Add(new ImportErrorMessageDto
                            {
                                RowNumber = GetNextErrorRowNumber(),
                                ErrorMessage = errMsg
                            });

                            _nLogger.Error(errMsg);
                        }

                        if (string.IsNullOrWhiteSpace(auditType))
                        {
                            errMsg = $"第{lineNumber}筆同仁稽核型態為必填欄位";
                            errorList.Add(new ImportErrorMessageDto
                            {
                                RowNumber = GetNextErrorRowNumber(),
                                ErrorMessage = errMsg
                            });

                            _nLogger.Error(errMsg);
                        }

                        if (!string.IsNullOrWhiteSpace(auditType) && new[] { "1", "2", "3" }.Contains(auditType))
                        {
                            if (string.IsNullOrWhiteSpace(auditLevel))
                            {
                                errMsg = $"第{lineNumber}筆稽核層級為必填欄位";
                                errorList.Add(new ImportErrorMessageDto
                                {
                                    RowNumber = GetNextErrorRowNumber(),
                                    ErrorMessage = errMsg
                                });

                                _nLogger.Error(errMsg);
                            }

                            if (auditType == "1")
                            {
                                if (string.IsNullOrWhiteSpace(auditReason))
                                {
                                    errMsg = $"第{lineNumber}筆稽核預設原因為必填欄位";
                                    errorList.Add(new ImportErrorMessageDto
                                    {
                                        RowNumber = GetNextErrorRowNumber(),
                                        ErrorMessage = errMsg
                                    });
                                    _nLogger.Error(errMsg);
                                }
                            }

                            if (string.IsNullOrWhiteSpace(auditExpand1))
                            {
                                errMsg = $"第{lineNumber}筆稽核擴充欄位一為必填欄位";
                                errorList.Add(new ImportErrorMessageDto
                                {
                                    RowNumber = GetNextErrorRowNumber(),
                                    ErrorMessage = errMsg
                                });

                                _nLogger.Error(errMsg);
                            }

                            if (string.IsNullOrWhiteSpace(auditExpand2))
                            {
                                errMsg = $"第{lineNumber}筆稽核擴充欄位二為必填欄位";
                                errorList.Add(new ImportErrorMessageDto
                                {
                                    RowNumber = GetNextErrorRowNumber(),
                                    ErrorMessage = errMsg
                                });

                                _nLogger.Error(errMsg);
                            }

                            if (string.IsNullOrWhiteSpace(auditExpand3))
                            {
                                errMsg = $"第{lineNumber}筆稽核擴充欄位三為必填欄位";
                                errorList.Add(new ImportErrorMessageDto
                                {
                                    RowNumber = GetNextErrorRowNumber(),
                                    ErrorMessage = errMsg
                                });

                                _nLogger.Error(errMsg);
                            }
                        }

                        // 如果沒有錯誤訊息，將資料加入匯入清單
                        if (string.IsNullOrEmpty(errMsg))
                        {
                            result.ImportFunList.Add(new FunEntity
                            {
                                AP_ID = apId,
                                FUN_ID = funId,
                                FUN_NAME = funName,
                                FUN_PATH = funPath,
                                FUN_DESC = string.IsNullOrWhiteSpace(funDesc) ? null : funDesc,
                                PARENT_FUN_ID = parentFunId,
                                OU_ID = string.IsNullOrWhiteSpace(ouId) ? null : ouId,
                                MGR_OU_ID0 = string.IsNullOrWhiteSpace(mgrOuId0) ? null : mgrOuId0,
                                MGR_OU_ID1 = string.IsNullOrWhiteSpace(mgrOuId1) ? null : mgrOuId1,
                                MGR_OU_ID2 = string.IsNullOrWhiteSpace(mgrOuId2) ? null : mgrOuId2,
                                MGR_OU_ID3 = string.IsNullOrWhiteSpace(mgrOuId3) ? null : mgrOuId3,
                                MGR_OU_ID4 = string.IsNullOrWhiteSpace(mgrOuId4) ? null : mgrOuId4,
                                MGR_OU_ID5 = string.IsNullOrWhiteSpace(mgrOuId5) ? null : mgrOuId5,
                                MGR_OU_ID6 = string.IsNullOrWhiteSpace(mgrOuId6) ? null : mgrOuId6,
                                USED_BY = string.IsNullOrWhiteSpace(usedBy) ? null : usedBy,
                                IS_SINGLE_AUTH = string.IsNullOrWhiteSpace(isSingleAuth) ? null : isSingleAuth,
                                IS_VISIBLE = string.IsNullOrWhiteSpace(isVisible) ? null : isVisible,
                                REMOTE_CALL = string.IsNullOrWhiteSpace(remoteCall) ? null : remoteCall,
                                REMOTE_SUB_SYS = string.IsNullOrWhiteSpace(remoteSubSys) ? null : remoteSubSys,
                                REMOTE_FUN_ID = string.IsNullOrWhiteSpace(remoteFunId) ? null : remoteFunId,
                                SORT_ORDER = string.IsNullOrWhiteSpace(sortOrder) ? null : sortOrder,
                                AUDIT_TYPE = auditType,
                                AUDIT_LEVEL = string.IsNullOrWhiteSpace(auditLevel) ? null : auditLevel,
                                AUDIT_REASON = string.IsNullOrWhiteSpace(auditReason) ? null : auditReason,
                                AUDIT_EXPAND1 = string.IsNullOrWhiteSpace(auditExpand1) ? null : auditExpand1,
                                AUDIT_EXPAND2 = string.IsNullOrWhiteSpace(auditExpand2) ? null : auditExpand2,
                                AUDIT_EXPAND3 = string.IsNullOrWhiteSpace(auditExpand3) ? null : auditExpand3,
                                SUB_SYS = string.IsNullOrWhiteSpace(subSys) ? null : subSys,
                            });
                        }
                        #endregion
                    }

                    // 有任何錯誤，就不匯入
                    if (errorList.Any())
                    {
                        return new Import1020ResultWithDataDto
                        {
                            IsValid = false,
                            IsImported = false,
                            ErrorMsgs = errorList,
                            ImportFunList = new List<FunEntity>()
                        };
                    }

                    #endregion
                }
                else if (dto.ImportOption == "2")
                {
                    #region 匯入 = 2.程式對應按鈕

                    var btnHeaders = headerLine.Split(',');
                    if (btnHeaders.Length < 5)
                    {
                        errorList.Add(new ImportErrorMessageDto
                        {
                            RowNumber = 1,
                            ErrorMessage = "CSV檔格式錯誤，格式應為*應用系統代號,*程式功能代號,*功能按鍵代號,*功能按鍵名稱,*排序"
                        });
                    }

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
                            errMsg = $"第{lineNumber}筆欄位數不符";

                            errorList.Add(new ImportErrorMessageDto
                            {
                                RowNumber = GetNextErrorRowNumber(),
                                ErrorMessage = errMsg
                            });

                            _nLogger.Error(errMsg);

                            continue;
                        }

                        var apId = cells[0].Trim();
                        var funId = cells[1].Trim();
                        var btnId = cells[2].Trim();
                        var btnName = cells[3].Trim();
                        var sortOrder = cells[4].Trim();

                        #region 驗證每一列
                        if (string.IsNullOrWhiteSpace(apId))
                        {
                            errMsg = $"第{lineNumber}筆系統代號為必填欄位";
                            errorList.Add(new ImportErrorMessageDto
                            {
                                RowNumber = GetNextErrorRowNumber(),
                                ErrorMessage = errMsg
                            });

                            _nLogger.Error(errMsg);
                        }

                        // 檢查應用系統是否存在，應該要存在
                        var isExists = await _iAMNC1010Repository.CheckFunctionExists(apId);
                        if (!isExists)
                        {
                            errMsg = $"第{lineNumber}筆系統代號不存在";
                            errorList.Add(new ImportErrorMessageDto
                            {
                                RowNumber = GetNextErrorRowNumber(),
                                ErrorMessage = errMsg
                            });

                            _nLogger.Error(errMsg);
                        }

                        if (string.IsNullOrWhiteSpace(funId))
                        {
                            errMsg = $"第{lineNumber}筆程式功能為必填欄位";
                            errorList.Add(new ImportErrorMessageDto
                            {
                                RowNumber = GetNextErrorRowNumber(),
                                ErrorMessage = errMsg
                            });

                            _nLogger.Error(errMsg);
                        }

                        // 檢查程式功能是否存在，應該要存在
                        isExists = await CheckFunctionExists(apId, funId);
                        if (!isExists)
                        {
                            errMsg = $"第{lineNumber}筆程式功能不存在";
                            errorList.Add(new ImportErrorMessageDto
                            {
                                RowNumber = GetNextErrorRowNumber(),
                                ErrorMessage = errMsg
                            });

                            _nLogger.Error(errMsg);
                        }

                        if (string.IsNullOrWhiteSpace(btnId))
                        {
                            errMsg = $"第{lineNumber}筆按鈕代號為必填欄位";
                            errorList.Add(new ImportErrorMessageDto
                            {
                                RowNumber = GetNextErrorRowNumber(),
                                ErrorMessage = errMsg
                            });

                            _nLogger.Error(errMsg);
                        }

                        // 檢查按鈕代號是否存在，不可重複
                        isExists = await _repository.CheckFunBtnExists(apId, funId, btnId);
                        if (isExists)
                        {
                            errMsg = $"第{lineNumber}筆按鈕代號已存在";
                            errorList.Add(new ImportErrorMessageDto
                            {
                                RowNumber = GetNextErrorRowNumber(),
                                ErrorMessage = errMsg
                            });

                            _nLogger.Error(errMsg);
                        }

                        if (string.IsNullOrWhiteSpace(sortOrder))
                        {
                            errMsg = $"第{lineNumber}筆按鈕排序為必填欄位";
                            errorList.Add(new ImportErrorMessageDto
                            {
                                RowNumber = GetNextErrorRowNumber(),
                                ErrorMessage = errMsg
                            });

                            _nLogger.Error(errMsg);
                        }
                        #endregion

                        // 如果沒有錯誤訊息，將資料加入匯入清單
                        if (string.IsNullOrEmpty(errMsg))
                        {
                            result.ImportBtnList.Add(new FunBtnEntity
                            {
                                AP_ID = apId,
                                FUN_ID = funId,
                                BTN_ID = btnId,
                                BTN_NAME = btnName,
                                SORT_ORDER = sortOrder,
                            });
                        }
                    }

                    if (result.ImportBtnList.Count > 0)
                    {
                        // 驗證按鈕代號是否重複（同一檔案內）
                        var duplicateBtns = result.ImportBtnList
                             .GroupBy(x => new { x.FUN_ID, x.BTN_ID })
                            .Where(g => g.Count() > 1)
                            .Select(g => g.Key)
                            .ToList();

                        if (duplicateBtns.Count != 0)
                        {
                            errMsg = $"CSV 檔案中有重複的按鈕代號: {string.Join(", ", duplicateBtns)}";
                            errorList.Add(new ImportErrorMessageDto
                            {
                                RowNumber = GetNextErrorRowNumber(),
                                ErrorMessage = errMsg
                            });

                            _nLogger.Error(errMsg);
                        }
                    }

                    // 有任何錯誤，就不匯入
                    if (errorList.Any())
                    {
                        return new Import1020ResultWithDataDto
                        {
                            IsValid = false,
                            IsImported = false,
                            ErrorMsgs = errorList,
                            ImportBtnList = new List<FunBtnEntity>()
                        };
                    }
                    #endregion
                }


                return new Import1020ResultWithDataDto
                {
                    IsValid = true,
                    IsImported = false,
                    ErrorMsgs = errorList,
                    ImportFunList = result.ImportFunList,
                    ImportBtnList = result.ImportBtnList,
                };
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "ParseCsvContent 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        #endregion

        #endregion
    }
}