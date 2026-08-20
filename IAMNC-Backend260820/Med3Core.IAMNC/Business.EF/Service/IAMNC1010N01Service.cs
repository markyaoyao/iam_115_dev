using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Log.Common.Logging;
using NLog;
using System.Diagnostics;

namespace Med3Core.IAMNC.Business.EF.Service
{
    public class IAMNC1010N01Service : IIAMNC1010Service
    {
        private readonly IIAMNC1010N01Repository _repository;
        private readonly IIAMCommonService _commonService;
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private static readonly ActivitySource _activitySource = new("IAMNC1010N01Service");
        private readonly IDateExtentions _dateExtentions;

        public IAMNC1010N01Service(IDateExtentions dateExtentions,IIAMNC1010N01Repository repository, IIAMCommonService commonService)
        {
            _repository = repository;
            _commonService = commonService;
            _dateExtentions = dateExtentions;
        }


        /// <summary>
        /// 取得系統資訊
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="systemName">系統名稱</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<object>> GetSystemInfo(string? systemId, string? systemName, int pageIndex, int pageSize)
        {
            using var activity = _activitySource.StartActivity("Service-GetSystemInfo");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetSystemInfo",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetSystemInfo");

                        var entityData = await _repository.GetSystemInfo(systemId, systemName, pageIndex, pageSize);
                        var entities = entityData.Entity?.ToList() ?? new List<AppEntity>();
                        var totalCount = entityData.TotalCount;

                        if (totalCount == 0 || entities.Count == 0)
                        {
                            return ApiResponseVM<object>.Ok(ErrorCodes.System.NO_DATA);
                        }
                        else if( totalCount ==1 && entities.Count == 1)
                        {
                            var data = new List<SystemDetailDto>();

                            foreach (var e in entities)
                            {
                                // 預設給空字串
                                string createUserIdStr = "";
                                string txtUserIdStr = "";

                                // 判斷：如果有值才去查資料並組合，若為 null 則維持空字串 ""
                                if (!string.IsNullOrEmpty(e.CREATE_USER))
                                {
                                    var createUserInfo = await _commonService.GetUserInfo(e.CREATE_USER, null);
                                    // Mapping 不到姓名時只顯示帳號，不加 "-"
                                    createUserIdStr = string.IsNullOrEmpty(createUserInfo?.UserName)
                                        ? e.CREATE_USER
                                        : $"{e.CREATE_USER}-{createUserInfo.UserName}";
                                }

                                if (!string.IsNullOrEmpty(e.TXT_USER))
                                {
                                    var modifyUserInfo = await _commonService.GetUserInfo(e.TXT_USER, null);
                                    txtUserIdStr = string.IsNullOrEmpty(modifyUserInfo?.UserName)
                                        ? e.TXT_USER
                                        : $"{e.TXT_USER}-{modifyUserInfo.UserName}";
                                }

                                data.Add(new SystemDetailDto
                                {
                                    SystemId = e.AP_ID,
                                    SystemName = e.AP_NAME,
                                    SystemLogo = e.AP_LOGO,
                                    SystemVersion = e.AP_VER,
                                    SystemDesc = e.AP_DESC,
                                    SystemPrgPath = e.AP_PATH,
                                    ActivateStartDate = _dateExtentions.ConvertToROCDateString(e.VALID_S_DATE),
                                    ActivateEndDate = _dateExtentions.ConvertToROCDateString(e.VALID_E_DATE),

                                    TxtDate = _dateExtentions.ConvertToROCDateString(e.TXT_DATE),
                                    CreateDate = _dateExtentions.ConvertToROCDateString(e.CREATE_DATE),

                                    // 帶入處理好的字串
                                    CreateUserId = createUserIdStr,
                                    TxtUserId = txtUserIdStr
                                });
                            }


                            var result = new PagedListDto<SystemDetailDto>
                            {
                                TotalCount = totalCount,
                                PageIndex = pageIndex,
                                Items = data
                            };

                            return ApiResponseVM<object>.Ok("Success", result);
                        }
                        else
                        {
                            var data = entities.Select(e => new SystemDto
                            {
                                SystemId = e.AP_ID,
                                SystemName = e.AP_NAME,
                                SystemPrgPath = e.AP_PATH,
                                ActivateStartDate = _dateExtentions.ConvertToROCDateString(e.VALID_S_DATE),
                                ActivateEndDate = _dateExtentions.ConvertToROCDateString(e.VALID_E_DATE),

                                TxtDate = _dateExtentions.ConvertToROCDateString(e.TXT_DATE),
                                CreateDate = _dateExtentions.ConvertToROCDateString(e.CREATE_DATE),
                                TxtUserId = e.TXT_USER,
                                CreateUserId = e.CREATE_USER

                            }).ToList();

                            var result = new PagedListDto<SystemDto>
                            {
                                TotalCount = totalCount,
                                PageIndex = pageIndex,
                                Items = data
                            };

                            return ApiResponseVM<object>.Ok("Success", result);
                        }
                    },
                    "取得系統資訊成功",
                    "取得系統資訊失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "取得系統資訊失敗 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 查詢系統資料明細
        /// </summary>
        /// <param name="systemId">系統代碼</param>
        /// <param name="systemName">系統名稱</param>
        /// <returns></returns>
        public async Task<ApiResponseVM<SystemDetailDto>> GetSystemDetail(string systemId, string systemName)
        {
            using var activity = _activitySource.StartActivity("Service-GetSystemDetail");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetSystemDetail",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetSystemDetail");

                        var entityData = await _repository.GetSystemInfo(systemId, systemName, 1 ,1);
                        var entity = entityData.Entity?.FirstOrDefault();

                        if (entity == null)
                        {
                            return ApiResponseVM<SystemDetailDto>.Ok(ErrorCodes.System.NO_DATA);
                        }

                       
                        string createUserIdStr = "";
                        string txtUserIdStr = "";

                        if (!string.IsNullOrEmpty(entity.CREATE_USER))
                        {
                            var createUserInfo = await _commonService.GetUserInfo(entity.CREATE_USER, null);
                            // Mapping 不到姓名時只顯示帳號，不加 "-"
                            createUserIdStr = string.IsNullOrEmpty(createUserInfo?.UserName)
                                ? entity.CREATE_USER
                                : $"{entity.CREATE_USER}-{createUserInfo.UserName}";
                        }

                        if (!string.IsNullOrEmpty(entity.TXT_USER))
                        {
                            var modifyUserInfo = await _commonService.GetUserInfo(entity.TXT_USER, null);
                            txtUserIdStr = string.IsNullOrEmpty(modifyUserInfo?.UserName)
                                ? entity.TXT_USER
                                : $"{entity.TXT_USER}-{modifyUserInfo.UserName}";
                        }

                        var result = new SystemDetailDto
                        {
                            SystemId = entity.AP_ID,
                            SystemName = entity.AP_NAME,
                            SystemLogo = entity.AP_LOGO,
                            SystemVersion = entity.AP_VER,
                            SystemDesc = entity.AP_DESC,
                            SystemPrgPath = entity.AP_PATH,
                            ActivateStartDate = _dateExtentions.ConvertToROCDateString(entity.VALID_S_DATE),
                            ActivateEndDate = _dateExtentions.ConvertToROCDateString(entity.VALID_E_DATE),

                            TxtDate = _dateExtentions.ConvertToROCDateString(entity.TXT_DATE),
                            CreateDate = _dateExtentions.ConvertToROCDateString(entity.CREATE_DATE),
                            CreateUserId = createUserIdStr,
                            TxtUserId = txtUserIdStr
                        };

                        return ApiResponseVM<SystemDetailDto>.Ok("Success", result);
                    },
                    "取得系統資訊明細成功",
                    "取得系統資訊明細失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "取得系統資訊明細 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        ///  新增系統
        /// </summary>
        /// <param name="query"></param>
        /// <param name="loginContext"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<bool>> CreateSystem(SystemQuery query, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-CreateSystem");
            try
            {
                // 日期轉換：民國年 -> 西元年 yyyyMMdd 格式字串（無時間）
                query.ActivateStartDate = _dateExtentions.ConvertROCToGregorianString(query.ActivateStartDate);
                query.ActivateEndDate = _dateExtentions.ConvertROCToGregorianString(query.ActivateEndDate);

                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-CreateSystem",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("CreateSystem");

                        // 檢查系統是否已存在
                        var isExists = await _repository.CheckSystemIdExists(query.SystemId);
                        if (isExists)
                        {
                            return ApiResponseVM<bool>.ValidationFail(ErrorCodes.System.DUPLICATE);
                        }

                        // 2026-08-12 SA 確認：1010 僅維護 IAMCO_APP，不再連動 FUNCTION/ROOT 權限。
                        // var isFuncitonExists = await _repository.CheckFunctionExists(query.SystemId);
                        const bool isFuncitonExists = false;

                        var result = await _repository.CreateSystemAndFunction(query, loginContext.UserId, isFuncitonExists);

                        if (result)
                        {
                            return ApiResponseVM<bool>.Ok("Success", result);
                        }

                        return ApiResponseVM<bool>.ValidationFail(ErrorCodes.System.INSERT_FAILED, ErrorCodes.BUSINESS_ERROR);

                    },
                    "新增系統資訊與功能權利成功",
                    "新增系統資訊與功能權利失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "新增系統資訊與功能權利 - SystemId: {SystemId} 發生例外", query.SystemId);
                throw;
            }
        }

        /// <summary>
        /// 更新系統與功能權利
        /// </summary>
        /// <param name="systemId"></param>
        /// <param name="query"></param>
        /// <param name="loginContext"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<bool>> UpdateSystem(string systemId, SystemQuery query, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-UpdateSystem");
            try
            {

                // 日期轉換：民國年 -> 西元年 yyyyMMdd 格式字串（無時間）
                query.ActivateStartDate = _dateExtentions.ConvertROCToGregorianString(query.ActivateStartDate);
                query.ActivateEndDate = _dateExtentions.ConvertROCToGregorianString(query.ActivateEndDate);

                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-UpdateSystem",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("UpdateSystem");

                        // 檢查路由參數與內容的系統代碼是否一致
                        if (!string.Equals(systemId, query.SystemId, StringComparison.OrdinalIgnoreCase))
                        {
                            return ApiResponseVM<bool>.ValidationFail(ErrorCodes.Validation.INVALID_SYSTEM_ID_MISMATCH);
                        }

                        // 檢查系統是否存在
                        var isExists = await _repository.CheckSystemIdExists(systemId);
                        if (!isExists)
                        {
                            return ApiResponseVM<bool>.ValidationFail(ErrorCodes.System.NOT_FOUND);
                        }

                        // 2026-08-12 SA 確認：1010 僅維護 IAMCO_APP，不再連動 FUNCTION/ROOT 權限。
                        // var isFuncitonExists = await _repository.CheckFunctionExists(query.SystemId);
                        const bool isFuncitonExists = false;

                        var result = await _repository.UpdateSystemAndFunction(query, loginContext.UserId, isFuncitonExists);

                        if (result)
                        {
                            return ApiResponseVM<bool>.Ok("Success", result);
                        }

                        return ApiResponseVM<bool>.ValidationFail(ErrorCodes.System.UPDATE_FAILED, ErrorCodes.BUSINESS_ERROR);

                    },
                    "更新系統與功能權利成功",
                    "更新系統與功能權利失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "更新系統與功能權利 - SystemId: {SystemId} 發生例外", systemId);
                throw;
            }
        }

        /// <summary>
        /// 刪除系統
        /// </summary>
        /// <param name="systemId"></param>
        /// <param name="loginContext"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<bool>> DeleteSystem(string systemId, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-DeleteSystem");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-DeleteSystem",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("DeleteSystem");

                        // 檢查系統是否存在
                        var isExists = await _repository.CheckSystemIdExists(systemId);
                        if (!isExists)
                        {
                            return ApiResponseVM<bool>.ValidationFail(ErrorCodes.System.NOT_FOUND);
                        }

                        // 2026-08-12 SA 確認：1010 僅維護 IAMCO_APP，不再連動 FUNCTION/ROOT 權限。
                        // var isFuncitonExists = await _repository.CheckFunctionExists(systemId);
                        const bool isFuncitonExists = false;
                        var result = await _repository.DeleteSystemAndFunction(systemId, loginContext.UserId, isFuncitonExists);

                        if (result)
                        {
                            return ApiResponseVM<bool>.Ok("Success", result);
                        }

                        return ApiResponseVM<bool>.ValidationFail(ErrorCodes.System.DELETE_FAILED, ErrorCodes.BUSINESS_ERROR);

                    },
                    "刪除系統與功能權利成功",
                    "刪除系統與功能權利失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "刪除系統與功能權利- SystemId: {SystemId} 發生例外", systemId);
                throw;
            }
        }
    }
}
