using Med3Core.IAMNC.Business.EF.Mappers;
using Med3Core.IAMNC.Business.EF.Mappers.Common;
using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Infrastructure.Interface;
using Med3Core.IAMNC.Repository.Interfaces;
using Med3Core.Log.Common.Logging;
using NLog;
using System.Diagnostics;

namespace Med3Core.IAMNC.Business.EF.Service
{
    /// <summary>
    /// IAMNC3000N01 待審查列表服務
    /// </summary>
    /// <remarks>
    /// 此服務負責處理待審查列表相關的業務邏輯，包含：
    /// 1. 取得分區別下拉選單資料
    /// 2. 取得申請表單類別下拉選單資料
    /// 3. 取得審查級別下拉選單資料
    /// 4. 查詢待審查申請單列表及提交者資訊
    /// 所有方法皆透過 TraceHelper 記錄追蹤及日誌
    /// </remarks>
    public class IAMNC3000N01Service : IIAMNC3000Service
    {
        private readonly IIAMNC3000N01Repository _repository;
        private readonly IDateExtentions _dateExtentions;
        private readonly IUserInfoServiceHelper _userInfoServiceHelper;
        protected static readonly Logger _nLogger = LogManager.GetCurrentClassLogger();
        private readonly IIAMCommonService _commonService;

        private static readonly ActivitySource _activitySource = new("IAMNC3000N01Service");

        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="userInfoServiceHelper">使用者資訊服務輔助介面</param>
        /// <param name="repository">IAMNC3000N01資料存取介面</param>
        public IAMNC3000N01Service(IDateExtentions dateExtentions, IIAMCommonService commonService, IUserInfoServiceHelper userInfoServiceHelper, IIAMNC3000N01Repository repository)
        {
            _dateExtentions = dateExtentions;
            _commonService = commonService;
            _repository = repository;
            _userInfoServiceHelper = userInfoServiceHelper;
        }

        #region 初始化

        /// <summary>
        /// 初始化頁面資料
        /// </summary>
        public async Task<ApiResponseVM<ReviewApplicationQueryDto>> InitData()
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

                        // 分區別下拉選單
                        var branchCodeListTask = _commonService.GetBranchCodeList();
                        // 取得申請表單類別下拉選單資料
                        var formTypeDropdownTask = _commonService.GetFormTypeDropdown();
                        // 取得審查級別下拉選單資料
                        var exmLevelDropdownTask = _commonService.GetExmLevelDropdown();

                        await Task.WhenAll(branchCodeListTask, formTypeDropdownTask, exmLevelDropdownTask);

                        var exmLevelDropdown = await exmLevelDropdownTask;
                        var branchCodeList = await branchCodeListTask;
                        var formTypeDropdown = await formTypeDropdownTask;

                        var result = new ReviewApplicationQueryDto()
                        {
                            BranchCodeList = branchCodeList,
                            FormTypeList = formTypeDropdown,
                            ExmLevelList = exmLevelDropdown,
                        };

                        return ApiResponseVM<ReviewApplicationQueryDto>.Ok("Success", result);
                    },
                    "IAMNC2020 Loading 所需資料完成",
                    "IAMNC2020 Loading 所需資料失敗"
                );
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _nLogger.Error(ex, "InitData 發生例外: {0}", ex.ToString());
                throw;
            }
        }

        #endregion


        /// <summary>
        /// 查詢待審查申請單列表
        /// </summary>
        /// <param name="query">查詢條件物件，包含分區代碼、表單類別、審查級別、申請日期區間等篩選條件</param>
        /// <returns>包含待審查申請單列表及提交者資訊的回應物件</returns>
        /// <remarks>
        /// 此方法查詢尚未完成審查的申請單清單，處理流程如下：
        /// 1. 移除申請日期的連字符號以符合資料庫格式
        /// 2. 從資料庫查詢符合條件的待審查記錄
        /// 3. 透過UserInfoServiceHelper取得提交者的使用者資訊
        /// 4. 將資料庫記錄轉換為DTO並與使用者資訊合併
        /// 若查無資料則回傳空結果
        /// </remarks>
        public async Task<ApiResponseVM<PendingReviewRecordsDto>> GetPendingReviewList(PendingReviewRecordQuery query, LoginContext loginContext)
        {
            return await TraceHelper.Log_RunWithTracingAndLogAsync(
               "Service-GetPendingReviewList",
               _nLogger,
               _activitySource,
               async () =>
               {
                   _nLogger.Info("GetPendingReviewList");

                   var data = await _repository.GetPendingReviewList(query, loginContext.UserId);
                   int totalCount = 0;
                   if (data != null && data.Any())
                   {
                       var firstRow = data.First();
                       if (firstRow.TryGetValue("TOTAL_COUNT", out var countValue))
                       {
                           totalCount = Convert.ToInt32(countValue);
                       }
                   }

                   List<PendingReviewRecord> item = new();
                   if (data != null && data.Any())
                   {
                       var userInfoList = await _userInfoServiceHelper.GetUserInfos(
                           data,
                           row => row.GetStringOrEmpty("SUBMIT_USER_ID"),
                           row => row.GetStringOrEmpty("SUBMIT_OU_ID"),
                           row => row.GetStringOrEmpty("SUBMIT_BRANCH_CODE"),
                           UserInfoMapper.MapForm);

                       item = PendingReviewRecordMapper.MapFrom(data, userInfoList);
                   }

                   var result = new PendingReviewRecordsDto
                   {
                       PageIndex = query.PageIndex,
                       TotalCount = totalCount,
                       Item = item
                   };

                   return ApiResponseVM<PendingReviewRecordsDto>.Ok("Success", result);
               },
               "取得審核單成功",
               "取得審核單失敗"
           );
        }

        /// <summary>
        /// 查詢待審查申請單列表新流程表單
        /// </summary>
        /// <param name="query">查詢條件物件，包含分區代碼、表單類別、審查級別、申請日期區間等篩選條件</param>
        /// <returns>包含待審查申請單列表及提交者資訊的回應物件</returns>
        /// <remarks>
        /// 此方法查詢尚未完成審查的申請單清單，處理流程如下：
        /// 1. 移除申請日期的連字符號以符合資料庫格式
        /// 2. 從資料庫查詢符合條件的待審查記錄
        /// 3. 透過UserInfoServiceHelper取得提交者的使用者資訊
        /// 4. 將資料庫記錄轉換為DTO並與使用者資訊合併
        /// 若查無資料則回傳空結果
        /// </remarks>
        public async Task<ApiResponseVM<PendingReviewRecordsDto>> GetPendingApplyList(PendingReviewRecordQuery query, LoginContext loginContext)
        {
            return await TraceHelper.Log_RunWithTracingAndLogAsync(
               "Service-GetPendingApplyList",
               _nLogger,
               _activitySource,
               async () =>
               {
                   _nLogger.Info("GetPendingApplyList");

                   //loginContext.UserId = "B110805";  // 此為SWAGGER 測試用，實際使用時應從參數取得

                   var data = await _repository.GetPendingApplyList(query, loginContext.UserId);
                   int totalCount = 0;
                   if (data != null && data.Any())
                   {
                       var firstRow = data.First();
                       if (firstRow.TryGetValue("TOTAL_COUNT", out var countValue))
                       {
                           totalCount = Convert.ToInt32(countValue);
                       }
                   }

                   List<PendingReviewRecord> item = new();
                   if (data != null && data.Any())
                   {
                       var userInfoList = await _userInfoServiceHelper.GetUserInfos(
                           data,
                           row => row.GetStringOrEmpty("AGENT_USER_ID"),
                           row => row.GetStringOrEmpty("AGENT_OU_ID"),
                           row => row.GetStringOrEmpty("AGENT_BRANCH_CODE"),
                           UserInfoMapper.MapForm);

                       item = PendingReviewRecordMapper.MapFrom(data, userInfoList);
                   }

                   //取得審核人資訊
                   var thisReviewer = await _commonService.QueryUserInfoByUserId(loginContext.UserId);
                   if (thisReviewer == null)
                   {
                       throw new InvalidOperationException($"查無審核者資訊: {loginContext.UserId}");
                   }

                   var result = new PendingReviewRecordsDto
                   {
                       UserId = loginContext.UserId,
                       ApproLevel = thisReviewer.ApproLevel,
                       PageIndex = query.PageIndex,
                       TotalCount = totalCount,
                       Item = item
                   };

                   return ApiResponseVM<PendingReviewRecordsDto>.Ok("Success", result);
               },
               "取得審核單成功",
               "取得審核單失敗"
           );
        }


        //private async Task<PendingReviewRecordsDto> GetPendingReviewRecords(PendingReviewRecordQuery query, string loginUserId, bool init)
        //{
        //    return await TraceHelper.Log_RunWithTracingAndLogAsync(
        //       "Service-GetPendingReviewRecords",
        //       _nLogger,
        //       _activitySource,
        //       async () =>
        //       {
        //           _nLogger.Info("GetPendingReviewRecords");
        //           query.ApplySDate = _dateExtentions.ConvertROCToGregorianString(query.ApplySDate);
        //           query.ApplyEDate = _dateExtentions.ConvertROCToGregorianString(query.ApplyEDate);


        //           var data = await _repository.GetPendingReviewList(query, loginUserId, init);

        //           if (data == null || !data.Any())
        //           {
        //               return new PendingReviewRecordsDto
        //               {
        //                   PageIndex = query.PageIndex,
        //                   // 假設有 Item 屬性
        //                   Item = new List<PendingReviewRecord>()
        //               };
        //           }

        //           var userInfoList = await _userInfoServiceHelper.GetUserInfos(
        //                 data
        //               , row => row.GetStringOrEmpty("SUBMIT_USER_ID")
        //               , row => row.GetStringOrEmpty("SUBMIT_OU_ID")
        //               , row => row.GetStringOrEmpty("SUBMIT_BRANCH_CODE")
        //               , UserInfoMapper.MapForm);

        //           var item = PendingReviewRecordMapper.MapFrom(data, userInfoList);

        //           return new PendingReviewRecordsDto()
        //           {
        //               PageIndex = query.PageIndex,
        //               Item = item
        //           };

        //       },
        //       "取得審核單成功",
        //       "取得審核單失敗"
        //   );
        //}
    }
}