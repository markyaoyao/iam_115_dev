namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC1031
{
    public class ImportResultWithDataDto
    {
        /// <summary>
        /// 是否驗證通過
        /// </summary>
        public bool IsValid { get; set; }

        /// <summary>
        /// 錯誤訊息（多個錯誤用分號串接）
        /// </summary>
        public string? ErrorMessage { get; set; } = string.Empty;

        /// <summary>
        /// 是否已寫入資料庫（ValidateOnly=false 且驗證通過時為 true）
        /// </summary>
        public bool IsImported { get; set; }

        /// <summary>
        /// 實際處理的資料筆數
        /// </summary>
        public int ProcessedRows { get; set; }

        /// <summary>
        /// 解析後的匯入資料清單
        /// </summary>
        public List<ImportRowDto>? ImportList { get; set; }

        /// <summary>
        /// CSV 資料筆數統計
        /// </summary>
        public int TotalRows { get; set; }

        /// <summary>
        /// 涉及的角色數量
        /// </summary>
        public int TotalRoles { get; set; }

        /// <summary>
        /// 涉及的功能數量
        /// </summary>
        public int TotalFunctions { get; set; }
    }
}