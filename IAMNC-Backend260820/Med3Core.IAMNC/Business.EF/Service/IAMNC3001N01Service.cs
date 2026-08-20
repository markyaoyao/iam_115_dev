using DnsClient.Protocol;
using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.EF.Mappers;
using Med3Core.IAMNC.Business.EF.Mappers.Common;
using Med3Core.IAMNC.Business.EF.Service.ReviewFlow;
using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC3001;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Business.Queries.IAMNC2040;
using Med3Core.IAMNC.Business.Queries.IAMNC2060;
using Med3Core.IAMNC.Business.Queries.IAMNC3001;
using Med3Core.IAMNC.Business.Queries.IAMNC4020;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain.Entity.IAMNC2040;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.IAMNC.Repository.ReviewFlow;
using Med3Core.Log.Common.Logging;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using static Med3Core.IAMNC.Business.Models.Common.ErrorCodes;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Med3Core.IAMNC.Business.EF.Service
{
    public class IAMNC3001N01Service : IIAMNC3001Service
    {
        private readonly IIAMNCFlowLibRepository _IAMNCFlowLibRepository;
        private readonly IIAMNCFlowLibService _IAMNCFlowLib;
        private readonly IIAMCommonService _commonService;
        private readonly IUserInfoServiceHelper _userInfoServiceHelper;
        private readonly IIAMNC3001N01Repository _repository;
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private static readonly ActivitySource _activitySource = new("IAMNC3001N01Service");
        private readonly IDateExtentions _dateExtentions;

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="commonService">IAM共用服務介面</param>
        /// <param name="IAMNCFlowLibRepository">IAMNC流程庫資料庫存取介面</param>
        /// <param name="IAMNCFlowLib">IAMNC流程庫服務介面</param>
        /// <param name="repository">IAMNC2020N01資料庫存取介面</param>
        /// <param name="oracleContext">Oracle資料庫連線</param>
        /// <param name="userInfoServiceHelper">使用者資訊服務輔助介面</param>
        public IAMNC3001N01Service(IIAMCommonService commonService, IIAMNCFlowLibRepository IAMNCFlowLibRepository, IIAMNCFlowLibService IAMNCFlowLib, IIAMNC3001N01Repository repository, IOracleDbContext oracleContext, IDateExtentions dateExtentions)
        {
            _commonService = commonService;
            _IAMNCFlowLibRepository = IAMNCFlowLibRepository;
            _IAMNCFlowLib = IAMNCFlowLib;
            _repository = repository;
            _dateExtentions = dateExtentions;
        }

        /// <summary>
        /// 初始化頁面資料
        /// </summary>
        public async Task<ApiResponseVM<IAMNC3001InitDataDto>> InitData(LoginContext loginContext)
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

                        // 使用者資料
                        var userInfoTask = _commonService.GetUserInfo(loginContext.UserId, loginContext.BranchCode);

                        // 分區別下拉選單
                        var branchCodeListTask = _commonService.GetBranchCodeList();

                        // 取得組織單位清單
                        var organizationListTask = _commonService.GetOrganizationList(loginContext.BranchCode);

                        //表單產製批號
                        var selApplyNoTask = _repository.GetSelApplyNo();

                        //A1: 單位主管層級別
                        var reviewDecideLevelTask = _repository.ReviewDecideLevel(loginContext.BranchCode, loginContext.UserId);

                        await Task.WhenAll(userInfoTask, branchCodeListTask, organizationListTask, selApplyNoTask, reviewDecideLevelTask);

                        var userInfo = await userInfoTask;
                        var branchCodeList = await branchCodeListTask;
                        var organizationList = await organizationListTask;
                        var selApplyNo = await selApplyNoTask;
                        var reviewDecideLevel = await reviewDecideLevelTask;

                        List<OptionDto> selReviewLevel = new List<OptionDto>();
                        selReviewLevel.Add(new OptionDto { Value = "A", Label = "" });
                        selReviewLevel.Add(new OptionDto { Value = "A0", Label = "A0-使用者" });
                        if (reviewDecideLevel == "A1")
                        {
                            selReviewLevel.Add(new OptionDto { Value = "A1", Label = "A1-申請單位主管" });
                        }

                        List<OptionDto> selApplyNoList = selApplyNo?.Select(x => new OptionDto
                        {
                            Value = x.BATCHNO,
                            Label = x.BATCHNO
                        }).ToList() ?? new List<OptionDto>();

                        var result = new IAMNC3001InitDataDto()
                        {
                            LoginOuId = userInfo.OuId,
                            OwnExmA1 = reviewDecideLevel == "A1" ? "A1" : "",
                            BranchCodeList = branchCodeList,
                            OrganizationList = organizationList,
                            SelApplyNoList = selApplyNoList,
                            SelReviewLevelList = selReviewLevel
                        };

                        return ApiResponseVM<IAMNC3001InitDataDto>.Ok("Success", result);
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
        /// 取得組織單位
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<List<OptionDto>>> GetMgrOuIDList(SelMgrOuIdEntity query)
        {
            List<OptionDto> op = new List<OptionDto>();
            if (query.reviewlevel == "A")
            {
                query.reviewlevel = "A0";
                List<SelMgrOuIdDto> SelMgrOuId = await _repository.GetSelMgrOuId(query);
                foreach (var item in SelMgrOuId)
                {
                    op.Add(new OptionDto { Value = item.MGROUID, Label = item.MGROUNAME });
                }

                query.reviewlevel = "A1";
                SelMgrOuId = await _repository.GetSelMgrOuId(query);
                foreach (var item in SelMgrOuId)
                {
                    op.Add(new OptionDto { Value = item.MGROUID, Label = item.MGROUNAME });
                }
            }
            else
            {
                List<SelMgrOuIdDto> SelMgrOuId = await _repository.GetSelMgrOuId(query);
                foreach (var item in SelMgrOuId)
                {
                    op.Add(new OptionDto { Value = item.MGROUID, Label = item.MGROUNAME });
                }
            }

            if (op.Count != 0)
                op = op.GroupBy(x => x.Value).Select(g => g.First()).ToList();

            return ApiResponseVM<List<OptionDto>>.Ok("Success", op);
        }

        /// <summary>
        /// 依表單產製批次號欄位選項重新讀取變更s.表單產製日期欄位顯示資料
        /// </summary>
        /// <param name="branchCode">產製批次號</param>
        /// <returns></returns>
        public async Task<ApiResponseVM<ApplyNoDateDto>> GetApplyNoDate(string branchCode)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetApplyNoDate",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetApplyNoDate");

                        // 若之後需要並行查多資源，可比照你的範例用 Task.WhenAll
                        var result = await _repository.GetApplyNoDate(branchCode);

                        return ApiResponseVM<ApplyNoDateDto>.Ok("Success", result);
                    },
                    "取得使用者同單位人員列表完成",
                    "取得使用者同單位人員列表失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetSelApplyNoDate 發生例外: {0}", ex.ToString());
                return ApiResponseVM<ApplyNoDateDto>.Fail("GetSelApplyNoDate 失敗 : " + ex.ToString());
            }
        }

        /// <summary>
        /// 查詢清單
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<object>> GetPermissionReviewCasesList(PermissionReviewCasesEntity query)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetPermissionReviewCasesList",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetUserAccountRecoveryApplication");

                        query.OwnExmA1 = await _repository.ReviewDecideLevel(query.loginBranchCode, query.loginUserId);

                        var data = await _repository.GetPermissionReviewCasesList(query);

                        var branchCodeListTask = _commonService.GetBranchCodeList();
                        var organizationListTask = _commonService.GetOrganizationList(query.loginBranchCode);
                        var reviewOrderNameTask = _IAMNCFlowLibRepository.GetReviewOrderName();

                        await Task.WhenAll(branchCodeListTask, organizationListTask, reviewOrderNameTask);
                        var branchCodeList = await branchCodeListTask;
                        var organizationList = await organizationListTask;
                        var reviewOrderName = await reviewOrderNameTask;

                        var records = GetPermissionReviewCasesListMapper.MapFrom(data, branchCodeList, organizationList, reviewOrderName);

                        if (records.Count == 0)
                        {
                            return ApiResponseVM<object>.Ok("查無相關資料", new List<PermissionReviewCaseDto>());
                        }
                        else
                        {
                            //var item = records.Skip((query.PageIndex - 1) * query.PageSize).Take(query.PageSize).ToList();

                            var result = new PagedListDto<PermissionReviewCaseDto>
                            {
                                TotalCount = records.Count,
                                PageIndex = query.PageIndex,
                                Items = records
                            };

                            return ApiResponseVM<object>.Ok("Success", result);
                        }
                    },
                    "讀取 查詢清單完成",
                    "讀取 查詢清單失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetPermissionReviewCasesList 發生例外: {0}", ex.ToString());
                return ApiResponseVM<object>.Fail("GetPermissionReviewCasesList 失敗 : " + ex.ToString());
            }
        }

        /// <summary>
        /// 定期權限確認審查確認(單筆)
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<object>> GetPermissionReviewCasesForOne(GetPermissionReviewCasesForOneEntity query)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetPermissionReviewCasesForOne",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetPermissionReviewCasesForOne");

                        var records = await _repository.QueryPeriodicPermissionReviewBaseData(query.nextrevieworder, query.applyNo);

                        // 分區別下拉選單
                        var branchCodeListTask = _commonService.GetBranchCodeList();
                        var organizationListTask = _commonService.GetOrganizationList(records.ApplyBranchCode);
                        var reviewOrderNameTask = _IAMNCFlowLibRepository.GetReviewOrderName();

                        await Task.WhenAll(branchCodeListTask, organizationListTask, reviewOrderNameTask);
                        var branchCodeList = await branchCodeListTask;
                        var organizationList = await organizationListTask;
                        var reviewOrderName = await reviewOrderNameTask;

                        records.ApplyOuName = organizationList.FirstOrDefault(x => x.Value == records.ApplyOuId)?.Label;
                        records.NextReviewOrderName = reviewOrderName.FirstOrDefault(X => X.CODE == records.NextReviewOrder)?.CODE_CNAME;


                        var GetRoleDetailList = await _repository.GetApplyRoleDetailList(query.applyNo, "R");
                        var GetApplyDetailList = await _repository.GetApplyRoleDetailList(query.applyNo, "F");

                        var result = new GetPermissionReviewCasesForOneDto
                        {
                            BranchCodeList = branchCodeList,
                            Items = records,
                            RoleDetailList = GetRoleDetailList,
                            ApplyDetailList = GetApplyDetailList
                        };

                        return ApiResponseVM<object>.Ok("Success", result);

                    },
                    "讀取 定期權限確認審查確認(單筆)完成",
                    "讀取 定期權限確認審查確認(單筆)失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetPermissionReviewCasesForOne 發生例外: {0}", ex.ToString());
                return ApiResponseVM<object>.Fail("GetPermissionReviewCasesForOne 失敗 : " + ex.ToString());
            }
        }

        private async Task<(ApplicationDetailEntity applicationDetail,
                      List<AppliedRolesEntity> appliedRoles,
                      List<AppliedUsersEntity> appliedUsers,
               List<ReviewStepDto> reviewRecords)>
               GetReviewDetailDataAsync(string applyNo)
        {
            var applicationDetail = await _IAMNCFlowLib.GetApplicationDetailByKey(applyNo);
            var appliedRoles = (await _IAMNCFlowLib.GetAppliedRolesByKey(applyNo))?.ToList() ?? new List<AppliedRolesEntity>();
            var appliedUsers = (await _IAMNCFlowLib.GetAppliedUsersByKey(applyNo))?.ToList() ?? new List<AppliedUsersEntity>();
            var reviewRecords = await _IAMNCFlowLib.GetExmProcLOG(applyNo) ?? new List<ReviewStepDto>();
            return (applicationDetail, appliedRoles, appliedUsers, reviewRecords);
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<string>> SubmitOK(List<SubmitOKEntity> query)
        {
            using var activity = _activitySource.StartActivity("Service-SubmitOK");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-SubmitOK",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("SubmitOK");
                        var list = new List<Submit30001FlowEntity>();
                        foreach (var item in query)
                        {
                            var reviewRecords = await _IAMNCFlowLib.GetExmProcLOG(item.ApplyNo) ?? new List<ReviewStepDto>();
                            
                            // 加入防護：若查無審核記錄，跳過或拋出有意義的例外
                            if (reviewRecords.Count==0)
                            {
                                _nLogger.Warn($"ApplyNo {item.ApplyNo} 查無審核流程記錄");
                                return ApiResponseVM<string>.Fail("查無審核記錄");
                                //continue; // 或 throw new InvalidOperationException($"ApplyNo {item.ApplyNo} 無審核記錄");
                            }

                            var lastReviewStep = reviewRecords.LastOrDefault();
                            var thisReviewer = await _IAMNCFlowLib.GetThisFlowUserInformation(lastReviewStep.ReviewerId, false);
                             

                            var nextReviewer = await _IAMNCFlowLib.GetThisFlowUserInformation(thisReviewer.USER_ID, false);

                            var nextReviewOrder = _IAMNCFlowLib.GetNextReviewOrder(false, item.ThisReviewOrder, thisReviewer.ORG_LEVEL_ID, nextReviewer.ORG_LEVEL_ID);
                            string sourceId = GetType().Name.Length >= 9 ? GetType().Name.Substring(0, 9) : GetType().Name;

                            var dto = new ReviewFlowCtrl
                            {
                                // 申請/流程基本資訊
                                ApplyNo = item.ApplyNo,
                                FormType = "B",
                                ApplyType = "I",
                                MultiUserMark = false,
                                JointReveiwMark = false,

                                // 
                                ThisReviewerId = thisReviewer.USER_ID,
                                ThisReviewOuId = thisReviewer.HR_OU_ID,
                                ThisReviewOrder = item.ThisReviewOrder,
                                ThisStepNo = lastReviewStep.StepNo,
                                ThisReviewOrgLevelId = thisReviewer.ORG_LEVEL_ID,
                                ThisReviewBranchCode = thisReviewer.BRANCH_CODE,

                                //
                                NextReviewOrgLevelId = nextReviewer?.ORG_LEVEL_ID,
                                NextReviewOrder = nextReviewOrder.Order,
                                NextStepNo = nextReviewOrder.StepNo,
                                NextReviewOuId = nextReviewer?.HR_OU_ID,
                                NextReviewBranchCode = nextReviewer?.BRANCH_CODE,
                                NextReviewerId = nextReviewer?.USER_ID,
                                //
                                ThisExecReviewerId = thisReviewer.USER_ID,
                                ThisExecReviewOuId = thisReviewer.HR_OU_ID,
                                ThisExecBranchCode = "1",

                                TxtSourseID = sourceId,
                                SendHigherApproval = nextReviewOrder.Order == "B1" ? "Y" : "N",
                                LoginUserId = thisReviewer.USER_ID, // 實際登入者ID

                                // 決定相關
                                ReviewComment = "",
                                DecideMark = "1"
                            };

                            bool isFlowClose = false;

                            if (item.ThisReviewOrder == "A1")
                            {
                                isFlowClose = true;
                                dto.DecideMark = "1";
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

                            var t = new Submit30001FlowEntity();
                            t.SubmitOK = item;
                            t.Ctrl = dto;
                            list.Add(t);
                        }

                        var result = await _repository.SubmitOK(list);

                        if (result)
                        {
                            return ApiResponseVM<string>.Ok("執行成功", "");
                        }

                        return ApiResponseVM<string>.Ok("執行失敗", "");
                    },
                    "執行成功",
                    "執行失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "SubmitOK 執行失敗發生例外");
                throw;
            }
        }


        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<object>> SubmitDecide(SubmitDecideEntity query)
        {
            using var activity = _activitySource.StartActivity("Service-SubmitDecide");
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-SubmitDecide",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("SubmitDecide");

                        string NexExmLevel = "";

                        // 取得審查明細檔 SQL100
                        //var applicationDetail = await _IAMNCFlowLib.GetApplicationDetailByKey(query.ApplyNo);
                        //var applicationDetail = await _IAMNCFlowLib.GetApplicationDetailByKey(query.ApplyNo);

                        // 取得審查流程紀錄檔 SQL900
                        var reviewRecords = await _IAMNCFlowLib.GetExmProcLOG(query.ApplyNo) ?? new List<ReviewStepDto>();

                        var lastReviewStep = reviewRecords.LastOrDefault();
                        var thisReviewer = await _IAMNCFlowLib.GetThisFlowUserInformation(lastReviewStep.ReviewerId, false);
                        var nextReviewer = await _IAMNCFlowLib.GetThisFlowUserInformation(thisReviewer.USER_ID, false);

                        var nextReviewOrder = _IAMNCFlowLib.GetNextReviewOrder(false, query.ThisReviewOrder, thisReviewer.ORG_LEVEL_ID, nextReviewer.ORG_LEVEL_ID);
                        string sourceId = GetType().Name.Length >= 9 ? GetType().Name.Substring(0, 9) : GetType().Name;

                        var dto = new ReviewFlowCtrl
                        {
                            // 申請/流程基本資訊
                            ApplyNo = query.ApplyNo,
                            FormType = "B",
                            ApplyType = "I",
                            MultiUserMark = false,
                            JointReveiwMark = false,

                            // 
                            ThisReviewerId = thisReviewer.USER_ID,
                            ThisReviewOuId = thisReviewer.HR_OU_ID,
                            ThisReviewOrder = query.ThisReviewOrder,
                            ThisStepNo = lastReviewStep.StepNo,
                            ThisReviewOrgLevelId = thisReviewer.ORG_LEVEL_ID,
                            ThisReviewBranchCode = thisReviewer.BRANCH_CODE,

                            //
                            NextReviewOrgLevelId = nextReviewer?.ORG_LEVEL_ID,
                            NextReviewOrder = nextReviewOrder.Order,
                            NextStepNo = nextReviewOrder.StepNo,
                            NextReviewOuId = nextReviewer?.HR_OU_ID,
                            NextReviewBranchCode = nextReviewer?.BRANCH_CODE,
                            NextReviewerId = nextReviewer?.USER_ID,
                            //
                            ThisExecReviewerId = thisReviewer.USER_ID,
                            ThisExecReviewOuId = thisReviewer.HR_OU_ID,
                            ThisExecBranchCode = "1",

                            TxtSourseID = sourceId,
                            SendHigherApproval = nextReviewOrder.Order == "B1" ? "Y" : "N",
                            LoginUserId = thisReviewer.USER_ID, // 實際登入者ID

                            // 決定相關
                            ReviewComment = "",
                            DecideMark = "1"
                        };

                        bool isFlowClose = false;

                        if (query.ThisReviewOrder == "A1")
                        {
                            isFlowClose = true;
                            dto.DecideMark = "1";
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

                        var submitResult = await _repository.SubmitDecide(dto, query);

                        if (submitResult)
                        {
                            return ApiResponseVM<object>.Ok("Success", new { isSuccess = submitResult, isFlowClose });
                        }

                        return ApiResponseVM<object>.Fail("執行失敗");
                    },
                    "執行成功",
                    "執行失敗"
                );
            }
            catch (Exception ex)
            {
                return ApiResponseVM<object>.Fail("SubmitDecide error" + ex.ToString());
            }
        }
    }
}
