using Med3Core.IAMNC.Business.EF.Mappers;
using Med3Core.IAMNC.Business.EF.Mappers.Common;
using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.IAMNC2060;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Domain.Entity.IAMNC2060;
using Med3Core.IAMNC.Domain.Enums;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Log.Common.Logging;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using System.Diagnostics;

namespace Med3Core.IAMNC.Business.EF.Service
{
    public class IAMNC2060N01Service : IIAMNC2060Service
    {
        private readonly IIAMNCApplyFlowRepository _IAMNCApplyFlowRepository;
        private readonly IIAMNCApplyFlowService _IAMNCFlowLib;
        private readonly IIAMCommonService _commonService;
        private readonly IUserInfoServiceHelper _userInfoServiceHelper;
        private readonly IIAMNC2060N01Repository _repository;
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private static readonly ActivitySource _activitySource = new("IAMNC2060N01Service");

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="commonService">IAM共用服務介面</param>
        /// <param name="IAMNCApplyFlowRepository">IAMNC流程庫資料庫存取介面</param>
        /// <param name="IAMCommonService">IAM共用服務介面</param>
        /// <param name="IAMNCApplyFlow">IAMNC流程庫服務介面</param>
        /// <param name="IAMCommon">IAM共用資料庫存取介面</param>
        /// <param name="repository">IAMNC2020N01資料庫存取介面</param>
        /// <param name="oracleContext">Oracle資料庫連線</param>
        /// <param name="userInfoServiceHelper">使用者資訊服務輔助介面</param>
        public IAMNC2060N01Service(IIAMCommonService commonService, IIAMNCApplyFlowRepository IAMNCApplyFlowRepository, IIAMCommonService IAMCommonService, IIAMNCApplyFlowService IAMNCApplyFlow, IIAMCommonRepository IAMCommon, IIAMNC2060N01Repository repository, IOracleDbContext oracleContext, IUserInfoServiceHelper userInfoServiceHelper)
        {
            _commonService = commonService;
            _IAMNCApplyFlowRepository = IAMNCApplyFlowRepository;
            _IAMNCFlowLib = IAMNCApplyFlow;
            _repository = repository;
            _userInfoServiceHelper = userInfoServiceHelper;
        }

        /// <summary>
        /// 初始化頁面資料
        /// </summary>
        public async Task<ApiResponseVM<IAMNC2060InitDataDto>> InitData(LoginContext loginContext)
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
                        var userInfoResult = await _IAMNCFlowLib.GetThisFlowUserInformation(loginContext.UserId, true);

                        // 分區別下拉選單
                        var branchCodeListTask = _commonService.GetBranchCodeList();

                        // 取得組織單位清單
                        //var organizationListTask = _commonService.GetSelectOuList(userInfoResult.BRANCH_CODE, userInfoResult.OU_ID);
                        // var organizationListTask = _commonService.GetSelectOuList("0", "AH20A");

                        //取得片語
                        var phraseListTask = _commonService.GetPhraseList("A");

                        //await Task.WhenAll(branchCodeListTask, organizationListTask);

                        var branchCodeList = await branchCodeListTask;
                        //var organizationList = await organizationListTask;
                        var phraseList = await phraseListTask;

                        var data = ApplyFlowUserInfoMapper.MapFrom(userInfoResult);

                        // 取得主管資訊
                        var mgrInfoResponse = await _commonService.GetApplicantSupervisor(loginContext.UserId);
                        var mgrInfoResult = new MgrInfoEntity();
                        if (mgrInfoResponse != null && !string.IsNullOrEmpty(mgrInfoResponse.MgrId))
                        {
                            mgrInfoResult.BRANCH_CODE = mgrInfoResponse.BranchCode;
                            mgrInfoResult.USER_ID = mgrInfoResponse.MgrId;
                            mgrInfoResult.USER_NAME = string.Empty;
                            mgrInfoResult.OU_ID = mgrInfoResponse.OuId;
                            mgrInfoResult.APPRO_LEVEL = mgrInfoResponse.ApproLevel;
                        }

                        var result = new IAMNC2060InitDataDto()
                        {
                            UserInfo = data,
                            MgrInfo = mgrInfoResult,
                            BranchCodeList = branchCodeList,
                            //OrganizationList = organizationList,
                            PhraseList = phraseList
                        };

                        return ApiResponseVM<IAMNC2060InitDataDto>.Ok("Success", result);
                    },
                    "IAMNC2060 Loading 所需資料完成",
                    "IAMNC2060 Loading 所需資料失敗"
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
        /// 取得使用者同單位人員列表
        /// </summary>
        /// <param name="orgBranchCode"></param>
        /// <param name="orgOuID"></param>
        /// <param name="branchCode"></param>
        /// <param name="userId"></param>
        /// <param name="searchMethod"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<List<UserWithOrgIdDto>>> GetUsersOfSameUnitByUnit(GetUserInfo query)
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
                        var ouids = new List<string>() { query.orgOuID };
                        var request = new UsersOfSameUnitByQuery
                        {
                            branchCode = query.branchCode,
                            orgOuID = ouids,
                            searchMethod = "2",
                            submitBranchCode = query.branchCode,
                        };

                        // 若之後需要並行查多資源，可比照你的範例用 Task.WhenAll
                        var result = await _commonService.GetUsersOfSameUnitByUnit(request);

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
        /// 查詢使用者帳號申請恢復使用申請清單
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<object>> GetUserAccountRecoveryApplication(UserAccountRecoveryApplicationQuery query)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetUserAccountRecoveryApplication",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetUserAccountRecoveryApplication");

                        var records = await _repository.GetUserAccountRecoveryApplication(query);

                        int totalCount = records.Count;

                        if (totalCount == 0)
                        {
                            return ApiResponseVM<object>.Ok("查無相關資料", new List<UserAccountRecoveryApplicationnEntity>());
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

                            var item = list.Skip((query.PageIndex - 1) * query.PageSize).Take(query.PageSize).ToList();

                            var result = new PagedListDto<UserAccountRecoveryApplicationnEntity>
                            {
                                TotalCount = totalCount,
                                PageIndex = pageIndex,
                                Items = item
                            };

                            return ApiResponseVM<object>.Ok("Success", result);
                        }
                    },
                    "讀取 查詢使用者帳號申請恢復使用申請清單完成",
                    "讀取 查詢使用者帳號申請恢復使用申請清單失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetUserAccountRecoveryApplication 發生例外: {0}", ex.ToString());
                return ApiResponseVM<object>.Fail("GetUserAccountRecoveryApplication 失敗 : " + ex.ToString());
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
        /// 新增使用者帳號申請恢復使用申請
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<ApprovalSuccessResponse>> InsertUserAccountRecoveryApplication(ApplyAcctResetApplyInsertDto requestDto)
        {
            try
            {

                var userInfo = await _IAMNCFlowLib.GetThisFlowUserInformation(requestDto.CreateUser, true);
                requestDto.ApproLevel = userInfo.APPRO_LEVEL;

                // 檢查使用者申請單是否存在
                var isApplyExist = await CheckApplyUserIdExist(requestDto.ApplyAcctReset.UserId);
                if (!string.IsNullOrEmpty(isApplyExist))
                {
                    return ApiResponseVM<ApprovalSuccessResponse>.ValidationFail(isApplyExist + "此使用者 ID 已被申請中!請重新輸入新ID");

                }

                // 取得申請單號
                string applyNo = await _IAMNCFlowLib.GetApplNo(requestDto.FormType, requestDto.ApplyType, requestDto.AgentBranchCode);

                // 建立流程參數
                var flowParameter = await _IAMNCFlowLib.BuildReviewFlowParameter(requestDto, applyNo);

                var simProcess = await _IAMNCFlowLib.ValidateApplyWorkflowPath(flowParameter.CreateUser, 5);
                if (!simProcess.IsValid)
                {
                    return ApiResponseVM<ApprovalSuccessResponse>.Fail("本申請單流程無法找到決行主管");
                    //$"申請單流程在第 {step} 關主管: {mgrNode.UserName}({mgrNode.UserId}), 層級:{mgrNode.ApproLevel}"
                }

                string sourceId = GetType().Name.Length >= 9 ? GetType().Name.Substring(0, 9) : GetType().Name;
                flowParameter.TxtSourseID = sourceId;

                var insertResult = await _repository.InseApplyAcctResetChangeApplication(applyNo, requestDto, flowParameter);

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
                return ApiResponseVM<ApprovalSuccessResponse>.Fail("新增使用者帳號申請恢復使用申請失敗");
            }
            catch (Exception ex)
            {

                return ApiResponseVM<ApprovalSuccessResponse>.Fail("新增使用者帳號申請恢復使用申請失敗 : " + ex.Message);
            }
        }

        /// <summary>
        /// 刪除使用者帳號申請恢復使用申請
        /// </summary>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<int>> DeleteApplyAcctReset(string applyNo)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-DeleteApplyAcctReset",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("DeleteApplyAcctReset");
                        var result = await _IAMNCApplyFlowRepository.DeleteApplicationByKey(applyNo);

                        if (result != 0)
                        {
                            return ApiResponseVM<int>.Ok("刪除使用者帳號申請恢復使用申請成功", result);
                        }
                        else
                        {
                            return ApiResponseVM<int>.Ok("刪除使用者帳號申請恢復使用申請失敗", result);
                        }
                    },
                    "刪除使用者帳號申請恢復使用申請成功",
                    "刪除使用者帳號申請恢復使用申請失敗"
                 );
            }
            catch (Exception ex)
            {
                return ApiResponseVM<int>.Fail("刪除使用者帳號申請恢復使用申請：" + ex.ToString());
            }
        }

        /// <summary>
        /// 確認使用者申請單是否存在
        /// </summary>
        /// <param name="userIdArray">使用者代碼</param>       
        /// <returns>存在/ return UserName /不存在 return String.Empty</returns>
        public async Task<string?> CheckApplyUserIdExist(string[] userIdArray)
        {
            using var activity = _activitySource.StartActivity("Service-CheckApplyUserIdExist");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-CheckUserIdExist",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("CheckApplyUserIdExist");

                        var userIdResult = new List<string>();

                        foreach (var userId in userIdArray)
                        {
                            var result = await _repository.CheckApplyUserIdExist(userId);

                            if (result != "0")
                            {
                                userIdResult.Add(userId);
                            }
                        }

                        return string.Join(",", userIdResult);
                    },
                    "檢查使用者申請單是否存在成功",
                    "檢查使用者申請單是否存在失敗"
                    );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "檢查使用者申請單是否存在 發生例外: {0}", ex.ToString());
                throw;
            }
        }
    }
}
