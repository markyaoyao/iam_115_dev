namespace Med3Core.IAMNC.Business.Queries.IAMNC1030
{
    public class SubmitRoleQuery
    {
        public required string SystemId { get; set; }
        public required string RoleId { get; set; }
        public required string RoleName { get; set; }
        public string? RoleKind { get; set; }
        public string RoleType { get; set; }
        public string? RoleDesc { get; set; }
        /// <summary>
        /// 分區代碼    
        /// </summary>
        public string? MgrBranchCode { get; set; }  
        public string? MgrOuId { get; set; }
        public string? SortOrder { get; set; }

         

    }
}