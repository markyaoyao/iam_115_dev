namespace Med3Core.IAMNC.Business.Queries.IAMNC1031
{
    /// <summary>
    /// 匯入角色功能對照查詢物件
    /// </summary>
    public class ImportRoleFunctionQuery
    {
        /// <summary>
        /// 系統代碼
        /// </summary>
        public string SystemId { get; set; } = string.Empty;
        /// <summary>
        /// CSV 檔案內容
        /// </summary>
        public IFormFile FileContent { get; set; }
        /// <summary>
        /// 檔案名稱
        /// </summary>
        public string FileName { get; set; } = string.Empty;
        /// <summary>
        /// 客戶端 IP 位址
        /// </summary>
        public string? ClientIpAddr { get; set; }
        // 匯入種類已不需要：改為單一 xlsx、三個工作表一次匯入，
        // 哪張表對應哪張資料表由工作表順序與標題列決定。
    }
}
