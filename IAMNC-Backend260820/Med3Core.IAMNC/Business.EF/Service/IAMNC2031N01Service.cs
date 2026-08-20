using DnsClient.Protocol;
using Med3Core.IAMNC.Business.EF.Mappers;
using Med3Core.IAMNC.Business.EF.Mappers.Common;
using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC2030;
using Med3Core.IAMNC.Business.Queries.IAMNC2031;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Domain.Entity.IAMNC2031;
using Med3Core.IAMNC.Domain.Enums;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Log.Common.Logging;
using Med3Core.Oth.Common.Interfaces;
using NLog;
using System.Diagnostics;
using System.Linq;
using static Med3Core.IAMNC.Business.Models.Common.ErrorCodes;
 

namespace Med3Core.IAMNC.Business.EF.Service
{
    public class IAMNC2031N01Service : IIAMNC2031Service
    {
        // private readonly IIAMNCFlowLibRepository _IAMNCFlowLibRepository;
        // private readonly IIAMNCFlowLibService _IAMNCFlowLib;
        private readonly IIAMNCApplyFlowRepository _IAMNCApplyFlowRepository;
        private readonly IIAMNCApplyFlowService _IAMNCFlowLib; 
        private readonly IIAMCommonService _commonService;
        private readonly IUserInfoServiceHelper _userInfoServiceHelper;
        private readonly IIAMNC2031N01Repository _repository;
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private static readonly ActivitySource _activitySource = new("IAMNC2031N01Service");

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
        public IAMNC2031N01Service(IIAMCommonService commonService, IIAMNCApplyFlowRepository IAMNCApplyFlowRepository, IIAMCommonService IAMCommonService, IIAMNCApplyFlowService IAMNCApplyFlow, IIAMCommonRepository IAMCommon, IIAMNC2031N01Repository repository, IOracleDbContext oracleContext, IUserInfoServiceHelper userInfoServiceHelper)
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
        public async Task<ApiResponseVM<IAMNC2030InitDataDto>> InitData(LoginContext loginContext)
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
                        // 取得使用者身分別清單
                        var userKindTask = _commonService.GetUserKindList();
                        // 取得組織單位清單
                        var organizationListTask = _commonService.GetOrganizationList(loginContext.BranchCode);
                        //取得印表機群組清單
                        var printerGroupListTask = _commonService.GetPrinterGroupList(loginContext.BranchCode);

                        await Task.WhenAll(userInfoTask, branchCodeListTask, userKindTask, organizationListTask, printerGroupListTask);

                        var userInfoResult = await userInfoTask;
                        var branchCodeList = await branchCodeListTask;
                        var userKindList = await userKindTask;
                        var organizationList = await organizationListTask;
                        var printerGroupList = await printerGroupListTask;

                        var data = ApplyFlowUserInfoMapper.MapFrom(userInfoResult);

                        // 取得主管資訊
                        var mgrInfoResponse = await _commonService.GetApplicantSupervisor(loginContext.UserId);
                        var mgrInfoResult = new List<MgrInfoEntity>();
                        if (mgrInfoResponse != null && !string.IsNullOrEmpty(mgrInfoResponse.MgrId))
                        {
                            mgrInfoResult.Add(new MgrInfoEntity
                            {
                                BRANCH_CODE = mgrInfoResponse.BranchCode,
                                USER_ID = mgrInfoResponse.MgrId,
                                USER_NAME = string.Empty,
                                OU_ID = mgrInfoResponse.OuId,
                                APPRO_LEVEL = mgrInfoResponse.ApproLevel
                            });
                        }

                        var result = new IAMNC2030InitDataDto()
                        {
                            UserInfo = data,
                            MgrInfo = mgrInfoResult,
                            BranchCodeList = branchCodeList,
                            OrganizationList = organizationList,
                            UserKindList = userKindList,
                            PrinterGroupList = printerGroupList,
                        };

                        return ApiResponseVM<IAMNC2030InitDataDto>.Ok("Success", result);
                    },
                    "IAMNC2031 Loading 所需資料完成",
                    "IAMNC2031 Loading 所需資料失敗"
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
        /// 讀取申請資料
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<object>> GetUserAccountChangeApplication(UserAccountChangeApplyQuery query)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                   "Service-GetUserAccountChangeApplication",
                   _nLogger,
                   _activitySource,
                   async () =>
                   {
                       _nLogger.Info("GetUserAccountChangeApplication");
                       var records = await _repository.GetUserAccountChangeApplication(query);
                       int totalCount = records.Count;

                       if (totalCount == 0)
                       {
                           return ApiResponseVM<object>.Ok("查無相關資料", new PagedListDto<UserAccountChangeApplyEntity>());
                       }
                       else
                       {
                           var pageIndex = query.PageIndex;
                           var pageSize = query.PageSize;

                           var item = records.Skip((query.PageIndex - 1) * query.PageSize).Take(query.PageSize).ToList();

                           var userInfo = await _userInfoServiceHelper.GetUserInfos(
                                item
                                , row => row.SubmitterId ?? string.Empty
                                , row => row.SubmitterOuId ?? string.Empty
                                , row => row.SubmitterBranchCode ?? string.Empty
                                , UserInfoMapper.MapForm);

                           // 取得流程階段和核定註記對照表
                           var reviewOrderOptions = await _commonService.GetExmLevelDropdown();
                           var decideMarkOptions = await _IAMNCFlowLib.GetDecideMarkOptions();

                           var list = item.Select(r => 
                           {
                               r.SubmitterName = userInfo.First().UserName;
                               r.FlowStatusName = reviewOrderOptions.FirstOrDefault(x => x.Value == r.FlowStatus)?.Label + (r.FlowStatus != ReviewFlowKeyEnums.Completed.GetReviewFlowKey() ? "審查中" : "");
                               r.DecideMarkName = decideMarkOptions.FirstOrDefault(x => x.Value == r.DecideMark)?.Label;
                               return r;
                           }).ToList();

                           var result = new PagedListDto<UserAccountChangeApplyEntity>
                           {
                               TotalCount = totalCount,
                               PageIndex = pageIndex,
                               Items = list
                           };

                           return ApiResponseVM<object>.Ok("Success", result);
                       }

                   },
                   "完成確認使用者代碼資訊成功",
                   "確認使用者代碼資訊發生失敗"
               );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetUserAccountChangeApplication 發生例外: {0}", ex.ToString());
                return ApiResponseVM<object>.Fail("GetUserAccountChangeApplication 失敗 : " + ex.ToString());
            }
        }

        /// <summary>
        /// 確認使用者是否存在
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<GetUserInfoEntity>> CheckUserIdExist(string userId)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                   "Service-CheckUserIdExist",
                   _nLogger,
                   _activitySource,
                   async () =>
                   {
                       _nLogger.Info("CheckUserIdExist");
                       var result = await _commonService.QueryUserInfoByUserId(userId);
                                           
                       return ApiResponseVM<GetUserInfoEntity>.Ok("Success", result);

                   },
                   "確認使用者是否存在成功",
                   "確認使用者是否存在失敗"
               );
            }
            catch (Exception ex)
            {
                return ApiResponseVM<GetUserInfoEntity>.Fail($"確認使用者是否存在失敗：" + ex.Message);
            }
        }


        /// <summary>
        /// 新增使用者帳號新增異動申請
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<ApiResponseVM<ApprovalSuccessResponse>> SummitUserAccountChangeApplicationReqest(UserAccountChangeApplyInsertDto requestDto)
        {
            try
            {

                var userInfo = await _IAMNCFlowLib.GetThisFlowUserInformation(requestDto.CreateUser, true);
                
                requestDto.ApproLevel = userInfo.APPRO_LEVEL;
                 
                // 檢查使用者是否存在
                var isExist = await _commonService.CheckUserIdExist(requestDto.UserDetailList[0].UserId, "");
                if (!string.IsNullOrEmpty(isExist))
                {
                    return ApiResponseVM<ApprovalSuccessResponse>.ValidationFail("此使用者 ID 已有使用!請重新輸入新ID");

                }
                
                // 檢查使用者申請單是否存在
                var isApplyExist = await CheckApplyUserIdExist(requestDto.UserDetailList[0].UserId);
                if (!string.IsNullOrEmpty(isApplyExist))
                {
                    return ApiResponseVM<ApprovalSuccessResponse>.ValidationFail("此使用者 ID 已被申請中!請重新輸入新ID");

                }

                // 取得申請單號
                string applyNo = await _IAMNCFlowLib.GetApplNo(requestDto.FormType, requestDto.ApplyType, requestDto.AgentBranchCode);

                // 建立流程參數
                var flowParameter = await _IAMNCFlowLib.BuildReviewFlowParameter(requestDto, applyNo);

                // 驗證流程是否可行              　
                var simProcess = await _IAMNCFlowLib.ValidateApplyWorkflowPath(flowParameter.CreateUser, 5);
                if (!simProcess.IsValid)
                {
                    return ApiResponseVM<ApprovalSuccessResponse>.Fail("本申請單流程無法找到決行主管");
                    //$"申請單流程在第 {step} 關主管: {mgrNode.UserName}({mgrNode.UserId}), 層級:{mgrNode.ApproLevel}"
                }  
                
                // 那一支程式
                string sourceId = GetType().Name.Length >= 9 ? GetType().Name.Substring(0, 9) : GetType().Name;
                flowParameter.TxtSourseID = sourceId;

                // 新增申請單及寫入ApplyUser
             
                var insertResult = await _repository.InserUserAccountChangeApplication(applyNo, requestDto, flowParameter);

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

                    return ApiResponseVM<ApprovalSuccessResponse>.Ok("新增人員異動審請單成功", response);
                }
                 
                return ApiResponseVM<ApprovalSuccessResponse>.Fail("新增使用者帳號新增異動申請單失敗");
            }
            catch (Exception ex)
            {

                return ApiResponseVM<ApprovalSuccessResponse>.Fail("新增申請單失敗 : " + ex.Message);
            }
        }

        /// <summary>
        /// 刪除申請單
        /// </summary>
        /// <param name="applyNo">申請單號碼</param>
        /// <returns>API回應結果，包含刪除影響的資料筆數</returns>
        /// <remarks>
        /// 根據申請單號碼刪除申請單資料，包含主檔和相關明細資料
        /// </remarks>
        public async Task<ApiResponseVM<int>> DeleteUserAccountChangeApplication(string applyNo)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-DeleteUserAccountChangeApplication",
                    _nLogger,
                    _activitySource,
                    async () =>
                    {
                        _nLogger.Info("DeleteUserAccountChangeApplication");
                        var result = await _IAMNCApplyFlowRepository.DeleteApplicationByKey(applyNo);

                        if (result != 0)
                        {
                            return ApiResponseVM<int>.Ok("刪除申請單成功", result);
                        }
                        else
                        {
                            return ApiResponseVM<int>.Ok("未刪除任何申請單", result);
                        }
                    },
                    "刪除申請單完成",
                    "刪除申請單失敗"
                 );
            }
            catch (Exception ex)
            {
                return ApiResponseVM<int>.Fail("刪除申請單時發生失敗：" + ex.Message);
            }
        }

        /// <summary>
        /// 確認使用者申請單是否存在
        /// </summary>
        /// <param name="userId">使用者代碼</param>       
        /// <returns>存在/ return UserName /不存在 return String.Empty</returns>
        public async Task<string?> CheckApplyUserIdExist(string userId)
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
                        return await _repository.CheckApplyUserIdExist(userId);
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
