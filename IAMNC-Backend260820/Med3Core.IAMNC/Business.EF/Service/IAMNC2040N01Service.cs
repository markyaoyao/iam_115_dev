using DnsClient.Protocol;
using Med3Core.IAMNC.Business.EF.Mappers;
using Med3Core.IAMNC.Business.EF.Mappers.Common;
using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC2030;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.IAMNC2040;
using Med3Core.IAMNC.Business.Queries.IAMNC2050;
using Med3Core.IAMNC.Business.Queries.IAMNC2060;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain;
using Med3Core.IAMNC.Domain.Entity.IAMNC2040;
using Med3Core.IAMNC.Domain.Enums;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Log.Common.Logging;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using System.Diagnostics;
using static Med3Core.IAMNC.Business.Models.Common.ErrorCodes;

namespace Med3Core.IAMNC.Business.EF.Service
{
    public class IAMNC2040N01Service: IIAMNC2040Service
    {
        private readonly IIAMNCFlowLibRepository _IAMNCFlowLibRepository;
        private readonly IIAMNCFlowLibService _IAMNCFlowLib;
        private readonly IIAMCommonService _commonService;
        private readonly IUserInfoServiceHelper _userInfoServiceHelper;
        private readonly IIAMNC2040N01Repository _repository;
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private static readonly ActivitySource _activitySource = new("IAMNC2040N01Service");

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="commonService">IAM共用服務介面</param>
        /// <param name="IAMNCFlowLibRepository">IAMNC流程庫資料庫存取介面</param>
        /// <param name="IAMCommonService">IAM共用服務介面</param>
        /// <param name="IAMNCFlowLib">IAMNC流程庫服務介面</param>
        /// <param name="IAMCommon">IAM共用資料庫存取介面</param>
        /// <param name="repository">IAMNC2020N01資料庫存取介面</param>
        /// <param name="oracleContext">Oracle資料庫連線</param>
        /// <param name="userInfoServiceHelper">使用者資訊服務輔助介面</param>
        public IAMNC2040N01Service(IIAMCommonService commonService, IIAMNCFlowLibRepository IAMNCFlowLibRepository, IIAMCommonService IAMCommonService, IIAMNCFlowLibService IAMNCFlowLib, IIAMCommonRepository IAMCommon, IIAMNC2040N01Repository repository, IOracleDbContext oracleContext, IUserInfoServiceHelper userInfoServiceHelper)
        {
            _commonService = commonService;
            _IAMNCFlowLibRepository = IAMNCFlowLibRepository;
            _IAMNCFlowLib = IAMNCFlowLib;
            _repository = repository;
            _userInfoServiceHelper = userInfoServiceHelper;
        }

        /// <summary>
        /// 初始化頁面資料
        /// </summary>
        public async Task<ApiResponseVM<IAMNC2040InitDataDto>> InitData(LoginContext loginContext)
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

                        // 取得登入者資訊
                        var userInfoTask = _IAMNCFlowLib.GetThisFlowUserInformation(loginContext.UserId, true);

                        // 分區別下拉選單
                        var branchCodeListTask = _commonService.GetBranchCodeList();

                        // 取得組織單位清單
                        var organizationListTask = _commonService.GetOrganizationList(loginContext.BranchCode);

                        await Task.WhenAll(userInfoTask, branchCodeListTask, organizationListTask);

                        var userInfoResult = await userInfoTask;
                        var branchCodeList = await branchCodeListTask;
                        var organizationList = await organizationListTask;

                        var data = FlowUserInfoMapper.MapFrom(userInfoResult);

                        var result = new IAMNC2040InitDataDto()
                        {
                            UserInfo = data,
                            BranchCodeList = branchCodeList,
                            OrganizationList = organizationList
                        };

                        return ApiResponseVM<IAMNC2040InitDataDto>.Ok("Success", result);
                    },
                    "IAMNC2040 Loading 所需資料完成",
                    "IAMNC2040 Loading 所需資料失敗"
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
        /// 取得片語列表
        /// </summary>
        /// <param name="applyType">申請類型</param>
        /// <returns>符合申請類型的片語選項清單</returns>
        /// <remarks>
        /// 從IAM系統的523片語代碼中，根據申請類型篩選出所有符合條件的片語
        /// </remarks>
        public async Task<ApiResponseVM<List<OptionDto>>> GetPhraseList(string applyType)
        {
            using var activity = _activitySource.StartActivity("Service-GetPhraseList");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetPhraseList",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetPhraseList");

                        var phraseList = await _commonService.GetPhraseList(applyType);
                        if (phraseList == null || phraseList.Count == 0)
                        {
                            return ApiResponseVM<List<OptionDto>>.Fail(Common.PHASE_NOT_FOUND);
                        }

                        return ApiResponseVM<List<OptionDto>>.Ok("Success", phraseList);
                    },
                    "取得片語列表完成",
                    "取得片語列表失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetPhraseList 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 查詢人員延長使用期限申請資料
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<object>> GetPersonnelExtensionOfPeriod(PersonnelExtensionOfPeriodQuery query)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetPersonnelExtensionOfPeriod",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetUserAccountRecoveryApplication");

                        // 若之後需要並行查多資源，可比照你的範例用 Task.WhenAll
                        var records = await _repository.GetPersonnelExtensionOfPeriod(query);
                        int totalCount = records.Count;

                        if (totalCount == 0)
                        {
                            return ApiResponseVM<object>.Ok("查無相關資料", new List<PersonnelExtensionOfPeriodEntity>());
                        }
                        else
                        {
                            var userInfo = await _userInfoServiceHelper.GetUserInfos(
                                 records
                                 , row => row.SubmitUserId ?? string.Empty
                                 , row => row.SubmitOuId ?? string.Empty
                                 , row => row.SubmitBranchCode ?? string.Empty
                                 , UserInfoMapper.MapForm);

                            // 取得流程階段和核定註記對照表
                            var reviewOrderOptions = await _commonService.GetExmLevelDropdown();
                            var decideMarkOptions = await _IAMNCFlowLib.GetDecideMarkOptions();

                            var list = records.Select(r =>
                            {
                                r.SubmitUserName = userInfo.First().UserName;
                                r.ReviewStatusName = reviewOrderOptions.FirstOrDefault(x => x.Value == r.ReviewStatus)?.Label + (r.ReviewStatus != ReviewFlowKeyEnums.Completed.GetReviewFlowKey() ? "審查中" : "");
                                r.DecideMarkName = decideMarkOptions.FirstOrDefault(x => x.Value == r.DecideMark)?.Label;
                                return r;
                            }).ToList();

                            var pageIndex = query.PageIndex;
                            var pageSize = query.PageSize;

                            var item = records.Skip((query.PageIndex - 1) * query.PageSize).Take(query.PageSize).ToList();

                            var result = new PagedListDto<PersonnelExtensionOfPeriodEntity>
                            {
                                TotalCount = totalCount,
                                PageIndex = pageIndex,
                                Items = item
                            };

                            return ApiResponseVM<object>.Ok("Success", result);
                        }
                    },
                    "讀取 查詢人員延長使用期限申請資料完成",
                    "讀取 查詢人員延長使用期限申請資料失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetPersonnelExtensionOfPeriod 發生例外: {0}", ex.ToString());
                return ApiResponseVM<object>.Fail("GetPersonnelExtensionOfPeriod 失敗 : " + ex.ToString());
            }
        }

        /// <summary>
        /// 取得使用者同單位人員列表
        /// </summary>
        /// <param name="orgBranchCode"></param>
        /// <param name="orgOuID"></param>
        /// <param name="branchCode"></param>
        /// <param name="userId"></param>
        /// <param name="searchMethod"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<List<UserWithOrgIdDto>>> GetUsersOfSameUnitByUnit(UsersOfSameUnitByQuery query)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetUsersOfSameUnitByUnit",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetUserAccountRecoveryApplication");

                        // 若之後需要並行查多資源，可比照你的範例用 Task.WhenAll
                        var result = await _commonService.GetUsersOfSameUnitByUnit(query);

                        return ApiResponseVM<List<UserWithOrgIdDto>>.Ok("Success", result);
                    },
                    "取得使用者同單位人員列表完成",
                    "取得使用者同單位人員列表失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetUsersOfSameUnitByUnit 發生例外: {0}", ex.ToString());
                return ApiResponseVM<List<UserWithOrgIdDto>>.Fail("GetUsersOfSameUnitByUnit 失敗 : " + ex.ToString());
            }
        }

        /// <summary>
        /// 取得已選取使用者列表
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<List<SelectedUserListEntity>>> GetSelectedUserList(string applyNo)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetSelectedUserList",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetSelectedUserList");

                        var result = await _commonService.GetSelectedUserList(applyNo);

                        return ApiResponseVM<List<SelectedUserListEntity>>.Ok("Success", result);
                    },
                    "讀取 取得已選取使用者列表完成",
                    "讀取 取得已選取使用者列表失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetSelectedUserList 發生例外: {0}", ex.ToString());
                return ApiResponseVM<List<SelectedUserListEntity>>.Fail("GetSelectedUserList 失敗 : " + ex.ToString());
            }
        }

        /// <summary>
        /// 新增人員延長使用期限申請
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<ApprovalSuccessResponse>> SummitPersonnelExtensionOfPeriodyReqest(PersonnelExtensionOfPeriodRequsetDto requestDto)
        {
            try
            {
                // 取得申請單號
                string applyNo = await _IAMNCFlowLib.GetApplNo(requestDto.FormType, requestDto.ApplyType, requestDto.BranchCode);

                // 建立流程參數
                var flowParameter = await _IAMNCFlowLib.BuildReviewFlowParameter(requestDto, applyNo);

                string sourceId = GetType().Name.Length >= 9 ? GetType().Name.Substring(0, 9) : GetType().Name;
                flowParameter.TxtSourseID = sourceId;

                var insertResult = await _repository.InsertPersonnelExtensionOfPeriod(applyNo, requestDto, flowParameter);

                if (insertResult)
                {
                    // 發信通知

                    string errorMsg = string.Empty;
                    var result = await _IAMNCFlowLib.SendReviewMail(applyNo, flowParameter, errorMsg);

                    if (result != 0)
                    {
                        return ApiResponseVM<ApprovalSuccessResponse>.Ok(errorMsg, null);
                    }

                    // 取得審查階段中文名稱
                    var reviewOrderOptions = await _commonService.GetExmLevelDropdown();
                    var reviewOrderMap = reviewOrderOptions.ToDictionary(x => x.Value, x => x.Label);
                    string thisFlowOrderName = "";
                    if (!string.IsNullOrEmpty(flowParameter.ThisReviewOrder) && reviewOrderMap.TryGetValue(flowParameter.ThisReviewOrder, out var orderName))
                    {
                        if (flowParameter.ThisReviewOrder == ReviewFlowKeyEnums.Completed.GetReviewFlowKey())
                        {
                            thisFlowOrderName = orderName;
                        }
                        else
                        {
                            thisFlowOrderName = orderName + "審查中";
                        }
                        //thisFlowOrderName = orderName;
                    }

                    ApprovalSuccessResponse response = new ApprovalSuccessResponse()
                    {
                        ApplyNo = applyNo,
                        ThisFlowOrder = flowParameter.ThisReviewOrder,
                        ThisFlowOrderName = thisFlowOrderName
                    };
                    return ApiResponseVM<ApprovalSuccessResponse>.Ok("Success", response);
                }

                return ApiResponseVM<ApprovalSuccessResponse>.Fail("新增人員延長使用期限申請單失敗");
            }
            catch (Exception ex)
            {

                return ApiResponseVM<ApprovalSuccessResponse>.Fail("新增申請單失敗 : " + ex.Message);
            }
        }

        /// <summary>
        /// 刪除人員延長使用期限申請
        /// </summary>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<int>> DeletePersonnelExtensionOfPeriodyRequest(string applyNo)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-DeletePersonnelExtensionOfPeriodyRequest",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("DeletePersonnelExtensionOfPeriodyRequest");
                        var result = await _IAMNCFlowLibRepository.DeleteApplicationByKey(applyNo);

                        if (result != 0)
                        {
                            return ApiResponseVM<int>.Ok("刪除人員延長使用期限申請成功", result);
                        }
                        else
                        {
                            return ApiResponseVM<int>.Ok("刪除人員延長使用期限申請失敗", result);
                        }
                    },
                    "刪除人員延長使用期限申請成功",
                    "刪除人員延長使用期限申請失敗"
                 );
            }
            catch (Exception ex)
            {
                return ApiResponseVM<int>.Fail("刪除人員延長使用期限申請：" + ex.ToString());
            }
        }
    }
}
