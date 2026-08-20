namespace Med3Core.IAMNC.Business.Models
{
    public class ReviewFlowCtrlUpdateDto
    {
        public string ThisReviewOrder { get; set; }           // gThisFlowOrder
        public string ThisStepNo { get; set; }              // gThisStepNo
        public string ThisReviewBranchCode { get; set; }      // gThisFlowBranchCode
        public string ThisReviewerId { get; set; }          // gThisFlowUserId
        public string ThisReviewOrgLevelId { get; set; }      // gThisFlowOrgLevelId
        public string ThisReviewExecBranchCode { get; set; }  // gThisFlowExecBranchCode
        public string ThisFlowExecReviewerId { get; set; }      // gThisFlowExecUserId
        public string DecideMark { get; set; }              // designMark
        public string NextReviewOrder { get; set; }         // gNextReviewOrder
        public string NextStepNo { get; set; }              // gNextStepNo
        public string NextReviewBranchCode { get; set; }    // gNextReviewBranchCode
        public string NextReviewerId { get; set; }         // gNextReviewMgrId
        public string Memo { get; set; }                    // memo
        public string TxtSourceId { get; set; }             // txtSourceId
        public string LoginUserId { get; set; }             // gLoginUserID
        public string ApplyNo { get; set; }                 // applyNo
    }
}