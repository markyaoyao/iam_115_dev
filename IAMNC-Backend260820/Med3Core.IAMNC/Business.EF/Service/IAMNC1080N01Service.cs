using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1080;
using Med3Core.IAMNC.Business.Queries.IAMNC1080;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Log.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using NLog;
using System.Diagnostics;
using static Med3Core.IAMNC.Business.Models.Common.ErrorCodes;

namespace Med3Core.IAMNC.Business.EF.Service
{
    public class IAMNC1080N01Service : IIAMNC1080Service
    {
        private readonly IIAMNC1080N01Repository _repository;
        private readonly IIAMNC1060N01Repository _repository1060;
        private readonly IDateExtentions _dateExtentions;
        private readonly IPxxtCodeRepository _pxxtCodeRepository;
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private static readonly ActivitySource _activitySource = new("IAMNC1080N01Service");

        public IAMNC1080N01Service(
              IIAMNC1080N01Repository repository
            , IIAMNC1060N01Repository repository1060
            , IDateExtentions dateExtentions
            , IPxxtCodeRepository pxxtCodeRepository)
        {
            _repository = repository;
            _repository1060 = repository1060;
            _dateExtentions = dateExtentions;
            _pxxtCodeRepository = pxxtCodeRepository;
        }

        /// <summary>
        /// 初始化資料
        /// </summary>
        public async Task<ApiResponseVM<InitData1080Dto>> InitData(LoginContext loginContext)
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

                        // 轉調/離職類別下拉選單
                        var Code009 = await _pxxtCodeRepository.GetPxxtCodesAsync("IAM", "009");
                        
                        var leaveKindListTask = Code009?.Select(x => new OptionDto
                                                    {
                                                        Value = x.CODE,
                                                        Label = x.CODE_CNAME
                                                    }).ToList() ?? new List<OptionDto>();

                        // 組織單位清單
                        var ouIDListTask = _repository1060.GetOuIDList(loginContext.BranchCode);

                        await Task.WhenAll(ouIDListTask);

                        var ouIdList = await ouIDListTask;

                        var result = new InitData1080Dto();
                        result.LeaveKindList = leaveKindListTask;
                        result.OuIdList = ouIdList;
                        return ApiResponseVM<InitData1080Dto>.Ok("Success", result);
                    },
                    "IAMNC1080 Loading 所需資料完成",
                    "IAMNC1080 Loading 所需資料失敗"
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
        /// 查詢列表
        /// </summary>
        public async Task<ApiResponseVM<object>> GetUserExterList(LoginContext loginContext, IAMNC1080QueryDto QueryDto)
        {
            using var activity = _activitySource.StartActivity("Service-GetUserExterList");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetUserExterList",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetUserExterList");

                        var data = await _repository.GetUserExterList(QueryDto, loginContext);

                        var result = new PagedListDto<QyeryResult1080Dto>
                        {
                            TotalCount = data.TotalCount,
                            PageIndex = QueryDto.PageIndex,
                            Items = data.Entity?.ToList() ?? new List<QyeryResult1080Dto>()
                        };

                        return ApiResponseVM<object>.Ok("Success", result);
                    },
                    "1080 查詢列表成功",
                    "1080 查詢列表失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetUserExterList 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 查詢明細
        /// </summary>
        public async Task<ApiResponseVM<object>> GetUserExterDetail(string UserId, string LeaveDate, string LeaveKind)
        {
            using var activity = _activitySource.StartActivity("Service-GetUserExterDetail");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetUserExterDetail",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetUserExterDetail");

                        #region 必填欄位檢查
                        if (string.IsNullOrWhiteSpace(UserId))
                        {
                            return ApiResponseVM<object>.ValidationFail(Common.REQUIRED_FIELD, null);
                        }

                        if (string.IsNullOrWhiteSpace(LeaveKind))
                        {
                            return ApiResponseVM<object>.ValidationFail(Common.REQUIRED_FIELD, null);
                        }

                        // 日期轉換：民國年 -> 西元年 yyyyMMdd 格式字串（無時間）
                        // 民國轉西元
                        LeaveDate = _dateExtentions.ConvertROCToGregorianString(LeaveDate);

                        if (string.IsNullOrEmpty(LeaveDate))
                        {
                            return ApiResponseVM<object>.ValidationFail(Common.INVALID_DATA, null);
                        }
                        #endregion

                        var data = await _repository.GetUserExterDetail(UserId, LeaveDate, LeaveKind);

                        return ApiResponseVM<object>.Ok("Success", data);
                    },
                    "1080 查詢明細成功",
                    "1080 查詢明細失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetUserExterDetail 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 新增
        /// </summary>
        public async Task<ApiResponseVM<object>> CreateUserExter(IAMNC1080AddDto AddDto, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-CreateUserExter");

            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-CreateUserExter",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("CreateUserExter");

                        #region 必填欄位檢查
                        if (string.IsNullOrWhiteSpace(AddDto.UserId))
                        {
                            return ApiResponseVM<object>.ValidationFail(Common.REQUIRED_FIELD, null);
                        }
                        if (string.IsNullOrWhiteSpace(AddDto.LeaveKind))
                        {
                            return ApiResponseVM<object>.ValidationFail(Common.REQUIRED_FIELD, null);
                        }
                        if (string.IsNullOrWhiteSpace(AddDto.OuId))
                        {
                            return ApiResponseVM<object>.ValidationFail(Common.REQUIRED_FIELD, null);
                        }

                        // 日期轉換：民國年 -> 西元年 yyyyMMdd 格式字串（無時間）
                        // 民國轉西元
                        AddDto.LeaveDate = _dateExtentions.ConvertROCToGregorianString(AddDto.LeaveDate);

                        if (string.IsNullOrEmpty(AddDto.LeaveDate))
                        {
                            return ApiResponseVM<object>.ValidationFail(Common.INVALID_DATA, null);
                        }
                        #endregion

                        // 檢查資料是否已存在
                        var isCanAdd = await _repository.CheckUserExterCanEdit(AddDto.UserId, AddDto.LeaveDate, AddDto.LeaveKind, "I");
                        if (!isCanAdd)
                        {
                            return ApiResponseVM<object>.ValidationFail(ErrorCodes.DUPLICATE_ERROR);
                        }

                        var result = await _repository.CreateUserExter(AddDto, loginContext);
                        if (result > 0)
                        {
                            var data = await _repository.GetUserExterDetail(AddDto.UserId, AddDto.LeaveDate, AddDto.LeaveKind);

                            return ApiResponseVM<object>.Ok("Success", data ?? new QyeryResult1080Dto());
                        }
                        else
                        {
                            return ApiResponseVM<object>.ValidationFail(ErrorCodes.Function.INSERT_FAILED, null);
                        }
                    },
                    "1070 新增完成",
                    "1070 新增失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "CreateUserExter 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 更新
        /// </summary>
        public async Task<ApiResponseVM<object>> UpdateUserExter(IAMNC1080AddDto AddDto, string RowId, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-UpdateUserExter");

            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-UpdateUserExter",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("UpdateUserExter");

                        #region 必填欄位檢查
                        if (string.IsNullOrWhiteSpace(AddDto.UserId))
                        {
                            return ApiResponseVM<object>.ValidationFail(Common.REQUIRED_FIELD, null);
                        }
                        if (string.IsNullOrWhiteSpace(AddDto.LeaveKind))
                        {
                            return ApiResponseVM<object>.ValidationFail(Common.REQUIRED_FIELD, null);
                        }
                        if (string.IsNullOrWhiteSpace(AddDto.OuId))
                        {
                            return ApiResponseVM<object>.ValidationFail(Common.REQUIRED_FIELD, null);
                        }

                        // 日期轉換：民國年 -> 西元年 yyyyMMdd 格式字串（無時間）
                        // 民國轉西元
                        AddDto.LeaveDate = _dateExtentions.ConvertROCToGregorianString(AddDto.LeaveDate);

                        if (string.IsNullOrEmpty(AddDto.LeaveDate))
                        {
                            return ApiResponseVM<object>.ValidationFail(Common.INVALID_DATA, null);
                        }
                        #endregion

                        // 檢查資料是否可調整
                        var isCanUpdate = await _repository.GetUserExterDetailByRowId(RowId);
                        if (isCanUpdate.ProcMark == "Y") // Y 代表 9002 這支批次已經處理過
                        {
                            return ApiResponseVM<object>.ValidationFail("此筆資料不可更改");
                        }

                        var result = await _repository.UpdateUserExter(AddDto, RowId, loginContext);
                        if (result > 0)
                        {
                            var data = await _repository.GetUserExterDetail(AddDto.UserId, AddDto.LeaveDate, AddDto.LeaveKind);

                            return ApiResponseVM<object>.Ok("Success", data ?? new QyeryResult1080Dto());
                        }
                        else
                        {
                            return ApiResponseVM<object>.ValidationFail(ErrorCodes.Function.UPDATE_FAILED, null);
                        }
                    },
                    "1080 更新完成",
                    "1080 更新失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "UpdateUserExter 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 刪除
        /// </summary>
        public async Task<ApiResponseVM<object>> DeleteUserExter(string RowId, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-DeleteUserExter");

            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-DeleteUserExter",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("DeleteUserExter");

                        // 檢查資料是否可刪除
                        var isCanUpdate = await _repository.GetUserExterDetailByRowId(RowId);
                        if (isCanUpdate.ProcMark == "Y") // Y 代表 9002 這支批次已經處理過
                        {
                            return ApiResponseVM<object>.ValidationFail("此筆資料不可刪除");
                        }

                        var result = await _repository.DeleteUserExter(RowId, loginContext);
                        if (result > 0)
                        {
                            return ApiResponseVM<object>.Ok("Success");
                        }
                        else
                        {
                            return ApiResponseVM<object>.ValidationFail(ErrorCodes.Function.DELETE_FAILED, null);
                        }
                    },
                    "1080 刪除完成",
                    "1080 刪除失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "DeleteUserExter 發生例外: {0}", ex.ToString());
                throw;
            }
        }
    }
}
