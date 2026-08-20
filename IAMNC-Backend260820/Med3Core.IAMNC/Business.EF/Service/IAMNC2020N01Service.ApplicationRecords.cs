using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.EF.Mappers;
using Med3Core.IAMNC.Business.EF.Mappers.Common;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.Log.Common.Logging;
using static Med3Core.IAMNC.Business.Models.Common.ErrorCodes;

namespace Med3Core.IAMNC.Business.EF.Service
{
    public partial class IAMNC2020N01Service
    {
        /// <summary>
        /// 取得使用者角色權利申請紀錄
        /// </summary>
        /// <param name="query">查詢條件</param>
        /// <param name="loginContext">登入上下文</param>
        /// <returns>分頁結果</returns>
        public async Task<ApiResponseVM<object>> GetApplicationRecords(ApplicationRecordQuery query, LoginContext loginContext)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetApplicationRecords",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetApplicationRecords");

                        // 民國轉西元
                        var applySDate = _dateExtentions.ConvertROCToGregorianString(query.ApplySDate);
                        var applyEDate = _dateExtentions.ConvertROCToGregorianString(query.ApplyEDate);

                        if (applySDate == null)
                        {
                            return ApiResponseVM<object>.ValidationFail(ErrorCodes.Validation.INVALID_SDATE_FORMAT);
                        }

                        if (applyEDate == null)
                        {
                            return ApiResponseVM<object>.ValidationFail(ErrorCodes.Validation.INVALID_EDATE_FORMAT);
                        }

                        var entity = new ApplicationsQueryEntity()
                        {
                            BranchCode = loginContext.BranchCode,
                            UserId = loginContext.UserId,
                            ApplyType = query.ApplyType,
                            ApplySDate = applySDate,
                            ApplyEDate = applyEDate,
                            ApplyNo = query.ApplyNo,
                            IsApproved = query.IsApproved,
                            PageIndex = query.PageIndex,
                            PageSize = query.PageSize
                        };

                        // 一次性查詢,取得總筆數和列表資料
                        var entityData = await _repository.QueryApplicationRecords(entity);
                        var entities = entityData?.Entity?.ToList() ?? new List<ApplicationListEntity>();
                        var totalCount = entityData?.TotalCount ?? 0;

                        if (totalCount == 0 || entities.Count == 0)
                        {
                            return ApiResponseVM<object>.Ok(SuccessCodes.NO_DATA);
                        }
                        else if (totalCount == 1)
                        {
                            // 單筆資料 - 使用 APPLY_NO 取得完整明細
                            var applyNo = entities[0].APPLY_NO;

                            var data = await GetApplicationRecordCore(applyNo);

                            if (data == null)
                            {
                                return ApiResponseVM<object>.Fail(Role.NO_DATA);
                            }

                            var result = new PagedListDto<ApplicationRecordDetailDto>
                            {
                                TotalCount = totalCount,
                                PageIndex = query.PageIndex,
                                Items = [data]
                            };
                            return ApiResponseVM<object>.Ok("Success", result);
                        }
                        else
                        {
                            // 多筆資料 - 回傳列表
                            var users = entities.Select(x => new Dictionary<string, object>
                            {
                                { "SUBMIT_USER_ID", x.SUBMIT_USER_ID },
                                { "SUBMIT_OU_ID", x.SUBMIT_OU_ID },
                                { "SUBMIT_BRANCH_CODE", x.SUBMIT_BRANCH_CODE }
                            });

                            var userInfoList = await _userInfoServiceHelper.GetUserInfos(
                                  users
                                , row => row.GetStringOrEmpty("SUBMIT_USER_ID")
                                , row => row.GetStringOrEmpty("SUBMIT_OU_ID")
                                , row => row.GetStringOrEmpty("SUBMIT_BRANCH_CODE")
                                , UserInfoMapper.MapForm);

                            // 取得流程階段和核定註記對照表
                            var reviewOrderOptions = await _commonService.GetExmLevelDropdown();
                            var decideMarkOptions = await _IAMNCFlowLib.GetDecideMarkOptions();

                            // 建立對照字典
                            var reviewOrderMap = reviewOrderOptions.ToDictionary(x => x.Value, x => x.Label);
                            var decideMarkMap = decideMarkOptions.ToDictionary(x => x.Value, x => x.Label);

                            // 使用 Mapper 進行資料轉換 (包含日期格式化與代碼對照)
                            var dataList = ApplicationRecordListMapper.MapFrom(
                                entities,
                                userInfoList,
                                reviewOrderMap,
                                decideMarkMap);

                            var result = new PagedListDto<object>
                            {
                                TotalCount = totalCount,
                                PageIndex = query.PageIndex,
                                Items = dataList.ToList<object>()
                            };

                            return ApiResponseVM<object>.Ok("Success", result);
                        }
                    },
                    "取得使用者角色權利申請紀錄完成",
                    "取得使用者角色權利申請紀錄失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetApplicationRecords 發生例外: {0}", ex.ToString());
                return ApiResponseVM<object>.Fail("取得使用者角色權利申請紀錄失敗 : " + ex.Message);
            }
        }

        /// <summary>
        /// 取得單筆使用者角色權利申請單明細
        /// </summary>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<ApplicationRecordDetailDto>> GetApplicationDetail(string applyNo)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetApplicationDetailByKey",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetApplicationDetailByKey");

                        if (string.IsNullOrEmpty(applyNo))
                        {
                            return ApiResponseVM<ApplicationRecordDetailDto>.ValidationFail(Validation.REQUIRED_APPLY_NO);
                        }

                        var result = await GetApplicationRecordCore(applyNo);

                        return ApiResponseVM<ApplicationRecordDetailDto>.Ok("Success", result);
                    },
                    "取得單筆使用者角色權利申請單明細完成",
                    "取得單筆使用者角色權利申請單明細失敗"
                );
            }
            catch (Exception ex)
            {
                return ApiResponseVM<ApplicationRecordDetailDto>.Fail("取得單筆使用者角色權利申請單明細失敗 : " + ex.Message);
                throw;
            }
        }

        private async Task<ApplicationRecordDetailDto?> GetApplicationRecordCore(string applyNo)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetApplicationRecordCore",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetApplicationRecordCore");


                        // 取得完整資料
                        var data = await _IAMNCFlowLib.GetApplicationDetailByKey(applyNo);

                        if (data == null)
                        {
                            return null;
                        }

                        var appliedRolesTask = _IAMNCFlowLib.GetAppliedRolesByKey(applyNo);

                        // 若 MULTI_USER_MARK 為 Y 則取得 appliedUsers，否則回傳空集合 (避免 null await)
                        Task<List<AppliedUsersEntity>> appliedUsersTask = data.MULTI_USER_MARK == "Y"
                            ? _IAMNCFlowLib.GetAppliedUsersByKey(applyNo).ContinueWith(t => t.Result.ToList())
                            : Task.FromResult(new List<AppliedUsersEntity>());

                        var reviewOrderOptionsTask = _commonService.GetExmLevelDropdown();
                        var decideMarkOptionsTask = _IAMNCFlowLib.GetDecideMarkOptions();

                        await Task.WhenAll(appliedRolesTask, appliedUsersTask, reviewOrderOptionsTask, decideMarkOptionsTask);

                        var reviewOrderOptions = reviewOrderOptionsTask.Result;
                        var decideMarkOptions = decideMarkOptionsTask.Result;
          
                        var appliedRoles = appliedRolesTask.Result;
                        var appliedUsersEnumerable = appliedUsersTask.Result ?? Enumerable.Empty<AppliedUsersEntity>();
                        var appliedUsers = appliedUsersEnumerable.ToList();
                        

                        // 建立需要查詢的 users 並去重
                        var usersToQuery = new List<(string UserId, string OuId, string Branch)>
                            {
                                (data.SUBMIT_USER_ID, data.SUBMIT_OU_ID, data.SUBMIT_BRANCH_CODE),
                                (data.APPLY_USER_ID, data.APPLY_OU_ID, data.APPLY_BRANCH_CODE)
                            };

                        // 去除空 userId 並去重後轉成 GetUserInfos 可接受的格式
                        var distinctUsers = usersToQuery
                            .Where(t => !string.IsNullOrWhiteSpace(t.UserId))
                            .Distinct()
                            .Select(t => new Dictionary<string, object>
                            {
                                    { "USER_ID", t.UserId },
                                    { "OU_ID", t.OuId },
                                    { "BRANCH_CODE", t.Branch }
                            })
                            .ToList();

                        var userInfoList = await _userInfoServiceHelper.GetUserInfos(
                              distinctUsers
                            , row => row.GetStringOrEmpty("USER_ID")
                            , row => row.GetStringOrEmpty("OU_ID")
                            , row => row.GetStringOrEmpty("BRANCH_CODE")
                            , UserInfoMapper.MapForm);

                        // 建立對照字典
                        var reviewOrderMap = reviewOrderOptions.ToDictionary(x => x.Value, x => x.Label, StringComparer.OrdinalIgnoreCase);
                        var decideMarkMap = decideMarkOptions.ToDictionary(x => x.Value, x => x.Label, StringComparer.OrdinalIgnoreCase);

                        // 使用 Mapper 進行資料轉換
                        var result = ApplicationDetailMapper.MapFrom(
                            data,
                            appliedRoles,
                            userInfoList,
                            reviewOrderMap,
                            decideMarkMap);

                        if (appliedUsers != null && data.MULTI_USER_MARK == "Y")
                        {
                            var userOptionsTyped = appliedUsers
                                  .Where(x => !string.IsNullOrWhiteSpace(x.USER_ID))
                                  .Select(x => new OptionDto { Value = x.USER_ID, Label = x.USER_NAME })
                                  .ToList();

                            result.AppliedUsers = userOptionsTyped;
                        }
                        return result;

                    },
                    "取得使用者角色權利申請明細完成",
                    "取得使用者角色權利申請明細失敗");
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetApplicationRecordCore 發生例外: {0}", ex.ToString());
                throw;
            }
        }
    }

}