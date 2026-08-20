namespace Med3Core.IAMNC.Business.Queries.IAMNC2050
{
    public class CopyPermissionsQuery
    {
        public string BranchCode { get; set; }
        public string ApplyNo { get; set; }
        public string? ApplySDate { get; set; }
        public string? ApplyEDate { get; set; }
        public bool IncludeDecided { get; set; }
        public string loginUserId { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }
}
