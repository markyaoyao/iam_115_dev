using Med3Core.IAMNC.Business.EF.Service.ApplyFlow;
using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.ApplyFlowDtos;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.IAMNC2031;
using Med3Core.IAMNC.Infrastructure.Models;
using Med3Core.IAMNC.Repository.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using OpenTelemetry;
using static Med3Core.IAMNC.Infrastructure.Models.BatchApprovalModels;
using static Med3Core.IAMNC.Infrastructure.Models.BatchProcessLogModels;

namespace Med3Core.IAMNC.Infrastructure
{
    public class BatchWorkerService : BackgroundService
    {

        private readonly BackgroundTaskQueue _taskQueue;
        private readonly IServiceScopeFactory _scopeFactory; // 用於在 BackgroundService 中建立 Scoped DB Context
        private readonly ILogger<BatchWorkerService> _logger;
        private readonly IMemoryCache _cache;

        public BatchWorkerService(
            BackgroundTaskQueue taskQueue,
            IServiceScopeFactory scopeFactory,
            IMemoryCache cache,
            ILogger<BatchWorkerService> logger)
           
        {
            _taskQueue = taskQueue;
            _scopeFactory = scopeFactory;
            _logger = logger;
            _cache = cache;
           
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Batch Worker Service 已啟動...");

            // 設定併發處理限制：同時最多只處理 5 筆，避免併發過高打爆 DB
            var semaphore = new SemaphoreSlim(5);

            while (!stoppingToken.IsCancellationRequested)
            {
                // 從 Channel 拿資料 (沒有資料時會非同步等待，不佔 CPU)
                var workItem = await _taskQueue.DequeueAsync(stoppingToken);

                await semaphore.WaitAsync(stoppingToken);

                // 啟動背景 Task 處理單筆單據
                _ = Task.Run(async () =>
                {
                    try
                    {
                        await ProcessSingleItemAsync(workItem, stoppingToken, workItem.LoginContext);
                    }
                    finally
                    {
                        semaphore.Release();
                    }
                }, stoppingToken);
            }
        }

        private async Task ProcessSingleItemAsync(BatchWorkItem workItem, CancellationToken ct, LoginContext loginContext)
        {
            // 因為 BackgroundService 是 Singleton，要使用 EF Core / DB 必須手動建立 Scope
            using var scope = _scopeFactory.CreateScope();

            // 準備 Log 清單
            var logList = new List<BatchProcessLog>();

            try
            {
                _logger.LogInformation("開始處理批次 {BatchId}，共 {Count} 筆單據", workItem.BatchId, workItem.Items.Count);

  
                // 逐筆處理每個申請單
                foreach (var item in workItem.Items)
                {
                    // 準備單筆 Log 物件 (預設 Success = false)
                    var log = new BatchProcessLog
                    {
                        BatchId = workItem.BatchId,
                        ApplyNo = item.ApplyNo,
                        BatchDateTime = DateTime.Now,
                        ReviewId = loginContext.UserId, // 審核人 ID
                        Success = false,
                        ErrorMessage = null
                    };

                    try
                    {
                        _logger.LogInformation("處理單據 {ApplyNo} (Batch: {BatchId})", item.ApplyNo, workItem.BatchId);

                        string execUser = string.Empty;
                        if (item.ExecureMark == "Y") execUser = loginContext.UserId;

                        var query = new UserAccountReviewDecisionQuery
                        {
                            ApplyNo = item.ApplyNo,
                            DecideMark = item.IsApproved,
                            ReviewComment = item.Comment ?? "",
                            ExecUserId = execUser,
                            ThisReviewOrder = "",
                            ExecBranchCode = loginContext.BranchCode,
                            ExecOuId = ""
                        };

                        var result = await scope.ServiceProvider.GetRequiredService<IIAMNC3031Service>().BatchUserAccountReviewDetailDecision(query, loginContext);

                        if (result.Success)
                        {
                            _logger.LogInformation("單據 {ApplyNo} 處理完成！", item.ApplyNo);

                            //  即時更新記憶體中的成功數 (極速，不打 DB)
                            if (_cache.TryGetValue($"BatchProgress:{workItem.BatchId}", out BatchProgressCounter? counter))
                            {
                                counter?.IncrementSuccess();
                            }

                            log.Success = true;
                        }
                        else
                        {
                            _logger.LogWarning("單據 {ApplyNo} 處理失敗：{ErrorMsg}", item.ApplyNo, result.ErrorMsg);

                            //  即時更新記憶體中的失敗數
                            if (_cache.TryGetValue($"BatchProgress:{workItem.BatchId}", out BatchProgressCounter? counter))
                            {
                                counter?.IncrementFailed();
                            }

                            log.Success = false;                            
                            log.ErrorMessage = result.ErrorMsg;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "處理單據 {ApplyNo} 時發生錯誤", item.ApplyNo);
                        
                        //  即時更新記憶體中的失敗數
                        if (_cache.TryGetValue($"BatchProgress:{workItem.BatchId}", out BatchProgressCounter? counter))
                        {
                            counter?.IncrementFailed();
                        }
                        log.Success = false;
                        log.ErrorMessage = ex.Message;
                    }
                    finally
                    {
                        // 將此筆 Log 加入清單
                        logList.Add(log);
                    }
                }

                _logger.LogInformation("批次 {BatchId} 處理完成，成功 {Success} 筆，失敗 {Failed} 筆", 
                    workItem.BatchId, 
                    logList.Count(l => l.Success), 
                    logList.Count(l => !l.Success));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "處理批次 {BatchId} 時發生錯誤", workItem.BatchId);
            }
            finally
            {
                // 不論成功或失敗，都把所有 Log 寫入 DB
                if (logList.Count > 0)
                {
                    try
                    {
                        var addResult = await scope.ServiceProvider.GetRequiredService<IIAMNCApplyFlowRepository>().InsertBatchProcessLog(logList);
                        _logger.LogInformation("批次 {BatchId} Log 已寫入，共 {Count} 筆", workItem.BatchId, logList.Count);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "寫入批次 {BatchId} Log 時發生錯誤", workItem.BatchId);
                    }
                }
            }
        }
    }

}

 

