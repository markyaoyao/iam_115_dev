namespace Med3Core.IAMNC.Business.Queries.IAMNC2040
{
    public class PersonnelExtensionOfPeriodQuery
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
