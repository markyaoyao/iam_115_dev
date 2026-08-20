using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.EF.Mappers;
using Med3Core.IAMNC.Business.EF.Mappers.Common;
using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.ApplyFlowDtos;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC3031;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.IAMNC1050;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain.Entity.IAMNC1050;
using Med3Core.IAMNC.Domain.Enums;
using Med3Core.IAMNC.Infrastructure;
using Med3Core.IAMNC.Infrastructure.Helpers;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Infrastructure.Models;
using Med3Core.IAMNC.Repository;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Log.Common.Logging;
using NLog;
using System.Diagnostics;
using static Med3Core.IAMNC.Business.Models.ApplyFlowDtos.ApplyPayloadDto;
using static Med3Core.IAMNC.Business.Models.Common.ErrorCodes;
using static Med3Core.IAMNC.Infrastructure.Models.BatchApprovalModels;

namespace Med3Core.IAMNC.Business.EF.Service
{
    public class IAMNC3031N01Service : IIAMNC3031Service
    {
        private readonly IIAMNC3031N01Repository _repository;
        private readonly IIAMNCApplyFlowService _IAMNCApplyFlowService;
        private readonly IIAMNC1050Service _IAMNC1050Service;
        private readonly IIAMCommonService _commonService;
        private static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private static readonly ActivitySource _activitySource = new(nameof(IAMNC3030N01Service));
        private readonly IUserInfoServiceHelper _userInfoServiceHelper;

        public IAMNC3031N01Service(IIAMCommonService commonService, IIAMNC1050Service IAMNC1050Service, IIAMNCApplyFlowService IAMNCApplyFlowService, IIAMNC3031N01Repository repository, IUserInfoServiceHelper userInfoServiceHelper)
        {
            _commonService = commonService;
            _IAMNCApplyFlowService = IAMNCApplyFlowService;
            _repository = repository;
            _userInfoServiceHelper = userInfoServiceHelper;
            _IAMNC1050Service= IAMNC1050Service;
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
        public async Task<ApiResponseVM<ApplyPayload<UserAccountApplyBody>>> UserAccountReviewDetailQuery(string applyNo)   //UserAccountApplyDetailDto
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                   "Service-UserAccountApplyDetailQuery",
                   _nLogger,
                   _activitySource,
                   async () =>
                   {
                       _nLogger.Info("UserAccountApplyDetailQuery");

 
                     
                       // 取得審查明細檔 SQL100                       
                       var applyCtrl = await _IAMNCApplyFlowService.GetApplyReviewFlowCtrl(applyNo);

                       if ( applyCtrl == null)
                       {
                           return ApiResponseVM<ApplyPayload<UserAccountApplyBody>>.NotFound($"查無此申請單號{applyNo}");
                       } 

                       // 取得審查流程紀錄檔 
                       var reviewRecords = await _IAMNCApplyFlowService.GetExmProcLOG(applyNo) ?? new List<ApplyFlowCtrlDto>(); //<ApplyStepDto>();

                       // 查詢審查流程紀錄檔
                       if (reviewRecords.Count <= 0 && reviewRecords == null)
                       {
                           return ApiResponseVM<ApplyPayload<UserAccountApplyBody>>.NotFound($"查無此申請單號的審查流程記錄檔{applyNo}");
                       }

                       // 取得審查USER的明細檔 
                       var applyUserDetail = await _IAMNCApplyFlowService.GetApplyReviewUser(applyNo);
                       if (applyUserDetail.Count <= 0 && applyUserDetail == null)
                       {
                           return ApiResponseVM<ApplyPayload<UserAccountApplyBody>>.NotFound($"查無此使用者申請資料{applyNo}");
                       }

                       // 取得審查流程紀錄檔內最後一個審查內容
                       var lastReviewStep = reviewRecords.OrderBy(x => x.StepNo).LastOrDefault();
                        
                       if( applyCtrl.FlowStatus !="9" && applyCtrl.NextReviewId==null)
                       {
                           var errMsg = $"查無下一階段審查主管資料，請查明後再處理!\n審查代號:{applyCtrl.ReviewUserId}";
                           return ApiResponseVM<ApplyPayload<UserAccountApplyBody>>.NotFound(errMsg, null);
                       }

                       // 取得目前審查人員的資料,此表單的MGR_ID
                       var thisReviewer = await _IAMNCApplyFlowService.GetThisFlowUserInformation(applyCtrl.NextReviewId, false);
                       

                       // 讀取下一個階段主管資料
                       var nextReviewer = await _IAMNCApplyFlowService.GetThisFlowUserInformation(thisReviewer.USER_ID, false);
                       if (nextReviewer == null)
                       {
                           var errMsg = $"查無填表人BPM流程審查主管資料，請查明後再處理!\n流程審查主管代號:{nextReviewer}";
                           return ApiResponseVM<ApplyPayload<UserAccountApplyBody>>.NotFound(errMsg, null);
                       }

                        

                       var branchCodeListTasks = _commonService.GetBranchCodeList();
                       var userKindTasks = _commonService.GetUserKindList();
                       var organizationListTasks = _commonService.GetOrganizationList(applyUserDetail[0].BRANCH_CODE);
                       var reviewOrderListTaks = _commonService.GetExmLevelDropdown();
                       var printerGroupListTask = _commonService.GetPrinterGroupList(applyUserDetail[0].BRANCH_CODE);

                       await Task.WhenAll(branchCodeListTasks, userKindTasks, organizationListTasks, reviewOrderListTaks, printerGroupListTask);

                       if(applyCtrl.ThisReviewOrder == ReviewFlowKeyEnums.JointReview.GetReviewFlowKey())
                       {
                           applyCtrl.ThisReviewOrder = "會辦審查中";
                       }
                       else
                       {

                           applyCtrl.ThisReviewOrder = "審查中";
                       }

                       var Contents = new UserAccountApplyBody
                       {                            
                           ApplyUsers= applyUserDetail,
                           BranchCodeList = await branchCodeListTasks,
                           UserKindList = await userKindTasks,
                           OrganizationList = await organizationListTasks,
                           ReviewOrderList = await reviewOrderListTaks,
                           PrinterGroupList = await printerGroupListTask
                       };

                       var payload = new ApplyPayload<UserAccountApplyBody>
                       {
                           Header  = applyCtrl, 
                           Records = reviewRecords,
                           Contents = Contents
                       };

                         
 
                       return ApiResponseVM< ApplyPayload<UserAccountApplyBody>>.Ok("Success", payload);
                   },
                   "取得使用者帳號新增異動審查明細成功",
                   "取得使用者帳號新增異動審查明細失敗"
               );
            }
            catch (Exception ex)
            {
                return ApiResponseVM< ApplyPayload<UserAccountApplyBody>>.Fail("UserAccountApplyDetailQuery error" + ex.ToString());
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

                       // 取得審查明細檔  :共用 
                       var applicationDetail = await _IAMNCApplyFlowService.GetApplyReviewFlowCtrl(query.ApplyNo);
                       if ( applicationDetail == null)
                       {
                           var errMsg = $"查無申請表單資料，請查明後再處理!\n申請表單單號:{query.ApplyNo}";
                           return ApiResponseVM<object>.NotFound(errMsg, null);
                       }

                       // 取得審查USER的明細檔 User部分  3031專用
                       var applicationUserDetail = await _IAMNCApplyFlowService.GetApplyReviewUser(query.ApplyNo);
                       if (applicationUserDetail == null)
                       {
                           var errMsg = $"無法取得USER審查資料!\n申請表單單號:{query.ApplyNo}";
                           return ApiResponseVM<object>.NotFound(errMsg, null);
                       }

                       // 取得審查流程紀錄檔  :共用
                       var reviewRecords = await _IAMNCApplyFlowService.GetExmProcLOG(query.ApplyNo) ?? new List<ApplyFlowCtrlDto>();
                       if (reviewRecords == null || reviewRecords.Count==0)
                       {
                           var errMsg = $"無法取得審查流程紀錄檔!\n申請表單單號:{query.ApplyNo}";
                           return ApiResponseVM<object>.NotFound(errMsg, null);
                       }

                       // 取得Log 最後一筆與主表比較setp_no 是否相等,若不相同跳出
                       var lastReviewStep = reviewRecords.OrderBy(x => x.StepNo).LastOrDefault();
                       if (lastReviewStep.StepNo!= applicationDetail.StepNo) 
                       {
                           var errMsg = $"主表單與記錄資料不一致!\n申請表單單號:{query.ApplyNo}";
                           return ApiResponseVM<object>.ValidationFail(errMsg, null);
                       }

                       // 取得目前審查人員的資料,此表單的MGR_ID :共用
                       var thisReviewer = await _IAMNCApplyFlowService.GetThisFlowUserInformation(applicationDetail.NextReviewId, false);

                       if (thisReviewer == null || applicationDetail.NextReviewId == null)
                       {
                           var errMsg = $"查無目前審查主管資料，請查明後再處理!\n流程審查主管代號:{applicationDetail.NextReviewId}";
                           return ApiResponseVM<object>.NotFound(errMsg, null);
                       }

                       // 重要流程: 取得下一階段審查資料及主要邏輯 :共用                       
                       var newFlowCtrl = await _IAMNCApplyFlowService.GetProcessReviewOrder(applicationDetail, query);

                       LoginContext loginContext = new LoginContext(newFlowCtrl.ReviewUserId, thisReviewer.BRANCH_CODE);

                       
                       if (newFlowCtrl.ReviewMark=="1" && query.ExecUserId== loginContext.UserId ) 
                       {

                        var inserttRes= InsertApplyUser(applicationUserDetail[0], loginContext);

                           if (!inserttRes.Result.Success)
                           {
                               return ApiResponseVM<object>.Fail("使用者資料寫入IAMNC1050系統失敗");
                           }
                       }
                       // 更新資料 APPLY_FLOW 及 Insert APPLY_FLOW_LOG 
                       // 因為 newFlowCtrl 只有寫入下一個UserID 資料不足所以將一開始資料加進來
                       newFlowCtrl.AgentBranchCode= applicationDetail.AgentBranchCode;
                       newFlowCtrl.AgentOuId = applicationDetail.AgentOuId;
                       newFlowCtrl.AgentUserId = applicationDetail.AgentUserId;
                       newFlowCtrl.ApplyDate = applicationDetail.ApplyDate;
                       newFlowCtrl.ApplyDesc = applicationDetail.ApplyDesc;

                       var submitResult = await _repository.UserAccountReviewDetailDecision(newFlowCtrl, applicationDetail, loginContext.UserId);

                       bool isFlowClose = false;
                       if (newFlowCtrl.FlowStatus=="9") isFlowClose=true;
                      
                       if (submitResult)
                       {
                           string errorMsg = string.Empty;
                           // SendReviewMail 有問題  
                           var result = await _IAMNCApplyFlowService.SendReviewMail(query.ApplyNo, newFlowCtrl, errorMsg); 
                           
                           result = 0;
                           if (result != 0)
                           {
                               return ApiResponseVM<object>.Fail(errorMsg, null);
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


        /// <summary>
        /// 送出使用者帳號新增異動審查批次處理
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<BatchOperationResult> BatchUserAccountReviewDetailDecision(UserAccountReviewDecisionQuery query, LoginContext loginContext)
        {
            try
            {
                var result = await TraceHelper.Log_RunWithTracingAndLogAsync(
                   "Service-BatchUserAccountReviewDetailDecision",
                   _nLogger,
                   _activitySource,
                   async () =>
                   {
                       _nLogger.Info("BatchUserAccountReviewDetailDecision");

                       // 取得審查明細檔  :共用 
                       var applicationDetail = await _IAMNCApplyFlowService.GetApplyReviewFlowCtrl(query.ApplyNo);
                       if (applicationDetail == null)
                       {
                           var errMsg = $"查無申請表單\n單號:{query.ApplyNo}";
                           return new BatchOperationResult { Success = false, ErrorMsg = errMsg };
                       }

                       // 取得審查USER的明細檔 User部分  3031專用
                       var applicationUserDetail = await _IAMNCApplyFlowService.GetApplyReviewUser(query.ApplyNo);
                       if (applicationUserDetail == null)
                       {
                           var errMsg = $"無法取得USER審查資料!\n單號:{query.ApplyNo}";
                           return new BatchOperationResult { Success = false, ErrorMsg = errMsg };
                       }

                       // 取得審查流程紀錄檔  :共用
                       var reviewRecords = await _IAMNCApplyFlowService.GetExmProcLOG(query.ApplyNo) ?? new List<ApplyFlowCtrlDto>();
                       if (reviewRecords == null || reviewRecords.Count == 0)
                       {
                           var errMsg = $"無法取得審查流程紀錄!\n單號:{query.ApplyNo}";
                           return new BatchOperationResult { Success = false, ErrorMsg = errMsg };
                       }

                       // 取得Log 最後一筆與主表比較setp_no 是否相等,若不相同跳出
                       var lastReviewStep = reviewRecords.OrderBy(x => x.StepNo).LastOrDefault();
                       if (lastReviewStep.StepNo != applicationDetail.StepNo)
                       {
                           var errMsg = $"主表單與記錄資料不一致!\n單號:{query.ApplyNo}";
                           return new BatchOperationResult { Success = false, ErrorMsg = errMsg };
                       }

                       // 取得目前審查人員的資料,此表單的MGR_ID :共用
                       var thisReviewer = await _IAMNCApplyFlowService.GetThisFlowUserInformation(applicationDetail.NextReviewId, false);

                       if (thisReviewer == null || applicationDetail.NextReviewId == null)
                       {
                           var errMsg = $"查無目前審查主管資料!\n主管代號:{applicationDetail.NextReviewId}";
                           return new BatchOperationResult { Success = false, ErrorMsg = errMsg };
                       }

                       // 重要流程: 取得下一階段審查資料及主要邏輯 :共用                       
                       var newFlowCtrl = await _IAMNCApplyFlowService.GetProcessReviewOrder(applicationDetail, query);
 

                       if (newFlowCtrl.DecideMark == "1" && query.ExecUserId == loginContext.UserId)
                       {

                           var inserttRes = InsertApplyUser(applicationUserDetail[0], loginContext);

                           if (!inserttRes.Result.Success)
                           {
                               return new BatchOperationResult { Success = false, ErrorMsg = "使用者資料寫入IAMNC1050系統失敗" };
                           }
                       }
                       // 更新資料 APPLY_FLOW 及 Insert APPLY_FLOW_LOG :3031專用


                       var submitResult = await _repository.UserAccountReviewDetailDecision(newFlowCtrl, applicationDetail, loginContext.UserId);

                       bool isFlowClose = false;
                       if (newFlowCtrl.FlowStatus == "9") isFlowClose = true;

                       if (submitResult)
                       {
                           string errorMsg = string.Empty;
                           // SendReviewMail 有問題  
                           var mailResult = await _IAMNCApplyFlowService.SendReviewMail(query.ApplyNo, newFlowCtrl, errorMsg);

                           mailResult = 0;
                           if (mailResult != 0)
                           {
                               return new BatchOperationResult { Success = false, ErrorMsg = errorMsg };
                           }
                           else
                           {
                               return new BatchOperationResult { Success = true, ErrorMsg = string.Empty, Data = new { isSuccess = mailResult, isFlowClose } };
                           }
                       }

                       return new BatchOperationResult { Success = false, ErrorMsg = "送出使用者帳號新增異動審查結果失敗" };

                   },
                   "送出使用者帳號新增異動審查結果成功",
                   "送出使用者帳號新增異動審查結果失敗"
                );

                return result;
            }
            catch (Exception ex)
            {
                return new BatchOperationResult { Success = false, ErrorMsg = $"BatchUserAccountReviewDetailDecision error: {ex.Message}" };
            }
        }



        #region 將使用者資料寫入IAMNC1050系統

        /// <summary>
        /// 新增使用者
        /// </summary>
        public async Task<ApiResponseVM<bool>> InsertApplyUser(ApplyAppliedUsersEntity userEntity, LoginContext loginContext)
        {
            using var activity = _activitySource.StartActivity("Service-InsertApplyUser");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-InsertApplyUser",
                    _nLogger,
                    _activitySource,
                    (Func<Task<ApiResponseVM<bool>>>)(async () =>
                    {
                        _nLogger.Info("InsertApplyUser");

                        userEntity.APP_ID = "IAM";  // 設定應用程式代碼為 IAM
                        var submitUserQuery = new SubmitUserQuery
                        {
                            UserId = userEntity.USER_ID,
                            UserName = userEntity.USER_NAME,
                            PrsnId = userEntity.PRSN_ID,
                            BranchCode = userEntity.BRANCH_CODE,
                            OuId = userEntity.OU_ID,
                            ApproLevel = userEntity.APPRO_LEVEL,
                            MgrId = userEntity.MGR_ID,
                            UserEmail = userEntity.USER_EMAIL,
                            UserKind = userEntity.USER_KIND,
                            PrinterGroup = userEntity.PRINTER_GROUP,
                            PinCode = userEntity.PIN_CODE,
                            Password = userEntity.PSWD,
                            UserAppList = new List<UserApp>
                            {
                                new UserApp
                                {
                                    UserId = userEntity.USER_ID,
                                    ApId = userEntity.APP_ID,
                                    ValidSDate = userEntity.VALID_S_DATE,
                                    ValidEDate = userEntity.VALID_E_DATE,
                                    WListMark = userEntity.WLIST_MARK ?? "N",
                                    WListSDate = userEntity.WLIST_S_DATE,
                                    WListEDate = userEntity.WLIST_E_DATE
                                   
                                }
                            }
                        };

                        var result = await _IAMNC1050Service.InsertUser(submitUserQuery, loginContext);

                        if (!result.Success)
                        {
                            return result;
                        }

                        _nLogger.Info("新增使用者成功: {UserId}", submitUserQuery.UserId);

                        return result;
                    }),
                    "新增使用者資料完成",
                    "新增使用者資料失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "InsertApplyUser 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        #endregion

    }
}
