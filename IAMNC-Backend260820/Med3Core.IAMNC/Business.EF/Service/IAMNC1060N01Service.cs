using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1060;
using Med3Core.IAMNC.Business.Queries.IAMNC1060;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Log.Common.Logging;
using NLog;
using System.Diagnostics;
using System.Text.Json;
using static Med3Core.IAMNC.Business.Models.Common.ErrorCodes; // 錯誤訊息用的


namespace Med3Core.IAMNC.Business.EF.Service
{
    public class IAMNC1060N01Service : IIAMNC1060Service
    {
        private readonly IIAMNC1060N01Repository _repository;
        private readonly IDateExtentions _dateExtentions;
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private static readonly ActivitySource _activitySource = new("IAMNC1060N01Service");

        public IAMNC1060N01Service(
            IIAMNC1060N01Repository repository
            , IDateExtentions dateExtentions)
        {
            _repository = repository;
            _dateExtentions = dateExtentions;
        }

        /// <summary>
        /// 取得IAMNC1060S01 初始化資料
        /// </summary>
        public async Task<ApiResponseVM<InitData1060Dto>> InitData(LoginContext loginContext)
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

                        // 業務類別下拉選單
                        var functionIdListTask = _repository.GetFuncationIdList();
                        // 組織單位清單
                        var ouIDListTask = _repository.GetOuIDList(loginContext.BranchCode);

                        await Task.WhenAll(functionIdListTask);

                        var functionIdList = await functionIdListTask;
                        var ouIdList = await ouIDListTask;

                        var result = new InitData1060Dto();

                        result.FunctionIdList = functionIdList;
                        result.OuIdList = ouIdList;
                        return ApiResponseVM<InitData1060Dto>.Ok("Success", result);
                    },
                    "IAMNC1060 Loading 所需資料完成",
                    "IAMNC1060 Loading 所需資料失敗"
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
        /// 讀取代理人列表
        /// </summary>
        public async Task<ApiResponseVM<object>> GetDelegate(LoginContext loginContext, IAMNC1060QueryDto QueryDto)
        {
            using var activity = _activitySource.StartActivity("Service-GetDelegate");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetDelegate",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetDelegate");

                        if (!string.IsNullOrEmpty(QueryDto.Date))
                        {
                            // 日期轉換：民國年 -> 西元年 yyyyMMdd 格式字串（無時間）
                            // 民國轉西元
                            QueryDto.Date = _dateExtentions.ConvertROCToGregorianString(QueryDto.Date);
                        }

                        var data = await _repository.GetDelegateEntityList(QueryDto, loginContext);

                        return ApiResponseVM<object>.Ok("Success", data);
                    },
                    "讀取代理人列表成功",
                    "讀取代理人列表失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetDelegate 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 讀取單筆代理人設定基本資訊
        /// </summary>
        public async Task<ApiResponseVM<object>> GetDelegateDetail(string RowId)
        {
            using var activity = _activitySource.StartActivity("Service-GetDelegate");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetDelegateDetail",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetDelegateDetail");

                        var data = await _repository.GetDelegateDetail(RowId);

                        return ApiResponseVM<object>.Ok("Success", data);
                    },
                    "讀取單筆代理人設定基本資訊成功",
                    "讀取單筆代理人設定基本資訊失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetDelegateDetail 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 新增代理人設定基本資訊
        /// </summary>
        public async Task<ApiResponseVM<Update1060ResultDto>> CreateDelegate(IAMNC1060AddDto AddDto, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-CreateDelegate");
            var resultList = new Update1060ResultDto();

            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-CreateDelegate",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("CreateDelegate");

                        #region 必填欄位檢查
                        var validFunIds = AddDto.FunId
                                        .Where(x => x != null && !string.IsNullOrWhiteSpace(x.FunId))
                                        .ToList();

                        if (validFunIds.Count == 0)
                        {
                            return ApiResponseVM<Update1060ResultDto>.ValidationFail(Validation.INVALID_FUN_ID, null);
                        }
                        if (string.IsNullOrWhiteSpace(AddDto.ReviewUserId))
                        {
                            return ApiResponseVM<Update1060ResultDto>.ValidationFail(Validation.REQUIRED_REVIEW_USER_ID, null);
                        }
                        if (string.IsNullOrWhiteSpace(AddDto.AgentUserId))
                        {
                            return ApiResponseVM<Update1060ResultDto>.ValidationFail(Validation.REQUIRED_AGENT_USER_ID, null);
                        }

                        // 日期轉換：民國年 -> 西元年 yyyyMMdd 格式字串（無時間）
                        // 民國轉西元
                        AddDto.ValidSDate = _dateExtentions.ConvertROCToGregorianString(AddDto.ValidSDate);
                        AddDto.ValidEDate = _dateExtentions.ConvertROCToGregorianString(AddDto.ValidEDate);

                        if (string.IsNullOrEmpty(AddDto.ValidSDate))
                        {
                            return ApiResponseVM<Update1060ResultDto>.ValidationFail(Validation.INVALID_SDATE_FORMAT, null);
                        }

                        if (string.IsNullOrEmpty(AddDto.ValidEDate))
                        {
                            return ApiResponseVM<Update1060ResultDto>.ValidationFail(Validation.INVALID_EDATE_FORMAT, null);
                        }
                        #endregion

                        // 逐筆檢查是否重疊
                        foreach (var fun in validFunIds)
                        {
                            var check = await _repository.CheckAgentDateOverLapping(
                                AddDto.ReviewUserId,
                                AddDto.AgentUserId,
                                fun!.FunId!,
                                AddDto.ValidSDate,
                                AddDto.ValidEDate);

                            if (check)
                            {
                                var funName = string.IsNullOrWhiteSpace(fun.FunName) ? fun.FunId : fun.FunName;
                                return ApiResponseVM<Update1060ResultDto>.ValidationFail($"{funName} 代理期間重複", null);
                            }
                        }

                        var result = await _repository.CreateDelegate(AddDto, loginContext);
                        if (result > 0)
                        {
                            // 更新成功後，取得更新後的資料
                            var dbDatas = await _repository.GetInDbDelegateData2(AddDto.ReviewUserId, AddDto.AgentUserId, AddDto.ValidSDate, AddDto.ValidEDate);
                            if (dbDatas.Count > 0)
                            {
                                var funList = dbDatas.Select(d => new FunIds
                                {
                                    Row_Id = d.Row_Id,
                                    FunId = d.FunctionId,
                                    FunName = d.FunctionName
                                })
                                .Cast<FunIds?>()
                                .ToList();

                                resultList.Row_Id = dbDatas.FirstOrDefault()?.Row_Id;
                                resultList.FunIds = funList;
                            }
                            
                            return ApiResponseVM<Update1060ResultDto>.Ok("Success", resultList);
                        }
                        else
                        {
                            return ApiResponseVM<Update1060ResultDto>.ValidationFail(ErrorCodes.Function.UPDATE_FAILED, null);
                        }
                    },
                    "新增代理人設定完成",
                    "新增代理人設定失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "CreateDelegate 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 更新代理人設定基本資訊
        /// </summary>
        public async Task<ApiResponseVM<Update1060ResultDto>> UpdateDelegate(IAMNC1060UpdateDto UpDto, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-UpdateDelegate");
            var resultList = new Update1060ResultDto();

            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-UpdateDelegate",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("UpdateDelegate");

                        var upDtoJson = JsonSerializer.Serialize(UpDto);
                        _nLogger.Info("UpdateDelegate 更新帶入參數 Request: {0}", upDtoJson);

                        var validFunIds = UpDto.FunId
                            .Where(x => x != null && !string.IsNullOrWhiteSpace(x.FunId))
                            .ToList();

                        if (validFunIds.Count == 0)
                        {
                            return ApiResponseVM<Update1060ResultDto>.ValidationFail(Validation.INVALID_FUN_ID, null);
                        }

                        if (string.IsNullOrWhiteSpace(UpDto.ReviewUserId))
                        {
                            return ApiResponseVM<Update1060ResultDto>.ValidationFail(Validation.REQUIRED_REVIEW_USER_ID, null);
                        }

                        if (string.IsNullOrWhiteSpace(UpDto.AgentUserId))
                        {
                            return ApiResponseVM<Update1060ResultDto>.ValidationFail(Validation.REQUIRED_AGENT_USER_ID, null);
                        }

                        UpDto.ValidSDate = _dateExtentions.ConvertROCToGregorianString(UpDto.ValidSDate);
                        UpDto.ValidEDate = _dateExtentions.ConvertROCToGregorianString(UpDto.ValidEDate);

                        if (string.IsNullOrEmpty(UpDto.ValidSDate))
                        {
                            return ApiResponseVM<Update1060ResultDto>.ValidationFail(Validation.INVALID_SDATE_FORMAT, null);
                        }

                        if (string.IsNullOrEmpty(UpDto.ValidEDate))
                        {
                            return ApiResponseVM<Update1060ResultDto>.ValidationFail(Validation.INVALID_SDATE_FORMAT, null);
                        }

                        //// 查詢目前在 table 中的代理類別
                        //var AgentList = await _repository.GetInDbDelegateData(UpDto.Row_Id);

                        //// 2000 系列是否沒有設定代理人
                        //var check = await _repository.CheckApplyFlowExist(AgentList[0].AgentUserId, AgentList[0].ValidSDate, AgentList[0].ValidEDate);
                        //if (!check) // true => 表示沒有資料
                        //{
                        //    return ApiResponseVM<Update1060ResultDto>.ValidationFail($"申請流程已設定代理人!", null);
                        //}

                        foreach (var fun in validFunIds)
                        {
                            if (string.IsNullOrWhiteSpace(fun?.Row_Id))
                            {
                                continue;
                            }

                            var check = await _repository.CheckAgentExist(fun.Row_Id);

                            if (check)
                            {
                                var funName = string.IsNullOrWhiteSpace(fun.FunName) ? fun.FunId : fun.FunName;
                                return ApiResponseVM<Update1060ResultDto>.ValidationFail($"{funName} 查無此資料", null);
                            }
                        }

                        var result = await _repository.UpdateDelegate(UpDto, loginContext);

                        if (result > 0)
                        {
                            // 更新成功後，取得更新後的資料
                            var dbDatas = await _repository.GetInDbDelegateData2(UpDto.ReviewUserId, UpDto.AgentUserId, UpDto.ValidSDate, UpDto.ValidEDate);

                            if (dbDatas.Count > 0)
                            {
                                var funList = dbDatas.Select(d => new FunIds
                                {
                                    Row_Id = d.Row_Id,
                                    FunId = d.FunctionId,
                                    FunName = d.FunctionName
                                })
                                .Cast<FunIds?>()
                                .ToList();

                                resultList.Row_Id = dbDatas.FirstOrDefault()?.Row_Id;
                                resultList.FunIds = funList;
                            }

                            return ApiResponseVM<Update1060ResultDto>.Ok("Success", resultList);
                        }

                        return ApiResponseVM<Update1060ResultDto>.ValidationFail(ErrorCodes.Function.UPDATE_FAILED, null);
                    },
                    "更新代理人設定完成",
                    "更新代理人設定失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "UpdateDelegate 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 刪除代理人設定基本資訊
        /// </summary>
        public async Task<ApiResponseVM<int>> DeleteDelegate(string RowId, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-DeleteDelegate");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-DeleteDelegate",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("DeleteDelegate");

                        var check = await _repository.CheckAgentExist(RowId);

                        if (check)
                        {
                            return ApiResponseVM<int>.ValidationFail($"查無資料");
                        }

                        // 查詢目前在 table 中的代理類別
                        var AgentList = await _repository.GetInDbDelegateData(RowId);

                        // 2000 系列是否沒有設定代理人
                        check = await _repository.CheckApplyFlowExist(AgentList[0].AgentUserId, AgentList[0].ValidSDate, AgentList[0].ValidEDate);
                        if (!check) // true => 表示沒有資料
                        {
                            return ApiResponseVM<int>.ValidationFail($"申請流程已設定代理人!");
                        }

                        int result = await _repository.DeleteDelegate(RowId, loginContext);
                        if (result > 0)
                        {
                            return ApiResponseVM<int>.Ok("Success", result);
                        }

                        return ApiResponseVM<int>.ValidationFail(ErrorCodes.Function.DELETE_FAILED, BUSINESS_ERROR);
                    },
                    "刪除代理人設定完成",
                    "刪除代理人設定失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "DeleteDelegate 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 取得同單位使用者
        /// </summary>
        public async Task<ApiResponseVM<PagedEntityResult<UserSameOuid1060Dto>>> GetUsers(IAMNC1060QueryUnitDto query)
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

                        var usersOfSameUnit = await _repository.GetUsersAsync(query);
                        if (usersOfSameUnit == null || usersOfSameUnit.TotalCount == 0)
                        {
                            return ApiResponseVM<PagedEntityResult<UserSameOuid1060Dto>>.Ok("查無相關資料", null);
                        }

                        return ApiResponseVM<PagedEntityResult<UserSameOuid1060Dto>>.Ok("Success", usersOfSameUnit);
                    },
                    "取得同單位使用者資料完成",
                    "取得同單位使用者資料失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetUsers 發生例外: {0}", ex.ToString());
                throw;
            }
        }
    }
}
