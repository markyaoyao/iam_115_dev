namespace Med3Core.IAMNC.Business.Queries.IAMNC1031
{
    public class AvailableFunctionsQuery
    {
        public required string SystemId { get; set; }
        public required string FirstFolderId { get; set; }
        public string? RoleId { get; set; }
        public List<string>? SelectedFunctions { get; set; } = [];
    }

    public class GetFunctionsQuery
    {
        public required string SystemId { get; set; }
        public string? BusCode { get; set; }
        public string? RoleId { get; set; }

        /// <summary>
        /// 角色類型 (1-系統預設角色、2-自訂單位角色)
        /// 與 OuId 共同構成 IAMCO_ROLE 的主鍵，缺一不可
        /// </summary>
        public string? RoleType { get; set; }

        /// <summary>
        /// 組織單位。角色的識別鍵是 AP_ID + ROLE_TYPE + OU_ID + ROLE_ID
        /// </summary>
        public string? OuId { get; set; }

        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }

    public class SelectedFunBtnQuery
    {
        public List<string> SelectedFunList { get; set; }
        public List<string>? List { get; set; }
        public string SystemId { get; set; }
    }
}