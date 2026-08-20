namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC1020
{
    /// <summary>
    /// CSV 匯入 DTO
    /// </summary>
    public class CsvImportQuery
    {
        /// <summary>應用系統代碼</summary>
        public string ApId { get; set; }

        /// <summary>上傳檔案</summary>
        public IFormFile File { get; set; } = default!;

        /// <summary>
        /// 匯入選項
        /// 1: 程式功能; 2:程式對應按鈕
        /// </summary>
        public string ImportOption { get; set; }
    }
}
