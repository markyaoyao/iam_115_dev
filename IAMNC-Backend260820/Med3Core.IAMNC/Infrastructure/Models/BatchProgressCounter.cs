namespace Med3Core.IAMNC.Infrastructure.Models
{
    public class BatchProgressCounter
    {
        public Guid BatchId { get; set; }
        public int TotalCount { get; set; }

        // 使用 private 欄位搭配 Interlocked 操作
        private int _successCount;
        private int _failedCount;

        public int SuccessCount => _successCount;
        public int FailedCount => _failedCount;
        public int ProcessedCount => _successCount + _failedCount;
        public double ProgressPercentage => TotalCount == 0 ? 0 : Math.Round((double)ProcessedCount / TotalCount * 100, 2);
        public bool IsCompleted => ProcessedCount >= TotalCount;

        public BatchProgressCounter(Guid batchId, int totalCount)
        {
            BatchId = batchId;
            TotalCount = totalCount;
        }

        // 原子操作：執行緒安全地加 1
        public void IncrementSuccess() => Interlocked.Increment(ref _successCount);
        public void IncrementFailed() => Interlocked.Increment(ref _failedCount);

 

    }
}
