namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC1031
{
    public class ImportRowDto
    {
        /// <summary>
        /// 列號
        /// </summary>
        public int RowNumber { get; set; }

        /// <summary>
        /// 系統代碼
        /// </summary>
        public string? SystemId { get; set; } = string.Empty;

        /// <summary>
        /// 角色代碼
        /// </summary>
        public string? RoleId { get; set; } = string.Empty;

        /// <summary>
        /// 程式功能代碼
        /// </summary>
        public string? FunctionId { get; set; } = string.Empty;

        /// <summary>
        /// 權力按鈕代號
        /// </summary>
        public string? buttonId { get; set; } = string.Empty;

        /// <summary>
        /// 是否有效
        /// </summary>
        public bool IsValid { get; set; }

        /// <summary>
        /// 錯誤訊息
        /// </summary>
        public string? ErrorMessage { get; set; } = string.Empty;
    }
}
