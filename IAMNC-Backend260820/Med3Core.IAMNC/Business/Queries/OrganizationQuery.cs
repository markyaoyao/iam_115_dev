namespace Med3Core.IAMNC.Business.Queries
{
    public class OrganizationQuery
    {
        public required string OuId { get; set; }
        public required string OuName { get; set; }
        public required string OuKind { get; set; }
        public required string BranchCode { get; set; }
        public required string Fstart { get; set; }  //2026/7/2 add
        public string? MgrUserID { get; set; } = null;   //目前留給前端使用,因為1040 抓不到login id 由前端帶入
        public string? SortOrder { get; set; } = null;
    }
}