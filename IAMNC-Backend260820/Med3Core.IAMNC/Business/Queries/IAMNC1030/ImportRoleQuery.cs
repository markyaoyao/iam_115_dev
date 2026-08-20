namespace Med3Core.IAMNC.Business.Queries.IAMNC1030
{
    /// <summary>
    /// 批次匯入角色
    /// CSV 格式: 系統,角色代號,角色名稱,角色類別,角色說明
    /// </summary>
    public class ImportRoleQuery
    {
    //    /// <summary>
    //    /// 系統代碼
    //    /// </summary>
    //    public string ApId { get; set; } = string.Empty;

        /// <summary>
        /// 角色類型，預設都是 1.系統預設角色
        /// </summary>
        public string RoleType { get; set; } = string.Empty;

        /// <summary>
        /// 科別代號
        /// </summary>
        public string OuId { get; set; } = string.Empty;

        /// <summary>
        /// CSV 檔案名稱
        /// </summary>
        //public string FileName { get; set; } = string.Empty;

        /// <summary>
        /// 上傳檔案
        /// </summary>
        public IFormFile File { get; set; } = default!;
    }

    /// <summary>
    /// 驗證匯入檔案查詢物件
    /// </summary>
    public class ValidateImportRoleQuery
    {
        /// <summary>
        /// 系統代碼
        /// </summary>
        public string ApId { get; set; } = string.Empty;

        /// <summary>
        /// CSV 檔案名稱
        /// </summary>
        public string FileName { get; set; } = string.Empty;

        /// <summary>
        /// CSV 檔案內容
        /// </summary>
        public string FileContent { get; set; } = string.Empty;
    }

    /// <summary>
    /// 匯入資料行 DTO
    /// </summary>
    public class ImportRoleRowDto
    {
        /// <summary>
        /// 系統代碼
        /// </summary>
        public string ApId { get; set; } = string.Empty;

        /// <summary>
        /// 角色代號
        /// </summary>
        public string RoleId { get; set; } = string.Empty;

        /// <summary>
        /// 角色名稱
        /// </summary>
        public string RoleName { get; set; } = string.Empty;

        /// <summary>
        /// 角色說明
        /// </summary>
        public string? RoleDesc { get; set; }

        /// <summary>
        /// 資料行號
        /// </summary>
        public int RowNumber { get; set; }
    }
}
