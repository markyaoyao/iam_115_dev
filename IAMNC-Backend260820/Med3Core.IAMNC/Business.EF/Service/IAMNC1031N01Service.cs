using Med3Core.IAMNC.Business.Helper;
using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1031;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.IAMNC1031;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Log.Common.Logging;
using NLog;
using System;
using System.Diagnostics;
using System.Text;

namespace Med3Core.IAMNC.Business.EF.Service
{
    /// <summary>
    /// IAMNC1031N01 角色功能權限配發服務
    /// </summary>
    /// <remarks>
    /// 此服務負責處理角色功能權限配發的相關業務邏輯，包含：
    /// 1. 角色功能權限查詢
    /// 2. 功能權限樹狀結構處理
    /// 3. 角色功能權限的新增與刪除
    /// 4. 權限配發驗證與檢查
    /// </remarks>
    public class IAMNC1031N01Service : IIAMNC1031Service
    {
        private readonly IIAMNC1031N01Repository _repository;
        private readonly IIAMCommonService _commonService;
        private readonly IPxxtCodeRepository _pxxtCodeRepository;
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private static readonly ActivitySource _activitySource = new("IAMNC1031N01Service");

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="commonService">IAM共用服務介面</param>
        /// <param name="repository">IAMNC1031N01資料庫存取介面</param>
        public IAMNC1031N01Service(IIAMCommonService commonService, IIAMNC1031N01Repository repository, IPxxtCodeRepository pxxtCodeRepository)
        {
            _commonService = commonService;
            _repository = repository;
            _pxxtCodeRepository = pxxtCodeRepository;
        }

        #region 初始化資料
        /// <summary>
        /// 取得IAMNC1031S01 初始化資料
        /// </summary>
        /// <param name="systemId">系統代號</param>
        /// <returns></returns>
        public async Task<ApiResponseVM<IAMNC1031InitDataDto>> InitData(string systemId)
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
                        _nLogger.Info("IAMNC1031 InitData");

                        var systemListTask = _commonService.GetSystemList();
                        var roleKindsTask = _commonService.GetRoleKindList(systemId);
                        var defaultRolesTask = _commonService.GetDefaultRoles(systemId);
                        var rolesTask = _commonService.GetRoleList(systemId);
                        var firstFoldersTask = GetFirstFolders(systemId);
                        // 角色清單取自 IAMCO_ROLE，與 IAMNC1030S01 維護的是同一張表；
                        // 權限表的角色鍵就是它的主鍵 AP_ID + ROLE_TYPE + OU_ID + ROLE_ID
                        var permissionRolesTask = _repository.GetPermissionRoles(systemId, null);

                        // 使用對象註記
                        var cboTargetUserMarkTask = _commonService.GetPxxtCode("IAM", "005");

                        await Task.WhenAll(systemListTask, roleKindsTask, defaultRolesTask, firstFoldersTask, rolesTask, permissionRolesTask);

                        var systemList = await systemListTask;
                        var roleKindList = await roleKindsTask;
                        var defaultRolesList = await defaultRolesTask;
                        var firstFolderList = await firstFoldersTask;
                        var roleList = await rolesTask;
                        var permissionRoleList = (await permissionRolesTask).ToList();

                        var result = new IAMNC1031InitDataDto()
                        {
                            SystemList = systemList,
                            PermissionRoleList = permissionRoleList,
                            RoleKindList = roleKindList,
                            DefaultRoleList = defaultRolesList,
                            FirstFolderList = firstFolderList,
                            RoleList = roleList
                        };

                        if (result == null)
                        {
                            return ApiResponseVM<IAMNC1031InitDataDto>.ValidationFail("初始化資料建立失敗，請聯絡系統管理員。");
                        }

                        return ApiResponseVM<IAMNC1031InitDataDto>.Ok("Success", result);
                    },
                    "IAMNC1031 初始化資料載入成功",
                    "IAMNC1031 初始化資料載入失敗"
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

        ///// <summary>
        ///// 取得角色
        ///// </summary>
        ///// <param name="systemId">系統代碼</param>
        ///// <returns></returns>
        //private async Task<List<RoleOptionDto>> GetRoles(string systemId)
        //{
        //    try
        //    {
        //        return await TraceHelper.Log_RunWithTracingAndLogAsync(
        //            "Service-GetRoles",
        //            _nLogger,
        //            _activitySource,
        //            async () =>
        //            {
        //                var rolesEntity = await _repository.GetRoles(systemId);
        //                var roles = rolesEntity.Select(rt => new RoleOptionDto
        //                {
        //                    Value = rt.ROLE_ID,
        //                    Label = rt.ROLE_NAME,
        //                    RoleKind = rt.ROLE_KIND
        //                }).ToList();

        //                return roles;
        //            });
        //    }
        //    catch (Exception ex)
        //    {
        //        _nLogger.Error(ex, "GetRoles 發生例外: {0}", ex.ToString());
        //        throw;
        //    }
        //}

        #region Function Management
        /// <summary>
        /// 取得首層目錄下拉選單
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <returns></returns>
        /// VB: IAMCommonLib.IAM_GetCodeInfo("$FUNCTION$", "002", SystemId, ...)
        private async Task<List<OptionDto>> GetFirstFolders(string systemId)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetFirstFolders",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        var firstFolders = await _repository.GetFirstFolders(systemId);
                        return firstFolders.Select(ff => new OptionDto
                        {
                            Value = ff.FUN_ID,
                            Label = ff.FUN_NAME,
                        }).ToList();
                    });
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetFirstFolders 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 取得可選程式功能清單
        /// </summary>
        /// 對應 VB: objQIami.QueryOptionFun(SystemId, firstFolderId)getOptionFun
        /// TARGET_USER_MARK 邏輯 (H/B/ALL)
        /// <summary>
        /// 取得可選程式功能清單
        /// 對應 VB: getOptionFun() -> QueryOptionFun() -> checkFun()
        /// </summary>
        /// <param name="query">查詢條件</param>
        /// <returns>可選功能清單</returns>
        public async Task<ApiResponseVM<IEnumerable<OptionDto>>> GetAvailableFunctions(AvailableFunctionsQuery query, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-GetAvailableFunctions");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetAvailableFunctions",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("開始取得可選功能，SystemId={SystemId}, FirstFolderId={FirstFolder}, LoginBranchCode={LoginBranchCode}",
                            query.SystemId, query.FirstFolderId, loginContext.BranchCode);

                        // ========== 步驟 1: 使用 SQL CTE 遞迴查詢，直接取得指定起點的完整功能樹 ==========
                        // 🎯 優化：使用 GetFunctionsByParent 替代原本的兩階段查詢
                        //    現在: GetFunctionsByParent(資料庫端 CTE 遞迴，只取需要的子樹)
                        // 對應 VB: QueryOptionFun 第一個 SQL - SELECT * FROM IAMI_FUNCTION WHERE AP_ID = :systemId
                        //         + QueryChildOptFun() 遞迴邏輯
                        var resultFunctions = await _repository.GetFunctionsByParent(query.SystemId, query.FirstFolderId);
                        var resultFunctionsList = resultFunctions.ToList();

                        _nLogger.Debug("使用 SQL CTE 遞迴查詢完成，FirstFolder={FirstFolder}, 取得功能數: {Count}",
                            query.FirstFolderId, resultFunctionsList.Count);

                        if (!resultFunctionsList.Any())
                        {
                            _nLogger.Warn("找不到起點功能或其子功能，SystemId={SystemId}, FirstFolder={FirstFolder}",
                                query.SystemId, query.FirstFolderId);
                            return ApiResponseVM<IEnumerable<OptionDto>>.Ok("success", new List<OptionDto>());
                        }

                        // ========== 步驟 4: 業務邏輯 - 排除已選功能 ==========
                        // 對應 VB: checkFun() 使用 ViewState("lstSelFun") 過濾
                        // ⚠️ 重要邏輯說明：
                        //   - VB 在初始載入時：從 DB 查詢已選功能 → 存入 ViewState("lstSelFun")
                        //   - VB 在後續操作：都基於 ViewState("lstSelFun") 判斷，不再查 DB
                        //   - 用戶按 > 新增功能：加入 ViewState("lstSelFun")
                        //   - 用戶按 < 移除功能：從 ViewState("lstSelFun") 移除
                        //   - 改變首層目錄時：checkFun() 根據 ViewState("lstSelFun") 排除功能
                        // 
                        // 因此，前端應該傳入「當前的完整已選清單」（對應 ViewState("lstSelFun")）
                        // 而不是只傳入「新增的功能」

                        // ========== 步驟 2: 業務邏輯 - 排除已選功能 ==========
                        // 對應 VB: checkFun() 使用 ViewState("lstSelFun") 過濾
                        // ⚠️ 重要邏輯說明：
                        //   - VB 在初始載入時：從 DB 查詢已選功能 → 存入 ViewState("lstSelFun")
                        //   - VB 在後續操作：都基於 ViewState("lstSelFun") 判斷，不再查 DB
                        //   - 用戶按 > 新增功能：加入 ViewState("lstSelFun")
                        //   - 用戶按 < 移除功能：從 ViewState("lstSelFun") 移除
                        //   - 改變首層目錄時：checkFun() 根據 ViewState("lstSelFun") 排除功能
                        // 
                        // 因此，前端應該傳入「當前的完整已選清單」（對應 ViewState("lstSelFun")）
                        // 而不是只傳入「新增的功能」

                        if (query.SelectedFunctions?.Any() == true)
                        {
                            var functionsToExclude = new HashSet<string>();

                            // 解析前端傳入的已選功能清單
                            // 前端格式："FUN_ID_TARGET_USER_MARK"

                            foreach (var funcWithMark in query.SelectedFunctions)
                            {
                                var funId = funcWithMark.Split('_')[0];
                                functionsToExclude.Add(funId);
                            }

                            _nLogger.Debug("前端傳入已選功能數量: {Count}", query.SelectedFunctions.Count);

                            // 從可選清單中排除已選功能
                            var beforeCount = resultFunctionsList.Count;
                            resultFunctionsList = resultFunctionsList
                                .Where(f => !functionsToExclude.Contains(f.FUN_ID))
                                .ToList();

                            _nLogger.Info(
                                "排除已選功能完成，過濾前={Before}, 排除數量={Excluded}, 過濾後={After}",
                                beforeCount, functionsToExclude.Count, resultFunctionsList.Count);
                        }
                        else
                        {
                            _nLogger.Debug("前端未傳入已選功能，不進行排除（可能是初始載入或角色尚未選擇任何功能）");
                        }

                        // ========== 步驟 6: 業務邏輯 - 分區權限過濾 ==========
                        // 對應 VB: cmdRight_Click 中的 If IACGVarLib.gLoginBranchCode <> 0 Then
                        // TARGET_USER_MARK:
                        //   "H" = 本局專用 (Headquarters only) - 分區人員不可見
                        //   "B" = 分區專用 (Branch only)
                        //   NULL/空值/ALL = 全部人員可用
                        if (!string.IsNullOrEmpty(loginContext.BranchCode) && loginContext.BranchCode != "0")
                        {
                            var beforeCount = resultFunctionsList.Count;
                            resultFunctionsList = resultFunctionsList
                                .Where(f => f.TARGET_USER_MARK != "H")
                                .ToList();

                            _nLogger.Info(
                                "分區權限過濾 (Branch Filter): LoginBranchCode={LoginBranchCode}, 過濾前={Before}, 過濾後={After}, 過濾掉={Filtered}個本局專用功能",
                                loginContext.BranchCode, beforeCount, resultFunctionsList.Count, beforeCount - resultFunctionsList.Count);
                        }

                        var functionDtos = resultFunctionsList
                            .OrderBy(f => f.FUN_ID)
                            .Select(f => new OptionDto
                            {
                                Value = $"{f.FUN_ID}_{f.TARGET_USER_MARK ?? "ALL"}",
                                Label = $"{f.FUN_ID}-{f.FUN_NAME}"
                            })
                            .ToList();

                        _nLogger.Info("取得可選功能完成，最終數量: {Count}", functionDtos.Count);

                        return ApiResponseVM<IEnumerable<OptionDto>>.Ok("success", functionDtos);
                    },
                    "取得可選功能完成",
                    "取得可選功能失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetAvailableFunctions 發生錯誤");
                throw;
            }
        }

        /// <summary>
        /// 遞迴建立功能樹（對應 VB 的 QueryChildOptFun）
        /// </summary>
        /// <param name="parentId">父功能ID</param>
        /// <param name="allFunctions">所有功能清單</param>
        /// <param name="result">結果清單</param>
        private void BuildFunctionTree(string parentId, List<FunctionEntity> allFunctions, List<FunctionEntity> result)
        {
            try
            {
                // 從所有功能中找出當前父功能的子功能
                // 並排除 FUN_ID = 'ROOT'（遵循 VB 邏輯）
                var children = allFunctions
                    .Where(f => f.PARENT_FUN_ID == parentId && !string.Equals(f.FUN_ID, "ROOT", StringComparison.OrdinalIgnoreCase))
                    .ToList();

                foreach (var child in children)
                {
                    result.Add(child);
                    BuildFunctionTree(child.FUN_ID, allFunctions, result);
                }
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "BuildFunctionTree 執行失敗，ParentId={ParentId}", parentId);
                throw;
            }
        }

        /// <summary>
        /// 取得已選程式功能清單
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="roleId">角色代碼</param>
        /// <returns></returns>
        /// 對應 VB: objQIami.QueryROLSelectedFun(SystemId, roleId)
        public async Task<ApiResponseVM<IEnumerable<FunctionDto>>> GetSelectedFunctions(string systemId, string roleId)
        {
            using var activity = _activitySource.StartActivity("Service-GetSelectedFunctions");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetSelectedFunctions",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        var selectedFunctions = await _repository.GetSelectedFunctions(systemId, roleId);
                        var selectedFunctionDtos = selectedFunctions.Select(sf => new FunctionDto
                        {
                            IsSensitiveMark = sf.SENSITIVE_FUN_FLAG,
                            FunctionId = sf.FUN_ID,
                            FunctionName = sf.FUN_NAME,
                            FunctionDesc = sf.FUN_DESC,
                        });

                        return ApiResponseVM<IEnumerable<FunctionDto>>.Ok("Success", selectedFunctionDtos);
                    },
                    "取得已選功能清單成功",
                    "取得已選功能清單失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetSelectedFunctions 發生例外: {0}", ex.ToString());
                throw;
            }
        }
        #endregion

        #region Role Function Operations
        // 【停用】見 IAMNC1031N01Repository.UpdateRoleFunctions 的停用說明
        // /// <summary>
        // /// 更新角色程式功能對照
        // /// 對應 VB: cmdUpd_Click -> getSaveCheck -> IamiRelRolFunIMPORT
        // /// </summary>
        // /// <param name="query">角色功能對照查詢物件</param>
        // /// <returns></returns>
        // /// <remarks>
        // /// VB 按下更新時送出的數據：
        // /// 1. 系統代碼 (SystemId)
        // /// 2. 角色代碼 (RoleId)
        // /// 3. 已選功能清單 (SelectedFunctions) - 格式: ["FUN_ID_TARGET_USER_MARK", ...]
        // /// 
        // /// VB 驗證邏輯：
        // /// 1. 系統、角色為必填
        // /// 2. H/B 互斥檢查（同一角色不可同時有 H 和 B 功能）
        // /// 3. 分區權限檢查（分區人員不可設置 H 功能）
        // /// 
        // /// VB 更新邏輯：
        // /// - 送出 lstSelectedFun.Items（UI 上的已選清單）
        // /// - 只送出 FUN_ID（從 "FUN_ID_TARGET_USER_MARK" 解析）
        // /// - 會完全覆蓋資料庫中該角色的所有功能
        // /// </remarks>
        // public async Task<ApiResponseVM<bool>> UpdateRoleFunctions(RoleFunctionQuery query, LoginContext loginContext)
        // {
        //     using var activity = _activitySource.StartActivity("Service-UpdateRoleFunctions");
        //     try
        //     {
        //         return await TraceHelper.Log_RunWithTracingAndLogAsync(
        //             "Service-UpdateRoleFunctions",
        //             _nLogger,
        //             _activitySource,
        //             async () =>
        //             {
        //                 _nLogger.Info("開始更新角色功能，SystemId={AppId}, RoleId={RoleId}, 功能數={Count}",
        //                     query.SystemId, query.RoleId, query.SelectedFunctions?.Count ?? 0);

        //                 // ========== 驗證 1: 必填欄位檢查 ==========
        //                 if (string.IsNullOrWhiteSpace(query.SystemId))
        //                 {
        //                     return ApiResponseVM<bool>.ValidationFail("系統為必要欄位");
        //                 }

        //                 if (string.IsNullOrWhiteSpace(query.RoleId))
        //                 {
        //                     return ApiResponseVM<bool>.ValidationFail("角色為必要欄位");
        //                 }

        //                 // ========== 驗證 2: 功能互斥檢查 (H vs B) ==========
        //                 var exclusiveResult = await ValidateFunctionExclusive(query.SelectedFunctions ?? new List<string>());

        //                 if (!exclusiveResult.Data.IsValid)
        //                 {
        //                     return ApiResponseVM<bool>.ValidationFail(exclusiveResult.Data.ErrorMessage);
        //                 }

        //                 // ========== 驗證 3: 分區權限限制 ==========
        //                 if (!string.IsNullOrEmpty(loginContext.BranchCode) && loginContext.BranchCode != "0")
        //                 {
        //                     var hasHeadquartersOnly = query.SelectedFunctions?
        //                         .Any(f => f.Split('_').LastOrDefault() == "H") ?? false;

        //                     if (hasHeadquartersOnly)
        //                     {
        //                         return ApiResponseVM<bool>.ValidationFail("同一角色不可同時選取「僅供署本部人員使用」及「僅供分區同仁使用」之程式功能");
        //                     }
        //                 }

        //                 // ========== 執行資料庫更新 ==========
        //                 var updateResult = await _repository.UpdateRoleFunctions(query, loginContext.UserId);

        //                 if (!updateResult)
        //                 {
        //                     return ApiResponseVM<bool>.ValidationFail("更新失敗", ErrorCodes.BUSINESS_ERROR);
        //                 }

        //                 return ApiResponseVM<bool>.Ok("Success", true);
        //             },
        //             "更新角色功能成功",
        //             "更新角色功能失敗"
        //         );
        //     }
        //     catch (Exception ex)
        //     {
        //         activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
        //         _nLogger.Error(ex, "UpdateRoleFunctions 發生例外: {0}", ex.ToString());
        //         throw;
        //     }
        // }
        #endregion

        #region Import Functions
        /// <summary>
        /// 取得匯入初始資料
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <returns></returns>
        public async Task<ApiResponseVM<IEnumerable<BaseFunctionDateDto>>> GetImportInitData(string systemId)
        {
            using var activity = _activitySource.StartActivity("Service-GetImportInitData");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetImportInitData",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        var functionsEntity = await _repository.GetAllFunctionsForImport(systemId);
                        var functions = functionsEntity.Select(f => new BaseFunctionDateDto
                        {
                            Id = f.FUN_ID,
                            Name = f.FUN_NAME,
                            TargetUserMark = f.TARGET_USER_MARK
                        }).ToList();

                        if (functions.Count == 0)
                        {
                            return ApiResponseVM<IEnumerable<BaseFunctionDateDto>>.Ok("找不到相關資料", null);
                        }

                        return ApiResponseVM<IEnumerable<BaseFunctionDateDto>>.Ok("Success", functions);
                    },
                    "取得匯入初始資料成功",
                    "取得匯入初始資料失敗"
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
        /// 統一的匯入/驗證 API
        /// <param name="query">匯入查詢物件</param>
        /// <returns>統一的匯入結果（包含驗證資料和匯入狀態）</returns>
        /// <remarks>
        /// 對應 VB: cmdOKS02_Click
        /// </remarks>
        public async Task<ApiResponseVM<ImportResultWithDataDto>> ImportRoleFunctions(ImportRoleFunctionQuery query, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-ImportRoleFunctions");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-ImportRoleFunctions",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        using var reader = new StreamReader(query.FileContent.OpenReadStream());
                        var csvContent = await reader.ReadToEndAsync();
                        // ========== 步驟 1: 驗證並解析 CSV ==========
                        var validateResult = await ValidateAndParseImportFile(new ValidateImportQuery
                        {
                            FileContent = csvContent,
                            FileName = query.FileName,
                            SystemId = query.SystemId
                        });

                        // ========== 步驟 2: 驗證失敗，直接返回 ==========
                        if (!validateResult.IsValid)
                        {
                            var failResult = new ImportResultWithDataDto
                            {
                                IsValid = false,
                                ErrorMessage = validateResult.ErrorMessage,
                                IsImported = false,
                                ProcessedRows = 0,
                                ImportList = null,
                                TotalRows = 0,
                                TotalRoles = 0,
                                TotalFunctions = 0,
                            };

                            return ApiResponseVM<ImportResultWithDataDto>.ValidationFail(validateResult.ErrorMessage);
                        }

                        var importList = validateResult.ImportList;

                        // ========== 步驟 3: 驗證通過後寫入資料庫 ==========
                        var temp = await _pxxtCodeRepository.GetPxxtCodesAsync("IPM", "990");  //從ICMCO_CODE 取得 code(程式功能代號)集合

                        foreach (var item in importList)
                        {
                           var Function = temp.FirstOrDefault(x => x.CODE == item.FunctionId);

                            if(!string.IsNullOrEmpty(item.buttonId))
                            {
                                char separator = Function.CODE_CNAME.Contains('|') ? '|' : ',';
                                var PxxtBtnIds = Function.CODE_CNAME.Split(separator);
                                var ImportBtnIds = item.buttonId.Split(separator);

                                foreach( var ImportBtnId in ImportBtnIds)
                                {
                                    var exists = PxxtBtnIds.Contains(ImportBtnId);

                                    if (!exists)
                                    {
                                        return ApiResponseVM<ImportResultWithDataDto>.ValidationFail("程式功能代號："+ item.FunctionId +"，無此按鈕權限「"+ ImportBtnId + "」");
                                    }
                                }

                            }
                        }

                        // ========== 步驟 4: 驗證通過後寫入資料庫 ==========

                        // 匯入模式：驗證通過後寫入資料庫
                        _nLogger.Info("開始執行批次匯入，準備寫入資料庫");
                        var importCount = await _repository.ImportRoleFunctions(importList, query.SystemId, loginContext.UserId);

                        if (importCount == -1 || importCount == 0)
                        {

                            var importFailResult = new ImportResultWithDataDto
                            {
                                IsValid = true, // 驗證通過
                                ErrorMessage = "匯入失敗",
                                IsImported = false,
                                ProcessedRows = 0,
                                ImportList = null,
                                TotalRows = validateResult.TotalRows,
                                TotalRoles = validateResult.TotalRoles,
                                TotalFunctions = validateResult.TotalFunctions,
                            };

                            return ApiResponseVM<ImportResultWithDataDto>.Fail(importFailResult.ErrorMessage);
                        }

                        // 匯入成功
                        var importSuccessResult = new ImportResultWithDataDto
                        {
                            IsValid = true,
                            IsImported = true,
                            ProcessedRows = importCount,
                            ImportList = null,
                            TotalRows = validateResult.TotalRows,
                            TotalRoles = validateResult.TotalRoles,
                            TotalFunctions = validateResult.TotalFunctions,
                        };

                        return ApiResponseVM<ImportResultWithDataDto>.Ok("Success", importSuccessResult);
                    },
                    "匯入角色功能完成",
                    "匯入角色功能失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "ImportRoleFunctions 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 驗證並解析匯入檔案
        /// 統整驗證和解析邏輯，避免重複處理，採用「收集所有錯誤」模式
        /// </summary>
        /// <param name="query">驗證查詢物件</param>
        /// <returns>包含驗證結果和解析後資料的完整結果</returns>
        /// <remarks>
        /// 對應 VB: cmdOKS02_Click 驗證邏輯
        /// </remarks>
        private async Task<FileValidationWithDataResultDto> ValidateAndParseImportFile(ValidateImportQuery query)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-ValidateAndParseImportFile",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Debug("開始驗證匯入檔案，FileName={FileName}, SystemId={SystemId}",
                            query.FileName, query.SystemId);

                        var errors = new List<string>();
                        List<ImportRowDto>? importList = null;

                        // 1. 檢查檔案副檔名是否為 CSV
                        if (!query.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                        {
                            errors.Add("匯入檔案副檔名不是csv，更正後再重新執行匯入處理");
                            _nLogger.Warn("檔案副檔名驗證失敗");
                        }

                        // 2. 解析 CSV 內容（只有在副檔名正確時才解析）
                        if (errors.Count == 0)
                        {
                            try
                            {
                                importList = ParseCsvContent(query.FileContent);

                                if (importList.Count == 0)
                                {
                                    errors.Add("CSV 檔案無有效資料");
                                    _nLogger.Warn("CSV 檔案無有效資料");
                                }
                                else
                                {
                                    _nLogger.Debug("CSV 解析成功，資料筆數: {Count}", importList.Count);
                                }
                            }
                            catch (Exception ex)
                            {
                                _nLogger.Error(ex, "CSV 解析失敗");
                                errors.Add($"CSV 解析失敗: {ex.Message}");
                            }
                        }

                        // 3. 如果 CSV 解析成功，繼續後續驗證
                        if (importList != null && importList.Count > 0)
                        {
                            // 3.1 驗證系統代碼一致性
                            var invalidSystemRows = importList.Where(x => x.SystemId != query.SystemId).ToList();
                            if (invalidSystemRows.Count != 0)
                            {
                                errors.Add($"CSV 檔案中有 {invalidSystemRows.Count} 筆資料的系統代碼與選擇的系統不一致");
                                _nLogger.Warn("系統代碼不一致，InvalidRows={Count}", invalidSystemRows.Count);
                            }

                            // 3.2 驗證角色代碼存在性（批次檢查，收集所有不存在的角色）
                            var uniqueRoles = importList.Select(x => x.RoleId).Distinct().ToList();
                            _nLogger.Debug("開始驗證角色存在性，角色數量: {Count}", uniqueRoles.Count);

                            var invalidRoles = new List<string>();
                            foreach (var roleId in uniqueRoles)
                            {
                                var roleExists = await _commonService.CheckRoleExists(query.SystemId, roleId, null); //exp MED3 , IAM
                                if (!roleExists)
                                {
                                    invalidRoles.Add(roleId);
                                }
                            }

                            if (invalidRoles.Count != 0)
                            {
                                errors.Add($"角色代碼不存在: {string.Join(", ", invalidRoles)}"); 
                                _nLogger.Warn("角色代碼驗證失敗，InvalidRoles={Roles}", string.Join(", ", invalidRoles));
                            }

                            // 3.3 驗證程式功能代碼存在性（批次檢查，收集所有不存在的功能）
                            _nLogger.Debug("開始驗證程式功能存在性");
                            var validFunctions = await _repository.GetAllFunctionsForImport(query.SystemId); //exp: 取MED3 所有function
                            var validFunctionIds = validFunctions.Select(f => f.FUN_ID).ToHashSet();

                            var uniqueFunctions = importList.Select(x => x.FunctionId).Distinct().ToList();
                            var invalidFunctions = uniqueFunctions
                                .Where(funcId => !validFunctionIds.Contains(funcId))
                                .ToList();

                            if (invalidFunctions.Count != 0)
                            {
                                errors.Add($"程式功能代碼不存在: {string.Join(", ", invalidFunctions)}");
                                _nLogger.Warn("程式功能代碼驗證失敗，InvalidFunctions={Functions}",
                                    string.Join(", ", invalidFunctions));
                            }
                        }

                        // 4. 根據收集的錯誤決定驗證結果
                        if (errors.Count != 0)
                        {
                            var errorMessage = string.Join("; ", errors);
                            var failResult = new FileValidationWithDataResultDto
                            {
                                IsValid = false,
                                ErrorMessage = errorMessage,
                                ImportList = new List<ImportRowDto>(),
                                TotalRows = 0,
                                TotalRoles = 0,
                                TotalFunctions = 0
                            };
                            _nLogger.Warn("檔案驗證失敗，錯誤數量: {ErrorCount}, 錯誤訊息: {ErrorMessage}",
                                errors.Count, errorMessage);

                            return failResult;
                        }

                        // 5. 驗證成功，返回解析後的資料和統計資訊
                        var uniqueRolesCount = importList.Select(x => x.RoleId).Distinct().Count();
                        var uniqueFunctionsCount = importList.Select(x => x.FunctionId).Distinct().Count();

                        var successResult = new FileValidationWithDataResultDto
                        {
                            IsValid = true,
                            ErrorMessage = "",
                            ImportList = importList,
                            TotalRows = importList.Count,
                            TotalRoles = uniqueRolesCount,
                            TotalFunctions = uniqueFunctionsCount
                        };

                        _nLogger.Info("檔案驗證成功，資料筆數: {DataCount}, 角色數: {RoleCount}, 功能數: {FunctionCount}",
                            successResult.TotalRows, successResult.TotalRoles, successResult.TotalFunctions);

                        return successResult;
                    });
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "ValidateAndParseImportFile error");
                var errorResult = new FileValidationWithDataResultDto
                {
                    IsValid = false,
                    ErrorMessage = "驗證過程發生錯誤",
                    ImportList = new List<ImportRowDto>()
                };
                return errorResult;
            }
        }
        #endregion

        #region 新-Import Functions(含按鈕權限)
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
                    "取得匯入初始資料成功",
                    "取得匯入初始資料失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetFunctionsBusCode 發生例外: {0}", ex.ToString());
                throw;
            }
        }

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
                        var functionsEntity = await _repository.GetFunctionsByPermissions(query, branchCode);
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

                            if(!string.IsNullOrEmpty(funitem.PermissionsId) && !string.IsNullOrEmpty(funitem.PermissionsName))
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
                    "取得匯入初始資料成功",
                    "取得匯入初始資料失敗"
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
        /// 查詢角色已授權功能的按鈕權限狀態（含勾選狀態）
        /// </summary>
        /// <param name="query">查詢條件（包含系統代碼、角色代碼、子系統代碼等）</param>
        /// <param name="loginBranchCode">登入者分區代碼</param>
        /// <returns>包含按鈕權限勾選狀態的功能清單</returns>
        /// <remarks>
        /// 使用場景：S03 查詢畫面，顯示角色已授權功能的所有按鈕權限及勾選狀態
        /// 
        /// 執行流程：
        /// 1. 查詢角色已授權的「功能+按鈕」組合 (GetSelectedFunctionsByPermissions)
        /// 2. 取得已授權功能的唯一 ID 清單
        /// 3. 查詢這些功能在 ICMCO_CODE 中定義的所有按鈕權限 (GetButtonPermissionsByFunctionIds)
        /// 4. 比對步驟1和步驟3的結果，產生 IsChecked 狀態
        /// 
        /// 優化重點：
        /// - 只查詢「已授權功能」的按鈕選項，而不是查詢「所有功能」
        /// - 減少不必要的資料查詢，提升效能
        /// </remarks>
        /// <summary>
        /// 取得該角色所有需要資料控管功能的資料權限設定（IAMCO_ROLE_FUN_DATA）
        /// </summary>
        /// <remarks>
        /// 以角色為單位一次回傳。先前是由畫面逐支已授權功能各打一次 API，
        /// 選一個角色會產生「功能數 × 2」次請求，其中大多數功能根本不需要資料控管。
        /// FunId 在這個查詢已不需要（更新時仍然需要）。
        /// </remarks>
        public async Task<ApiResponseVM<object>> GetRoleDataPermissions(DataPermissionQuery query)
        {
            using var activity = _activitySource.StartActivity("Service-GetRoleDataPermissions");
            try
            {
                if (string.IsNullOrWhiteSpace(query.SystemId) ||
                    string.IsNullOrWhiteSpace(query.RoleType) ||
                    string.IsNullOrWhiteSpace(query.OuId) ||
                    string.IsNullOrWhiteSpace(query.RoleId))
                {
                    return ApiResponseVM<object>.ValidationFail("必填欄位不可為空");
                }

                var result = await _repository.GetRoleDataPermissions(
                    query.SystemId, query.RoleType, query.OuId, query.RoleId);

                return ApiResponseVM<object>.Ok("Success", result);
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetRoleDataPermissions 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        // 【停用】見 IAMNC1031N01Repository.GetDataSubSystems 的停用說明
        // /// <summary>
        // /// 取得系統別清單（資料權限設定的上方選單）
        // /// </summary>
        // public async Task<ApiResponseVM<object>> GetDataSubSystems()
        // {
        //     using var activity = _activitySource.StartActivity("Service-GetDataSubSystems");
        //     try
        //     {
        //         var result = await _repository.GetDataSubSystems();
        //         return ApiResponseVM<object>.Ok("Success", result);
        //     }
        //     catch (Exception ex)
        //     {
        //         _nLogger.Error(ex, "GetDataSubSystems 發生例外: {0}", ex.ToString());
        //         throw;
        //     }
        // }

        /// <summary>
        /// 更新某支功能的資料功能權限
        /// </summary>
        public async Task<ApiResponseVM<object>> UpdateFunctionDataPermissions(
            DataPermissionQuery query, string loginUserId)
        {
            using var activity = _activitySource.StartActivity("Service-UpdateFunctionDataPermissions");
            try
            {
                if (string.IsNullOrWhiteSpace(query.SystemId) ||
                    string.IsNullOrWhiteSpace(query.RoleType) ||
                    string.IsNullOrWhiteSpace(query.OuId) ||
                    string.IsNullOrWhiteSpace(query.RoleId) ||
                    string.IsNullOrWhiteSpace(query.FunId))
                {
                    return ApiResponseVM<object>.ValidationFail("必填欄位不可為空");
                }

                // 一個角色只能對應一種系統別。匯入時有擋，畫面上也要擋——
                // 資料權限頁簽會列出所有系統別的資料類別，不擋的話使用者可以跨系統別勾選，
                // 存下去就會產生一個橫跨兩種系統別的角色。
                var validationError = await ValidateSingleSubSysPerRole(query);
                if (validationError != null)
                {
                    return ApiResponseVM<object>.ValidationFail(validationError);
                }

                await _repository.UpdateFunctionDataPermissions(
                    query.SystemId, query.RoleType, query.OuId, query.RoleId, query.FunId,
                    query.SelectedDataPermissions, loginUserId);

                return ApiResponseVM<object>.Ok("Success", true);
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "UpdateFunctionDataPermissions 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 檢查存檔後這個角色是否仍然只對應一種系統別；沒問題回 null，有問題回錯誤訊息。
        /// </summary>
        /// <remarks>
        /// 這次更新會把該功能的資料權限整組取代，所以「存檔後的系統別」＝
        /// 這次送上來的系統別 ∪ 該角色在其他功能上已授予的系統別。
        /// </remarks>
        private async Task<string?> ValidateSingleSubSysPerRole(DataPermissionQuery query)
        {
            var incoming = (query.SelectedDataPermissions ?? new())
                .Select(x => x.SubSys ?? string.Empty)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (incoming.Count > 1)
            {
                return $"一個角色只能對應一種系統別，這次選取跨了 {string.Join("、", incoming)}，請只保留其中一種";
            }

            if (incoming.Count == 0)
            {
                return null; // 全部取消授權，不會造成跨系統別
            }

            var others = (await _repository.GetRoleGrantedSubSys(
                    query.SystemId, query.RoleType, query.OuId, query.RoleId, query.FunId))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var conflict = others
                .Where(x => !string.Equals(x, incoming[0], StringComparison.OrdinalIgnoreCase))
                .ToList();

            return conflict.Count == 0
                ? null
                : $"此角色在其他功能已設定系統別「{string.Join("、", conflict)}」，" +
                  $"與這次選取的「{incoming[0]}」不同。一個角色只能對應一種系統別";
        }

        public async Task<ApiResponseVM<object>> QueryRoleAuthorizedFunctionsWithButtonState(GetFunctionsQuery query, string loginBranchCode)
        {
            using var activity = _activitySource.StartActivity("Service-QueryRoleAuthorizedFunctionsWithButtonState");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-QueryRoleAuthorizedFunctionsWithButtonState",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("開始查詢角色已授權功能的按鈕權限狀態，SystemId={SystemId}, RoleId={RoleId}, BusCode={BusCode}",
                            query.SystemId, query.RoleId, query.BusCode);

                        // 步驟 1: 查詢角色已授權的「功能+按鈕」組合
                        var authorizedFunctionButtons = await _repository.GetSelectedFunctionsByPermissions(query);
                        var authorizedFunctionButtonList = authorizedFunctionButtons.ToList();
                        
                        if (authorizedFunctionButtonList.Count == 0)
                        {
                            _nLogger.Info("角色尚未授權任何功能，SystemId={SystemId}, RoleId={RoleId}", 
                                query.SystemId, query.RoleId);
                            return ApiResponseVM<object>.Ok("找不到已授權程式", new PagedListDto<GetFunctionsByPermissionsDto>());
                        }

                        _nLogger.Info("查詢到角色已授權的「功能+按鈕」組合數: {Count}", authorizedFunctionButtonList.Count);

                        // 步驟 2: 取得已授權功能的唯一 FUN_ID 清單
                        var authorizedFunctionIds = authorizedFunctionButtonList
                            .Select(fb => fb.FunId)
                            .Distinct()
                            .ToList();

                        _nLogger.Info("已授權的唯一功能數: {Count}, 功能清單: {FunctionIds}", 
                            authorizedFunctionIds.Count, 
                            string.Join(", ", authorizedFunctionIds.Take(10)));

                        // 步驟 3: 查詢這些功能在 ICMCO_CODE 中定義的所有按鈕權限
                        
                        var functionButtonDefinitions = await _repository.GetButtonPermissionsByFunctionIds(
                            authorizedFunctionIds, 
                            query.SystemId);
                        var functionButtonDefinitionList = functionButtonDefinitions.ToList();
                        
                        if (functionButtonDefinitionList.Count == 0)
                        {
                            _nLogger.Warn("找不到功能的按鈕權限定義，SystemId={SystemId}, FunctionCount={Count}", 
                                query.SystemId, authorizedFunctionIds.Count);
                            return ApiResponseVM<object>.Ok("找不到程式按鈕權限定義", new PagedListDto<GetFunctionsByPermissionsDto>());
                        }
                        
                        _nLogger.Info("查詢到功能按鈕權限定義數: {Count}", functionButtonDefinitionList.Count);
                        

                      

                        // 步驟 4: 分頁處理
                        int totalCount = functionButtonDefinitionList.Count;
                        var pageIndex = query.PageIndex;
                        var pageSize = query.PageSize;
                        var pagedFunctionList = functionButtonDefinitionList
                            .Skip((query.PageIndex - 1) * query.PageSize)
                            .Take(query.PageSize)
                            .ToList();

                        _nLogger.Debug("分頁處理：總數={TotalCount}, 頁碼={PageIndex}, 每頁={PageSize}, 當前頁項目數={CurrentPageCount}",
                            totalCount, pageIndex, pageSize, pagedFunctionList.Count);

                        // 步驟 5: 建立 HashSet 以提升比對效能
                        var authorizedButtonSet = authorizedFunctionButtonList
                            .Where(fb => !string.IsNullOrEmpty(fb.BtnId))
                            .Select(fb => $"{fb.FunId}|{fb.BtnId}")
                            .ToHashSet();

                        _nLogger.Debug("建立授權按鈕 HashSet，數量: {Count}", authorizedButtonSet.Count);

                        // 步驟 6: 拆分按鈕權限字串，建立 DTO 並設定 IsChecked 狀態
                        var functionDtoList = new List<GetFunctionsByPermissionsDto>();
                        
                        foreach (var functionDef in pagedFunctionList)
                        {
                            var functionDto = new GetFunctionsByPermissionsDto
                            {
                                BusCode = functionDef.BusCode,
                                FunId = functionDef.FunId,
                                FunName = functionDef.FunName
                            };

                            // 處理按鈕權限清單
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
                                        var buttonId = buttonIdArray[i];
                                        var buttonName = buttonNameArray[i];
                                        var authorizedKey = $"{functionDef.FunId}|{buttonId}";

                                        var buttonDto = new ButtonPermissionsDto
                                        {
                                            PermissionsId = buttonId,
                                            PermissionsName = buttonName,
                                            // 🔑 關鍵：使用 HashSet 快速比對該按鈕是否已授權
                                            IsChecked = authorizedButtonSet.Contains(authorizedKey)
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

                        var result = new PagedListDto<GetFunctionsByPermissionsDto>
                        {
                            TotalCount = totalCount,
                            PageIndex = pageIndex,
                            Items = functionDtoList
                        };

                        _nLogger.Info("查詢角色授權功能按鈕狀態完成，總功能數={TotalCount}, 當前頁功能數={ItemCount}, 總按鈕數={ButtonCount}",
                            totalCount, 
                            functionDtoList.Count,
                            functionDtoList.Sum(f => f.PermissionsList?.Count ?? 0));

                        return ApiResponseVM<object>.Ok("Success", result);
                    },
                    "查詢角色功能權限成功",
                    "查詢角色功能權限失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "QueryRoleAuthorizedFunctionsWithButtonState 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        //private List<GetFunctionsByPermissionsDto> MergeFunctionsWithAuthorizations(
        //List<FunctionPermissionDto> allFunctions,
        //List<FunctionEntityDto> authorizedFunctions)
        //{
        //    // 建立已授權的功能+按鈕對照 HashSet
        //    var authorizedSet = authorizedFunctions
        //        .Select(f => $"{f.FunId}|{f.BtnId}")
        //        .ToHashSet();

        //    // 將所有功能依 FunId 分組
        //    var grouped = allFunctions.GroupBy(f => new
        //    {
        //        f.BusCode,
        //        f.FunId,
        //        f.FunName
        //    });

        //    var result = new List<GetFunctionsByPermissionsDto>();

        //    foreach (var group in grouped)
        //    {
        //        var dto = new GetFunctionsByPermissionsDto
        //        {
        //            BusCode = group.Key.BusCode,
        //            FunctionId = group.Key.FunId,
        //            FunctionName = group.Key.FunName,
        //            Permissions = group.Select(p => new PermissionDto
        //            {
        //                PermissionsId = p.PermissionsId,
        //                PermissionsName = p.PermissionsName,
        //                // ✅ 檢查此按鈕是否已授權
        //                IsChecked = authorizedSet.Contains($"{group.Key.FunId}|{p.PermissionsId}")
        //            }).ToList()
        //        };

        //        result.Add(dto);
        //    }

        //    return result;
        //}

        public async Task<ApiResponseVM<IEnumerable<FunctionsPermissionsDto>>> GetSelectedFunctionsByPermissions(GetFunctionsQuery query)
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
                        var functionsEntity = await _repository.GetSelectedFunctionsByPermissions(query);
                        var functions = functionsEntity.ToList();

                        return ApiResponseVM<IEnumerable<FunctionsPermissionsDto>>.Ok("Success", functions);
                    },
                    "取得匯入初始資料成功",
                    "取得匯入初始資料失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetImportInitData 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        public async Task<ApiResponseVM<bool>> UpdateRoleFunctionsByPermissions(RoleFunctionByPermissionsQuery query, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-UpdateRoleFunctions");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-UpdateRoleFunctions",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("開始更新角色功能，SystemId={AppId}, RoleId={RoleId}, 功能數={Count}",
                            query.SystemId, query.RoleId, query.SelectedFunctionByPermissions?.Count ?? 0);

                        // ========== 驗證 1: 必填欄位檢查 ==========
                        if (string.IsNullOrWhiteSpace(query.SystemId))
                        {
                            return ApiResponseVM<bool>.ValidationFail("系統為必要欄位");
                        }

                        if (string.IsNullOrWhiteSpace(query.RoleId))
                        {
                            return ApiResponseVM<bool>.ValidationFail("角色為必要欄位");
                        }

                        // ========== 驗證 2: 功能互斥檢查 (H vs B) ==========
                        var exclusiveResult = await ValidateFunctionByPermissionsExclusive(query.SelectedFunctionByPermissions ?? new List<FunctionByPermissions>());

                        if (!exclusiveResult.Data.IsValid)
                        {
                            return ApiResponseVM<bool>.ValidationFail(exclusiveResult.Data.ErrorMessage);
                        }

                        // ========== 驗證 3: 分區權限限制 ==========
                        if (!string.IsNullOrEmpty(loginContext.BranchCode) && loginContext.BranchCode != "0")
                        {
                            var hasHeadquartersOnly = query.SelectedFunctionByPermissions?
                                .Any(f => f.FunId.Split('_').LastOrDefault() == "H") ?? false;

                            if (hasHeadquartersOnly)
                            {
                                return ApiResponseVM<bool>.ValidationFail("同一角色不可同時選取「僅供署本部人員使用」及「僅供分區同仁使用」之程式功能");
                            }
                        }

                        // ========== 執行資料庫更新 ==========
                        var updateResult = await _repository.UpdateRoleFunctionsButton(query, loginContext.UserId);

                        if (!updateResult)
                        {
                            return ApiResponseVM<bool>.ValidationFail("更新失敗", ErrorCodes.BUSINESS_ERROR);
                        }

                        return ApiResponseVM<bool>.Ok("Success", true);
                    },
                    "更新角色功能成功",
                    "更新角色功能失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "UpdateRoleFunctions 發生例外: {0}", ex.ToString());
                throw;
            }
        }
        #endregion

        #region Private Helper Methods
        /// <summary>
        /// 解析 CSV 內容
        /// 對應 VB: cmdOKS02_Click CSV 解析邏輯
        /// </summary>
        /// <param name="csvContent">CSV 檔案內容</param>
        /// <returns>解析後的匯入資料清單</returns>
        private List<ImportRowDto> ParseCsvContent(string csvContent)
        {
            var result = new List<ImportRowDto>();

            // 解析 CSV 內容，格式: 系統,角色代號,程式功能代號
            using (var reader = new StringReader(csvContent))
            {
                // 讀取標題行
                var headerLine = reader.ReadLine();
                if (string.IsNullOrWhiteSpace(headerLine))
                {
                    throw new Exception("CSV 檔案為空");
                }

                var headers = headerLine.Split(',');
                if (headers.Length < 3)
                {
                    throw new Exception("CSV檔格式錯誤,格式應為系統,角色代號,程式功能代號");
                }

                // 讀取資料行
                string? line;
                int lineNumber = 1;
                while ((line = reader.ReadLine()) != null)
                {
                    lineNumber++;
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    var cells = line.Split(',');
                    if (cells.Length < 4)
                    {
                        throw new Exception($"第 {lineNumber} 行格式錯誤，欄位數量不足");
                    }

                    var systemId = cells[0].Trim();
                    var roleId = cells[1].Trim();
                    var functionId = cells[2].Trim();
                    var buttonId = cells[3].Trim();

                    // 驗證必填欄位
                    if (string.IsNullOrWhiteSpace(systemId))
                    {
                        throw new Exception($"第 {lineNumber} 行系統代碼為空");
                    }

                    if (string.IsNullOrWhiteSpace(roleId))
                    {
                        throw new Exception($"第 {lineNumber} 行角色代號為空");
                    }

                    if (string.IsNullOrWhiteSpace(functionId))
                    {
                        throw new Exception($"第 {lineNumber} 行程式功能代號為空");
                    }

                    result.Add(new ImportRowDto
                    {
                        SystemId = systemId,
                        RoleId = roleId,
                        FunctionId = functionId,
                        buttonId = buttonId,
                        RowNumber = lineNumber
                    });
                }
            }

            return result;
        }
        #endregion


        # region 驗證功能互斥性
        /// <summary>
        /// 驗證功能互斥性
        /// 對應 VB: getSaveCheck 中的 FunLocationH 和 FunLocationB 檢查
        /// </summary>
        /// <param name="query">功能互斥驗證查詢物件</param>
        /// <returns></returns>
        /// <remarks>
        /// VB 邏輯：
        /// - 遍歷 lstSelectedFun.Items
        /// - 如果找到 H (本局專用) 功能，設置 FunLocationH = True
        /// - 如果找到 B (分區專用) 功能，設置 FunLocationB = True
        /// - 如果 FunLocationH 和 FunLocationB 同時為 True，顯示錯誤訊息
        /// 
        /// 錯誤訊息：
        /// "同一角色不可同時選取「僅供署本部人員使用」及「僅供分區同仁使用」之程式功能"
        /// </remarks>
        public async Task<ApiResponseVM<FunctionExclusiveResultDto>> ValidateFunctionExclusive(List<string> selectedFunctions)
        {
            using var activity = _activitySource.StartActivity("Service-ValidateFunctionExclusive");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-ValidateFunctionExclusive",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Debug("開始驗證功能互斥性，功能數: {Count}", selectedFunctions?.Count ?? 0);

                        bool hasHeadquarters = false; // H - 本局專用（署本部人員使用）
                        bool hasBranch = false;       // B - 分區專用（分區同仁使用）

                        // 遍歷已選功能，檢查是否同時存在 H 和 B
                        foreach (var function in selectedFunctions ?? new List<string>())
                        {
                            // 解析格式："FUN_ID_TARGET_USER_MARK"
                            var parts = function.Split('_');
                            if (parts.Length < 2) continue;

                            var targetMark = parts[parts.Length - 1]; // 取最後一個部分

                            if (targetMark == "H")
                            {
                                hasHeadquarters = true;
                                _nLogger.Debug("發現本局專用功能: {Function}", function);
                            }
                            else if (targetMark == "B")
                            {
                                hasBranch = true;
                                _nLogger.Debug("發現分區專用功能: {Function}", function);
                            }

                            // 如果同時存在 H 和 B，立即返回錯誤
                            if (hasHeadquarters && hasBranch)
                            {
                                _nLogger.Warn("功能互斥檢查失敗：同時存在 H 和 B 功能");
                                break;
                            }
                        }

                        var isValid = !(hasHeadquarters && hasBranch);
                        var errorMessage = isValid ? "" : "同一角色不可同時選取「僅供署本部人員使用」及「僅供分區同仁使用」之程式功能";

                        var result = new FunctionExclusiveResultDto
                        {
                            IsValid = isValid,
                            ErrorMessage = errorMessage
                        };

                        return ApiResponseVM<FunctionExclusiveResultDto>.Ok("Success", result);
                    },
                    "功能互斥驗證完成",
                    "功能互斥驗證失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "ValidateFunctionExclusive 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        public async Task<ApiResponseVM<FunctionExclusiveResultDto>> ValidateFunctionByPermissionsExclusive(List<FunctionByPermissions> selectedFunctions)
        {
            using var activity = _activitySource.StartActivity("Service-ValidateFunctionExclusive");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-ValidateFunctionExclusive",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Debug("開始驗證功能互斥性，功能數: {Count}", selectedFunctions?.Count ?? 0);

                        bool hasHeadquarters = false; // H - 本局專用（署本部人員使用）
                        bool hasBranch = false;       // B - 分區專用（分區同仁使用）

                        // 遍歷已選功能，檢查是否同時存在 H 和 B
                        foreach (var function in selectedFunctions ?? new List<FunctionByPermissions>())
                        {
                            // 解析格式："FUN_ID_TARGET_USER_MARK"
                            var parts = function.FunId.Split('_');
                            if (parts.Length < 2) continue;

                            var targetMark = parts[parts.Length - 1]; // 取最後一個部分

                            if (targetMark == "H")
                            {
                                hasHeadquarters = true;
                                _nLogger.Debug("發現本局專用功能: {Function}", function);
                            }
                            else if (targetMark == "B")
                            {
                                hasBranch = true;
                                _nLogger.Debug("發現分區專用功能: {Function}", function);
                            }

                            // 如果同時存在 H 和 B，立即返回錯誤
                            if (hasHeadquarters && hasBranch)
                            {
                                _nLogger.Warn("功能互斥檢查失敗：同時存在 H 和 B 功能");
                                break;
                            }
                        }

                        var isValid = !(hasHeadquarters && hasBranch);
                        var errorMessage = isValid ? "" : "同一角色不可同時選取「僅供署本部人員使用」及「僅供分區同仁使用」之程式功能";

                        var result = new FunctionExclusiveResultDto
                        {
                            IsValid = isValid,
                            ErrorMessage = errorMessage
                        };

                        return ApiResponseVM<FunctionExclusiveResultDto>.Ok("Success", result);
                    },
                    "功能互斥驗證完成",
                    "功能互斥驗證失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "ValidateFunctionExclusive 發生例外: {0}", ex.ToString());
                throw;
            }
        }
        #endregion

        #region IAMNC1031 匯入（單一 xlsx，三個工作表）

        /// <summary>CSV/Excel 只帶角色代號，角色類別固定為系統預設角色</summary>
        private const string ImportRoleType = "1";

        /// <summary>比照 1020 的匯入範本體例：第 1 列說明、第 2 列標題、第 3 列範例，第 4 列起才是資料</summary>
        private const int ImportDataStartRow = 4;

        /// <summary>標題列（第 2 列）在各工作表應有的欄位，用來確認使用者沒有把工作表順序調換</summary>
        private static readonly string[][] ImportSheetHeaders =
        {
            new[] { "應用系統代號", "角色代號", "程式功能代號" },
            new[] { "應用系統代號", "角色代號", "程式功能代號", "按鈕代號" },
            new[] { "應用系統代號", "角色代號", "程式功能代號", "系統別", "資料類別" }
        };

        private static readonly string[] ImportSheetPurposes =
        {
            "角色對應功能",
            "角色按鈕功能",
            "角色資料權限"
        };

        /// <summary>
        /// 匯入角色權限。一個 xlsx、三個工作表，分別對應三張權限表。
        /// </summary>
        /// <remarks>
        /// 三個工作表與資料表是一對一的：
        ///   第 1 張 角色對應功能  → IAMCO_ROLE_FUN
        ///   第 2 張 角色按鈕功能  → IAMCO_ROLE_FUN_BTN
        ///   第 3 張 角色資料權限  → IAMCO_ROLE_FUN_DATA
        ///
        /// 全有全無：先把三張表全部驗完、蒐集所有錯誤，只要有一筆不通過就完全不寫入，
        /// 資料庫不會有任何新增、修改或刪除。驗證全數通過才進同一個交易一次寫完。
        /// 因為是同一個交易，第 2、3 張表可以依賴第 1 張表當次要建立的功能授權，
        /// 不必像先前拆成兩個檔案那樣得先匯一次、再匯一次。
        ///
        /// 寫入語意是只新增不刪除：檔案沒提到的既有設定一律保留。
        /// </remarks>
        public async Task<ApiResponseVM<RolePermissionImportResultDto>> ImportRolePermissions(
            ImportRoleFunctionQuery query, string loginUserId)
        {
            using var activity = _activitySource.StartActivity("Service-ImportRolePermissions");
            try
            {
                var result = new RolePermissionImportResultDto();

                if (string.IsNullOrWhiteSpace(query.SystemId))
                {
                    result.Errors.Add("請選擇應用系統");
                    return BuildImportValidationFail(result);
                }

                if (query.FileContent == null || query.FileContent.Length == 0)
                {
                    result.Errors.Add("請選擇匯入檔");
                    return BuildImportValidationFail(result);
                }

                if (!query.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                {
                    result.Errors.Add("匯入檔案副檔名不是 xlsx，更正後再重新執行匯入處理");
                    return BuildImportValidationFail(result);
                }

                List<XlsxReader.Sheet> sheets;
                try
                {
                    using var stream = query.FileContent.OpenReadStream();
                    sheets = XlsxReader.Read(stream);
                }
                catch (Exception ex)
                {
                    _nLogger.Warn(ex, "匯入檔解析失敗 FileName={0}", query.FileName);
                    result.Errors.Add("檔案無法解析，請確認是未加密的 Excel 活頁簿（.xlsx）");
                    return BuildImportValidationFail(result);
                }

                if (sheets.Count < ImportSheetHeaders.Length)
                {
                    result.Errors.Add(
                        $"活頁簿只有 {sheets.Count} 個工作表，應為 {ImportSheetHeaders.Length} 個" +
                        $"（{string.Join("、", ImportSheetPurposes)}），請使用最新的匯入範本");
                    return BuildImportValidationFail(result);
                }

                // ---------- 1. 解析三個工作表 ----------
                var funRows = ParseImportSheet(sheets[0], 0, result.Errors);
                var btnRows = ParseImportSheet(sheets[1], 1, result.Errors);
                var dataRows = ParseImportSheet(sheets[2], 2, result.Errors);

                result.TotalRows = funRows.Count + btnRows.Count + dataRows.Count;

                if (result.Errors.Count > 0)
                {
                    return BuildImportValidationFail(result);
                }

                if (result.TotalRows == 0)
                {
                    result.Errors.Add("三個工作表都沒有資料列（第 4 列起才視為資料）");
                    return BuildImportValidationFail(result);
                }

                // ---------- 2. 驗證 ----------
                await ValidateImportRows(query.SystemId, funRows, btnRows, dataRows, result.Errors);

                if (result.Errors.Count > 0)
                {
                    return BuildImportValidationFail(result);
                }

                // ---------- 3. 全數通過才寫入 ----------
                result.TotalRoles = funRows.Concat(btnRows).Concat(dataRows)
                    .Select(r => r.RoleId)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Count();

                result.AffectedRows = await _repository.ImportRolePermissions(
                    query.SystemId, ImportRoleType, funRows, btnRows, dataRows, loginUserId);
                result.IsImported = true;

                _nLogger.Info("匯入完成。SystemId={0}, 資料列={1}, 寫入={2}",
                    query.SystemId, result.TotalRows, result.AffectedRows);

                return ApiResponseVM<RolePermissionImportResultDto>.Ok(
                    $"匯入成功，共 {result.TotalRows} 筆資料、新增 {result.AffectedRows} 筆權限", result);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "ImportRolePermissions 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        private static ApiResponseVM<RolePermissionImportResultDto> BuildImportValidationFail(
            RolePermissionImportResultDto result)
        {
            result.IsImported = false;
            result.AffectedRows = 0;

            var response = ApiResponseVM<RolePermissionImportResultDto>.ValidationFail(
                $"匯入未執行，檔案有 {result.Errors.Count} 項問題，請更正後重新匯入");
            response.Data = result;
            return response;
        }

        /// <summary>
        /// 解析單一工作表。格式問題逐列記進 errors 而不是丟例外，
        /// 讓使用者一次看到全部問題，不用改一列跑一次。
        /// </summary>
        private static List<RolePermissionImportRowDto> ParseImportSheet(
            XlsxReader.Sheet sheet, int sheetIndex, List<string> errors)
        {
            var rows = new List<RolePermissionImportRowDto>();
            var expected = ImportSheetHeaders[sheetIndex];
            var label = $"第 {sheetIndex + 1} 張工作表（{ImportSheetPurposes[sheetIndex]}）";

            // 先確認標題列，避免使用者調換了工作表順序卻得到一堆看不懂的欄位錯誤
            var header = sheet.Rows.Count >= 2 ? sheet.Rows[1] : Array.Empty<string>();
            for (var i = 0; i < expected.Length; i++)
            {
                var actual = i < header.Length ? NormalizeHeader(header[i]) : string.Empty;
                if (!string.Equals(actual, expected[i], StringComparison.Ordinal))
                {
                    errors.Add($"{label}的標題列不符，第 {i + 1} 欄應為「{expected[i]}」，" +
                               $"實際為「{(string.IsNullOrEmpty(actual) ? "（空白）" : actual)}」。請使用最新的匯入範本");
                    return rows;
                }
            }

            for (var r = ImportDataStartRow - 1; r < sheet.Rows.Count; r++)
            {
                var cells = sheet.Rows[r];
                var rowNumber = r + 1;

                if (cells.All(c => string.IsNullOrWhiteSpace(c)))
                {
                    continue; // 空白列，Excel 常留下一堆
                }

                if (cells.Length < expected.Length)
                {
                    errors.Add($"{label}第 {rowNumber} 列欄位數不足，應有 {expected.Length} 欄");
                    continue;
                }

                var row = new RolePermissionImportRowDto
                {
                    SheetLabel = label,
                    RowNumber = rowNumber,
                    ApId = cells[0].Trim(),
                    RoleId = cells[1].Trim(),
                    FunId = cells[2].Trim()
                };

                if (sheetIndex == 1)
                {
                    row.BtnIds = SplitImportList(cells[3]);
                }
                else if (sheetIndex == 2)
                {
                    row.SubSys = cells[3].Trim();
                    row.DataTypes = SplitImportList(cells[4]);
                }

                rows.Add(row);
            }

            return rows;
        }

        /// <summary>標題比對時忽略必填星號與前後空白</summary>
        private static string NormalizeHeader(string text) =>
            (text ?? string.Empty).Trim().TrimStart('*').Trim();

        /// <summary>多值欄位以 | 或 , 分隔，沿用既有匯入對按鈕代號的處理方式</summary>
        private static List<string> SplitImportList(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return new List<string>();
            }

            var separator = value.Contains('|') ? '|' : ',';
            return value.Split(separator)
                        .Select(x => x.Trim())
                        .Where(x => x.Length > 0)
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToList();
        }

        /// <summary>
        /// 三張工作表一起驗證。錯誤全部蒐集、不在第一筆就中斷，使用者才能一次修完。
        /// </summary>
        private async Task ValidateImportRows(
            string apId,
            List<RolePermissionImportRowDto> funRows,
            List<RolePermissionImportRowDto> btnRows,
            List<RolePermissionImportRowDto> dataRows,
            List<string> errors)
        {
            var all = funRows.Concat(btnRows).Concat(dataRows).ToList();

            // 角色：檔案只帶代號，OU_ID 要查表回推
            var roleOuMap = (await _repository.GetRolesForImport(apId, ImportRoleType))
                .GroupBy(r => r.RoleId, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key,
                              g => g.Select(x => x.OuId).Distinct().ToList(),
                              StringComparer.OrdinalIgnoreCase);

            var functionMap = (await _repository.GetFunctionsForImport(apId))
                .ToDictionary(f => f.FunId, f => f, StringComparer.OrdinalIgnoreCase);

            // ---------- 三張表共同的欄位 ----------
            foreach (var row in all)
            {
                var prefix = $"{row.SheetLabel}第 {row.RowNumber} 列";

                if (!string.Equals(row.ApId, apId, StringComparison.OrdinalIgnoreCase))
                {
                    errors.Add($"{prefix}應用系統代號「{row.ApId}」與選擇的系統「{apId}」不符");
                }

                if (string.IsNullOrWhiteSpace(row.RoleId))
                {
                    errors.Add($"{prefix}角色代號為必填");
                }
                else if (!roleOuMap.TryGetValue(row.RoleId, out var ouIds))
                {
                    errors.Add($"{prefix}角色代號「{row.RoleId}」不存在，或不是系統預設角色");
                }
                else if (ouIds.Count > 1)
                {
                    // 只帶角色代號時無法分辨是哪一個組室的角色，不可任選一個
                    errors.Add($"{prefix}角色代號「{row.RoleId}」對應到多個組織單位（{string.Join("、", ouIds)}），無法辨識");
                }
                else
                {
                    row.OuId = ouIds[0];
                }

                if (string.IsNullOrWhiteSpace(row.FunId))
                {
                    errors.Add($"{prefix}程式功能代號為必填");
                }
                else if (!functionMap.ContainsKey(row.FunId))
                {
                    // 最常見的填法錯誤：把「作業代號」當成「程式功能代號」。
                    // 規格書的散文會寫 ICMNC0130，但 IAMCO_FUN.FUN_ID 一律帶畫面代號後綴。
                    var hint = functionMap.Keys
                        .FirstOrDefault(k => k.StartsWith(row.FunId, StringComparison.OrdinalIgnoreCase));

                    errors.Add(hint == null
                        ? $"{prefix}程式功能代號「{row.FunId}」不存在"
                        : $"{prefix}程式功能代號「{row.FunId}」不存在，是否要填「{hint}」？");
                }
            }

            // 這次檔案要建立的功能授權；第 2、3 張表可以依賴它
            var grantedInFile = funRows
                .Where(r => !string.IsNullOrWhiteSpace(r.OuId))
                .Select(r => $"{r.OuId}|{r.RoleId}|{r.FunId}")
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var grantedInDb = (await _repository.GetRoleFunctionsForImport(apId))
                .Where(x => string.Equals(x.RoleType, ImportRoleType, StringComparison.Ordinal))
                .Select(x => $"{x.OuId}|{x.RoleId}|{x.FunId}")
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            bool IsGranted(RolePermissionImportRowDto row) =>
                grantedInFile.Contains($"{row.OuId}|{row.RoleId}|{row.FunId}") ||
                grantedInDb.Contains($"{row.OuId}|{row.RoleId}|{row.FunId}");

            // ---------- 第 2 張：按鈕 ----------
            var funBtnMap = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
            foreach (var item in await _repository.GetFunctionButtonsForImport(apId))
            {
                if (!funBtnMap.TryGetValue(item.FunId, out var set))
                {
                    set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    funBtnMap[item.FunId] = set;
                }
                set.Add(item.BtnId);
            }

            foreach (var row in btnRows)
            {
                var prefix = $"{row.SheetLabel}第 {row.RowNumber} 列";

                if (string.IsNullOrWhiteSpace(row.OuId) || !functionMap.ContainsKey(row.FunId))
                {
                    continue; // 前面已經報過錯，不重複轟炸
                }

                if (!IsGranted(row))
                {
                    errors.Add($"{prefix}角色「{row.RoleId}」沒有程式功能「{row.FunId}」的授權，" +
                               $"請在第 1 張工作表加上這筆，或確認該角色已在畫面上授權");
                }

                funBtnMap.TryGetValue(row.FunId, out var validBtns);
                foreach (var btnId in row.BtnIds)
                {
                    if (validBtns == null || !validBtns.Contains(btnId))
                    {
                        errors.Add($"{prefix}程式功能「{row.FunId}」沒有按鈕「{btnId}」");
                    }
                }
            }

            // ---------- 第 3 張：資料權限 ----------
            var existingSubSys = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
            foreach (var item in await _repository.GetRoleFunctionDataForImport(apId))
            {
                var key = $"{item.OuId}|{item.RoleId}";
                if (!existingSubSys.TryGetValue(key, out var set))
                {
                    set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    existingSubSys[key] = set;
                }
                set.Add(item.SubSys);
            }

            var dataSourceCache = new Dictionary<string, HashSet<string>?>(StringComparer.OrdinalIgnoreCase);

            foreach (var row in dataRows)
            {
                var prefix = $"{row.SheetLabel}第 {row.RowNumber} 列";

                if (string.IsNullOrWhiteSpace(row.OuId) || !functionMap.TryGetValue(row.FunId, out var fun))
                {
                    continue;
                }

                if (!string.Equals(fun.MgrData, "Y", StringComparison.OrdinalIgnoreCase))
                {
                    errors.Add($"{prefix}程式功能「{row.FunId}」未標記為需要資料控管，不能設定資料權限");
                    continue;
                }

                if (string.IsNullOrWhiteSpace(row.SubSys))
                {
                    errors.Add($"{prefix}系統別為必填");
                }

                if (row.DataTypes.Count == 0)
                {
                    errors.Add($"{prefix}資料類別為必填");
                }

                // 資料權限依附在已授權的功能上。不自動補授權——
                // 用一張資料權限工作表就能讓角色多出功能授權，是不該有的權限擴張。
                if (!IsGranted(row))
                {
                    errors.Add($"{prefix}角色「{row.RoleId}」沒有程式功能「{row.FunId}」的授權，" +
                               $"請在第 1 張工作表加上這筆，或確認該角色已在畫面上授權");
                    continue;
                }

                if (!dataSourceCache.TryGetValue(row.FunId, out var pairs))
                {
                    pairs = await _repository.GetDataSourcePairsForImport(fun.DataSource);
                    dataSourceCache[row.FunId] = pairs;
                }

                if (pairs == null)
                {
                    // 功能標記了要控管、但來源解析不出來。目前唯一的案例是 ICMNC0601
                    // （來源 ICMCO_DLTEMPLATE_DEF 至今沒有欄位定義可依循）。
                    // 訊息要講得出下一步，否則使用者只知道「不支援」卻不知道該怎麼辦。
                    errors.Add($"{prefix}程式功能「{row.FunId}」的資料來源尚未支援，" +
                               $"無法驗證系統別與資料類別，請先移除這一列。" +
                               $"（此功能的資料權限待取得來源欄位定義後才能設定，" +
                               $"第 1 張工作表的功能授權不受影響）");
                    continue;
                }

                foreach (var dataType in row.DataTypes)
                {
                    if (!pairs.Contains($"{row.SubSys}|{dataType}"))
                    {
                        errors.Add($"{prefix}程式功能「{row.FunId}」沒有系統別「{row.SubSys}」" +
                                   $"搭配資料類別「{dataType}」的資料");
                    }
                }
            }

            ValidateOneSubSysPerRole(dataRows, existingSubSys, errors);
        }

        /// <summary>
        /// 一個角色只會對應一種系統別。因為匯入不刪除既有資料，
        /// 若放行不同的系統別，角色就會同時擁有兩種，違反這個規則。
        /// </summary>
        private static void ValidateOneSubSysPerRole(
            List<RolePermissionImportRowDto> dataRows,
            Dictionary<string, HashSet<string>> existingSubSys,
            List<string> errors)
        {
            var groups = dataRows
                .Where(r => !string.IsNullOrWhiteSpace(r.OuId) && !string.IsNullOrWhiteSpace(r.SubSys))
                .GroupBy(r => $"{r.OuId}|{r.RoleId}", StringComparer.OrdinalIgnoreCase);

            foreach (var group in groups)
            {
                var roleId = group.First().RoleId;

                var inFile = group.Select(r => r.SubSys).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                if (inFile.Count > 1)
                {
                    errors.Add($"角色「{roleId}」在檔案中出現多個系統別（{string.Join("、", inFile)}），" +
                               $"一個角色只能對應一種系統別");
                    continue;
                }

                if (existingSubSys.TryGetValue(group.Key, out var existing) &&
                    existing.Count > 0 &&
                    !existing.Contains(inFile[0]))
                {
                    errors.Add(
                        $"角色「{roleId}」目前的系統別是「{string.Join("、", existing)}」，" +
                        $"與檔案中的「{inFile[0]}」不同。匯入不會刪除既有設定，請先於畫面調整後再匯入");
                }
            }
        }

        #endregion
    }
}
