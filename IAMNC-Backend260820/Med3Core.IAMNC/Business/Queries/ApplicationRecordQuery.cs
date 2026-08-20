namespace Med3Core.IAMNC.Business.Queries
{
    public class ApplicationRecordQuery
    {
        public string? SystemId { get; set; }
        public required string BranchCode { get; set; }
        public string? ApplyNo { get; set; }
        public string? ApplyType { get; set; }
        public required string ApplySDate { get; set; }
        public required string ApplyEDate { get; set; }
        public bool IsApproved { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}