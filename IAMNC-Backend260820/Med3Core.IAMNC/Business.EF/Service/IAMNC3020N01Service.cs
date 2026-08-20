using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.EF.Mappers;
using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain.Enums;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Log.Common.Logging;
using NLog;
using System.Diagnostics;

namespace Med3Core.IAMNC.Business.EF.Service
{
    public class IAMNC3020N01Service : IIAMNC3020Service
    {
        private readonly IIAMNC3020N01Repository _repository;
        private readonly IIAMNCFlowLibService _IAMNCFlowLibService;
        private readonly IIAMCommonService _commonService;
        private static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private static readonly ActivitySource _activitySource = new(nameof(IAMNC3020N01Service));

        public IAMNC3020N01Service(IIAMCommonService commonService, IIAMNCFlowLibService IAMNCFlowLibService, IIAMNC3020N01Repository repository)
        {
            _commonService = commonService;
            _IAMNCFlowLibService = IAMNCFlowLibService;
            _repository = repository;
        }

        public async Task<ApiResponseVM<PermissionReviewDetailDto>> GetPermissionReviewDetail(string applyNo, LoginContext loginContext)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                   "Service-GetPermissionReviewDetail",
                   _nLogger,
                   _activitySource,
                   async () =>
                   {
                       _nLogger.Info("GetPermissionReviewDetail");

                       var (applicationDetail, appliedRoles, appliedUsers, reviewRecords) = await GetReviewDetailDataAsync(applyNo);

                       // SQL900 查詢審查流程紀錄檔*
                       if (reviewRecords.Count <= 0 && reviewRecords == null)
                       {
                           return ApiResponseVM<PermissionReviewDetailDto>.Fail("查無此申請單號的審查流程記錄檔");
                       }

                       var lastReviewStep = reviewRecords.LastOrDefault();
                       var thisReviewer = await _IAMNCFlowLibService.GetThisFlowUserInformation(lastReviewStep.ReviewerId, false);

                       if (thisReviewer == null)
                       {
                           var errMsg = $"BPM流程審查階層表查本審查主管資料，請查明後再處理!\n審查主管代號:{lastReviewStep.ReviewerId}";
                           return ApiResponseVM<PermissionReviewDetailDto>.Ok(errMsg, null);
                       }

                       // 讀取下一個階段主管資料
                       var nextReviewerTask = _IAMNCFlowLibService.GetThisFlowUserInformation(thisReviewer.USER_ID, false);

                       if (nextReviewerTask == null)
                       {
                           var errMsg = $"查無填表人BPM流程審查主管資料，請查明後再處理!\n流程審查主管代號";
                           return ApiResponseVM<PermissionReviewDetailDto>.Ok(errMsg, null);
                       }

                       var branchCodeListTask = _commonService.GetBranchCodeList();
                       var systemCodeListTask = _commonService.GetSystemList();
                       var reviewOrderListTaks = _commonService.GetExmLevelDropdown();

                       await Task.WhenAll(systemCodeListTask, branchCodeListTask, nextReviewerTask, reviewOrderListTaks);

                       var systemCodeList = await systemCodeListTask;
                       var branchCodeList = await branchCodeListTask;
                       var nextReviewer = await nextReviewerTask;
                       var reviewOrderList = await reviewOrderListTaks;
                       var result = PermissionReviewDetailMapper.MapFrom(applicationDetail, appliedRoles, appliedUsers, reviewRecords, thisReviewer);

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
                       result.SystemCodeList = systemCodeList;
                       result.BranchCodeList = branchCodeList;

                       return ApiResponseVM<PermissionReviewDetailDto>.Ok("Success", result);
                   },
                   "完成取得使用者資訊成功",
                   "取得使用者資訊發生失敗"
               );
            }
            catch (Exception ex)
            {
                return ApiResponseVM<PermissionReviewDetailDto>.Fail("GetPermissionReviewDetail error" + ex.Message);
            }
        }


        /// <summary>
        /// 送出權限申請單決定
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<object>> SubmitPermissionReviewDecision(SubmitReviewDecisionQuery query, LoginContext loginContext)
        {
            try
            {
                var result = await TraceHelper.Log_RunWithTracingAndLogAsync(
                   "Service-SubmitPermissionReviewDecision",
                   _nLogger,
                   _activitySource,
                   async () =>
                   {
                       _nLogger.Info("SubmitPermissionReviewDecision");

                       var (applicationDetail, appliedRoles, appliedUsers, reviewRecords) = await GetReviewDetailDataAsync(query.ApplyNo);

                       var lastReviewStep = reviewRecords.LastOrDefault();
                       var thisReviewer = await _IAMNCFlowLibService.GetThisFlowUserInformation(lastReviewStep.ReviewerId, false);
                       var nextReviewer = await _IAMNCFlowLibService.GetThisFlowUserInformation(thisReviewer.USER_ID, false);
                       var execReviewer = await _IAMNCFlowLibService.GetThisFlowUserInformation(loginContext.UserId, false);
                       //依照主管流程組織階層別，判斷下一流層階段別
                       var nextReviewOrder = _IAMNCFlowLibService.GetNextReviewOrder(applicationDetail.JOINT_REVIEW_MARK == "Y", query.ThisReviewOrder, thisReviewer.ORG_LEVEL_ID, nextReviewer.ORG_LEVEL_ID);
                       string sourceId = GetType().Name.Length >= 9 ? GetType().Name.Substring(0, 9) : GetType().Name;

                       var dto = new ReviewFlowCtrl
                       {
                           // 申請/流程基本資訊
                           ApplyNo = query.ApplyNo,
                           FormType = applicationDetail.FORM_TYPE,
                           ApplyType = applicationDetail.APPLY_TYPE,
                           SubmitterId = applicationDetail.SUBMIT_USER_ID,
                           ApplyerId = applicationDetail.USER_ID,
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
                           NextReviewerId = nextReviewer.USER_ID,
                           NextStepNo = nextReviewOrder.StepNo,

                           //
                           ThisExecReviewerId = execReviewer.USER_ID,
                           ThisExecReviewOuId = execReviewer.HR_OU_ID,
                           ThisExecBranchCode = execReviewer.BRANCH_CODE,

                           TxtSourseID = sourceId,
                           SendHigherApproval = query.SelfApprovalMark == "Y" ? "Y" : "N",
                           LoginUserId = execReviewer.USER_ID, // 實際登入者ID

                           // 決定相關
                           ReviewComment = query.ReviewComment,
                           DecideMark = query.DecideMark,
                           UserRoleBranchCode = applicationDetail.USER_ROLE_BRANCH_CODE
                       };

                       bool isFlowClose = false;

                       if (query.SelfApprovalMark == "N" && query.ThisReviewOrder == "B1" && query.DecideMark == "1") //送上級主管決行
                       {
                           dto.DecideMark = "H";
                       }

                       if (query.DecideMark == "2" || query.DecideMark == "3")
                       {
                           isFlowClose = true;
                       }
                       else if (query.SelfApprovalMark == "Y" && query.ThisReviewOrder == "B1" && query.DecideMark == "1")
                       {
                           isFlowClose = true;
                           dto.DecideMark = query.DecideMark;
                       }

                       // 流程結束-結案處理
                       if (isFlowClose)
                       {
                           dto.NextReviewOrder = "Z";
                           dto.NextStepNo = "99";
                           dto.NextReviewerId = null;
                           dto.NextReviewerName = null;
                           dto.NextReviewOuId = null;
                           dto.NextReviewOuName = null;
                           dto.NextReviewOrgLevelId = null;
                           dto.NextReviewOrgName = null;
                       }

                       var submitResult = await _repository.SubmitPermissionReviewDecision(dto, query.SystemId, appliedUsers, query.SelectedRoleList);

                       //await _IAMNCFlowLibService.UpdateReviewFlowCtrl(transaction, dto);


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

                       return ApiResponseVM<object>.Fail("送出權限申請單決定失敗");

                   },
                   "送出權限申請單決定成功",
                   "送出權限申請單決定失敗"
                );

                return result;
            }
            catch (Exception ex)
            {
                return ApiResponseVM<object>.Fail("SubmitPermissionReviewDecision error" + ex.ToString());
            }
        }


        private async Task<(ApplicationDetailEntity applicationDetail,
                   List<AppliedRolesEntity> appliedRoles,
                   List<AppliedUsersEntity> appliedUsers,
            List<ReviewStepDto> reviewRecords)>
            GetReviewDetailDataAsync(string applyNo)
        {
            var applicationDetail = await _IAMNCFlowLibService.GetApplicationDetailByKey(applyNo);
            var appliedRoles = (await _IAMNCFlowLibService.GetAppliedRolesByKey(applyNo))?.ToList() ?? new List<AppliedRolesEntity>();
            var appliedUsers = (await _IAMNCFlowLibService.GetAppliedUsersByKey(applyNo))?.ToList() ?? new List<AppliedUsersEntity>();
            var reviewRecords = await _IAMNCFlowLibService.GetExmProcLOG(applyNo) ?? new List<ReviewStepDto>();
            return (applicationDetail, appliedRoles, appliedUsers, reviewRecords);
        }

    }
}