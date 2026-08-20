using Amazon.Auth.AccessControlPolicy;
using Confluent.Kafka;
using Dapper;
using Med3Core.IAMNC.Business.EF.Mappers.Common;
using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1050;
using Med3Core.IAMNC.Business.Queries.IAMNC1050;
using Med3Core.IAMNC.Business.Queries.IAMNC4030;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain.Entity.IAMNC1050;
using Med3Core.IAMNC.Infrastructure.Helpers;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Log.Common.Logging;
using Med3Core.Oth.Common.OracleTracing.Tracing;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using NLog;
using Oracle.ManagedDataAccess.Client;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using static Med3Core.IAMNC.Business.Models.Common.ErrorCodes;

namespace Med3Core.IAMNC.Business.EF.Service
{
    /// <summary>
    /// IAMNC1050 使用者資料維護服務
    /// </summary>
    public class IAMNC1050N01Service : IIAMNC1050Service
    {
        private readonly IIAMNC1050N01Repository _repository;
        private readonly IIAMNCFlowLibService _IAMNCFlowLib;
        private readonly IIAMCommonService _commonService;
        private readonly IUserInfoServiceHelper _userInfoServiceHelper;
        private readonly IDateExtentions _dateExtentions;
        private readonly IKmsRepository _kmsRepository;
        private readonly IPxxtCodeRepository _pxxtCodeRepository;
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private static readonly ActivitySource _activitySource = new("IAMNC1050N01Service");

        public IAMNC1050N01Service(IDateExtentions dateExtentions, IIAMNCFlowLibService IAMNCFlowLib, IKmsRepository kmsRepository, IUserInfoServiceHelper userInfoServiceHelper, IIAMCommonService commonService, IIAMNC1050N01Repository repository, IPxxtCodeRepository pxxtCodeRepository)
        {
            _dateExtentions = dateExtentions;
            _IAMNCFlowLib = IAMNCFlowLib;
            _kmsRepository = kmsRepository;
            _userInfoServiceHelper = userInfoServiceHelper;
            _commonService = commonService;
            _repository = repository;
            _pxxtCodeRepository = pxxtCodeRepository;
        }

        #region 初始化

        /// <summary>
        /// 初始化頁面資料
        /// </summary>
        public async Task<ApiResponseVM<IAMNC1050InitDataDto>> InitData(LoginContext loginContext)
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
                        _nLogger.Info("InitData - 開始執行，BranchCode={BranchCode}", loginContext.BranchCode);

                        var policyId = "MED3";

                        try
                        {
                            // 取得使用者帳號密碼原則
                            _nLogger.Info("InitData - 準備取得使用者密碼原則");
                            var userPolicyTask = _commonService.GetUserPolicList(policyId);
                            
                            // 分區別下拉選單
                            _nLogger.Info("InitData - 準備取得分區別清單");
                            var branchCodeListTask = _commonService.GetBranchCodeList();
                            
                            // 取得使用者身分別清單
                            _nLogger.Info("InitData - 準備取得使用者身分別清單");
                            var userKindTask = _commonService.GetUserKindList();
                            
                            // 取得組織單位清單
                            _nLogger.Info("InitData - 準備取得組織單位清單，BranchCode={BranchCode}", loginContext.BranchCode);
                            var organizationListTask = _commonService.GetOrganizationList(loginContext.BranchCode);

                            _nLogger.Info("InitData - 開始並行執行所有查詢");
                            await Task.WhenAll(userPolicyTask, branchCodeListTask, userKindTask, organizationListTask);
                            _nLogger.Info("InitData - 所有查詢執行完成");

                            var userPolicy = await userPolicyTask;
                            _nLogger.Info("InitData - userPolicy 結果: {IsNull}", userPolicy == null ? "null" : "not null");
                            
                            var branchCodeList = await branchCodeListTask;
                            _nLogger.Info("InitData - branchCodeList 結果: {Count} 筆", branchCodeList?.Count ?? 0);
                            
                            var userKindList = await userKindTask;
                            _nLogger.Info("InitData - userKindList 結果: {Count} 筆", userKindList?.Count ?? 0);
                            
                            var organizationList = await organizationListTask;
                            _nLogger.Info("InitData - organizationList 結果: {Count} 筆", organizationList?.Count ?? 0);

                        // 處理 userPolicy 可能為 null 的情況
                        if (userPolicy == null)
                        {
                            _nLogger.Warn("GetUserPolicList 回傳 null，PolicyId={PolicyId}，使用預設值", policyId);
                            userPolicy = new UserPolicyEntity
                            {
                                IdMinLen = 1,
                                PassMinLen = 0,
                                PassMixCharNum = "N",
                                PassNoSameIdName = "N",
                                PassNoSpecChar = "N"
                            };
                        }

                        // 處理其他可能為 null 的清單
                        if (branchCodeList == null)
                        {
                            _nLogger.Warn("GetBranchCodeList 回傳 null，使用空清單");
                            branchCodeList = new List<OptionDto>();
                        }

                        if (userKindList == null)
                        {
                            _nLogger.Warn("GetUserKindList 回傳 null，使用空清單");
                            userKindList = new List<OptionDto>();
                        }

                        if (organizationList == null)
                        {
                            _nLogger.Warn("GetOrganizationList 回傳 null，BranchCode={BranchCode}，使用空清單", loginContext.BranchCode);
                            organizationList = new List<OptionDto>();
                        }

                        var result = new IAMNC1050InitDataDto()
                        {
                            IdMinLen = userPolicy.IdMinLen,
                            PassMinLen = userPolicy.PassMinLen,
                            PassMixCharNum = userPolicy.PassMixCharNum,
                            PassNoSameIdName = userPolicy.PassNoSameIdName,
                            PassNoSpecChar = userPolicy.PassNoSpecChar,
                            BranchCodeList = branchCodeList,
                            OrganizationList = organizationList,
                            UserKindList = userKindList,
                        };

                        _nLogger.Info("InitData - 成功建立回應物件");
                        return ApiResponseVM<IAMNC1050InitDataDto>.Ok("Success", result);
                        }
                        catch (Exception innerEx)
                        {
                            _nLogger.Error(innerEx, "InitData - 內部執行發生錯誤: {Message}", innerEx.Message);
                            throw;
                        }
                    },
                    "IAMNC1050 Loading 所需資料完成",
                    "IAMNC1050 Loading 所需資料失敗"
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

        #region 基本CRUD操作

        /// <summary>
        /// 新增使用者
        /// </summary>
        public async Task<ApiResponseVM<bool>> InsertUser(SubmitUserQuery query, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-InsertUser");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-InsertUser",
                    _nLogger,
                    _activitySource,
                    (Func<Task<ApiResponseVM<bool>>>)(async () =>
                    {
                        _nLogger.Info("InsertUser");

                        // 處理支援單位清單的日期轉換（民國年 -> 西元年 yyyyMMdd 格式）
                        /*
                         if (query.SupportBranchCode != null && query.SupportBranchCode.Count != 0)
                         {
                             foreach (var item in query.SupportBranchCode)
                             {
                                 item.SDate = _dateExtentions.ConvertROCToGregorianString(item.SDate);
                                 item.EDate = _dateExtentions.ConvertROCToGregorianString(item.EDate);
                             }
                         }
                        */
                        // ==================== 1. 驗證 ====================
                        /*
                        var validateResult = await ValidateUser(query, loginContext, true);
                        if (validateResult != null)
                        {
                            return validateResult;
                        }
                        */

                        // ==================== 查詢是否已有USER ID ====================
                        var isExist = await _commonService.CheckUserIdExist(query.UserId, query.BranchCode);                        
                        if (!string.IsNullOrEmpty(isExist))
                        {
                            return ApiResponseVM<bool>.ValidationFail("此使用者 ID 已有使用!請重新輸入新ID");
                                
                        }


                        bool blFoundRoles = true;
                        string ext_msg = string.Empty;

                        // 1.查詢系統預設角色
                        string subSys = "IAM";
                        var defaultRoles = await _commonService.GetPxxtCode(subSys, "006");

                        if (defaultRoles.Count > 0)
                        {
                            _nLogger.Info("InsertUser 找到 {Count} 個預設角色", defaultRoles.Count);

                            foreach (var role in defaultRoles)
                            {
                                if (!string.IsNullOrEmpty(role.Value) && !string.IsNullOrEmpty(role.Label))
                                {
                                    var roleExists = await _commonService.CheckRoleExists(role.Label, role.Value, query.OuId);

                                    if (!roleExists)
                                    {
                                        blFoundRoles = false;
                                        ext_msg = $"但資料庫查無預設角色[{role.Label} - {role.Value}]，故無法成功設定預設角色";
                                        break;
                                    }
                                }
                            }
                        }

                        string defaultPassword = (query.UserKind == "0" || query.UserKind == "1") ? string.Empty : query.UserId.Trim();
                        var salt = HashHelper.GenerateSalt(); // 初次密碼設定同帳號
                        var passwordHash = HashHelper.ComputeSha256Hash(defaultPassword, salt);
                       // var SupervisorInfo = await _commonService.GetApplicantSupervisor(query.MgrId);

                        // 2.==================== 組建 主表 Entity ====================
                        // 依據 UserEntity.txt 定義：移除非主表欄位，修正 MGR_ID、TXT_USER、PSWD_SALT 等名稱
                        var entity = new UserEntity
                        {
                            BRANCH_CODE = query.BranchCode,
                            USER_ID = query.UserId,
                            USER_NAME = query.UserName,
                            PSWD = passwordHash,
                            PRSN_ID = query.PrsnId,
                            APPRO_LEVEL = query.ApproLevel,
                            PSWD_SALT = salt,
                            USER_KIND = query.UserKind,
                            OU_ID = query.OuId,
                            MGR_ID = query.MgrId,// SupervisorInfo != null ? SupervisorInfo.MgrId : null, //先暫時Bypass
                            USER_EMAIL = query.UserEmail,
                            PRINTER_GROUP = query.PrinterGroup,                       
                            TXT_USER = loginContext.UserId,
                            CREATE_DATE = DateTime.Now.ToString("yyyyMMdd"),
                            CREATE_USER = loginContext.UserId,
                            APPLY_USER = loginContext.UserId,
                        };

                        // 3. 如果身分證號不為空且長度為10，則進行解密
                        if (!string.IsNullOrEmpty(query.PrsnId) && query.PrsnId.Length == 10)
                        {
                            var dIdDecryptedArray = await _kmsRepository.GetEncrypted(query.PrsnId.ToUpper());
                            if (dIdDecryptedArray != null && dIdDecryptedArray.Length > 0 && !string.IsNullOrEmpty(dIdDecryptedArray[0]))
                            {
                                entity.PRSN_ID = dIdDecryptedArray[0];
                            }
                            else
                            {
                                _nLogger.Error("UpdateUser - 身分證號解密失敗: UserId={UserId}, PrsnId={PrsnId}", query.UserId, query.PrsnId);
                                return ApiResponseVM<bool>.ValidationFail("身分證號加密失敗，請檢查輸入資料");
                            }
                        }


                        // 4.==================== 處理並組建一對多應用系統清單 (UserAppEntity) ====================
                        var userAppEntityList = query.UserAppList?.Select(app =>
                        {
                            // 在此處逐筆將個別系統的民國年轉為西元年字串
                            var validSDate = _dateExtentions.ConvertROCToGregorianString(app.ValidSDate);
                            var validEDate = _dateExtentions.ConvertROCToGregorianString(app.ValidEDate);

                            string? wListSDate = null;
                            string? wListEDate = null;
                            if (app.WListMark == "Y")
                            {
                                wListSDate = _dateExtentions.ConvertROCToGregorianString(app.WListSDate);
                                wListEDate = _dateExtentions.ConvertROCToGregorianString(app.WListEDate);
                            }

                            return new UserAppEntity
                            {
                                USER_ID = query.UserId,
                                AP_ID = app.ApId,
                                VALID_S_DATE = validSDate,
                                VALID_E_DATE = validEDate,
                                WLIST_MARK = app.WListMark,
                                WLIST_S_DATE = wListSDate,
                                WLIST_E_DATE = wListEDate,
                                ID_LOCK_STATE = "N", // 新增帳號預設皆為未鎖定 "N"
                                CREATE_USER = loginContext.UserId,
                                CREATE_DATE = DateTime.Now.ToString("yyyyMMdd"),
                                TXT_USER = loginContext.UserId
                            };
                        }).ToList() ?? new List<UserAppEntity>();


                        // ==================== 處理 支援單位清單 目前不用 ====================
                        var supportUserEntityList = new List<SupportUserEntity>();
                        // 註：支援分區別功能暫不實作，保留空列表以符合 Repository 接口
                        
                        // ==================== 執行新增 (加入應用系統清單參數) ====================
                        var result = await _repository.InsertUserWithDefaultRoles(entity, userAppEntityList, defaultRoles, supportUserEntityList);
                        if (!result)
                        {
                            _nLogger.Info("InsertUser - 執行新增失敗");
                            return ApiResponseVM<bool>.Fail(User.INSERT_FAILED);
                        }

                        // ==================== 若成功，寫入User_log表格 ====================
                        await _repository.InsertUserLog(entity, "I");


                        foreach (var item in userAppEntityList)
                        {

                            // InsertLog
                            var deleteItem = new UserAppEntity
                            {
                                USER_ID = item.USER_ID,
                                AP_ID = item.AP_ID,
                                VALID_S_DATE = item.VALID_S_DATE,
                                VALID_E_DATE = item.VALID_E_DATE,
                                WLIST_MARK = item.WLIST_MARK,
                                WLIST_S_DATE = item.WLIST_S_DATE,
                                WLIST_E_DATE = item.WLIST_E_DATE,
                                ID_LOCK_STATE = item.ID_LOCK_STATE,
                                CREATE_USER = loginContext.UserId,
                                CREATE_DATE = DateTime.Now.ToString("yyyyMMdd"),
                                TXT_DATE = DateTime.Now.ToString("yyyyMMdd"),
                                TXT_USER = loginContext.UserId

                            };

                            await _repository.InsertUserAppLog(item, "I");
                        }

 
                        // ==================== 回傳結果 ====================
                        string successMessage = blFoundRoles
                            ? "新增人員資料成功"
                            : $"新增人員資料成功{ext_msg}";

                        _nLogger.Info("新增使用者成功: {UserId}, 預設角色: {RolesStatus}", query.UserId, blFoundRoles ? "全部設定成功" : "部分失敗");

                        return ApiResponseVM<bool>.Ok(successMessage, result);
                    }),
                    "新增使用者資料完成",
                    "新增使用者資料失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "InsertUser 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 更新使用者資料
        /// </summary>
        public async Task<ApiResponseVM<bool>> UpdateUser(SubmitUserQuery query, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-UpdateUser");
            try
            {
                 
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-UpdateUser",
                    _nLogger,
                    _activitySource,
                    (Func<Task<ApiResponseVM<bool>>>)(async () =>
                    {
                        _nLogger.Info("UpdateUser - 開始更新使用者: UserId={UserId}, BranchCode={BranchCode}", query.UserId, query.BranchCode);

                        // ==================== 驗證 ====================
                        var validateResult = await ValidateUser(query, loginContext, false);
                        if (validateResult != null)
                        {
                            return validateResult;
                        }

                        //var supervisorInfo = await _commonService.GetApplicantSupervisor(query.MgrId);

                        // 1. 組裝使用者主檔 Entity (只保留主檔相關欄位)
                        var updateEntity = new UserEntity
                        {
                            BRANCH_CODE = query.BranchCode,
                            USER_ID = query.UserId,
                            USER_NAME = query.UserName,
                            PSWD = "",
                            PRSN_ID = query.PrsnId,
                            APPRO_LEVEL = query.ApproLevel,
                            // 依據您的 UserEntity.txt 定義修正欄位名稱與對應
                            LEAVE_DATE = !string.IsNullOrEmpty(query.LeaveDate) ? _dateExtentions.ConvertROCToGregorianString(query.LeaveDate) : null,
                            USER_EMAIL = query.UserEmail,
                            MGR_ID = query.MgrId,//supervisorInfo?.MgrId,  // 先暫時Bypass
                            USER_KIND = query.UserKind,
                            OU_ID = query.OuId,
                            TXT_USER = loginContext.UserId,
                            PRINTER_GROUP = query.PrinterGroup,
                        };

                        // 2. 如果密碼不為空 檢查使用者身分並加密
                        if (!string.IsNullOrEmpty(query.Password) && (query.UserKind != "0" && query.UserKind != "1"))
                        {
                            var vaildPassWord = await CheckPasswordPolicy(query);
                            if (vaildPassWord != null)
                            {
                                return vaildPassWord;
                            }

                            string defaultPassword = query.Password;
                            var salt = HashHelper.GenerateSalt();
                            var passwordHash = HashHelper.ComputeSha256Hash(defaultPassword, salt);

                            updateEntity.PSWD = passwordHash;
                            updateEntity.PSWD_SALT = salt; // 依據您的 UserEntity.txt 定義修正為 PSWD_SALT
                        }

                        // 3. 如果身分證號不為空且長度為10，則進行解密
                        if (!string.IsNullOrEmpty(query.PrsnId) && query.PrsnId.Length == 10)
                        {
                            var dIdDecryptedArray = await _kmsRepository.GetEncrypted(query.PrsnId);
                            if (dIdDecryptedArray != null && dIdDecryptedArray.Length > 0 && !string.IsNullOrEmpty(dIdDecryptedArray[0]))
                            {
                                updateEntity.PRSN_ID = dIdDecryptedArray[0];
                            }
                            else
                            {
                                _nLogger.Error("UpdateUser - 身分證號解密失敗: UserId={UserId}, PrsnId={PrsnId}", query.UserId, query.PrsnId);
                                return ApiResponseVM<bool>.ValidationFail("身分證號解密失敗，請檢查輸入資料");
                            }
                        }

                        var result = await _repository.UpdateUserrWithDefaultRoles(updateEntity, query,loginContext);

                        _nLogger.Info("UpdateUser - 更新使用者成功: UserId={UserId}", query.UserId);
                        return ApiResponseVM<bool>.Ok("更新使用者資料成功", true);
                    }),
                    "更新使用者資訊完成",
                    "更新使用者資訊失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "UpdateUser 發生例外: {0}", ex.ToString());
                throw;
            }
        }
        /// <summary>
        /// UpdateUserApp 
        /// </summary>
        /// <param name="query"></param>
        /// <param name="loginContext"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<bool>> UpdateUserApp(SubmitUserQuery query, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-UpdateUserApp");
            try
            {

                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-UpdateUser",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("UpdateUserApp - 開始更新使用者: UserId={UserId}, BranchCode={BranchCode}", query.UserId, query.BranchCode);

                        
                        if (query.UserAppList == null || query.UserAppList.Count == 0)
                        {
                            return ApiResponseVM<bool>.ValidationFail("應用系統清單不可為空");
                        }

                        /// 1.先讀取所有該UserId 的 App
                        IEnumerable<UserAppEntity> dbUserApp = await _repository.GetUserApp(query.UserId);

                        /// 2.找出刪除的資料（資料庫中有但 query.UserAppList 中沒有的）
                        var toDelete = dbUserApp.Where(db =>
                            !query.UserAppList.Any(q => q.ApId == db.AP_ID)
                        ).ToList();

                        /// 3.刪除資料toDelete
                        foreach (var item in toDelete )
                        {
                             
                            // InsertLog
                            var deleteItem =new UserAppEntity
                            {
                                USER_ID = item.USER_ID,
                                AP_ID = item.AP_ID,
                                VALID_S_DATE = item.VALID_S_DATE,
                                VALID_E_DATE = item.VALID_E_DATE,
                                WLIST_MARK = item.WLIST_MARK,
                                WLIST_S_DATE = item.WLIST_S_DATE,
                                WLIST_E_DATE = item.WLIST_E_DATE,
                                ID_LOCK_STATE = item.ID_LOCK_STATE,
                                CREATE_USER = loginContext.UserId,
                                CREATE_DATE = item.CREATE_DATE,
                                TXT_DATE = item.TXT_DATE,
                                TXT_USER = loginContext.UserId,
                                CNT_FAULT = item.CNT_FAULT,
                                LOGIN_KIND = item.LOGIN_KIND,
                            };

                            await _repository.InsertUserAppLog(deleteItem, "D");
                            
                            //要擺在InsertLog之後，因為刪除後就沒有資料了
                            await _repository.DeleteUserApp(item.USER_ID, item.AP_ID);

                        }

                        foreach (var item in query.UserAppList)
                        {
                            // 檢查該使用者應用系統是否存在
                            var userAppEntity = await _repository.GetUserAppSingle(item.UserId, item.ApId);
                            
                            if (userAppEntity != null)
                            {
                                // 更新模式：先記錄舊資料到 log，再執行更新
                                await _repository.InsertUserAppLog(userAppEntity, "U");
                                
                                var updateResult = await UpdateUserAppCore(item, loginContext);
                                if (!updateResult.Success)
                                {
                                    return updateResult;
                                }
                            }
                            else
                            {
                                // 新增模式：先新增，再記錄到 log
                                var insertResult = await InsertUserAppCore(item, loginContext);
                                if (!insertResult.Success)
                                {
                                    return insertResult;
                                }
                                
                                // 組成新增的資料來記錄 log
                                var newAppEntity = new UserAppEntity
                                {
                                    USER_ID = item.UserId,
                                    AP_ID = item.ApId,
                                    VALID_S_DATE = _dateExtentions.ConvertROCToGregorianString(item.ValidSDate),
                                    VALID_E_DATE = _dateExtentions.ConvertROCToGregorianString(item.ValidEDate),
                                    WLIST_MARK = item.WListMark,
                                    WLIST_S_DATE = _dateExtentions.ConvertROCToGregorianString(item.WListSDate),
                                    WLIST_E_DATE = _dateExtentions.ConvertROCToGregorianString(item.WListEDate),
                                    ID_LOCK_STATE = item.IdLockState,
                                    CREATE_USER = loginContext.UserId,
                                    CREATE_DATE = DateTime.Now.ToString("yyyyMMdd"),
                                    TXT_USER = loginContext.UserId
                                };
                                
                                await _repository.InsertUserAppLog(newAppEntity, "I");
                            }
                        }
 
                        return ApiResponseVM<bool>.Ok("更新使用者應用系統成功", true);
                    },
                    "更新使用者資訊完成",
                    "更新使用者資訊失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "UpdateUserApp 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// InsertUserAppCore 
        /// </summary>
        /// <param name="UserApp"></param>
        /// <param name="loginContext"></param>
        /// <returns></returns>
       
        public async Task<ApiResponseVM<bool>> InsertUserAppCore(UserApp app, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-UpdateUserAppCore");
            try
            {

                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-UpdateUser",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("UpdateUserAppCore - 開始更新使用者: UserId={UserId}", app.UserId);
 
                            // 在此處逐筆將個別系統的民國年轉為西元年字串
                            var validSDate = _dateExtentions.ConvertROCToGregorianString(app.ValidSDate);
                            var validEDate = _dateExtentions.ConvertROCToGregorianString(app.ValidEDate);

                            string? wListSDate = null;
                            string? wListEDate = null;
                            if (app.WListMark == "Y")
                            {
                                wListSDate = _dateExtentions.ConvertROCToGregorianString(app.WListSDate);
                                wListEDate = _dateExtentions.ConvertROCToGregorianString(app.WListEDate);
                            }

                        var userApp = new UserAppEntity
                        {
                            USER_ID = app.UserId,
                            AP_ID = app.ApId,
                            VALID_S_DATE = validSDate,
                            VALID_E_DATE = validEDate,
                            WLIST_MARK = app.WListMark,
                            WLIST_S_DATE = wListSDate,
                            WLIST_E_DATE = wListEDate,
                            ID_LOCK_STATE = "N", // 新增帳號預設皆為未鎖定 "N"
                            CREATE_USER = loginContext.UserId,
                            CREATE_DATE = DateTime.Now.ToString("yyyyMMdd"),
                            TXT_USER = loginContext.UserId
                        };

                        var result = await _repository.InsertUserApp(userApp);

                        var resultLog = await _repository.InsertUserAppLog(userApp, "I");
                        if (result & resultLog)
                        {
                           
                            return ApiResponseVM<bool>.Ok("Success", result);
                        }

                        return ApiResponseVM<bool>.Fail(User.UPDATE_FAILED);
                    },
                    "更新使用者資訊完成",
                    "更新使用者資訊失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "InsertUserApp 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// UpdateUserAppCore 
        /// </summary>
        /// <param name="UserApp"></param>
        /// <param name="loginContext"></param>
        /// <returns></returns>

        public async Task<ApiResponseVM<bool>> UpdateUserAppCore(UserApp app, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-UpdateUserAppCore");
            try
            {

                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-UpdateUser",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("UpdateUserAppCore - 開始更新使用者: UserId={UserId}", app.UserId);

                        // 在此處逐筆將個別系統的民國年轉為西元年字串
                        var validSDate = _dateExtentions.ConvertROCToGregorianString(app.ValidSDate);
                        var validEDate = _dateExtentions.ConvertROCToGregorianString(app.ValidEDate);

                        string? wListSDate = null;
                        string? wListEDate = null;
                        if (app.WListMark == "Y")
                        {
                            wListSDate = _dateExtentions.ConvertROCToGregorianString(app.WListSDate);
                            wListEDate = _dateExtentions.ConvertROCToGregorianString(app.WListEDate);
                        }

                        var userApp = new UserAppEntity
                        {
                            USER_ID = app.UserId,
                            AP_ID = app.ApId,
                            VALID_S_DATE = validSDate,
                            VALID_E_DATE = validEDate,
                            WLIST_MARK = app.WListMark,
                            WLIST_S_DATE = wListSDate,
                            WLIST_E_DATE = wListEDate,
                            ID_LOCK_STATE = app.IdLockState, // 新增帳號預設皆為未鎖定 "N"
                            //CNT_FAILLOGIN = "0", // 新增帳號登入失敗次數預設歸零
                            //CREATE_USER = loginContext.UserId,
                            //CREATE_DATE = DateTime.Now.ToString("yyyyMMdd"),  // 這裡不應該更新 CREATE_USER 和 CREATE_DATE，因為這是更新操作
                            TXT_USER = loginContext.UserId
                        };

                        var result = await _repository.UpdateUserApp(userApp);
 
                      //  var resultLog = await _repository.InsertUserAppLog(userApp,"U");

                        if (result)
                        {

                            return ApiResponseVM<bool>.Ok("Success", result);
                        }



                        return ApiResponseVM<bool>.Fail(User.UPDATE_FAILED);
                    },
                    "更新使用者資訊完成",
                    "更新使用者資訊失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "UpdateUserApp 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 刪除使用者資訊與移除相關權限
        /// </summary>
        public async Task<ApiResponseVM<bool>> DeleteUser(string branchCode, string userId, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-DeleteUser");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-DeleteUser",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("DeleteUser");

                        // 檢查使用者是否存在
                        var isExist = await _commonService.CheckUserIdExist(userId, branchCode);
                        if (string.IsNullOrEmpty(isExist))
                        {
                            return ApiResponseVM<bool>.NotFound(User.NOT_FOUND);
                        }

                                               
                        //刪除使用者前，先查詢使用者資訊，並寫入User_log表格
                        var entity = await _repository.GetUserDetail(branchCode, userId);                        
                        await _repository.InsertUserLog(entity, "D");

                        //刪除使用者前明細
                        foreach (var item in entity.USER_APP)
                        {

                            var usrapp = new UserAppEntity
                            {
                                USER_ID = item.USER_ID,
                                AP_ID = item.AP_ID,
                                VALID_S_DATE = item.VALID_S_DATE,
                                VALID_E_DATE = item.VALID_E_DATE,
                                WLIST_MARK = item.WLIST_MARK,
                                WLIST_S_DATE = item.WLIST_S_DATE,
                                WLIST_E_DATE = item.WLIST_E_DATE,
                                ID_LOCK_STATE = item.ID_LOCK_STATE,
                                CREATE_USER = item.CREATE_USER,
                                CREATE_DATE = item.CREATE_DATE,
                                TXT_DATE = item.TXT_DATE,
                                TXT_USER = item.TXT_USER,
                                CNT_FAULT = item.CNT_FAULT,
                                LOGIN_KIND = item.LOGIN_KIND,
                            };                             
                            
                            await _repository.InsertUserAppLog(usrapp, "D");
                        }

 

                        // 4. 呼叫 Repository 刪除使用者
                        var result = await _repository.DeleteUserWithPermisson(branchCode, userId);
                        if (!result)
                        {
                            _nLogger.Info("DeleteUser - 刪除User失敗");
                            return ApiResponseVM<bool>.Fail(User.DELETE_FAILED);
                        }

                        //var result = await _repository.InsertUserLog(branchCode, userId);
                        //var result = await _repository.InsertUserLog(branchCode, userId);

                        // ==================== 若成功，寫入User_log表格 ====================
                        //操作類型為更新"D"
                        //Todo: 這部分先註解掉，因為其他寫進user_log所需的欄位資料可能還要再額外call API去找所有IAMNO_USER欄位，可能需要在Common動作
                        //var successLog = await _repository.InsertUserLog(deleteEntity, "D");
                        //if (!successLog)
                        //{
                        //    _nLogger.Info("DeleteUser - 寫入User_log表格失敗");
                        //    return ApiResponseVM<bool>.Fail(User.INSERT_LOG_FAILED);
                        //}

                        return ApiResponseVM<bool>.Ok("Success", result);
                    },
                    "刪除使用者資訊與移除相關權限完成",
                    "刪除使用者資訊與移除相關權限失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "DeleteUserWithPermisson 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 刪除使用者應用系統
        /// </summary>
        public async Task<ApiResponseVM<bool>> DeleteUserApp(List<SubmitDeleteUserApp> query, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-DeleteUserApp");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-DeleteUserApp",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("DeleteUserApp - 開始刪除使用者應用系統，數量: {Count}", query.Count);

                        if (query == null || query.Count == 0)
                        {
                            return ApiResponseVM<bool>.ValidationFail("刪除清單不可為空");
                        }

                        int successCount = 0;
                        int failCount = 0;
                        var errorMessages = new List<string>();

                        // 逐筆處理刪除
                        foreach (var item in query)
                        {
                            try
                            {
                                // 檢查使用者是否存在
                                var isExist = await _commonService.CheckUserIdExist(item.UserId, item.BranchCode);
                                if (string.IsNullOrEmpty(isExist))
                                {
                                    errorMessages.Add($"使用者 {item.UserId} 不存在");
                                    failCount++;
                                    continue;
                                }

                                // 執行刪除
                                var result = await _repository.DeleteUserApp(item.UserId, item.ApId);
                                if (result)
                                {
                                    successCount++;
                                    _nLogger.Info("DeleteUserApp - 成功刪除: UserId={UserId}, BranchCode={BranchCode}, ApId={ApId}", 
                                        item.UserId, item.BranchCode, item.ApId);
                                }
                                else
                                {
                                    errorMessages.Add($"刪除使用者 {item.UserId} 的應用系統 {item.ApId} 失敗");
                                    failCount++;
                                }
                            }
                            catch (Exception ex)
                            {
                                errorMessages.Add($"刪除使用者 {item.UserId} 的應用系統 {item.ApId} 時發生錯誤: {ex.Message}");
                                failCount++;
                                _nLogger.Error(ex, "DeleteUserApp - 刪除失敗: UserId={UserId}, ApId={ApId}", item.UserId, item.ApId);
                            }
                        }

                        // 根據結果返回
                        if (failCount == 0)
                        {
                            return ApiResponseVM<bool>.Ok($"成功刪除 {successCount} 筆應用系統", true);
                        }
                        else if (successCount == 0)
                        {
                            var errorMsg = string.Join("; ", errorMessages);
                            return ApiResponseVM<bool>.Fail($"刪除失敗: {errorMsg}");
                        }
                        else
                        {
                            var errorMsg = string.Join("; ", errorMessages);
                            return ApiResponseVM<bool>.Ok($"部分成功: 成功 {successCount} 筆，失敗 {failCount} 筆。錯誤訊息: {errorMsg}", true);
                        }
                    },
                    "刪除使用者應用系統完成",
                    "刪除使用者應用系統失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "DeleteUserApp 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 查詢使用者資訊
        /// </summary>
        public async Task<ApiResponseVM<object>> GetUsers(SearchUserQuery query, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-GetUsers");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetUsers",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetUsers");

                        var entityData = await _repository.GetUsers(query, loginContext, true);
                        var entities = entityData.Entity?.ToList() ?? new List<UserListEntity>();
                        var totalCount = entityData.TotalCount;

                        if (totalCount == 0 || entities.Count == 0)
                        {
                            return ApiResponseVM<object>.Ok(User.NO_DATA);
                        }
                        else if (totalCount == 1 && entities.Count == 1)
                        {
                            var firstEntity = entities[0];

                            var userDetail = await GetUserDetailCore(firstEntity.USER_ID, firstEntity.BRANCH_CODE, query.IdEnable);
                            if (userDetail == null)
                            {
                                return ApiResponseVM<object>.Fail(User.NOT_FOUND);
                            }

                            var result = new PagedListDto<UserDetailDto>
                            {
                                TotalCount = totalCount,
                                PageIndex = query.PageIndex,
                                Items = [userDetail]
                            };

                            return ApiResponseVM<object>.Ok("Success", result);
                        }
                        else
                        {
                            var data = entities.Select(e => UserInfoMapper.ListMapForm(e, _dateExtentions)).ToList();
                             
                            var result = new PagedListDto<UserWithMgrDto>
                            {
                                TotalCount = totalCount,
                                PageIndex = query.PageIndex,
                                Items = data
                            };

                            return ApiResponseVM<object>.Ok("Success", result);
                        }
                    },
                    "取得使用者資訊成功",
                    "取得使用者資訊失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "取得使用者資訊失敗 發生例外: {0}", ex.ToString());
                throw;
            }
        }
        /// <summary>
        /// 查詢使用者資訊使用AppId
        /// </summary>
        public async Task<ApiResponseVM<object>> GetUsersByAppId(SearchUserQuery query, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-GetUsers");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetUsers",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetUsers");

                        var entityData = await _repository.GetUsersByAppId(query, loginContext, true);
                        var entities = entityData.Entity?.ToList() ?? new List<UserListEntity>();
                        var totalCount = entityData.TotalCount;

                        if (totalCount == 0 || entities.Count == 0)
                        {
                            return ApiResponseVM<object>.Ok(User.NO_DATA);
                        }
                        else if (totalCount == 1 && entities.Count == 1)
                        {
                            var firstEntity = entities[0];

                            var userDetail = await GetUserDetailCore(firstEntity.USER_ID, firstEntity.BRANCH_CODE);
                            if (userDetail == null)
                            {
                                return ApiResponseVM<object>.Fail(User.NOT_FOUND);
                            }

                            var result = new PagedListDto<UserDetailDto>
                            {
                                TotalCount = totalCount,
                                PageIndex = query.PageIndex,
                                Items = [userDetail]
                            };

                            return ApiResponseVM<object>.Ok("Success", result);
                        }
                        else
                        {
                            var data = entities.Select(e => UserInfoMapper.ListMapForm(e, _dateExtentions)).ToList();

                            var result = new PagedListDto<UserWithMgrDto>
                            {
                                TotalCount = totalCount,
                                PageIndex = query.PageIndex,
                                Items = data
                            };

                            return ApiResponseVM<object>.Ok("Success", result);
                        }
                    },
                    "取得使用者資訊成功",
                    "取得使用者資訊失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "取得使用者資訊失敗 發生例外: {0}", ex.ToString());
                throw;
            }
        }
        /// <summary>
        /// 取得單一使用者詳細資料
        /// </summary>
        public async Task<ApiResponseVM<UserDetailDto>> GetUserDetail(string branchCode, string userId)
        {
            using var activity = _activitySource.StartActivity("Service-GetUserDetail");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetUserDetail",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetUserDetail");

                        // 檢查使用者是否存在
                        var isExist = await _commonService.CheckUserIdExist(userId, branchCode);  // 這裡應該使用 userId 而不是 branchCode
                        if (string.IsNullOrEmpty(isExist))
                        {
                            return ApiResponseVM<UserDetailDto>.NotFound(User.NOT_FOUND);
                        }

                        var result = await GetUserDetailCore(userId, branchCode);

                        if (result == null)
                        {
                            return ApiResponseVM<UserDetailDto>.Fail(Common.INVALID_DATA);
                        }

                        return ApiResponseVM<UserDetailDto>.Ok("Success", result);
                    },
                    "刪除使用者資訊與移除相關權限完成",
                    "刪除使用者資訊與移除相關權限失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "DeleteUserWithPermisson 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        private async Task<UserDetailDto?> GetUserDetailCore(string userId, string branchCode, string idEnable = "")
        {
            // 取得主資料
            var entity = await _repository.GetUserDetail(branchCode, userId);
            if (entity == null) return null;

            // 取得應用系統清單 (暫時設為空列表)
            var userAppEntities = new List<UserAppEntity>();
            
            // 取得主管名稱
            string? mgrName = string.Empty;
            if (!string.IsNullOrWhiteSpace(entity.MGR_ID))
            {
                mgrName = await _commonService.CheckUserIdExist(entity.MGR_ID, entity.BRANCH_CODE);
            }

            string? submitUserName = string.Empty;
            if (!string.IsNullOrWhiteSpace(entity.TXT_USER))
            {
                submitUserName = await _commonService.CheckUserIdExist(entity.TXT_USER, entity.BRANCH_CODE);
            }

            // 取得支援分區別
            var supportBranchCodeEntity = await _repository.GetSupportBranchCodeByKey(userId);
            var supportBranchCode = supportBranchCodeEntity.Select(s => new SupportBranchCode
            {
                BranchCode = s.SUP_BRANCH_CODE,
                SDate = _dateExtentions.ConvertToROCDateString(s.SDATE),
                EDate = _dateExtentions.ConvertToROCDateString(s.EDATE),
                UserDesc = s.USER_DESC
            }).ToList();

            // 先查異動人員名稱                      
            string createUserIdStr= string.Empty;
            string txtUserIdStr = string.Empty;
            string applyUserIdStr = string.Empty;

            if (!string.IsNullOrEmpty(entity.CREATE_USER))
            {
               var createUserInfo = await _commonService.GetUserInfo(entity.CREATE_USER, null);
                if (!string.IsNullOrEmpty(createUserInfo?.UserName))
                    createUserIdStr = $"{entity.CREATE_USER}-{createUserInfo?.UserName ?? ""}";
                else
                    createUserIdStr = entity.CREATE_USER;
            }
            if (!string.IsNullOrEmpty(entity.TXT_USER))
            {
               var txtUserInfo = await _commonService.GetUserInfo(entity.TXT_USER, null);
                if (!string.IsNullOrEmpty(txtUserInfo?.UserName))
                    txtUserIdStr = $"{entity.TXT_USER}-{txtUserInfo?.UserName ?? ""}";
                else
                    txtUserIdStr = entity.TXT_USER;
            }

            if (!string.IsNullOrEmpty(entity.APPLY_USER))
            {
                var applyUserInfo = await _commonService.GetUserInfo(entity.APPLY_USER, null);
                if (!string.IsNullOrEmpty(applyUserInfo?.UserName))
                    applyUserIdStr = $"{entity.APPLY_USER}-{applyUserInfo?.UserName ?? ""}";
                else
                    applyUserIdStr = entity.APPLY_USER;
            }

            // 3. 如果身分證號不為空且長度為10，則進行解密
            if (!string.IsNullOrEmpty(entity.PRSN_ID) && entity.PRSN_ID.Length > 10)
            {
                var dIdDecryptedArray = await _kmsRepository.GetDecrypted(entity.PRSN_ID);
                if (dIdDecryptedArray != null && dIdDecryptedArray.Length > 0 && !string.IsNullOrEmpty(dIdDecryptedArray[0]))
                {
                    entity.PRSN_ID = dIdDecryptedArray[0];
                }
                else
                {
                    _nLogger.Error("UpdateUser - 身分證號解密失敗: UserId={UserId}, PrsnId={PrsnId}", entity.USER_ID, entity.PRSN_ID);
                    //return ApiResponseVM<bool>.ValidationFail("身分證號解密失敗，請檢查輸入資料");
                }
            }


            var result = UserInfoMapper.DetailMapForm(entity, createUserIdStr, txtUserIdStr, applyUserIdStr, supportBranchCode, _dateExtentions);

            return result;
        }

        #endregion

        #region 密碼相關操作

        /// <summary>
        /// 重設使用者密碼
        /// </summary>
        public async Task<ApiResponseVM<bool>> ResetPassword(PasswordResetQuery query, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-IAMNC1050-ResetPassword");
            try
            {
                var salt = HashHelper.GenerateSalt();
                string defaultPassword = (query.UserKind == "0" || query.UserKind == "1") ? string.Empty : query.UserId;
                var passwordHash = HashHelper.ComputeSha256Hash(defaultPassword, salt);

                // 呼叫 KMS 加密
                //var encryptedArr = await _kmsRepository.GetEncrypted(passwordHash);

                var passwordResetEntity = new ResetPasswordEntity
                {
                    BRANCH_CODE = query.BranchCode,
                    USER_ID = query.UserId,
                    PASSWORD = passwordHash,
                    SALT = salt,
                    ID_ENABLE = query.IsIdEnabled ? "Y" : "N",
                    CHG_PSWD="Y",
                    //NEED_CHANPSWD = "Y",  // 固定設為 Y
                    TXT_USER = loginContext.UserId
                };

                // ==================== 執行密碼重設 ====================
                var result = await _repository.ResetPassword(passwordResetEntity);
                // ==================== 密碼重設結果 ====================
                if (!result)
                {
                    return ApiResponseVM<bool>.Fail(User.RESET_PASSWORD_FAILED);
                }

                // ==================== 若成功，寫入User_log表格 ====================
                //Todo: update 寫log
                //操作類型為更新"U"
                /* 要先抓基本資料
                var successLog = await _repository.InsertUserLog(updateEntity, "R");
                if (!successLog)
                {
                    _nLogger.Info("InsertUser - 寫入User_log表格失敗");
                    return ApiResponseVM<bool>.Fail(User.INSERT_FAILED);
                }
                */

                _nLogger.Info("密碼重設成功: UserId={UserId}", query.UserId);

                //刪除使用者前，先查詢使用者資訊，並寫入User_log表格
                var entity = await _repository.GetUserDetail(query.BranchCode,query.UserId);
                await _repository.InsertUserLog(entity, "U");

                return ApiResponseVM<bool>.Ok("Success", result);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "ResetPassword 發生例外: {0}", ex.ToString());
                throw;
            }
        }
        #endregion

        #region 驗證功能
        /// <summary>
        /// 檢查密碼是否符合原則（只在更正時檢查，新增和重設密碼不檢查）
        /// </summary>
        private async Task<ApiResponseVM<bool>?> CheckPasswordPolicy(SubmitUserQuery query)
        {
            using var activity = _activitySource.StartActivity("Service-IAMNC1050-CheckPasswordPolicy");
            try
            {
                var policy = await _repository.GetPasswordPolicy("MED3");
                if (policy == null)
                {
                    _nLogger.Warn("找不到密碼原則設定, PolicyId = {PolicyId}", "MED3");
                    return null;
                }

                var result = int.TryParse(policy.PASS_MIN_LEN, out var passWordMinLength) ? passWordMinLength : 0;

                if (passWordMinLength > 0 && query.Password.Length < passWordMinLength)
                {
                    return ApiResponseVM<bool>.ValidationFail("");
                }

                if (policy.PASS_NO_SAME_ID_NAME == "Y")
                {
                    if (string.Equals(query.Password, query.UserId, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(query.Password, query.UserName, StringComparison.OrdinalIgnoreCase))
                    {
                        return ApiResponseVM<bool>.ValidationFail("密碼不可同使用者代碼或名稱");
                    }
                }

                if (policy.PASS_NO_SPEC_CHAR == "Y")
                {
                    var regex = new Regex(@"^[a-zA-Z0-9]*$");
                    if (!regex.IsMatch(query.Password))
                    {
                        return ApiResponseVM<bool>.ValidationFail("密碼不可含特殊字元或空白,只能使用[0-9,a-z,A-Z]組合");
                    }
                }

                if (policy.PASS_MIX_CHAR_NUM == "Y")
                {
                    var regex = new Regex(@"^.*(?=.*\d)(?=.*[a-zA-Z]).*$");
                    if (!regex.IsMatch(query.Password))
                    {
                        return ApiResponseVM<bool>.ValidationFail("密碼必須包含文數字組合[a-zA-Z]+[0-9]組合");
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "CheckPasswordPolicy 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 驗證主管ID是否存在
        /// </summary>
        public async Task<ApiResponseVM<string>> ValidateMgrId(string branchCode, string mgrId)
        {
            using var activity = _activitySource.StartActivity("Service-ValidateMgrId");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-ValidateMgrId",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("ValidateMgrId");

                        // 查詢使用者本身
                        var userName = await _commonService.CheckUserIdExist(mgrId, branchCode);
                        if (string.IsNullOrEmpty(userName))
                        {
                            return ApiResponseVM<string>.NotFound(User.MGR_ID_NOT_FOUND);
                        }

                        return ApiResponseVM<string>.Ok("Success", userName);
                    },
                    "驗證主管ID是否存在完成",
                    "驗證主管ID是否存在失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "ValidateMgrId 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        #endregion

        #region 批次匯入

        /// <summary>
        /// 批次匯入使用者
        /// </summary>
        public async Task<ApiResponseVM<bool>> ImportUsers(IFormFile csvFile, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-IAMNC1050-ImportUsers");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-ImportUsers",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        var users = new List<UserImportDto>();
                        var userIdSet = new HashSet<string>();
                        var errMsg = string.Empty;

                        // 1. 取得必要參考資料
                        var validUserKindsTask = _commonService.GetUserKindList();
                        var validOuIdsTask = _commonService.GetOrganizationList(loginContext.BranchCode);
                        var existUserIdsTask = _commonService.GetOrganizationList(loginContext.BranchCode);

                        await Task.WhenAll(validUserKindsTask, validOuIdsTask, existUserIdsTask);

                        var validUserKinds = await validUserKindsTask;
                        var validOuIds = await validOuIdsTask;
                        var existUserIds = await existUserIdsTask;

                        var big5Encoding = System.Text.Encoding.GetEncoding("big5");
                    // ========== 驗證並解析 CSV ==========
                    using (var reader = new StreamReader(csvFile.OpenReadStream(), big5Encoding))// Encoding.UTF8,true ))
                        {
                            string headerLine = await reader.ReadLineAsync();
                            var headers = headerLine.Split(',');
                            if (headers.Length < 6)
                            {
                                var errMessage = "CSV檔格式錯誤,格式應為分區別,使用者代號,使用者名稱,使用者身分別,隸屬組織,主管代號,使用者說明";
                                return ApiResponseVM<bool>.ValidationFail(errMessage);
                            }

                            int rowNum = 1;
                            while (!reader.EndOfStream)
                            {
                                rowNum++;
                                var line = await reader.ReadLineAsync();
                                var cells = line.Split(',');
                                /*
                                var (isValid, error) = ValidateCsvRow(cells, rowNum, loginContext.BranchCode, validUserKinds, validOuIds, existUserIds, userIdSet, loginContext.UserId);
                                if (!isValid)
                                {
                                    errMsg = error;
                                    continue;
                                }
                                */
                                // 3. 組成 DTO

                                string defaultPassword = cells[1].Trim(); // 預設密碼為帳號 
                                var salt = HashHelper.GenerateSalt(); // 初次密碼設定同帳號
                                var passwordHash = HashHelper.ComputeSha256Hash(defaultPassword, salt);

                                var user = new UserImportDto
                                {
                                    BranchCode = cells[0].Trim(),
                                    UserId = cells[1].Trim(),
                                    UserName = cells[2].Trim(),
                                    UserKind = cells[3].Trim(),
                                    OuId = cells[4].Trim(),
                                    MgrId = cells[5].Trim(),
                                    Pswd = passwordHash, // 預設密碼為帳號                                      
                                    PswdSalt = salt , 
                                    CreateUser = loginContext.UserId,
                                    TxtUser = loginContext.UserId,
                                    ApplyUser = loginContext.UserId
                                };
                                                                    
                                
                                users.Add(user);
                                userIdSet.Add(user.UserId);
                            }
                        }

                        if (users.Count == 0)
                        {
                            var errorMsg = "無有效資料";
                            return ApiResponseVM<bool>.ValidationFail(errorMsg);
                        }

                        // 寫入資料庫
                        _nLogger.Info("開始執行批次匯入，準備寫入資料庫");
                        var result = await _repository.BulkInsertUsers(users);
                        if (result)
                        {
                            return ApiResponseVM<bool>.Ok("匯入成功", result);

                        }
                        
                        return ApiResponseVM<bool>.Fail("匯入失敗"); //2026.4.28 修改為失敗訊息加上結果，方便前端顯示失敗原因

                    },
                    "匯入角色功能完成",
                    "匯入角色功能失敗"
                    );

            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                throw;
            }
        }

        /// <summary>
        /// 批次匯入使用者應用系統
        /// </summary>
        public async Task<ApiResponseVM<bool>> ImportUserApps(IFormFile csvFile, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-IAMNC1050-ImportUserApps");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-ImportUserApps",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        var users = new List<UserAppImportDto>();
                        var userIdSet = new HashSet<string>();
                        var errMsg = string.Empty;

                        // 1. 取得必要參考資料
                        var validUserKindsTask = _commonService.GetUserKindList();
                        var validOuIdsTask = _commonService.GetOrganizationList(loginContext.BranchCode);
                        var existUserIdsTask = _commonService.GetOrganizationList(loginContext.BranchCode);

                        await Task.WhenAll(validUserKindsTask, validOuIdsTask, existUserIdsTask);

                        var validUserKinds = await validUserKindsTask;
                        var validOuIds = await validOuIdsTask;
                        var existUserIds = await existUserIdsTask;

                        var big5Encoding = System.Text.Encoding.GetEncoding("big5"); //才能正確顯示中文

                    // ========== 驗證並解析 CSV ==========
                    using (var reader = new StreamReader(csvFile.OpenReadStream(), big5Encoding)) 
                        {
                            string headerLine = await reader.ReadLineAsync();
                            var headers = headerLine.Split(',');
                            if (headers.Length !=6)
                            {
                                var errMessage = "CSV檔格式錯誤,格式應為分區別,使用者代號,應用系統";
                                return ApiResponseVM<bool>.ValidationFail(errMessage);
                            }

                            var seenKeys = new Dictionary<string, int>();
                            int rowNum = 1;
                            while (!reader.EndOfStream)
                            {
                                rowNum++;
                                var line = await reader.ReadLineAsync();
                                var cells = line.Split(',');
                               
                                // 3. 組成 DTO
                                var user = new UserAppImportDto
                                {
                                    UserId = cells[1].Trim(),
                                    ApId = cells[2].Trim(),                                                                      
                                    CreateUser = loginContext.UserId,
                                    TxtUser = loginContext.UserId
                                };

                                // 【驗證】檢查前三個欄位組合是否重複
                                string uniqueKey = $"{user.ApId}_{user.UserId}";
                                if (seenKeys.TryGetValue(uniqueKey, out int originalLine))
                                {
                                    _nLogger.Warn("ImportUserApps - 第 {RowNum} 行：資料重複！前三欄組合 ({ApId}, {UserId}) 與第 {OriginalLine} 行重複。", rowNum, user.ApId, user.UserId, originalLine);
                                    continue; // 記錄錯誤後，繼續檢查下一行
                                }

                                seenKeys.Add(uniqueKey, rowNum);
                                users.Add(user);
                                userIdSet.Add(user.UserId);
                            }
                        }

                        if (users.Count == 0)
                        {
                            var errorMsg = "無有效資料";
                            return ApiResponseVM<bool>.ValidationFail(errorMsg);
                        }

                        // 寫入資料庫
                        _nLogger.Info("開始執行批次匯入，準備寫入資料庫");
                        var result = await _repository.BulkInsertUserApps(users);
                        if (result)
                        {
                            return ApiResponseVM<bool>.Ok("匯入成功", result);

                        }

                        return ApiResponseVM<bool>.Fail("匯入失敗"); //2026.4.28 修改為失敗訊息加上結果，方便前端顯示失敗原因

                    },
                    "匯入使用者應用系統完成",
                    "匯入使用者應用系統失敗"
                    );

            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                throw;
            }
        }


        #endregion

        #region 印表機 
        //Todo: 不需要這支API可刪除，common有類似功能的
        /// <summary>
        /// 取得印表機API
        /// </summary>
        /// <returns></returns>
        public async Task<ApiResponseVM<List<PrinterDto>>> GetPrinterGroups(string branch_code)
        {
            using var activity = _activitySource.StartActivity("Service-GetIrsCodes");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetIrsCodes",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetIrsCodes");
                        var result = await _repository.GetPrinterGroups(branch_code);
                        if (result == null || !result.Any())
                        {
                            return ApiResponseVM<List<PrinterDto>>.NotFound("查無IRS代碼資料");
                        }
                        return ApiResponseVM<List<PrinterDto>>.Ok("Success", result);
                    },
                    "查詢IRS代碼完成",
                    "查詢IRS代碼失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetIrsCodes 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        #endregion

        /// <summary>
        /// 驗證使用者資料（新增/更新共用）
        /// </summary>
        /// <param name="query">使用者查詢物件</param>
        /// <param name="loginContext">登入上下文</param>
        /// <param name="isInsert">是否為新增模式</param>
        private async Task<ApiResponseVM<bool>?> ValidateUser(SubmitUserQuery query, LoginContext loginContext, bool isInsert)
        {
            // ==================== 1. 必要欄位檢查 ====================
            var requiredFieldResult = ValidateRequiredFields(query);
            if (requiredFieldResult != null)
                return requiredFieldResult;

            // ==================== 4. 白名單日期檢查 ====================
            // 註：白名單檢查移至 UserAppList 中個別系統的驗證，此處略過

            // ==================== 5. 使用者代號長度檢查（僅新增時 & 非系統管理員）====================
            if (isInsert && query.UserKind != "0" && query.UserKind != "1")
            {
                var userIdLengthResult = await ValidateUserIdLength(query, loginContext);
                if (userIdLengthResult != null)
                    return userIdLengthResult;
            }

            // ==================== 6. 密碼原則檢查（僅更新時 & 非系統管理員 & 有輸入密碼）====================
            //if (!isInsert && query.UserKind != "0" && query.UserKind != "1" && !string.IsNullOrWhiteSpace(query.Password))
            //{
            //    var passwordResult = await _passwordPolicyService.CheckPasswordPolicyAsync(
            //        query.BranchCode,
            //        query.UserId,
            //        query.Password,
            //        loginContext.UserName,
            //        loginContext);

            //    if (!passwordResult.IsValid)
            //    {
            //        return ApiResponseVM<bool>.ValidationFail(passwordResult.ErrorMessage);
            //    }
            //}

            //// ==================== 7. 主管代號存在性檢查 ====================
            if (!string.IsNullOrWhiteSpace(query.MgrId))
            {
                var mgrExists = await _commonService.CheckUserIdExist(query.MgrId, query.BranchCode);

                if (string.IsNullOrEmpty(mgrExists))
                {
                    return ApiResponseVM<bool>.ValidationFail(User.MGR_ID_NOT_FOUND);
                }
            }

            // ==================== 8. 組織單位權限檢查 ====================
            //var hasOrgPermission = await _repository.CheckOrganizationPermission(
            //    loginContext.BranchCode,
            //    loginContext.UserId,
            //    query.OuId);

            //if (!hasOrgPermission)
            //{
            //    string message = string.Format(Permission.NO_ORG_PERMISSION, query.OuId);
            //    return ApiResponseVM<bool>.ValidationFail(message);
            //}

            // ==================== 使用者代號存在性檢查（新增 vs 更新）====================
            var userExists = await _commonService.CheckUserIdExist(query.UserId, query.BranchCode);

            if (isInsert)
            {
                // 新增：不可重複
                if (!string.IsNullOrEmpty(userExists))
                {
                    return ApiResponseVM<bool>.ValidationFail(User.DUPLICATE, DUPLICATE_ERROR);
                }
            }
            else
            {
                // 更新：必須存在
                if (string.IsNullOrEmpty(userExists))
                {
                    return ApiResponseVM<bool>.ValidationFail(User.NOT_FOUND);
                }
            }

            // 驗證通過
            return null;
        }

        // ==================== 輔助方法：必要欄位檢查 ====================
        private static ApiResponseVM<bool>? ValidateRequiredFields(SubmitUserQuery query)
        {
            if (string.IsNullOrWhiteSpace(query.UserId))
                return ApiResponseVM<bool>.ValidationFail(Validation.REQUIRED_USER_ID);

            if (string.IsNullOrWhiteSpace(query.UserName))
                return ApiResponseVM<bool>.ValidationFail(Validation.REQUIRED_USER_NAME);

            if (string.IsNullOrWhiteSpace(query.OuId))
                return ApiResponseVM<bool>.ValidationFail(Validation.REQUIRED_ORGANIZATION_ID);

            if (string.IsNullOrWhiteSpace(query.UserKind))
                return ApiResponseVM<bool>.ValidationFail(Validation.REQUIRED_USER_KIND);

            // 註：生效日期的檢查由 UserAppList 中個別系統進行驗證

            return null;
        }

        // ==================== 輔助方法：使用者代號長度檢查 ====================
        private async Task<ApiResponseVM<bool>?> ValidateUserIdLength(SubmitUserQuery query, LoginContext loginContext)
        {
            var userIdMinLen = await _repository.GetUserIdMinLength("MED3");

            if (userIdMinLen > 0 && query.UserId.Length < userIdMinLen)
            {
                string errMsg = string.Format(Validation.INVALID_USER_ID_LENGTH, userIdMinLen);
                return ApiResponseVM<bool>.ValidationFail(errMsg);
            }

            return null;
        }

        /// <summary>
        /// 匯入檔案驗證
        /// </summary>
        /// <param name="cells"></param>
        /// <param name="rowNum"></param>
        /// <param name="branchCode"></param>
        /// <param name="listKund"></param>
        /// <param name="lstOuID"></param>
        /// <param name="lstUserID"></param>
        /// <param name="userIdSet"></param>
        /// <param name="loginUserId"></param>
        /// <returns></returns>
        private (bool isValid, string error) ValidateCsvRow(string[] cells, int rowNum, string branchCode, List<OptionDto> listKund, List<OptionDto> lstOuID, List<OptionDto> lstUserID, HashSet<string> userIdSet, string loginUserId)
        {
            if (cells.Length < 6)
            {
                return (false, $"第{rowNum}筆欄位數不足");
            }

            string csvBranchCode = cells[0].Trim();
            string userId = cells[1].Trim();
            string userName = cells[2].Trim();
            string userKind = cells[3].Trim();
            string ouId = cells[4].Trim();
            string mgrId = cells[5].Trim();
            // cells[6] = userDesc

            if (string.IsNullOrEmpty(csvBranchCode))
                return (false, $"第{rowNum}筆分區別為必要條件");
            if (csvBranchCode != branchCode)
                return (false, $"第{rowNum}筆欄位分區別代號錯誤");
            if (string.IsNullOrEmpty(userId))
                return (false, $"第{rowNum}筆使用者代號為必要條件");
            if (string.IsNullOrEmpty(userName))
                return (false, $"第{rowNum}筆名稱為必要條件");
            if (string.IsNullOrEmpty(userKind))
                return (false, $"第{rowNum}筆使用者身分別為必要條件");
            if (!listKund.Any(x => x.Value == userKind))
                return (false, $"第{rowNum}筆使用者身分別錯誤");
            if (string.IsNullOrEmpty(ouId))
                return (false, $"第{rowNum}筆隸屬組織為必要條件");
            if (!lstOuID.Any(x => x.Value == ouId))
                return (false, $"第{rowNum}筆隸屬組織錯誤");
            if (userKind == "0" && string.IsNullOrEmpty(mgrId))
                return (false, $"第{rowNum}筆主管代號不可為空值");
            if (lstUserID != null && lstUserID.Any(x => x.Value == userId))
                return (false, $"第{rowNum}筆使用者代號資料重覆寫入");
            if (userIdSet.Contains(userId))
                return (false, $"第{rowNum}筆使用者代號重覆");

            // 權限檢查（如需呼叫外部服務，請於主流程判斷）
            // if (!HasOuPermission(branchCode, loginUserId, ouId)) return (false, ...);

            return (true, null);
        }
        /// <summary>
        /// 匯入應用系統檔案驗證
        /// </summary>
        /// <param name="cells"></param>
        /// <param name="rowNum"></param>
        /// <param name="branchCode"></param>
        /// <param name="listKund"></param>
        /// <param name="lstOuID"></param>
        /// <param name="lstUserID"></param>
        /// <param name="userIdSet"></param>
        /// <param name="loginUserId"></param>
        /// <returns></returns>
        private (bool isValid, string error) ValidateAppCsvRow(string[] cells, int rowNum, string branchCode, List<OptionDto> listKund, List<OptionDto> lstOuID, List<OptionDto> lstUserID, HashSet<string> userIdSet, string loginUserId)
        {
            if (cells.Length !=3)
            {
                return (false, $"第{rowNum}筆欄位數不對");
            }

            string csvBranchCode = cells[0].Trim();
            string userId = cells[1].Trim();
            string apId = cells[2].Trim();
             

            if (string.IsNullOrEmpty(csvBranchCode))
                return (false, $"第{rowNum}筆分區別為必要條件");
            if (csvBranchCode != branchCode)
                return (false, $"第{rowNum}筆欄位分區別代號錯誤");
            if (string.IsNullOrEmpty(userId))
                return (false, $"第{rowNum}筆使用者代號為必要條件");



           

            // 權限檢查（如需呼叫外部服務，請於主流程判斷）
            // if (!HasOuPermission(branchCode, loginUserId, ouId)) return (false, ...);

            return (true, null);
        }

        /// <summary>
        /// 初始化頁面資料
        /// </summary>
        public async Task<ApiResponseVM<List<OptionDto>>> GetOrganization(string branchCode, string? ouId, string? ouName)
        {
            using var activity = _activitySource.StartActivity("Service-GetOrganization");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetOrganization",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        try
                        {
                            // 取得組織單位清單
                            _nLogger.Info("GetOrganization - 準備取得組織單位清單，BranchCode={branchCode}", branchCode);
                            var organizationListTask = _commonService.GetOrganizationList(branchCode);

                            await Task.WhenAll(organizationListTask);

                            var organizationList = await organizationListTask;

                            _nLogger.Info("GetOrganization - 成功建立回應物件");
                            return ApiResponseVM<List<OptionDto>>.Ok("Success", organizationList);
                        }
                        catch (Exception innerEx)
                        {
                            _nLogger.Error(innerEx, "GetOrganization - 內部執行發生錯誤: {Message}", innerEx.Message);
                            throw;
                        }
                    },
                    "IAMNC1050 GetOrganization 所需資料完成",
                    "IAMNC1050 GetOrganization 所需資料失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetOrganization 發生例外: {0}", ex.ToString());
                throw;
            }
        }
    }
}
