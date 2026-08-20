using Med3Core.IAMNC.Business.EF.Mappers;
using Med3Core.IAMNC.Business.EF.Mappers.Common;
using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain.Enums;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Log.Common.Logging;
using NLog;
using System.Diagnostics;

namespace Med3Core.IAMNC.Business.EF.Service
{
    public class IAMNC3030N01Service : IIAMNC3030Service
    {
        private readonly IIAMNC3030N01Repository _repository;
        private readonly IIAMNCFlowLibService _IAMNCFlowLibService;
        private readonly IIAMCommonService _commonService;
        private static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private static readonly ActivitySource _activitySource = new(nameof(IAMNC3030N01Service));
        private readonly IUserInfoServiceHelper _userInfoServiceHelper;

        public IAMNC3030N01Service(IIAMCommonService commonService, IIAMNCFlowLibService IAMNCFlowLibService, IIAMNC3030N01Repository repository, IUserInfoServiceHelper userInfoServiceHelper)
        {
            _commonService = commonService;
            _IAMNCFlowLibService = IAMNCFlowLibService;
            _repository = repository;
            _userInfoServiceHelper = userInfoServiceHelper;
        }

        // 在透過3000頁面進來時只能看到自己或者是代理人的審查單
        // 是否須再確認登入者是否為目前審查主管資料 或 代理人?

        //if(loginUserId != thisReviewer.USER_ID)
        //{
        //    var errMsg = $"目前此單號待審層級別為 {lastReviewStep.ReviewOrder} ，經查您無授予此權限";
        //    return ApiResponseVM<UserAccountReviewDetailDto>.Ok(errMsg, null);
        //}

        /// <summary>
        /// 取得使用者帳號新增異動審查明細
        /// </summary>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<UserAccountReviewDetailDto>> UserAccountReviewDetailQuery(string applyNo)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                   "Service-UserAccountReviewDetailQuery",
                   _nLogger,
                   _activitySource,
                   async () =>
                   {
                       _nLogger.Info("UserAccountReviewDetailQuery");


                       // 取得審查明細檔 SQL100
                       var applicationDetail = await _IAMNCFlowLibService.GetApplicationDetailByKey(applyNo);

                       // 取得審查流程紀錄檔 SQL900
                       var reviewRecords = await _IAMNCFlowLibService.GetExmProcLOG(applyNo) ?? new List<ReviewStepDto>();

                       // SQL900 查詢審查流程紀錄檔
                       if (reviewRecords.Count <= 0 && reviewRecords == null)
                       {
                           return ApiResponseVM<UserAccountReviewDetailDto>.Fail("查無此申請單號的審查流程記錄檔");
                       }

                       // 取得審查流程紀錄檔內最後一個審查內容
                       var lastReviewStep = reviewRecords.LastOrDefault();
                       // 取得目前審查主管資料
                       var thisReviewer = await _IAMNCFlowLibService.GetThisFlowUserInformation(lastReviewStep.ReviewerId, false);

                       if (thisReviewer == null)
                       {
                           var errMsg = $"BPM流程審查階層表查本審查主管資料，請查明後再處理!\n審查主管代號:{lastReviewStep.ReviewerId}";
                           return ApiResponseVM<UserAccountReviewDetailDto>.Ok(errMsg, null);
                       }

                       // 讀取下一個階段主管資料
                       var nextReviewer = await _IAMNCFlowLibService.GetThisFlowUserInformation(thisReviewer.USER_ID, false);
                       if (nextReviewer == null)
                       {
                           var errMsg = $"查無填表人BPM流程審查主管資料，請查明後再處理!\n流程審查主管代號:{nextReviewer}";
                           return ApiResponseVM<UserAccountReviewDetailDto>.Ok(errMsg, null);
                       }

                       // 取得填表人, 使用者, 使用者主管資訊
                       var submitterInfo = await _userInfoServiceHelper.GetUserInfos(
                           new[] { applicationDetail },
                           row => row.SUBMIT_USER_ID ?? string.Empty,
                           row => row.SUBMIT_OU_ID ?? string.Empty,
                           row => row.SUBMIT_BRANCH_CODE ?? string.Empty,
                           UserInfoMapper.MapForm);

                       //var applyUserInfo = await _userInfoServiceHelper.GetUserInfos(
                       //    new[] { applicationDetail },
                       //    row => row.APPLY_USER_ID ?? string.Empty,
                       //    row => row.APPLY_OU_ID ?? string.Empty,
                       //    row => row.APPLY_BRANCH_CODE ?? string.Empty,
                       //    UserInfoMapper.MapForm);

                       //var mgrUserInfo = await _userInfoServiceHelper.GetUserInfos(
                       //    new[] { applicationDetail },
                       //    row => row.MGR_USER_ID ?? string.Empty,
                       //    row => row.APPLY_OU_ID ?? string.Empty,
                       //    row => row.APPLY_BRANCH_CODE ?? string.Empty,
                       //    UserInfoMapper.MapForm);

                       var allUserInfos = submitterInfo
                       .GroupBy(x => new { x.UserId, x.OuId, x.BranchCode }) // 避免重複
                       .Select(g => g.First())
                       .ToList();


                       var branchCodeListTasks = _commonService.GetBranchCodeList();
                       var userKindTasks = _commonService.GetUserKindList();
                       var organizationListTasks = _commonService.GetOrganizationList(applicationDetail.SUBMIT_BRANCH_CODE);
                       var reviewOrderListTaks = _commonService.GetExmLevelDropdown();
                       var printerGroupListTask = _commonService.GetPrinterGroupList(applicationDetail.SUBMIT_BRANCH_CODE);

                       await Task.WhenAll(branchCodeListTasks, userKindTasks, organizationListTasks, reviewOrderListTaks, printerGroupListTask);

                       var branchCodeList = await branchCodeListTasks;
                       var userKindList = await userKindTasks;
                       var organizationList = await organizationListTasks;
                       var reviewOrderList = await reviewOrderListTaks;
                       var printerGroupList = await printerGroupListTask;

                       var result = UserAccountReviewDetailMapper.MapFrom(applicationDetail, reviewRecords, allUserInfos, thisReviewer, organizationList);

                       if (result.ThisReviewOrder == ReviewFlowKeyEnums.JointReview.GetReviewFlowKey())
                       {
                           result.ThisReviewOrderName = "會辦審查中";
                       }
                       else {
                           var orderName = reviewOrderList?.FirstOrDefault(r => r.Value == result.ThisReviewOrder)?.Label ?? "";
                           if (result.ThisReviewOrder == ReviewFlowKeyEnums.Completed.GetReviewFlowKey())
                           {
                               result.ThisReviewOrderName = orderName;
                           }
                           else
                           {
                               result.ThisReviewOrderName = orderName + "審查中";
                           }

                           //result.ThisReviewOrderName = reviewOrderList?.FirstOrDefault(r => r.Value == result.ThisReviewOrder)?.Label ?? "";
                       }

                       result.BranchCodeList = branchCodeList;
                       result.UserKindList = userKindList;
                       result.OuIdList = organizationList;
                       result.printerGroupList = printerGroupList;
                       return ApiResponseVM<UserAccountReviewDetailDto>.Ok("Success", result);
                   },
                   "取得使用者帳號新增異動審查明細成功",
                   "取得使用者帳號新增異動審查明細失敗"
               );
            }
            catch (Exception ex)
            {
                return ApiResponseVM<UserAccountReviewDetailDto>.Fail("UserAccountReviewDetailQuery error" + ex.ToString());
            }
        }

        /// <summary>
        /// 送出使用者帳號新增異動審查結果
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<object>> UserAccountReviewDetailDecision(UserAccountReviewDecisionQuery query)
        {
            try
            {
                var result = await TraceHelper.Log_RunWithTracingAndLogAsync(
                   "Service-UserAccountReviewDetailDecision",
                   _nLogger,
                   _activitySource,
                   async () =>
                   {
                       _nLogger.Info("UserAccountReviewDetailDecision");

                       // 取得審查明細檔 SQL100
                       var applicationDetail = await _IAMNCFlowLibService.GetApplicationDetailByKey(query.ApplyNo);

                       var SupervisorInfo = await _commonService.GetApplicantSupervisor(applicationDetail.USER_ID);

                       if (SupervisorInfo != null)
                       {
                           applicationDetail.MGR_USER_ID = SupervisorInfo.MgrId;
                       }
                       else
                       {
                           applicationDetail.MGR_USER_ID = null;
                       }

                       // 取得審查流程紀錄檔 SQL900
                       var reviewRecords = await _IAMNCFlowLibService.GetExmProcLOG(query.ApplyNo) ?? new List<ReviewStepDto>();

                       var lastReviewStep = reviewRecords.LastOrDefault();
                       var thisReviewer = await _IAMNCFlowLibService.GetThisFlowUserInformation(lastReviewStep.ReviewerId, false);
                       var nextReviewer = await _IAMNCFlowLibService.GetThisFlowUserInformation(thisReviewer.USER_ID, false);

                       //依照主管流程組織階層別，判斷下一流層階段別
                       var nextReviewOrder = _IAMNCFlowLibService.GetNextReviewOrder(applicationDetail.JOINT_REVIEW_MARK == "Y", query.ThisReviewOrder, thisReviewer.ORG_LEVEL_ID, nextReviewer.ORG_LEVEL_ID);
                       string sourceId = GetType().Name.Length >= 9 ? GetType().Name.Substring(0, 9) : GetType().Name;

                       var dto = new ReviewFlowCtrl
                       {
                           // 申請/流程基本資訊
                           ApplyNo = query.ApplyNo,
                           FormType = applicationDetail.FORM_TYPE,
                           ApplyType = applicationDetail.APPLY_TYPE,
                           MultiUserMark = applicationDetail.MULTI_USER_MARK == "Y",
                           JointReveiwMark = applicationDetail.JOINT_REVIEW_MARK == "Y",

                           // 
                           ThisReviewerId = thisReviewer.USER_ID,
                           ThisReviewOuId = thisReviewer.HR_OU_ID,
                           ThisReviewOrder = query.ThisReviewOrder,
                           ThisStepNo = lastReviewStep.StepNo,
                           ThisReviewOrgLevelId = thisReviewer.ORG_LEVEL_ID,
                           ThisReviewBranchCode = applicationDetail.REVIEW_BRANCH_CODE,

                           //
                           NextReviewOrgLevelId = nextReviewer?.ORG_LEVEL_ID,
                           NextReviewOrder = nextReviewOrder.Order,
                           NextStepNo = nextReviewOrder.StepNo,
                           NextReviewOuId = nextReviewer?.HR_OU_ID,
                           NextReviewBranchCode = nextReviewer?.BRANCH_CODE,
                           NextReviewerId = nextReviewer?.USER_ID,
                           //

                           //
                           ThisExecReviewerId = thisReviewer.USER_ID,
                           ThisExecReviewOuId = thisReviewer.HR_OU_ID,
                           ThisExecBranchCode = thisReviewer.BRANCH_CODE,

                           TxtSourseID = sourceId,
                           SendHigherApproval = query.SelfApprovalMark == "Y" ? "Y" : "N",
                           LoginUserId = thisReviewer.USER_ID, // 實際登入者ID

                           // 決定相關
                           ReviewComment = query.ReviewComment,
                           DecideMark = query.DecideMark
                       };

                       bool isFlowClose = false;

                       if (query.SelfApprovalMark == "N" && query.ThisReviewOrder == ReviewFlowKeyEnums.SeniorManagerReview.GetReviewFlowKey() && query.DecideMark == "1") //送上級主管決行
                       {
                           dto.DecideMark = "H";
                       }

                       if (query.DecideMark == "2" || query.DecideMark == "3")
                       {
                           isFlowClose = true;
                       }
                       else if (query.SelfApprovalMark == "Y" && query.ThisReviewOrder == ReviewFlowKeyEnums.SeniorManagerReview.GetReviewFlowKey() && query.DecideMark == "1")
                       {
                           isFlowClose = true;
                           dto.DecideMark = query.DecideMark;
                       }

                       // 流程結束-結案處理
                       if (isFlowClose)
                       {
                           dto.NextReviewOrder = ReviewFlowKeyEnums.Completed.GetReviewFlowKey();
                           dto.NextStepNo = "99";
                           dto.NextReviewerId = null;
                           dto.NextReviewerName = null;
                           dto.NextReviewOuId = null;
                           dto.NextReviewOuName = null;
                           dto.NextReviewOrgLevelId = null;
                           dto.NextReviewOrgName = null;
                       }


                       string loginUserId = dto.LoginUserId;

                       var submitResult = await _repository.UserAccountReviewDetailDecision(dto, applicationDetail, loginUserId);

                       if (submitResult)
                       {
                           string errorMsg = string.Empty;
                           var result = await _IAMNCFlowLibService.SendReviewMail(query.ApplyNo, dto, errorMsg);
                           // SendReviewMail 有問題 
                           result = 0;
                           if (result != 0)
                           {
                               return ApiResponseVM<object>.Ok(errorMsg, null);
                           }
                           else
                           {
                               return ApiResponseVM<object>.Ok("Success", new { isSuccess = result, isFlowClose });
                           }
                       }

                       return ApiResponseVM<object>.Fail("送出使用者帳號新增異動審查結果失敗");

                   },
                   "送出使用者帳號新增異動審查結果成功",
                   "送出使用者帳號新增異動審查結果失敗"
                );

                return result;
            }
            catch (Exception ex)
            {
                return ApiResponseVM<object>.Fail("UserAccountReviewDetailDecision error" + ex.ToString());
            }
        }


        //    private async Task<(ApplicationDetailEntity applicationDetail,
        //       List<AppliedUsersEntity> appliedUsers,
        //List<ReviewStepDto> reviewRecords)>
        //GetReviewDetailDataAsync(string applyNo)
        //    {
        //        var applicationDetail = await _IAMNCFlowLibService.GetApplicationDetailByKey(applyNo);
        //        var appliedUsers = (await _IAMNCFlowLibService.GetAppliedUsersByKey(applyNo))?.ToList() ?? new List<AppliedUsersEntity>();
        //        var reviewRecords = await _IAMNCFlowLibService.GetExmProcLOG(applyNo) ?? new List<ReviewStepDto>();
        //        return (applicationDetail, appliedUsers, reviewRecords);
        //    }
    }
}
