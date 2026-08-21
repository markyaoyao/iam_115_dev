namespace Med3Core.IAMNC.Business.Queries
{
    public class RoleSearchQuery
    {
        /// <summary>
        /// 系統代碼 (必填)
        /// </summary>
        public required string ApId { get; set; }

        /// <summary>
        /// 角色類型 (可選, QueryRoles 未給值時不加此條件)
        /// </summary>
        public string? RoleType { get; set; }

        /// <summary>
        /// 角色代號 (可選, 模糊查詢)
        /// </summary>
        public string? RoleId { get; set; }

        /// <summary>
        /// 角色名稱 (可選, 模糊查詢)
        /// </summary>
        public string? RoleName { get; set; }

        /// <summary>
        /// 科別 (QueryRoles 不使用；GetRoleUsersMapping 需要，由該服務自行驗證)
        /// </summary>
        public string? OuId { get; set; }

        /// <summary>
        /// 頁碼
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 每頁筆數
        /// </summary>
        public int PageSize { get; set; } = 20;
    }
}
