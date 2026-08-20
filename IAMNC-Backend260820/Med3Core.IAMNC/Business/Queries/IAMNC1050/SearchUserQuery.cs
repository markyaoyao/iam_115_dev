namespace Med3Core.IAMNC.Business.Queries.IAMNC1050
{
    /// <summary>
    /// IAMNC1050 使用者資料查詢條件
    /// </summary>
    public class SearchUserQuery
    {
        /// <summary>
        /// 分區別
        /// </summary>
        public required string BranchCode { get; set; }
        /// <summary>
        /// 系統別
        /// </summary>
        public  string? ApId { get; set; }
        /// <summary>
        /// 使用者代號
        /// </summary>
        public string? UserId { get; set; }
        /// <summary>
        /// 使用者名稱
        /// </summary>
        public string? UserName { get; set; }
        /// <summary>
        /// 使用者身分別
        /// </summary>
        public string? UserKind { get; set; }
        /// <summary>
        /// 隸屬組織單位
        /// </summary>
        public string? OuId { get; set; }
        /// <summary>
        /// 主管代號
        /// </summary>
        public string? MgrId { get; set; }
        /// <summary>
        /// 帳號啟用
        /// </summary>
        public  string? IdEnable { get; set; }
        public required int PageIndex { get; set; }
        public required int PageSize { get; set; }

    }
}
