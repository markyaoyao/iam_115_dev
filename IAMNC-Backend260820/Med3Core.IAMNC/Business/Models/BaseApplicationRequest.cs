namespace Med3Core.IAMNC.Business.Models
{
    public abstract class BaseApplicationRequest
    {
        public string FormType { get; set; }
        public string ApplyType { get; set; }
        public string SystemId { get; set; }
        public string SubmitterId { get; set; }
        public string SubmitBranchCode { get; set; }
        public string SubmitOuId { get; set; }
        public string SubmitOrgLevelId { get; set; }
        public string ApplyDesc { get; set; }
        public bool MultiUserMark { get; set; } = false;
        public bool JointReviewMark { get; set; } = false;
    }
}