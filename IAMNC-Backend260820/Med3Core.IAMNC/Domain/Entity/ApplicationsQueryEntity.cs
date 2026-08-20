namespace Med3Core.IAMNC.Domain.Entity
{
    public class ApplicationsQueryEntity
    {
        public required string BranchCode { get; set; }
        public string UserId { get; set; }
        public string? ApplyNo { get; set; }
        public string? ApplyType { get; set; }
        public string ApplySDate { get; set; }
        public string ApplyEDate { get; set; }
        public bool IsApproved { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}