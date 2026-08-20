namespace Med3Core.IAMNC.Business.Queries
{
    public class CustomRoleFunPermissionQuery
    {
        public string BranchCode { get; set; }
        public string? ApplyNo  { get; set; }
        public string ApplyType { get; set; }
        public string ApplySDate { get; set; }
        public string ApplyEDate { get; set; }
        public bool IsApproved { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}