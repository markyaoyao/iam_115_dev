namespace Med3Core.IAMNC.Business.Models
{
    public class ReviewProcRecDto
    {
        public string BusCode { get; set; }
        public string ApplyNo { get; set; }
        public string ThisReviewOrder { get; set; }
        public string ThisStepNo { get; set; }
        public string ThisReviewBranchCode { get; set; }
        public string ThisReviewOuId { get; set; }
        public string ThisReviewerId { get; set; }
        public string ThisReviewOrgLevelId { get; set; }
        public string ThisExecBranchCode { get; set; }
        public string ThisExecOuId { get; set; }
        public string ThisExecUserId { get; set; }
        public string DecideMark { get; set; }
        public string ReviewComment { get; set; }
        public string? JointReviewMark { get; set; } = null;
        public string? JointReviewReason { get; set; } = null;
        public string? Memo { get; set; } = null;
        public bool SendHigherApproval { get; set; } = false;
        public string TxtSourceId { get; set; }
        public string TxtUserId { get; set; }
    }
}