namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC1031
{
    public class FileValidationWithDataResultDto
    {
        /// <summary>
        /// 是否驗證通過
        /// </summary>
        public bool IsValid { get; set; }

        /// <summary>
        /// 錯誤訊息（多個錯誤用分號串接）
        /// </summary>
        public string ErrorMessage { get; set; } = string.Empty;

        /// <summary>
        /// 解析後的匯入資料清單（驗證通過時才有資料）
        /// </summary>
        public List<ImportRowDto> ImportList { get; set; } = new List<ImportRowDto>();

        /// <summary>
        /// 資料筆數統計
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
