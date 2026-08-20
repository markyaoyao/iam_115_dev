namespace Med3Core.IAMNC.Business.Models.Dtos
{
    public class DeleteCheckResultDto
    {
        /// <summary>
        /// 是否可以刪除
        /// </summary>
        public bool CanDelete { get; set; } = true;

        /// <summary>
        /// 警告訊息（對應原始的 lblDel.Text）
        /// </summary>
        public string WarningMessage { get; set; } = string.Empty;

        /// <summary>
        /// 受影響的功能數量（對應 delDT.Rows.Count - 1）
        /// </summary>
        public int AffectedCount { get; set; }

        /// <summary>
        /// 刪除清單（對應 delDT，用於前端顯示）
        /// </summary>
        public List<DeleteListItem> DeleteList { get; set; } = new();
    }

    /// <summary>
    /// 刪除清單項目
    /// </summary>
    public class DeleteListItem
    {
        /// <summary>
        /// 功能代號（對應 FUN_ID）
        /// </summary>
        public string FUN_ID { get; set; } = string.Empty;

        /// <summary>
        /// 功能名稱（對應 FUN_NAME）
        /// </summary>
        public string FUN_NAME { get; set; } = string.Empty;
    }
}
