namespace Med3Core.IAMNC.Business.Models
{
    public class PendingReviewRecordsDto
    {

        public string UserId { get; set; }

        public string ApproLevel { get; set; }
        public int PageIndex { get; set; }
        public int TotalCount { get; set; }
        public List<PendingReviewRecord> Item { get; set; }
    }

    public class PendingReviewRecord
    {
        public string FormType { get; set; }
        public string FormTypeName { get; set; }
        public string ApplyType { get; set; }
        public string SubmitBranchCode { get; set; }
        public string Submitter { get; set; }
        public string ApplyDate { get; set; }
        public string ApplyNo { get; set; }
        public string PendingReviewOrder { get; set; }
        public string PendingReviewOrderName { get; set; }
        public bool MultiUserMark { get; set; }
        public bool JointReviewMark { get; set; }
        public string ReviewComment { get; set; }
    }
}
