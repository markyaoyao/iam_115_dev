using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.EF.Mappers;
using Med3Core.IAMNC.Business.EF.Mappers.Common;
using Med3Core.IAMNC.Business.EF.Service.ApplyFlow;
using Med3Core.IAMNC.Business.EF.Service.ReviewFlow;
using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.ApplyFlowDtos;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC2050;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC3031;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC3050;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain.Enums;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Log.Common.Logging;
using NLog;
using System.Diagnostics;
using static Med3Core.IAMNC.Business.Models.ApplyFlowDtos.ApplyPayloadDto;

namespace Med3Core.IAMNC.Business.EF.Service
{
    public class IAMNC3050N01Service: IIAMNC3050Service
    {
        private readonly IIAMNC3050N01Repository _repository;
        private readonly IIAMNCApplyFlowService _IAMNCApplyFlowService;
        private readonly IIAMCommonService _commonService;
        private static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private static readonly ActivitySource _activitySource = new(nameof(IAMNC3050N01Service));
        private readonly IUserInfoServiceHelper _userInfoServiceHelper;

        public IAMNC3050N01Service(IIAMCommonService commonService, IIAMNCApplyFlowService IAMNCFlowLibService, IIAMNC3050N01Repository repository, IUserInfoServiceHelper userInfoServiceHelper)
        {
            _commonService = commonService;
            _IAMNCApplyFlowService = IAMNCFlowLibService;
            _repository = repository;
            _userInfoServiceHelper = userInfoServiceHelper;
        }

        /// <summary>
        /// 初始化頁面資料
        /// </summary>
        public async Task<ApiResponseVM<InitData2050Dto>> InitData(LoginContext loginContext)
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

                        // 取得組織單位清單
                        var organizationListTask = _commonService.GetOrganizationList(loginContext.BranchCode);
                        // 取得系統列表
                        var systemListTask = _commonService.GetSystemList();

                        await Task.WhenAll(organizationListTask, systemListTask);

                        var organizationList = await organizationListTask;
                        var systemList = await systemListTask;

                        var result = new InitData2050Dto()
                        {
                            OrganizationList = organizationList,
                            SystemList = systemList,
                        };

                        return ApiResponseVM<InitData2050Dto>.Ok("Success", result);
                    },
                    "IAMNC3050 InitData 完成",
                    "IAMNC3050 InitData 失敗"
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
        /// 取得複製他人權限申請單明細
        /// </summary>
        /// <param name="applyNo"></param>
        public async Task<ApiResponseVM<ApplyPayload<PermissionReviewCopyBody>>> CopyPermissionDetail(string applyNo)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                   "Service-3050-GetPermissionReviewDetail",
                   _nLogger,
                   _activitySource,
                   async () =>
                   {
                       _nLogger.Info("3050-GetPermissionReviewDetail");

                       if (string.IsNullOrEmpty(applyNo))
                       {
                           return ApiResponseVM<ApplyPayload<PermissionReviewCopyBody>>.Fail("申請單號不可為空");
                       }

                       // 取得審查明細檔 SQL100                       
                       var applyCtrl = await _IAMNCApplyFlowService.GetApplyReviewFlowCtrl(applyNo);

                       if (applyCtrl == null)
                       {
                           return ApiResponseVM<ApplyPayload<PermissionReviewCopyBody>>.NotFound($"查無此申請單號{applyNo}");
                       }

                       // 取得審查流程紀錄檔 
                       var reviewRecords = await _IAMNCApplyFlowService.GetExmProcLOG(applyNo) ?? new List<ApplyFlowCtrlDto>();

                       // 查詢審查流程紀錄檔
                       if (reviewRecords.Count <= 0 && reviewRecords == null)
                       {
                           return ApiResponseVM<ApplyPayload<PermissionReviewCopyBody>>.NotFound($"查無此申請單號的審查流程記錄檔{applyNo}");
                       }


                     var appliedRoles = (await _IAMNCApplyFlowService.GetAppliedRolesByKey(applyNo))?.ToList() ?? new List<AppliedRolesEntity>();
                      
                     var appliedUsers = (await _IAMNCApplyFlowService.GetAppliedUsersByKey(applyNo))?.ToList() ?? new List<AppliedUsersEntity>();



                   // 取得 複製他人權限申請檔 
                   var applyUserDetail = await _repository.GetApplyPermCopy(applyNo);
                       if (applyUserDetail == null)
                       {
                           return ApiResponseVM<ApplyPayload<PermissionReviewCopyBody>>.NotFound($"查無此使用者申請資料{applyNo}");
                       }

                      // applyUserDetail.ReviewRecords = reviewRecords;

                       // 取得審查流程紀錄檔內最後一個審查內容
                       var lastReviewStep = reviewRecords.OrderBy(x => x.StepNo).LastOrDefault();

                       // 取得目前審查人員的資料,此表單的MGR_ID
                       var thisReviewer = await _IAMNCApplyFlowService.GetThisFlowUserInformation(applyCtrl.NextReviewId, false);

                       // 讀取下一個階段主管資料
                       var nextReviewer = await _IAMNCApplyFlowService.GetThisFlowUserInformation(thisReviewer.USER_ID, false);
                       if (nextReviewer == null)
                       {
                           var errMsg = $"查無填表人BPM流程審查主管資料，請查明後再處理!\n流程審查主管代號:{nextReviewer}";
                           return ApiResponseVM<ApplyPayload<PermissionReviewCopyBody>>.NotFound(errMsg, null);
                       }
                       var branchCodeListTask = _commonService.GetBranchCodeList();
                       var systemCodeListTask = _commonService.GetSystemList();
                       var reviewOrderListTaks = _commonService.GetExmLevelDropdown();
                       
                       UsersOfSameUnitByQuery query = new UsersOfSameUnitByQuery
                       {
                           branchCode = applyCtrl.AgentBranchCode,
                           orgOuID = [applyCtrl.AgentOuId],
                           submitBranchCode = applyCtrl.AgentBranchCode
                       };

                       var copyUserListTaks = _commonService.GetUsersOfSameUnitByUnit(query);

                       await Task.WhenAll(systemCodeListTask, branchCodeListTask, reviewOrderListTaks, copyUserListTaks);

                       var branchCodeList = await branchCodeListTask;
                       var systemCodeList = await systemCodeListTask;
                       var reviewOrderList = await reviewOrderListTaks;
                       var copyUserList = await copyUserListTaks;
                        
                       // 設定審查階段顯示名稱
                       string thisReviewOrderName;
                       if (applyCtrl.ThisReviewOrder == ReviewFlowKeyEnums.JointReview.GetReviewFlowKey())
                       {
                           thisReviewOrderName = "會辦審查中";
                       }
                       else
                       {
                           var orderInfo = reviewOrderList?.FirstOrDefault(r => r.Value == applyCtrl.ThisReviewOrder);
                           thisReviewOrderName = orderInfo != null ? $"{orderInfo.Label}審查中" : "審查中";
                       }

                       var contents = new PermissionReviewCopyBody
                       {
                           ApplyUser= applyUserDetail,
                           BranchCodeList = branchCodeList,
                           SystemCodeList = systemCodeList,
                           ReviewOrderList = reviewOrderList,
                           CopyUserList = copyUserList,
                           AppliedRoles = appliedRoles,
                           AppliedUsers = appliedUsers,
                           ApplyPermCopy = applyUserDetail
                       };

                       var payload = new ApplyPayload<PermissionReviewCopyBody>
                       {
                           Header = applyCtrl,
                           Records = reviewRecords,
                           Contents = contents
                       };

                       return ApiResponseVM<ApplyPayload<PermissionReviewCopyBody>>.Ok("Success", payload);
                   },
                   "3050 取得申請單 成功",
                   "3050 取得申請單 失敗"
               );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "3050-GetPermissionReviewDetail 發生例外: {0}", ex.ToString());
                return ApiResponseVM<ApplyPayload<PermissionReviewCopyBody>>.Fail("3050-GetPermissionReviewDetail error" + ex.Message);
            }
        }

        
 
    }
}
