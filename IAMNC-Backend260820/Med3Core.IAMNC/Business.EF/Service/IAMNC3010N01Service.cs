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
    public class IAMNC3010N01Service : IIAMNC3010Service
    {
        private readonly IIAMNC3010N01Repository _repository;
        private readonly IIAMNC2010Service _iam2010repository;
        private readonly IIAMNCFlowLibService _IAMNCFlowLibService;
        private readonly IIAMCommonService _commonService;
        private static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private static readonly ActivitySource _activitySource = new(nameof(IAMNC3010N01Service));
        private readonly IUserInfoServiceHelper _userInfoServiceHelper;

        public IAMNC3010N01Service(IIAMCommonService commonService, IIAMNCFlowLibService IAMNCFlowLibService, IIAMNC3010N01Repository repository, IIAMNC2010Service iam2010repository, IUserInfoServiceHelper userInfoServiceHelper)
        {
            _commonService = commonService;
            _IAMNCFlowLibService = IAMNCFlowLibService;
            _repository = repository;
            _iam2010repository = iam2010repository;
            _userInfoServiceHelper = userInfoServiceHelper;
        }

        /// <summary>
        /// 取得使用者帳號新增異動審查明細
        /// </summary>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<UserAccountReviewDetailByJointDto>> CustomRoleFunPermissionDetail(string applyNo)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                   "Service-CustomRoleFunPermissionDetail",
                   _nLogger,
                   _activitySource,
                   async () =>
                   {
                       _nLogger.Info("CustomRoleFunPermissionDetail");


                       // 取得審查明細檔 SQL100
                       var applicationDetail = await _IAMNCFlowLibService.GetApplicationDetailByJoint(applyNo);

                       // 取得審查流程紀錄檔 SQL900
                       var reviewRecords = await _IAMNCFlowLibService.GetExmProcLOG(applyNo);

                       // SQL900 查詢審查流程紀錄檔
                       if (reviewRecords.Count <= 0 && reviewRecords == null)
                       {
                           return ApiResponseVM<UserAccountReviewDetailByJointDto>.Fail("查無此申請單號的審查流程記錄檔");
                       }

                       //排除會審
                       var lastReviewreviewRecord = reviewRecords.Where(x => x.ReviewOrder != ReviewFlowKeyEnums.JointReview.GetReviewFlowKey()).ToList();
                       // 取得審查流程紀錄檔內最後一個審查內容
                       var lastReviewStep = lastReviewreviewRecord.LastOrDefault();
                       // 取得目前審查主管資料
                       var thisReviewer = await _IAMNCFlowLibService.GetThisFlowUserInformation(lastReviewStep.ReviewerId, false);

                       if (thisReviewer == null)
                       {
                           var errMsg = $"BPM流程審查階層表查本審查主管資料，請查明後再處理!\n審查主管代號:{lastReviewStep.ReviewerId}";
                           return ApiResponseVM<UserAccountReviewDetailByJointDto>.Ok(errMsg, null);
                       }

                       // 讀取下一個階段主管資料
                       var nextReviewer = await _IAMNCFlowLibService.GetThisFlowUserInformation(thisReviewer.USER_ID, false);
                       if (nextReviewer == null)
                       {
                           var errMsg = $"查無填表人BPM流程審查主管資料，請查明後再處理!\n流程審查主管代號:{nextReviewer}";
                           return ApiResponseVM<UserAccountReviewDetailByJointDto>.Ok(errMsg, null);
                       }

                       // 取得填表人, 使用者, 使用者主管資訊
                       var submitterInfo = await _userInfoServiceHelper.GetUserInfos(
                           new[] { applicationDetail },
                           row => row.SUBMIT_USER_ID ?? string.Empty,
                           row => row.SUBMIT_OU_ID ?? string.Empty,
                           row => row.SUBMIT_BRANCH_CODE ?? string.Empty,
                           UserInfoMapper.MapForm);

                       var applyUserInfo = await _userInfoServiceHelper.GetUserInfos(
                           new[] { applicationDetail },
                           row => row.APPLY_USER_ID ?? string.Empty,
                           row => row.APPLY_OU_ID ?? string.Empty,
                           row => row.APPLY_BRANCH_CODE ?? string.Empty,
                           UserInfoMapper.MapForm);

                       var mgrUserInfo = await _userInfoServiceHelper.GetUserInfos(
                           new[] { applicationDetail },
                           row => row.MGR_USER_ID ?? string.Empty,
                           row => row.APPLY_OU_ID ?? string.Empty,
                           row => row.APPLY_BRANCH_CODE ?? string.Empty,
                           UserInfoMapper.MapForm);

                       var allUserInfos = submitterInfo
                       .Concat(applyUserInfo)
                       .Concat(mgrUserInfo)
                       .GroupBy(x => new { x.UserId, x.OuId, x.BranchCode }) // 避免重複
                       .Select(g => g.First())
                       .ToList();

                       var branchCodeListTasks = _commonService.GetBranchCodeList();
                       var userKindTasks = _commonService.GetUserKindList();
                       var organizationListTasks = _commonService.GetOrganizationList(applicationDetail.SUBMIT_BRANCH_CODE);
                       var reviewOrderListTaks = _commonService.GetExmLevelDropdown();
                       var jonintReviewListTaks = _IAMNCFlowLibService.GetJonintReviewList(applyNo);
                       var systemListTask = _commonService.GetSystemList();
                       var systemId = "MED3";
                       var roleKindTask = _commonService.GetRoleKindList(systemId);
                       var customRoleApplicationDetailTask = _iam2010repository.GetCustomRoleApplicationDetail(applyNo);

                       await Task.WhenAll(branchCodeListTasks, userKindTasks, organizationListTasks, reviewOrderListTaks, jonintReviewListTaks, systemListTask, roleKindTask, customRoleApplicationDetailTask);

                       var branchCodeList = await branchCodeListTasks;
                       var userKindList = await userKindTasks;
                       var organizationList = await organizationListTasks;
                       var reviewOrderList = await reviewOrderListTaks;
                       var jonintReviewList = await jonintReviewListTaks;
                       var systemList = await systemListTask;
                       var roleKindData = await roleKindTask;
                       var customRoleApplicationDetail = await customRoleApplicationDetailTask;

                       var roleKindList = roleKindData
                            .Select(x => new OptionDto { Label = x, Value = x })
                            .ToList();

                       var result = UserAccountReviewDetailByJointMapper.MapFrom(applicationDetail, reviewRecords, allUserInfos, thisReviewer, jonintReviewList, organizationList);

                       if (result.ThisReviewOrder == ReviewFlowKeyEnums.JointReview.GetReviewFlowKey())
                       {
                           result.ThisReviewOrderName = "會辦審查";
                       }
                       else
                       {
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
                       result.FunctionList = customRoleApplicationDetail.Data.FunctionList;
                       //result.CustomRoleApplicationDetail = customRoleApplicationDetail.Data;
                       result.SystemList = systemList;
                       result.RoleKindList = roleKindList;

                       return ApiResponseVM<UserAccountReviewDetailByJointDto>.Ok("Success", result);
                   },
                   "取得使用者帳號新增異動審查明細成功",
                   "取得使用者帳號新增異動審查明細失敗"
               );
            }
            catch (Exception ex)
            {
                return ApiResponseVM<UserAccountReviewDetailByJointDto>.Fail("CustomRoleFunPermissionDetail error" + ex.ToString());
            }
        }

        /// <summary>
        /// 送出使用者帳號新增異動審查結果
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<object>> SubmitCustomRoleFunPermissionDecision(UserAccountReviewDecisionQuery query)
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
                       var userInfo = await _commonService.GetUserInfo(query.ExecUserId);
                       // 取得審查明細檔 SQL100
                       var applicationDetail = await _IAMNCFlowLibService.GetApplicationDetailByJoint(query.ApplyNo);

                       // 取得審查流程紀錄檔 SQL900
                       var reviewRecords = await _IAMNCFlowLibService.GetExmProcLOG(query.ApplyNo) ?? new List<ReviewStepDto>();

                       //排除會審
                       var lastReviewreviewRecord = reviewRecords.Where(x => x.ReviewOrder != ReviewFlowKeyEnums.JointReview.GetReviewFlowKey()).ToList();
                       var lastReviewStep = lastReviewreviewRecord.LastOrDefault();
                       var thisReviewer = await _IAMNCFlowLibService.GetThisFlowUserInformation(lastReviewStep.ReviewerId, false);
                       var userid = query.ThisReviewOrder == ReviewFlowKeyEnums.JointReview.GetReviewFlowKey() ? lastReviewStep.ReviewerId : thisReviewer.USER_ID;
                       var nextReviewer = await _IAMNCFlowLibService.GetThisFlowUserInformation(userid, false);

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
                           NextReviewerId = nextReviewOrder.Order == ReviewFlowKeyEnums.JointReview.GetReviewFlowKey() ? "NA" : nextReviewer?.USER_ID,
                           //

                           //
                           ThisExecReviewerId = userInfo.UserId,
                           ThisExecReviewOuId = userInfo.OuId,
                           ThisExecBranchCode = userInfo.BranchCode,

                           TxtSourseID = sourceId,
                           SendHigherApproval = query.SelfApprovalMark == "Y" ? "Y" : "N",
                           LoginUserId = query.ExecUserId, // 實際登入者ID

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

                       var customRoleApplicationDetail = await _iam2010repository.GetCustomRoleApplicationCore(query.ApplyNo);

                       var submitResult = await _repository.UserAccountReviewDetailDecision(dto, applicationDetail, query, customRoleApplicationDetail, loginUserId);

                       if (query.ThisReviewOrder == ReviewFlowKeyEnums.JointReview.GetReviewFlowKey())
                           return ApiResponseVM<object>.Ok("Success", new { isSuccess = submitResult, isFlowClose });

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

                       return ApiResponseVM<object>.Fail("送出自訂角色與功能權利申請審查結果失敗");

                   },
                   "送出自訂角色與功能權利申請審查結果成功",
                   "送出自訂角色與功能權利申請審查結果失敗"
                );

                return result;
            }
            catch (Exception ex)
            {
                return ApiResponseVM<object>.Fail("UserAccountReviewDetailDecision error" + ex.ToString());
            }
        }
    }
}
