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
        /// <summary>
        /// 匯入種類：BUTTON=按鈕功能設定、DATA=資料權限設定。
        /// 兩種格式的欄位與寫入的資料表都不同，由畫面明示，不用欄位數去猜。
        /// 未指定時視為 BUTTON。
        /// </summary>
        public string? ImportType { get; set; }
    }
}
