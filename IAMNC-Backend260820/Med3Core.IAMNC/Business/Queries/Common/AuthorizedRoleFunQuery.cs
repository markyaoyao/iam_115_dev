namespace Med3Core.IAMNC.Business.Queries.Common
{
    /// <summary>
    /// 已授權查詢請求參數
    /// 對應VB功能: IAMUserControl001.cmdSearch2_Click -> QueryIamiRelUsrRol
    /// </summary>
    public class AuthorizedRoleFunQuery
    {
        /// <summary>
        /// 分區別代碼（必填）
        /// </summary>
        public required string BranchCode { get; set; } = string.Empty;

        /// <summary>
        /// 使用者ID（必填）
        /// </summary>
        public required List<string> UserIds { get; set; } = new();
        /// <summary>
        /// 組織單位ID（可選，多個以逗號分隔）
        /// </summary>
        public List<string>? OuIds { get; set; }
        /// <summary>
        /// 應用系統ID（可選）
        /// </summary>
        public string? SystemId { get; set; }
        /// <summary>
        /// 是否啟用（可選，Y/N/A=全部）
        /// </summary>
        public string? IdEnable { get; set; } = "A";
        /// <summary>
        /// 查詢日期（可選，格式：yyyy/MM/dd）
        /// </summary>
        public string? EDate { get; set; }
    }
}
