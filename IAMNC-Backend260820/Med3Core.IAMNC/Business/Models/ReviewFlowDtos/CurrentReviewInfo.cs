namespace Med3Core.IAMNC.Business.Models
{
    public class CurrentReviewInfo
    {
        public string SubmitterId { get; set; }
        public string SubmitterOuId { get; set; }
        public string ThisReviewOrder { get; set; }
        public string ThisReviewBranchCode { get; set; }
        public string ThisReviewerID { get; set; }
        public string NextReviewBranchCode { get; set; }
        public string NextReviewOrder { get; set; }
        public string NextReviewerId { get; set; }
        public string? JointReviewMark { get; set; }
    }
}