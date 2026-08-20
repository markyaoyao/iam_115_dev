using Med3Core.IAMNC.Business.Models.Common;

namespace Med3Core.IAMNC.Infrastructure.Models
{
    public static class BatchApprovalModels
    {
         // 前端傳進來的批次請求
         public record  BatchApprovalRequest(
                 List<ApprovalItem> Items
         );

        // 單筆審核項目
        public record ApprovalItem(
            string ApplyNo,
            string IsApproved,
            string? ExecureMark,
            string? Comment
        );

        // 背景 Queue 內傳遞的 Message (支援多筆)
        public record BatchWorkItem(
            Guid BatchId,
            List<ApprovalItem> Items,
            LoginContext LoginContext
        );

        // 批次操作單筆結果
        public class BatchOperationResult
        {
            public bool Success { get; set; }
            public string ErrorMsg { get; set; } = string.Empty;
            public object? Data { get; set; }
        }
    }
}
