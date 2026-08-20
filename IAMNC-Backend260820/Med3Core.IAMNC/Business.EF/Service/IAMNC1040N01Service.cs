using Med3Core.IAMNC.Business.EF.Helper;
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
using System.Xml.Linq;

namespace Med3Core.IAMNC.Business.EF.Service
{
    public class IAMNC1040N01Service : IIAMNC1040Service
    {
        private readonly IIAMNC1040N01Repository _repository;
        private readonly IIAMCommonService _commonService;
        private readonly IDateExtentions _dateExtentions;
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private static readonly ActivitySource _activitySource = new("IAMNC1040N01Service");

        public IAMNC1040N01Service(IIAMCommonService commonService, IIAMNC1040N01Repository repository, IDateExtentions dateExtentions)
        {
            _commonService = commonService;
            _repository = repository;
            _dateExtentions = dateExtentions;
        }

        /// <summary>
        /// 取得IAMNC1040S01 初始化資料
        /// </summary>
        /// <returns></returns>
        public async Task<ApiResponseVM<InitData1040Dto>> InitData()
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
                        // 組織別下拉選單
                        var orgKindTask = _commonService.GetOrganizationTypeList();

                         

                        await Task.WhenAll(branchCodeListTask, orgKindTask);

                        var branchCodeList = await branchCodeListTask;
                        var orgKindList = await orgKindTask;

                        var result = new InitData1040Dto();

                        result.BranchCodeList = branchCodeList;
                        result.OuKindList = orgKindList;
                        return ApiResponseVM<InitData1040Dto>.Ok("Success", result);
                    },
                    "IAMNC1040 Loading 所需資料完成",
                    "IAMNC1040 Loading 所需資料失敗"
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
        /// 讀取組室別基本資訊
        /// </summary>
        /// <param name="branchCode">分區別</param>
        /// <param name="ouId">組室別代碼</param>
        /// <param name="ouName">組室別名稱</param>
        /// <param name="pageIndex">目前所在頁面，初次呼叫預設為1</param>
        /// <param name="pageSize">每分頁筆數</param>
        /// <returns></returns>
        public async Task<ApiResponseVM<object>> GetOrganizationInfo(string branchCode, string? ouId, string? ouName, int pageIndex, int pageSize)
        {
            using var activity = _activitySource.StartActivity("Service-GetOrganizationInfo");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetOrganizationInfo",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetOrganizationInfo");

                        // 驗證分區別不可空白
                        if (string.IsNullOrWhiteSpace(branchCode))
                        {
                            return ApiResponseVM<object>.ValidationFail(ErrorCodes.Validation.REQUIRED_BRANCH_CODE);
                        }

                        var entityData = await _repository.GetOrganizationInfo(branchCode, ouId, ouName, pageIndex, pageSize);                      

                        if (entityData.TotalCount == 0)
                        {
                            // 正常查詢結果為空 - 這不是錯誤
                            return ApiResponseVM<object>.Ok("查無符合條件的資料", new PagedListDto<OrganizationDto>
                            {
                                TotalCount = 0,
                                PageIndex = pageIndex,
                                Items = new List<OrganizationDto>()
                            });
                        }

                        var data = new List<OrganizationDto>();

                        foreach (var e in entityData.Entity)
                        {
                            data.Add(new OrganizationDto
                            {
                                BranchCode = e.BRANCH_CODE,
                                OuId = e.OU_ID,
                                OuName = e.OU_NAME,
                                OuKind = e.OU_KIND,
                                FStart=e.FSTART,
                                TxtDate = _dateExtentions.ConvertToROCDateString(e.TXT_DATE),
                                CreateDate = _dateExtentions.ConvertToROCDateString(e.CREATE_DATE), // 建議確認欄位是否為 CREATE_DATE

                                CreateUserId = e.CREATE_USER,
                                TxtUserId = e.TXT_USER
                            });
                        }

                        var result = new PagedListDto<OrganizationDto>
                        {
                            TotalCount = entityData.TotalCount,
                            PageIndex = pageIndex,
                            Items = data
                        };

                        return ApiResponseVM<object>.Ok("Success", result);
                    },
                    "讀取組室別基本資訊成功",
                    "讀取組室別基本資訊失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetOrganizationInfo 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 新增組室別基本資訊
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<bool>> CreateOrganization(OrganizationQuery query, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-CreateOrganization");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-CreateOrganization",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("CreateOrganization");

                         
                        // 驗證必填欄位
                        if (string.IsNullOrWhiteSpace(query.BranchCode))
                        {
                            return ApiResponseVM<bool>.ValidationFail(ErrorCodes.Validation.REQUIRED_BRANCH_CODE);
                        }

                        if (string.IsNullOrWhiteSpace(query.OuId))
                        {
                            return ApiResponseVM<bool>.ValidationFail(ErrorCodes.Validation.REQUIRED_ORGANIZATION_ID);
                        }

                        if (string.IsNullOrWhiteSpace(query.OuName))
                        {
                            return ApiResponseVM<bool>.ValidationFail(ErrorCodes.Validation.REQUIRED_ORGANIZATION_NAME);
                        }

                        // 檢查組室別代碼是否已存在
                        var isExists = await _repository.CheckOuIdExists(query.BranchCode, query.OuId);
                        if (isExists)
                        {
                            return ApiResponseVM<bool>.ValidationFail(ErrorCodes.Organization.DUPLICATE, ErrorCodes.DUPLICATE_ERROR);
                        }

                        var result = await _repository.CreateOrganization(query, loginContext.UserId);

                        var resultLog = await _repository.InsertOrganizationLog(query, loginContext.UserId, "A");

                        if (result && resultLog)
                        {                          
                            return ApiResponseVM<bool>.Ok("Success", result);
                        }

                        return ApiResponseVM<bool>.ValidationFail(ErrorCodes.Organization.INSERT_FAILED, ErrorCodes.BUSINESS_ERROR);

                    },
                    "新增組室別基本資訊成功",
                    "新增組室別基本資訊失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "CreateOrganization 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 更新組室別基本資料
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<bool>> UpdateOrganization(OrganizationQuery query, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-UpdateOrganization");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-UpdateOrganization",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("UpdateOrganization");

                        // 驗證必填欄位
                        if (string.IsNullOrWhiteSpace(query.BranchCode))
                        {
                            return ApiResponseVM<bool>.ValidationFail(ErrorCodes.Validation.REQUIRED_BRANCH_CODE);
                        }

                        if (string.IsNullOrWhiteSpace(query.OuId))
                        {
                            return ApiResponseVM<bool>.ValidationFail(ErrorCodes.Validation.REQUIRED_ORGANIZATION_ID);
                        }

                        if (string.IsNullOrWhiteSpace(query.OuName))
                        {
                            return ApiResponseVM<bool>.ValidationFail(ErrorCodes.Validation.REQUIRED_ORGANIZATION_NAME);
                        }

                        // 檢查組室別是否存在
                        var isExists = await _repository.CheckOuIdExists(query.BranchCode, query.OuId);
                        if (!isExists)
                        {
                            return ApiResponseVM<bool>.NotFound(ErrorCodes.Organization.NOT_FOUND);
                        }
                        //loginContext.UserId = "B150441";

                        var result = await _repository.UpdateOrganization(query, loginContext.UserId);

                        var resultLog = await _repository.InsertOrganizationLog(query, loginContext.UserId, "U");

                        if (result && resultLog)
                        {                          
                            return ApiResponseVM<bool>.Ok("Success", result);
                        }

                        return ApiResponseVM<bool>.ValidationFail(ErrorCodes.Organization.UPDATE_FAILED, ErrorCodes.BUSINESS_ERROR);

                    },
                    "更新組室別基本資料成功",
                    "更新組室別基本資料失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "UpdateOrganization 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 刪除組室別基本資訊
        /// </summary>
        /// <param name="branchCode">分區別代碼</param>
        /// <param name="ouId">組室別代碼</param>
        /// <returns></returns>
        public async Task<ApiResponseVM<bool>> DeleteOrganization(string branchCode, string ouId, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-DeleteOrganization");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-DeleteOrganization",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("DeleteOrganization");

                        // 驗證必填欄位
                        if (string.IsNullOrWhiteSpace(branchCode))
                        {
                            return ApiResponseVM<bool>.ValidationFail(ErrorCodes.Validation.REQUIRED_BRANCH_CODE);
                        }

                        if (string.IsNullOrWhiteSpace(ouId))
                        {
                            return ApiResponseVM<bool>.ValidationFail(ErrorCodes.Validation.REQUIRED_ORGANIZATION_ID);
                        }

                        // 檢查組室別是否存在
                        var isExists = await _repository.CheckOuIdExists(branchCode, ouId);
                        if (!isExists)
                        {
                            return ApiResponseVM<bool>.NotFound(ErrorCodes.Organization.NOT_FOUND);
                        }

                        var entityData = await _repository.GetOrganizationInfo(branchCode, ouId, "", 1, 1);

                        var result = await _repository.DeleteOrganization(branchCode, ouId);
                         
                       
                        var entity = entityData.Entity?.FirstOrDefault();
                        var entityForLog = new OrganizationQuery
                        {
                            BranchCode = entity?.BRANCH_CODE,
                            OuId = entity?.OU_ID,
                            OuName = entity?.OU_NAME,
                            OuKind = entity?.OU_KIND,                           
                            Fstart = entity?.FSTART,
                        };


                        var resultLog = await _repository.InsertOrganizationLog(entityForLog, loginContext.UserId, "D");


                        if (result && resultLog)
                        {
                            return ApiResponseVM<bool>.Ok("Success", result);
                        }

                        return ApiResponseVM<bool>.ValidationFail(ErrorCodes.Organization.DELETE_FAILED, ErrorCodes.BUSINESS_ERROR);
                    },
                    "刪除組室別基本資訊成功",
                    "刪除組室別基本資訊失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "DeleteOrganization 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        ///// <summary>
        ///// 確認組室別代碼是否已存在
        ///// </summary>
        ///// <param name="branchCode">分區別</param>
        ///// <param name="ouId">組室別代碼</param>
        ///// <returns></returns>
        //public async Task<bool> CheckOuIdExists(string branchCode, string ouId)
        //{
        //    using var activity = _activitySource.StartActivity("Service-CheckOuIdExists");
        //    try
        //    {
        //        return await TraceHelper.Log_RunWithTracingAndLogAsync(
        //            "Service-CheckOuIdExists",
        //            _nLogger,
        //            _activitySource,
        //            async () =>
        //            {
        //                _nLogger.Info("CheckOuIdExists");

        //                return await _repository.CheckOuIdExists(branchCode, ouId);
        //            },
        //            "確認系統代碼是否存在完成",
        //            "確認系統代碼是否存在失敗"
        //        );
        //    }
        //    catch (Exception ex)
        //    {
        //        activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
        //        _nLogger.Error(ex, "CheckOuIdExists 發生例外: {0}", ex.ToString());
        //        throw;
        //    }
        //}
    }
}
