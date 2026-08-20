namespace Med3Core.IAMNC.Infrastructure.Models
{
    public class BatchProcessLogModels
    {
        public class BatchProcessLog
        {
         //   public long Id { get; set; }                  // 流水號主鍵
            public Guid BatchId { get; set; }             // 批次編號
            public string ApplyNo { get; set; } = string.Empty; // 單號 (Apply_No)
            public DateTime BatchDateTime { get; set; }   // 批次處理/建立時間
            public bool Success { get; set; }             // 是否成功 (true/false)
            public string? ErrorMessage { get; set; }     // 失敗時的錯誤訊息
            public string? ReviewId { get; set; }         // 審核人 ID / 審核單據關聯 ID
        }

    }
}
