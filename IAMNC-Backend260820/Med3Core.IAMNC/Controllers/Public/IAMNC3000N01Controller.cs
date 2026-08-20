using Amazon.Runtime.Internal.Util;
using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Infrastructure;
using Med3Core.IAMNC.Infrastructure.Models;
using Med3Core.Log.Common.Logging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using System.Diagnostics;
using static Med3Core.IAMNC.Infrastructure.Models.BatchApprovalModels;

namespace Med3Core.IAMNC.Controllers.Public
{
    /// <summary>
    /// IAMNC3000N01 待審查列表控制器
    /// </summary>
    /// <remarks>
    /// 此控制器負責處理待審查列表相關的HTTP請求，提供以下功能：
    /// 1. 取得分區別下拉選單資料
    /// 2. 取得申請表單類別下拉選單資料
    /// 3. 取得審查級別下拉選單資料
    /// 4. 查詢待審查申請單列表
    /// 所有API端點皆記錄Activity追蹤及NLog日誌
    /// </remarks>
    //[Authorize]
    [Route("iamncapi/[controller]")]
    [ApiController]
    public class IAMNC3000N01Controller: BaseApiController
    {
        private readonly IIAMNC3000Service _service;
        private static readonly ActivitySource _activitySource = new("IAMNC3000N01Controller");
        /// <summary>
        /// 背景處理批次使用的Queue 處理器
        /// </summary>
        private readonly BackgroundTaskQueue _taskQueue;
        /// <summary>
        /// 背景處理批次使用的 Cache 
        /// </summary>
        private readonly IMemoryCache _cache;
        /// <summary>
        /// 建構子
        /// </summary>
        /// <param name="service">IAMNC3000服務介面</param>
        /// <param name="logger">日誌記錄器介面</param>
        public IAMNC3000N01Controller(IIAMNC3000Service service, BackgroundTaskQueue taskQueue, IMemoryCache Cache,ILogger<BaseApiController> logger) : base(logger)
        {
            _service = service;
            _taskQueue = taskQueue;
            _cache= Cache;
        }

        #region 2020S01-Init
        /// <summary>
        /// 取得初始化資料
        /// </summary>
        /// <returns></returns>
        [HttpGet("InitData")]
        public async Task<IActionResult> InitData()
        {
            using var activity = _activitySource.StartActivity("API-IAMNC3000-InitData");
            using (NLogHelper.Log_PushCaseScope("IAMNC3000-InitData"))
            {
                //// 確認登入者與其審查者是否在BPM表中
                //var permissionCheck = await CheckUserAndManager();
                //if (permissionCheck != null) return permissionCheck;

                try
                {
                    var result = await _service.InitData();
                    return result.Success ? Ok(result) : BadRequest(result);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    _nLogger.Error(ex, "初始化失敗");
                    return StatusCode(500, "系統錯誤，請稍後再試");
                }
            }
        }
        #endregion

        /// <summary>
        /// 查詢待審查申請單列表
        /// </summary>
        /// <param name="query">查詢條件物件，包含分區代碼、表單類別、審查級別、申請日期區間等篩選條件</param>
        /// <returns>包含待審查申請單列表及分頁資訊的回應結果</returns>
        /// <remarks>
        /// HTTP POST: iamncapi/IAMNC3000N01/PendingReviewList
        /// 根據提供的查詢條件，取得尚未完成審查的申請單清單
        /// 支援分頁查詢功能
        /// </remarks>
        [HttpPost("PendingReviewList")]
        public async Task<IActionResult> GetPendingReviewList([FromBody] PendingReviewRecordQuery query)
        {
            using var activity = _activitySource.StartActivity("API-PendingReviewList");
            using (NLogHelper.Log_PushCaseScope("PendingApplyist"))
            {
                var loginContext = GetLoginContext();
               
                var result = await _service.GetPendingApplyList(query, loginContext);
                return Ok(result);
            }
        }

        /// <summary>
        /// 批次提交審核申請單
        /// </summary>    
        /// <returns>先回應批次單號背景進行處理</returns>     
        [HttpPost("BatchApprovalSubmit")]
         public async Task<IActionResult> SubmitBatch([FromBody] BatchApprovalRequest request)
         {

            var loginContext = GetLoginContext();

           // loginContext.UserId = "B110805"; //此為SWAGGER 測試用，實際使用時應從參數取得

            if (request.Items == null || !request.Items.Any())
            {
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "批次內容不可為空",
                        Data = (object?)null
                    });
            }

                Guid batchId = Guid.NewGuid();

                // 1. TODO: 在 DB 建立這筆批次 Master 紀錄 (Status: Processing, TotalCount: request.Items.Count)
                _logger.LogInformation("收到批次審核請求 {BatchId}，共 {Count} 筆", batchId, request.Items.Count);

                int totalCount = request.Items.Count;

               // 2. 在 MemoryCache 初始化該批次進度，設定 1 小時後自動清理快取
               var counter = new BatchProgressCounter(batchId, totalCount);
                _cache.Set($"BatchProgress:{batchId}", counter, TimeSpan.FromHours(1));


               // 3. 將整批單據塞進背景 Queue（一個 BatchWorkItem 包含所有 items）
               await _taskQueue.QueueWorkItemAsync(new BatchWorkItem(batchId, request.Items, loginContext));

            // 4. 立刻回傳 202 Accepted，讓前端不需要等稽核處理完
            return Accepted(new
            {
                Success = true,
                Message = $"收到批次審核請求，共 {request.Items.Count} 筆，背景處理中",
                Data = new
                {
                    BatchId = batchId,
                    TotalCount = request.Items.Count
                }
            });
        }
        
        /// <summary>
        /// 提供給前端輪詢進度用的 API
        /// </summary>    
        /// <returns>先回應批次單號背景進行處理</returns>     
        [HttpGet("GetBatchProgress/{batchId}")]
        public async Task<IActionResult> GetBatchProgress(Guid batchId)
        {
            // TODO: 從 記憶體查出該 batchId 的處理進度 (如：成功 N 筆、失敗 M 筆)
            string cacheKey = $"BatchProgress:{batchId}";

            // 1. ⚡ 優先從記憶體快取拿 (進行中的批次 100% 命中，極速且絕對即時)
            if (_cache.TryGetValue(cacheKey, out BatchProgressCounter? counter) && counter != null)
            {
                return Ok(new
                {
                    Success = true,
                    Message = "取得批次進度成功",
                    Data = new
                    {
                        BatchId = counter.BatchId,
                        TotalCount = counter.TotalCount,
                        SuccessCount = counter.SuccessCount,
                        FailedCount = counter.FailedCount,
                        ProcessedCount = counter.ProcessedCount,
                        ProgressPercentage = counter.ProgressPercentage,
                        IsCompleted = counter.IsCompleted,
                        Source = "MemoryCache (Live)" // 標示來自即時記憶體
                    }
                });
            }

            return NotFound(new 
            { 
                Success = false, 
                Message = "找不到該批次資料",
                Data = new { BatchId = batchId }
            });
        }
         
    }
}