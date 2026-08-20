using Med3Core.IAMNC.Business.EF.Mappers;
using Med3Core.IAMNC.Business.EF.Mappers.Common;
using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC1060;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC2050;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.IAMNC1060;
using Med3Core.IAMNC.Business.Queries.IAMNC2050;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain;
using Med3Core.IAMNC.Domain.Entity;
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
    public class IAMNC2050N01Service: IIAMNC2050Service
    {
        private readonly IIAMNCApplyFlowService _IAMNCFlowLib;
        private readonly IIAMCommonService _commonService;
        private readonly IIAMNC2050N01Repository _repository;
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private static readonly ActivitySource _activitySource = new("IAMNC2050N01Service");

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
        public IAMNC2050N01Service(IIAMCommonService commonService, IIAMCommonService IAMCommonService, IIAMCommonRepository IAMCommon, IIAMNC2050N01Repository repository, IOracleDbContext oracleContext
            ,IIAMNCApplyFlowService IAMNCApplyFlow)
        {
            _commonService = commonService;
            _repository = repository;
            _IAMNCFlowLib = IAMNCApplyFlow;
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
                    "IAMNC2050 InitData 完成",
                    "IAMNC2050 InitData 失敗"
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
        /// 取得同單位使用者
        /// </summary>
        public async Task<ApiResponseVM<PagedEntityResult<UserSameOuid1060Dto>>> GetUsersOfSameUnitByUnit(IAMNC2050QueryUnitDto query)
        {
            using var activity = _activitySource.StartActivity("Service-GetUsers");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetUsers",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetUsers");

                        var usersOfSameUnit = await _repository.GetUsersAsync(query);
                        if (usersOfSameUnit == null || usersOfSameUnit.TotalCount == 0)
                        {
                            return ApiResponseVM<PagedEntityResult<UserSameOuid1060Dto>>.Ok("查無相關資料", null);
                        }

                        return ApiResponseVM<PagedEntityResult<UserSameOuid1060Dto>>.Ok("Success", usersOfSameUnit);
                    },
                    "取得 2050 同單位使用者資料完成",
                    "取得 2050同單位使用者資料失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "GetUsers 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// 新增複製他人權限申請
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<ApprovalSuccessResponse>> InserCopyPermissions(InsertCopyPermissionsDto requestDto, LoginContext loginContext)
        {
            try
            {
                var userInfo = await _IAMNCFlowLib.GetThisFlowUserInformation(requestDto.CreateUser, true);

                requestDto.ApproLevel = userInfo.APPRO_LEVEL;

                // 取得申請單號
                string applyNo = await _IAMNCFlowLib.GetApplNo(requestDto.FormType, requestDto.ApplyType, requestDto.AgentBranchCode);

                // 建立流程參數
                var flowParameter = await _IAMNCFlowLib.BuildReviewFlowParameter(requestDto, applyNo);

                string sourceId = GetType().Name.Length >= 9 ? GetType().Name.Substring(0, 9) : GetType().Name;
                flowParameter.TxtSourseID = sourceId;
                flowParameter.MultiUserMark = requestDto.ApplyUserId.Split(new[] { ';', '；' }, StringSplitOptions.RemoveEmptyEntries).Length > 1;
                flowParameter.ReviewOuId = requestDto.ApplyOuId;
                flowParameter.ReviewBranchCode = requestDto.AgentBranchCode;
                flowParameter.FormType = requestDto.FormType;

                // 驗證流程是否可行              　
                var simProcess = await _IAMNCFlowLib.ValidateApplyWorkflowPath(flowParameter.CreateUser, 5);
                if (!simProcess.IsValid)
                {
                    return ApiResponseVM<ApprovalSuccessResponse>.Fail("本申請單流程無法找到決行主管");
                    //$"申請單流程在第 {step} 關主管: {mgrNode.UserName}({mgrNode.UserId}), 層級:{mgrNode.ApproLevel}"
                }

                // 新增申請單及寫入 IAMCO_APPLY_PERM_COPY
                var insertResult = await _repository.InserCopyPermissions(applyNo, requestDto, flowParameter, loginContext);

                if (insertResult)
                {
                    // 發信通知

                    string errorMsg = string.Empty;
                    var result = await _IAMNCFlowLib.SendReviewMail(applyNo, flowParameter, errorMsg);

                    // 發信這段先註解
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
                    }

                    ApprovalSuccessResponse response = new ApprovalSuccessResponse()
                    {
                        ApplyNo = applyNo,
                        ThisFlowOrder = flowParameter.ThisReviewOrder,
                        ThisFlowOrderName = thisFlowOrderName
                    };

                    return ApiResponseVM<ApprovalSuccessResponse>.Ok("Success", response);
                }

                return ApiResponseVM<ApprovalSuccessResponse>.Fail("複製他人權限申請申請失敗");
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "2050 InserCopyPermissions 發生例外: {0}", ex.ToString());
                return ApiResponseVM<ApprovalSuccessResponse>.Fail("新增申請單失敗 : " + ex.Message);
            }
        }
    }
}
