using Med3Core.IAMNC.Business.EF.Mappers;
using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.ApplyFlowDtos;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Domain.Entity.ApplyFlow;
using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.IAMNC2031;
using Med3Core.IAMNC.Domain.Entity.ApplyFlow;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.JTR.Common.Models.Dtos;
using Med3Core.JTR.Common.Services;
using Med3Core.Log.Common.Logging;
using NLog;
using System.Diagnostics;
using System.Runtime.ConstrainedExecution;
using DnsClient.Protocol;

namespace Med3Core.IAMNC.Business.EF.Service.ApplyFlow
{
    public partial class IAMNCApplyFlowService : IIAMNCApplyFlowService
    {
        private readonly IIAMNCApplyFlowRepository _repository;
        private readonly IDateExtentions _dateExtentions;
        private readonly IPxxtCodeRepository _pxxtCodeRepository;
        private readonly IIAMCommonRepository _commonRepository;
        private readonly IIAMCommonService _commonService;
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private static readonly ActivitySource activitySource = new("IAMNCApplyFlowService");
        private readonly ApimService _apimService;
        private readonly TokenService _tokenService;
        private readonly TokenRequestDto _requestDto;

        public record ReviewOrderStep(string Order, int StepNo);

        public IAMNCApplyFlowService(IIAMNCApplyFlowRepository repository, IIAMCommonService commonService, IDateExtentions dateExtentions, IPxxtCodeRepository pxxtCodeRepository, IIAMCommonRepository commonRepository, ApimService apimService, TokenService tokenService, [FromKeyedServices("APIM")] TokenRequestDto requestDto)
        {
            _commonService = commonService;
            _repository = repository;
            _dateExtentions = dateExtentions;
            _pxxtCodeRepository = pxxtCodeRepository;
            _commonRepository = commonRepository;
            _apimService = apimService;
            _tokenService = tokenService;
            _requestDto = requestDto;
        }

        #region 隨機產製申請單受理編號
        /// <summary>
        /// 依申請單類別，隨機產製申請單受理編號
        /// </summary>
        /// <param name="formType">申請單類別</param>
        /// <param name="applyType">申請類型 Optional="A"：限A/U/D/I</param>
        /// <param name="branchCode">申請分區別</param>
        /// <returns>申請單受理編號</returns>
        /// 備註：申請編號組合公式
        ///       表單類別C(1)+申請類型C(1)+系統日C(8)【YYYYMMDD】+"_"+分區別C(1)+流水號C(8)【不足前補'0'】
        ///       例：AA20170316_000012345 (共 20 Bytes)
        ///           CA20170316_000012346 (共 20 Bytes)
        /// </remarks>
        public async Task<string> GetApplNo(string formType, string applyType, string branchCode)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetApplNo",
                    _nLogger,
                    activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetApplNo");
                        formType = formType.ToUpper();
                        applyType = applyType.ToUpper();

                        return await _repository.GetApplNo(formType, applyType, branchCode);
                    },
                    "隨機產製申請單受理編號完成",
                    "隨機產製申請單受理編號失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetApplNo 發生例外");
                throw;
            }
        }

        #endregion

        #region 建立審查流程參數
        /// <summary>
        /// 建立審查流程參數
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        public async Task<ApplyFlowCtrlDto> BuildReviewFlowParameter(IApplyFlowSource dto, string applyNo)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-BuildReviewFlowParameter",
                    _nLogger,
                    activitySource,
                    async () =>
                    {
                        _nLogger.Info("BuildReviewFlowParameter");

                        var ctrl = InitBaseFlow(dto, applyNo);

                        string sourceId = GetType().Name.Length >= 9 ? GetType().Name.Substring(0, 9) : GetType().Name;
                        ctrl.TxtSourseID = sourceId;

                        // 如果為初審案件
                        if (dto.IsNewFlowCase)
                        {
                            ctrl = await InitFirstReviewStep(ctrl);
                            ctrl.ReviewDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                            ctrl.ReviewBranchCode = dto.ReviewBranchCode;
                            ctrl.ReviewUserId = dto.CreateUser;
                            ctrl.ReviewOuId = dto.AgentOuId;
                            ctrl.ApproLevel = dto.ApproLevel;
                            ctrl.SeqNo = 0;
                            ctrl.StepNo = 1;
                            ctrl.ReviewMark = "0";
                            ctrl.FlowStatus = "1";
                            ctrl.CreateUser = dto.CreateUser;
                        }
                        else
                        {
                            ctrl = await InitNextReviewStep(ctrl, applyNo);
                        }

                        var nextReviewerInfo = await _commonService.GetApplicantSupervisor(ctrl.ReviewUserId);

                        ctrl.NextReviewId = nextReviewerInfo.UserId;
                        ctrl.NextApproLevel = nextReviewerInfo.ApproLevel;
                        ctrl.NextBranchCode = nextReviewerInfo.BranchCode;
                        ctrl.NextReviewOuId = nextReviewerInfo.OuId;

                        var reviewStep = GetNextReviewOrder(ctrl.JointReveiwMark, "A0", ctrl.ApproLevel, nextReviewerInfo.ApproLevel);

                        //ctrl.NextReviewOrder = reviewStep.Order;
                        //ctrl.NextStepNo = reviewStep.StepNo;

                        return ctrl;
                    },
                    "建立審查流程參數完成",
                    "建立審查流程參數失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "BuildReviewFlowParameter 發生例外");
                throw;
            }
        }
        #endregion

        #region InitBaseFlow 初始化參數
        /// <summary>
        /// 
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        private ApplyFlowCtrlDto InitBaseFlow(IApplyFlowSource dto, string applyNo)
        {
            var formType = GetFormTypeFromApplyNo(applyNo);
            
            return new ApplyFlowCtrlDto
            {
                ApplyNo = applyNo,
                SeqNo = 0,
                StepNo = 0,
                FormType = formType,
                ApplyType = dto.ApplyType,
                ApplyDesc = dto.ApplyDesc,
                ApplyDate = dto.ApplyDate,
                AgentUserId = dto.AgentUserId,
                AgentOuId = dto.AgentOuId,
                AgentBranchCode = dto.AgentBranchCode,
                MultiUserMark = dto.MultiUserMark == "Y",
                ReviewBranchCode = dto.ReviewBranchCode,
                ReviewUserId = dto.CreateUser,
                ReviewOuId = dto.ReviewOuId,
                ApproLevel = dto.ApproLevel,
                JointReveiwMark = dto.JointTrailMark == "Y",
                ProxyId = dto.ProxyId,
            };
        }

        /// <summary>
        /// 從申請單號取得表單類型
        /// A-角色與功能權利申請作業
        /// B-使用者權限申請
        /// C-使用者帳號新增異動申請作業
        /// D-人員延長使用期限申請作業
        /// E-複製他人權限申請作業
        /// F-使用者帳號申請恢復使用申請作業
        /// </summary>
        /// <param name="applyNo">申請單號（如: CA20260818_100005143）</param>
        /// <returns>表單類型</returns>
        private string GetFormTypeFromApplyNo(string applyNo)
        {
            if (string.IsNullOrEmpty(applyNo))
            {
                return string.Empty;
            }

            // 表單類型對照字典
            var formTypeMapping = new Dictionary<string, string>
            {
                { "A", "A" }, // 角色與功能權利申請作業
                { "B", "B" }, // 使用者權限申請
                { "C", "C" }, // 使用者帳號新增異動申請作業
                { "D", "D" }, // 人員延長使用期限申請作業
                { "E", "E" }, // 複製他人權限申請作業
                { "F", "F" }  // 使用者帳號申請恢復使用申請作業
            };

            var firstChar = applyNo[0].ToString().ToUpper();
            
            return formTypeMapping.TryGetValue(firstChar, out var formType) ? formType : string.Empty;
        }
        #endregion

        #region 初次流程初始化
        /// <summary>
        /// 
        /// </summary>
        /// <param name="ctrl"></param>
        /// <returns></returns>
        private async Task<ApplyFlowCtrlDto> InitFirstReviewStep(ApplyFlowCtrlDto ctrl)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-InitFirstReviewStep",
                    _nLogger,
                    activitySource,
                    async () =>
                    {
                        _nLogger.Info("InitFirstReviewStep");

                        ctrl.ThisReviewOrder = "A0";
                        ctrl.StepNo = 1;

                        return ctrl;
                    },
                    "初次流程初始化完成",
                    "初次流程初始化失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "InitFirstReviewStep 發生例外");
                throw;
            }
        }
        #endregion

        #region 非初次申請流程
        /// <summary>
        /// 
        /// </summary>
        /// <param name="ctrl"></param>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        private async Task<ApplyFlowCtrlDto> InitNextReviewStep(ApplyFlowCtrlDto ctrl, string applyNo)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-InitNextReviewStep",
                    _nLogger,
                    activitySource,
                    async () =>
                    {
                        _nLogger.Info("InitNextReviewStep");

                        var current = await _repository.GetCurrentReviewOrderFlow(applyNo);
                        if (current == null)
                        {
                            throw new InvalidOperationException($"查無申請單號 {applyNo} 的審查流程資訊");
                        }

                        var nextReviewerInfo = await GetReviewerInfo(current.NEXT_REVIEW_MGR_ID, null, isSelfQuery: true);
                        ctrl.ThisReviewOrder = current.NEXT_REVIEW_ORDER;
                        ctrl.ReviewBranchCode = current.NEXT_REVIEW_BRANCH_CODE;
                        ctrl.ReviewUserId = current.NEXT_REVIEW_MGR_ID;
                        ctrl.ReviewOuId = nextReviewerInfo.OuId;
                        ctrl.ApproLevel = nextReviewerInfo.OrgLevelId;

                        return ctrl;
                    },
                    "非初次申請流程初始化完成",
                    "非初次申請流程初始化失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "InitNextReviewStep 發生例外");
                throw;
            }
        }
        #endregion

        #region 審核流程階段推算
        /// <summary>
        /// 
        /// </summary>
        /// <param name="jointReviewMark"></param>
        /// <param name="thisReviewOrder"></param>
        /// <param name="thisReviewOrgLevelId"></param>
        /// <param name="nextReviewOrgLevelId"></param>
        /// <returns></returns>
        public ReviewOrderStep GetNextReviewOrder(bool jointReviewMark, string thisReviewOrder, string thisReviewOrgLevelId, string nextReviewOrgLevelId)
        {
            try
            {
                Func<ReviewOrderStep> func = () =>
                {
                    _nLogger.Info("GetReviewOrderStepNo");

                    bool isCoReview = jointReviewMark;
                    int.TryParse(thisReviewOrgLevelId, out var thisLevelId);
                    int.TryParse(nextReviewOrgLevelId, out var nextLevelId);

                    return thisReviewOrder switch
                    {
                        "A0" => isCoReview
                                    ? new("A1", 2)
                                    : nextLevelId <= 51 ? new("B1", 4) : new("A1", 2),
                        "A1" => isCoReview
                                    ? (nextLevelId <= 51 ? new("AX", 3) : new("A1", 2))
                                    : (thisLevelId <= 51 || nextLevelId <= 51 ? new("B1", 4) : new("A1", 2)),
                        "AX" => isCoReview ? new("B1", 4) : new("AX", 3),
                        "B1" => new("B1", 4),
                        _ => new(string.Empty, 0)
                    };
                };

                return TraceHelper.Log_RunWithTracingAndLog(
                    "Service-GetReviewOrderStepNo",
                    _nLogger,
                    activitySource,
                    func,
                    "審核流程階段推算完成",
                    "審核流程階段推算失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetReviewOrderStepNo 發生例外");
                throw;
            }
        }
        #endregion

        #region 取得審查人員資訊
        /// <summary>
        /// 
        /// </summary>
        /// <param name="thisReviewerID"></param>
        /// <param name="thisFlowOrder"></param>
        /// <param name="isSelfQuery"></param>
        /// <returns></returns>
        private async Task<ApproverInfoDto> GetReviewerInfo(string thisReviewerID, string thisFlowOrder, bool isSelfQuery)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetReviewerInfo",
                    _nLogger,
                    activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetReviewerInfo");

                        if (thisFlowOrder != "AX")
                        {
                            var data = await _repository.GetThisFlowUserInformation(thisReviewerID, isSelfQuery);
                            if (data != null)
                            {
                                return ApproveInfoMapper.MapFrom(data);
                            }
                        }

                        return new ApproverInfoDto();
                    },
                    "取得審查人員資訊完成",
                    "取得審查人員資訊失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetReviewerInfo 發生例外");
                throw;
            }
        }
        #endregion

        #region 查詢現階段審查流程資訊
        /// <summary>
        /// 查詢現階段審查流程資訊
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="applyNo"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public async Task<T> GetCurrentFlowInfo<T>(string applyNo)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetReviewerInfo",
                    _nLogger,
                    activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetCurrentFlowInfo");
                        var entity = await _repository.GetCurrentReviewOrderFlow(applyNo);
                        if (entity == null)
                        {
                            throw new InvalidOperationException($"查無申請單號 {applyNo} 的審查流程資訊");
                        }

                        var reviewOrderNames = await _repository.GetReviewOrderName();

                        return typeof(T) switch
                        {
                            var type when type == typeof(ApplyFlowCtrlDto) => (T)(object)ApproveFlowCtrlMapper.MapFrom(entity),
                            //var type when type == typeof(ReviewStepDTO) => (T)(object)ReviewFlowMapper.MapFrom(entity, reviewOrderNames),
                            _ => throw new InvalidOperationException($"不支援的類型 {typeof(T).Name}")
                        };

                    },
                    "查詢現階段審查流程資訊完成",
                    "查詢現階段審查流程資訊失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetCurrentFlowInfo 發生例外");
                throw;
            }
        }
        #endregion

        #region GetThisFlowUserInformation
        /// <summary>
        /// 
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="isSelfQuery"></param>
        /// <returns></returns>
        public async Task<ApplyExmUserInfoEntity?> GetThisFlowUserInformation(string userId, bool isSelfQuery)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                  "Service-GetThisFlowUserInformation",
                  _nLogger,
                  activitySource,
                  async () =>
                  {
                      _nLogger.Info("GetThisFlowUserInformation");
                      return await _repository.GetThisFlowUserInformation(userId, isSelfQuery);
                  },
                  "完成取得目前審查階段使用者資訊成功",
                  "取得目前審查階段使用者資訊發生失敗"
                  );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetThisFlowUserInformation 發生例外");
                throw;
            }
        }
        #endregion

        #region 寄送審查通知郵件
        /// <summary>
        /// 寄送審查通知郵件
        /// </summary>
        /// <param name="applyNo">申請單號</param>
        /// <param name="ctrl">流程控制物件</param>
        /// <param name="errorMsg">錯誤訊息</param>
        /// <returns>0-成功, 非0-失敗</returns>
        async Task<int> IIAMNCApplyFlowService.SendReviewMail(string applyNo, ApplyFlowCtrlDto ctrl, string errorMsg)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-SendReviewMail",
                    _nLogger,
                    activitySource,
                    async () =>
                    {
                        _nLogger.Info($"SendReviewMail - ApplyNo: {applyNo}, NextReviewOrder: {ctrl.StepNo}");

                        // TODO: 實作郵件發送邏輯
                        // 1. 建立郵件物件
                        // 2. 設定收件人 (下一關審核者)
                        // 3. 設定郵件內容 (申請單資訊、審核連結等)
                        // 4. 發送郵件
                        // 5. 記錄發送結果

                        var dt100 = await _repository.GetReviewApplicationDataForEmail(applyNo);

                        if (dt100 != null)
                        {
                            //查詢角色
                            var sendReviewRole = "";
                            switch (ctrl.TxtMark)
                            {
                                case "A1":
                                    sendReviewRole = "IAM_EXM_A1";
                                    break;
                                case "B1":
                                    sendReviewRole = "IAM_EXM_B1";
                                    break;
                                case "AX":
                                    sendReviewRole = "AX";
                                    break;
                                case "M":
                                    sendReviewRole = "A0";
                                    break;
                                case "Z":
                                    sendReviewRole = "A0";
                                    break;
                                default:
                                    sendReviewRole = "Z";
                                    break;

                            }

                            //var homeUrl = (await _commonRepository.tempPxxtCode("IAM", "999")).FirstOrDefault(x => x.CODE == "004")?.CODE_CNAME;
                            //var formName = (await _commonRepository.tempPxxtCode("IAM", "510")).FirstOrDefault(x => x.CODE == ctrl.FormType)?.CODE_CNAME;
                            var homeUrl = (await _pxxtCodeRepository.GetPxxtCodesAsync("IAM", "999")).FirstOrDefault(x => x.CODE == "004")?.CODE_CNAME;
                            var formName = (await _pxxtCodeRepository.GetPxxtCodesAsync("IAM", "510")).FirstOrDefault(x => x.CODE == "004")?.CODE_CNAME;

                            var acptRole = sendReviewRole.Replace("IAM_EXM_", "");

                            //var acprReviewLevelName = acptRole + " " + (await _commonRepository.tempPxxtCode("IAM", "504")).FirstOrDefault(x => x.CODE == acptRole)?.CODE_CNAME;
                            var acprReviewLevelName = acptRole + " " + (await _pxxtCodeRepository.GetPxxtCodesAsync("IAM", "504")).FirstOrDefault(x => x.CODE == acptRole)?.CODE_CNAME;

                            if (sendReviewRole == "A0")
                                acprReviewLevelName = acprReviewLevelName + "(填表人)";

                            var createDate = dt100.CreateDate;

                            List<ApplyLevelUserDto> userList = new List<ApplyLevelUserDto>();


                            if (sendReviewRole == "A0")
                            {
                                if (string.IsNullOrEmpty(dt100.Email))
                                {
                                    _nLogger.Error("查無員工：" + dt100.SubmitUserId + "-" + dt100.SubmitUserName + "的EMAIL", "SendReviewMail 發生例外");
                                    return 0;
                                }

                                userList.Add(new ApplyLevelUserDto
                                {
                                    UserId = dt100.SubmitUserId,
                                    UserName = dt100.SubmitUserName,
                                    Email = dt100.Email
                                });
                            }
                            else if (sendReviewRole == "AX")
                            {

                                var JonintReviewList = await GetJonintReviewList(applyNo);

                                foreach (var item in JonintReviewList)
                                {
                                    var userinfo = await _commonRepository.GetUserInfo(item.ReviewMgrId, item.ReviewBranchCode, "");

                                    if (string.IsNullOrEmpty(userinfo.USER_EMAIL))
                                    {
                                        _nLogger.Error("查無員工：" + userinfo.USER_ID + "-" + userinfo.USER_NAME + "的EMAIL", "SendReviewMail 發生例外");
                                        return 0;
                                    }

                                    userList.Add(new ApplyLevelUserDto
                                    {
                                        UserId = userinfo.USER_ID,
                                        UserName = userinfo.USER_NAME,
                                        Email = userinfo.USER_EMAIL
                                    });

                                }
                                if (userList.Count == 0)
                                {
                                    return -1;
                                }
                            }
                            else
                            {
                                //舊寫法會撈多個簽核USER
                                //userList = await _repository.GetExmLevelUserList(sendReviewRole, ctrl.NextReviewOrder, dt100.SubmitBranchCode, dt100.ApplyBranchCode, dt100.SubmitOuId);

                                //只抓下一關簽核者資料
                                var userinfo = await _commonRepository.GetUserInfo(ctrl.NextReviewId, ctrl.NextBranchCode, "");

                                if (string.IsNullOrEmpty(userinfo.USER_EMAIL))
                                {
                                    _nLogger.Error("查無員工：" + userinfo.USER_ID + "-" + userinfo.USER_NAME + "的EMAIL", "SendReviewMail 發生例外");
                                    return 0;
                                }

                                userList.Add(new ApplyLevelUserDto
                                {
                                    UserId = userinfo.USER_ID,
                                    UserName = userinfo.USER_NAME,
                                    Email = userinfo.USER_EMAIL
                                });

                                if (userList.Count == 0)
                                {
                                    return -1;
                                }
                            }

                            var content = "";
                            var subject = "醫療IAM電子化權限申請表單(" + applyNo + ")";
                            //var DecideMarkName = (await _commonRepository.tempPxxtCode("IAM", "507")).FirstOrDefault(x => x.CODE == ctrl.DecideMark)?.CODE_CNAME;
                            var DecideMarkName = (await _pxxtCodeRepository.GetPxxtCodesAsync("IAM", "507")).FirstOrDefault(x => x.CODE == acptRole)?.CODE_CNAME;
                            if (ctrl.NextReviewOrder == "Z")
                            {
                                subject += "處理完畢通知";

                                if (ctrl.DecideMark != "1")
                                {
                                    subject += "(" + DecideMarkName + ")";
                                }

                                subject += createDate + " 申請";

                                content += "以下為已審畢之權限管控電子申請表單!" + Environment.NewLine;
                            }
                            else if (ctrl.NextReviewOrder == "M")
                            {
                                subject += "已授權通知";
                                subject += createDate + " 申請";
                                content += "以下為已核定之權限管控電子申請表單!" + Environment.NewLine;
                            }
                            else
                            {
                                subject += "待處理通知";
                                subject += createDate + " 申請";
                                content += "以下為使用者申請之權限管控電子申請表單!" + Environment.NewLine;
                            }

                            content += "處理層級別：" + acprReviewLevelName + Environment.NewLine;
                            content += "申請日期：" + createDate + Environment.NewLine;
                            content += "表單類別：" + formName + Environment.NewLine;
                            content += "表單編號：" + applyNo + Environment.NewLine;
                            content += "填表人：" + dt100.SubmitUserId + " " + dt100.SubmitUserName + Environment.NewLine;
                            content += "申請原因：" + dt100.ApplyDesc + Environment.NewLine;

                            if (sendReviewRole == "A0")
                            {
                                content += "核定日期：" + _dateExtentions.ConverToRocYear(DateTime.Now) + Environment.NewLine;
                                content += "核定結果：" + DecideMarkName + Environment.NewLine;
                                content += "核定意見：" + ctrl.ReviewMark + Environment.NewLine;

                                content += "請點擊下方[醫療資訊系統]入口網址，以登入查詢資料：" + Environment.NewLine + Environment.NewLine + homeUrl;
                            }
                            else
                            {
                                content += "請點擊下方[醫療資訊系統]入口網址，以登入查詢資料：" + Environment.NewLine + Environment.NewLine + homeUrl;
                                content += Environment.NewLine;
                                content += "【備註】：" + Environment.NewLine;
                                content += "(1).煩請登入後至「IAM應用系統權限管控子系統」->「51000電子化權限審查」->「I5100權限審查作業」執行審查。" + Environment.NewLine;
                                content += "(2).茲因批次發信作業於每半小時啟動執行一次，故會延遲收到本信件。" + Environment.NewLine;
                            }

                            var i = 0;
                            foreach (var item in userList)
                            {
                                i++;
                                //var user = (await _commonRepository.tempPxxtCode("IAM", "526")).Where(x => x.CODE == item.UserId
                                //&& DateTime.TryParse(x.VALID_S_DATE, out var sd)
                                //&& DateTime.TryParse(x.VALID_E_DATE, out var ed)
                                //&& sd <= DateTime.Now
                                //&& ed >= DateTime.Now);

                                var today = int.Parse(DateTime.Now.ToString("yyyyMMdd"));

                                var user = (await _pxxtCodeRepository.GetPxxtCodesAsync("IAM", "526"))
                                    .Where(x => x.CODE == item.UserId
                                             && x.VALID_S_DATE.HasValue
                                             && x.VALID_E_DATE.HasValue
                                             && x.VALID_S_DATE.Value <= today
                                             && x.VALID_E_DATE.Value >= today);

                                if (user.Count() == 1)
                                {
                                    continue;
                                }

                                MyPrtQueDataListQueryDto qryDto = new MyPrtQueDataListQueryDto();

                                if (item.Email != null)
                                {
                                    qryDto.sSender = "";
                                    qryDto.sSubject = subject;
                                    qryDto.sNoteText = content;
                                    qryDto.sAddressee = item.UserName;
                                    qryDto.sMailAddr = item.Email;
                                    qryDto.sChCode = "B";
                                    qryDto.sQueryKey = applyNo;
                                    qryDto.sSendMailNum = i.ToString();
                                    qryDto.sExePriority = "";
                                    qryDto.sAttFileName = "";
                                    qryDto.sAttachFiles1 = "";
                                    qryDto.sAttachFiles2 = "";
                                    qryDto.sAttachFiles3 = "";
                                    qryDto.sAttachFiles4 = "";
                                    qryDto.sAttachFiles5 = "";
                                }
                                else
                                {
                                    var msg = item.UserId + " " + item.UserName + "的Email為空";
                                    _nLogger.Error(msg, "SendReviewMail 發生例外");
                                    errorMsg = msg;
                                    return -1;
                                }

                                var apimResponse = await _apimService.CallApim<MyPrtQueDataListQueryDto, MyPrtQueDataListResponseDto?>("/IEACC5100SVR/IEACC5103M01/EMailDataUpLoad", _requestDto, qryDto);

                                if (apimResponse.Data.RtnCode != "00")
                                {
                                    _nLogger.Error(apimResponse.Data.RtnMsg, "SendReviewMail 發生例外");
                                    errorMsg = apimResponse.Data.RtnMsg;
                                    return -1;
                                }
                            }
                        }
                        else
                        {
                            _nLogger.Error("寄送EMAIL查無此單 單號：" + applyNo, "SendReviewMail 發生例外");
                            return -1;
                        }
                        // 暫時回傳成功，避免阻擋流程
                        //_nLogger.Warn("SendReviewMail 方法尚未完整實作，郵件功能暫時略過");
                        return 0;
                    },
                    "寄送審查通知郵件成功",
                    "寄送審查通知郵件失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "SendReviewMail 發生例外");
                errorMsg = ex.Message;
                return -1;
            }
        }
        #endregion

        ///**************************************************\
        // * 函式名稱 : 查詢會審審查主管資料
        // * 用    途 : 傳入會審單位代號查詢出BPM會審審查主管資料
        // * 參    數 : 1.會審單位代號(authorityOwnerOuId)
        // * 回 傳 值 : BPM相關資料
        // * 備    註 : (1).先查詢一筆權責單位最小階層人員資料為基準。            
        // *            (2).查出後再依繼承關係查出該人員至少(含)科長級以上之主管執行會審簽核。
        // \*************************************************/
        public async Task<IEnumerable<ApplyExmUserInfoEntity>> GetJointReviewManagerData(List<string> jointReviewOuIdList)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetJointReviewManagerData",
                    _nLogger,
                    activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetJointReviewManagerData");
                        var result = (await _repository.GetJointReviewManagerData(jointReviewOuIdList)).ToList();

                        if (result.Count != jointReviewOuIdList.Count)
                        {
                            var foundOuIds = result.Select(m => m.OU_ID).ToList();
                            var missing = jointReviewOuIdList.Except(foundOuIds).ToList();
                            var err = string.Join("、", missing);
                            throw new InvalidOperationException($"查會審單位<{err}>查無BPM流程審查主管資料，請查明後再處理!");
                        }



                        return await _repository.GetJointReviewManagerBranchCode(result);
                    },
                  "完成取得查詢會審審查主管資料成功",
                  "取得查詢會審審查主管資料發生失敗"
                  );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetJointReviewManagerData 發生例外");
                throw;
            }
        }

        #region 取得流程階段和核定註記對照
        /// <summary>
        /// 取得流程階段名稱對照 (DATA_TYPE='505')
        /// </summary>
        /// <returns>流程階段選項列表</returns>
        public async Task<List<OptionDto>> GetReviewOrderOptions()
        {
            try
            {
                // 先嘗試從 Cache 取得
                var pxxtCodesEntities = await _pxxtCodeRepository.GetPxxtCodesAsync("IAM", "990");

                //if (pxxtCodesEntities != null && pxxtCodesEntities.Count > 0)
                //{
                return pxxtCodesEntities.Select(x => new OptionDto
                {
                    Value = x.CODE,
                    Label = x.CODE_CNAME
                }).ToList();
                //}

                _nLogger.Warn("GetPxxtCodesAsync 回傳空值，改用直讀 table");

                // Cache 失敗時，直接呼叫 IAMCommonRepository 讀取 table
                //var directData = await _commonRepository.tempPxxtCode("IAM", "505");

                //return directData?.Select(x => new OptionDto
                //{
                //    Value = x.CODE,
                //    Label = x.CODE_CNAME
                //}).ToList() ?? new List<OptionDto>();
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetReviewOrderOptions Cache 失敗，嘗試直讀 table");
                throw;
                //try
                //{
                //    // 發生例外時，直接呼叫 IAMCommonRepository 讀取 table
                //    var directData = await _commonRepository.tempPxxtCode("IAM", "505");

                //    return directData?.Select(x => new OptionDto
                //    {
                //        Value = x.CODE,
                //        Label = x.CODE_CNAME
                //    }).ToList() ?? new List<OptionDto>();
                //}
                //catch (Exception directEx)
                //{
                //    _nLogger.Error(directEx, "GetReviewOrderOptions 直讀 table 也失敗");
                //    throw;
                //}
            }
        }

        /// <summary>
        /// 取得核定註記名稱對照 (DATA_TYPE='507')
        /// </summary>
        /// <returns>核定註記選項列表</returns>
        public async Task<List<OptionDto>> GetDecideMarkOptions()
        {
            try
            {
                // 先嘗試從 Cache 取得
                var pxxtCodesEntities = await _pxxtCodeRepository.GetPxxtCodesAsync("IAM", "507");

                //if (pxxtCodesEntities != null && pxxtCodesEntities.Count > 0)
                //{
                return pxxtCodesEntities.Select(x => new OptionDto
                {
                    Value = x.CODE,
                    Label = x.CODE_CNAME
                }).ToList();
                //}

                // Cache 失敗時，直接呼叫 IAMCommonRepository 讀取 table
                //var directData = await _commonRepository.tempPxxtCode("IAM", "507");

                //return directData?.Select(x => new OptionDto
                //{
                //    Value = x.CODE,
                //    Label = x.CODE_CNAME
                //}).ToList() ?? new List<OptionDto>();
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "GetDecideMarkOptions Cache 失敗，嘗試直讀 table");
                throw;
                //try
                //{
                //    // 發生例外時，直接呼叫 IAMCommonRepository 讀取 table
                //    var directData = await _commonRepository.tempPxxtCode("IAM", "507");

                //    return directData?.Select(x => new OptionDto
                //    {
                //        Value = x.CODE,
                //        Label = x.CODE_CNAME
                //    }).ToList() ?? new List<OptionDto>();
                //}
                //catch (Exception directEx)
                //{
                //    _nLogger.Error(directEx, "GetDecideMarkOptions 直讀 table 也失敗");
                //    throw;
                //}
            }
        }
        #endregion

        public async Task<ApplyFlowCtrlDto> GetProcessReviewOrder(ApplyFlowCtrlDto currentForm, UserAccountReviewDecisionQuery query)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-GetProcessReviewOrder",
                    _nLogger,
                    activitySource,
                    async () =>
                    {
                        _nLogger.Info("GetProcessReviewOrder");

                        var newForm = new ApplyFlowCtrlDto
                        {
                            ApplyNo = currentForm.ApplyNo,
                            SeqNo = currentForm.SeqNo,
                            StepNo = currentForm.StepNo + 1,
                            FormType = currentForm.FormType,
                            ApplyType = currentForm.ApplyType,
                            FlowStatus= currentForm.FlowStatus,
                            ApplyDate = currentForm.ApplyDate,  //不需再轉國歷
                            JointReveiwMark = currentForm.JointReveiwMark ,
                            MultiUserMark = currentForm.MultiUserMark,
                       
                            ReviewMark = query.DecideMark,
                            ReviewDesc = query.ReviewComment ?? string.Empty,
                            ReviewDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"),
                            ReviewBranchCode = query.ExecBranchCode,
                            ReviewUserId = query.ExecUserId,
                            ReviewOuId = query.ExecOuId,


                        };

                        string sourceId = GetType().Name.Length >= 9 ? GetType().Name.Substring(0, 9) : GetType().Name;
                        newForm.TxtSourseID = sourceId;

                        //取得此表單審核人資訊
                        var thisReviewer = await _commonService.QueryUserInfoByUserId(currentForm.NextReviewId);
                        if (thisReviewer == null)
                        {
                            throw new InvalidOperationException($"查無審核者資訊: {currentForm.NextReviewId}");
                        }

                        newForm.ReviewBranchCode = thisReviewer.BranchCode;
                        newForm.ReviewUserId = thisReviewer.UserId;
                        newForm.ReviewOuId = thisReviewer.OuId;
                        newForm.ApproLevel = thisReviewer.ApproLevel;
                        
                        newForm.StepNo = currentForm.StepNo + 1;

                        // 情境 A：主管選擇「不同意 (2)」-> 流程結束
                        if (query.DecideMark == "2")
                        {
                            newForm.FlowStatus = "9";
                            newForm.ExecureMark = "N";
                            newForm.NextReviewOrder = "Z";
                            newForm.NextReviewId = null;
                            newForm.NextApproLevel = null;
                            newForm.NextBranchCode = null;
                            newForm.NextReviewOuId = null;
                          //  newForm.ApplyDesc = query.ReviewComment;
                            _nLogger.Info($"審核不同意，流程結束: {currentForm.ApplyNo}");
                            return newForm;
                        }

                        // 情境 B：主管選擇「同意 (1)」
                        if (query.DecideMark == "1")
                        {
                            bool isExecuted = false;

                            // 檢查是否決行（科長51、專委41、組長31）
                            if (thisReviewer.ApproLevel == "51" || thisReviewer.ApproLevel == "41" || thisReviewer.ApproLevel == "31")
                            {
                                if (!string.IsNullOrEmpty(query.ExecUserId) && query.ExecUserId == thisReviewer.UserId)
                                {
                                    newForm.ExecureMark = "Y";
                                    newForm.FlowStatus = "9";
                                    newForm.NextReviewOrder = "Z";
                                    isExecuted = true;
                                    _nLogger.Info($"審核同意並決行，流程結束: {currentForm.ApplyNo}");
                                }
                            }

                            // 未決行，繼續往上送
                            if (!isExecuted)
                            {
                                // 取得下一關審核者資訊
                                var nextReviewer = await _commonService.QueryUserInfoByUserId(thisReviewer.MgrId);
                                if (nextReviewer == null)
                                {
                                    throw new InvalidOperationException($"查無下一關審核者資訊: {thisReviewer.MgrId}");
                                }

                                
                                newForm.FlowStatus = "2";  
                                newForm.ExecureMark = "N";
                                newForm.NextReviewId = nextReviewer.UserId;
                                newForm.NextApproLevel = nextReviewer.ApproLevel;
                                newForm.NextReviewOuId = nextReviewer.OuId;
                                newForm.NextBranchCode = nextReviewer.BranchCode;

                                var reviewStep = GetNextReviewOrder(
                                    currentForm.JointReveiwMark,
                                    newForm.ThisReviewOrder,
                                    newForm.ApproLevel,
                                    nextReviewer.ApproLevel
                                );

                                newForm.NextReviewOrder = reviewStep.Order;
                                newForm.NextStepNo = reviewStep.StepNo;

                                _nLogger.Info($"審核同意，繼續往上送: {currentForm.ApplyNo}, NextOrder: {reviewStep.Order}");
                            }

                        }

                        return newForm;
                    },
                    "處理審查流程完成",
                    "處理審查流程失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "ProcessReviewOrder 發生例外");
                throw;
            }
        }

        /// <summary>
        /// 申請單成立前，進行簽核路徑模擬預檢
        /// </summary>
        /// <param name="agentUserId">填表人帳號</param>
        /// <param name="maxDepth">最大關卡限制 (預設為 5 關)</param>
        /// <returns>預檢結果</returns>
        public async Task<WorkflowValidateResult> ValidateApplyWorkflowPath(string agentUserId, int maxDepth = 5)
        {
            try
            {
                return await TraceHelper.Log_RunWithTracingAndLogAsync(
                    "Service-ValidateApplyWorkflowPath",
                    _nLogger,
                    activitySource,
                    async () =>
                    {
                        _nLogger.Info("ValidateApplyWorkflowPath");

                        var result = new WorkflowValidateResult { IsValid = false };

                        // 1. 取得填表人資訊
                        var currentUser = await _commonService.QueryUserInfoByUserId(agentUserId);
                        if (currentUser == null)
                        {
                            result.ErrorMessage = $"【送件失敗】找不到填表人 ({agentUserId}) 的基本資料。";
                            return result;
                        }

                        // 紀錄簽核路徑，供 Log 或除錯使用
                        List<string> pathLog = new List<string>();
                        pathLog.Add($"填表人: {currentUser.UserName}({currentUser.UserId}), 層級:{currentUser.ApproLevel}");

                        string currentSearchUserId = currentUser.UserId;
                        bool reachedValidLevel = false;

                        // 2. 開始模擬簽核關卡 (最多跑 maxDepth 關)
                        for (int step = 1; step <= maxDepth; step++)
                        {
                            // 取得目前人員的資訊，再找其直屬主管
                            var userNode = await _commonService.QueryUserInfoByUserId(currentSearchUserId);

                            // 卡點檢測 1: 直屬主管未設定 (MGR_ID 為空)
                            if (string.IsNullOrEmpty(userNode.MgrId))
                            {
                                result.ErrorMessage = $"【送件失敗】卡點於第 {step} 關：人員 [{userNode.UserName}({userNode.UserId})] 未設定直屬主管 (MGR_ID)，無法繼續向上陳核。";
                                return result;
                            }

                            // 取得主管資訊
                            var mgrNode = await _commonService.QueryUserInfoByUserId(userNode.MgrId);

                            // 卡點檢測 2: 找不到該主管的帳號資料
                            if (mgrNode == null)
                            {
                                result.ErrorMessage = $"【送件失敗】卡點於第 {step} 關：找不到主管帳號 [{userNode.MgrId}] 的使用者資料。";
                                return result;
                            }

                            pathLog.Add($"第 {step} 關主管: {mgrNode.UserName}({mgrNode.UserId}), 層級:{mgrNode.ApproLevel}");

                            // 檢查該主管是否具備決行資格 (層級 <= 51，如科長51, 專委41, 組長31)
                            if (int.TryParse(mgrNode.ApproLevel, out int approLevelValue) && approLevelValue <= 51)
                            {
                                reachedValidLevel = true;
                                result.IsValid = true;
                                result.TotalSteps = step;
                                result.FinalApproverId = mgrNode.UserId;
                                result.ErrorMessage = $"【預檢成功】預計經過 {step} 關簽核，可由 [{mgrNode.UserName}({mgrNode.UserId})] (層級 {mgrNode.ApproLevel}) 進行決行。";
                                return result;
                            }

                            // 若此主管還不能決行 (層級 > 51，例如 60, 61, 70)，準備推算下一關
                            currentSearchUserId = mgrNode.UserId;
                        }

                        // 3. 跑完 5 關仍未找到 <= 51 的主管
                        if (!reachedValidLevel)
                        {
                            result.ErrorMessage = $"【送件失敗】已達簽核上限 {maxDepth} 關，仍無法尋找到具備決行資格 (層級 <= 51) 的主管。最終卡在第 {maxDepth} 關主管 [{currentSearchUserId}]。";
                            return result;
                        }

                        return result;
                    },
                    "申請單簽核路徑預檢完成",
                    "申請單簽核路徑預檢失敗"
                );
            }
            catch (Exception ex)
            {
                _nLogger.Error(ex, "ValidateApplyWorkflowPath 發生例外");
                throw;
            }
        }
    }
}