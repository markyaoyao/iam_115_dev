using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1070;
using Med3Core.IAMNC.Business.Queries.IAMNC1070;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Log.Common.Logging;
using NLog;
using System.Diagnostics;
using System.Text.Json;
using static Med3Core.IAMNC.Business.Models.Common.ErrorCodes;

namespace Med3Core.IAMNC.Business.EF.Service
{
    public class IAMNC1070N01Service : IIAMNC1070Service
    {
        private readonly IIAMNC1070N01Repository _repository;
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private static readonly ActivitySource _activitySource = new("IAMNC1070N01Service");

        public IAMNC1070N01Service(
            IIAMNC1070N01Repository repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// 查詢列表
        /// </summary>
        public async Task<ApiResponseVM<object>> GetAgentTypeList(LoginContext loginContext, IAMNC1070QueryDto QueryDto)
        {
            using var activity = _activitySource.StartActivity("Service-GetAgentTypeList");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetAgentTypeList",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetAgentTypeList");

                        var data = await _repository.GetAgentTypeList(QueryDto, loginContext);

                        var result = new PagedListDto<QyeryResult1070Dto>
                        {
                            TotalCount = data.TotalCount,
                            PageIndex = QueryDto.PageIndex,
                            Items = data.Entity?.ToList() ?? new List<QyeryResult1070Dto>()
                        };

                        return ApiResponseVM<object>.Ok("Success", result);
                    },
                    "1070 查詢列表成功",
                    "1070 查詢列表失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetAgentTypeList 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 讀取單筆
        /// </summary>
        public async Task<ApiResponseVM<object>> GetAgentTypeDetail(string TypeId)
        {
            using var activity = _activitySource.StartActivity("Service-GetAgentTypeDetail");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetAgentTypeDetail",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetAgentTypeDetail");

                        var data = await _repository.GetAgentTypeDetail(TypeId);

                        return ApiResponseVM<object>.Ok("Success", data);
                    },
                    "1070 讀取單筆成功",
                    "1070 讀取單筆失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetAgentTypeDetail 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 新增
        /// </summary>
        public async Task<ApiResponseVM<object>> CreateAgentType(IAMNC1070AddDto AddDto, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-CreateAgentType");

            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-CreateAgentType",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("CreateAgentType");

                        #region 必填欄位檢查
                        if (string.IsNullOrWhiteSpace(AddDto.TypeId))
                        {
                            return ApiResponseVM<object>.ValidationFail(Common.REQUIRED_FIELD, null);
                        }
                        if (string.IsNullOrWhiteSpace(AddDto.TypeName))
                        {
                            return ApiResponseVM<object>.ValidationFail(Common.REQUIRED_FIELD, null);
                        }
                        if (string.IsNullOrWhiteSpace(AddDto.TypeCode))
                        {
                            return ApiResponseVM<object>.ValidationFail(Common.REQUIRED_FIELD, null);
                        }
                        #endregion

                        // 檢查
                        var check = await _repository.CheckTypeIdExists(AddDto.TypeId);
                        if (check)
                        {
                            return ApiResponseVM<object>.ValidationFail(@$"{AddDto.TypeId} 已存在", null);
                        }

                        var result = await _repository.CreateAgentType(AddDto, loginContext);
                        if (result > 0)
                        {
                            var dto = await _repository.GetAgentTypeDetail(AddDto.TypeId);

                            return ApiResponseVM<object>.Ok("Success", dto);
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
                _nLogger.Error(ex, "CreateAgentType 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 修改
        /// </summary>
        public async Task<ApiResponseVM<object>> UpdateAgentType(IAMNC1070AddDto AddDto, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-UpdateAgentType");

            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-UpdateAgentType",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("UpdateAgentType");

                        var upDtoJson = JsonSerializer.Serialize(AddDto);
                        _nLogger.Info("1070 更新帶入參數 Request: {0}", upDtoJson);

                        #region 必填欄位檢查
                        if (string.IsNullOrWhiteSpace(AddDto.TypeId))
                        {
                            return ApiResponseVM<object>.ValidationFail(Common.REQUIRED_FIELD, null);
                        }
                        if (string.IsNullOrWhiteSpace(AddDto.TypeName))
                        {
                            return ApiResponseVM<object>.ValidationFail(Common.REQUIRED_FIELD, null);
                        }
                        if (string.IsNullOrWhiteSpace(AddDto.TypeCode))
                        {
                            return ApiResponseVM<object>.ValidationFail(Common.REQUIRED_FIELD, null);
                        }
                        #endregion

                        // 檢查
                        var check = await _repository.CheckTypeIdExists(AddDto.TypeId);
                        if (check)
                        {
                            var result = await _repository.UpdateAgentType(AddDto, loginContext);
                            if (result > 0)
                            {
                                var dto = await _repository.GetAgentTypeDetail(AddDto.TypeId);

                                return ApiResponseVM<object>.Ok("Success", dto);
                            }
                            else
                            {
                                return ApiResponseVM<object>.ValidationFail(ErrorCodes.Function.UPDATE_FAILED, null);
                            }
                        }

                        return ApiResponseVM<object>.ValidationFail(ErrorCodes.Function.NOT_FOUND, null);
                    },
                    "1070 更新完成",
                    "1070 更新失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "UpdateAgentType 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 刪除
        /// </summary>
        public async Task<ApiResponseVM<int>> DeleteAgentType(string TypeId, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-DeleteAgentType");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-DeleteAgentType",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("DeleteAgentType");

                        var check = await _repository.CheckTypeIdExistsIn1060(TypeId);

                        if (check)
                        {
                            return ApiResponseVM<int>.ValidationFail($"業務表單已被代理，不可刪除");
                        }

                        check = await _repository.CheckTypeIdExists(TypeId);

                        if (check)
                        {
                            int result = await _repository.DeleteAgentType(TypeId, loginContext);
                            if (result > 0)
                            {
                                return ApiResponseVM<int>.Ok("Success", result);
                            }

                            return ApiResponseVM<int>.ValidationFail(ErrorCodes.Function.DELETE_FAILED, BUSINESS_ERROR);
                        }
                        else
                        {
                            return ApiResponseVM<int>.ValidationFail(ErrorCodes.Function.NOT_FOUND, BUSINESS_ERROR);
                        }
                    },
                    "1070 刪除完成",
                    "1070 刪除失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "DeleteAgentType 發生例外: {0}", ex.ToString());
                throw;
            }
        }
    }
}
