namespace Med3Core.IAMNC.Business.Models
{
    public class SubmitReviewDecisionDto
    {
        public string ThisReviewOrder { get; set; }
        public string ThisStepNo { get; set; }
        public string ThisFlowBranchCode { get; set; }
        public string ThisReviewerId { get; set; }
        public string ThisReviewOrgLevelId { get; set; }
        public string ThisReviewExecBranchCode { get; set; }
        public string ThisFlowExecReviewerId { get; set; }
        public string DecideMark { get; set; } // 審查決定
        public string NextReviewOrder { get; set; }
        public string NextStepNo { get; set; }
        public string NextReviewBranchCode { get; set; }
        public string NextReviewerId { get; set; }
        public string LoginUserId { get; set; }
        public string ApplyNo { get; set; }
    }
}