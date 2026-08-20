namespace Med3Core.IAMNC.Business.Queries
{
    public class PendingReviewRecordQuery
    {
        public string? FormType { get; set; }
        public string ApplySDate { get; set; }
        public string ApplyEDate { get; set; }
      
        public string BranchCode { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}