namespace Med3Core.IAMNC.Business.Queries
{
    /// <summary>
    /// 驗證匯入檔案查詢物件
    /// </summary>
    public class ValidateImportQuery
    {
        /// <summary>
        /// 系統代碼
        /// </summary>
        public string SystemId { get; set; } = string.Empty;
        /// <summary>
        /// 檔案內容
        /// </summary>
        public string FileContent { get; set; } = string.Empty;
        /// <summary>
        /// 檔案名稱
        /// </summary>
        public string FileName { get; set; } = string.Empty;
    }
}