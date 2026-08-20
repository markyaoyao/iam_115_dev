namespace Med3Core.IAMNC.Business.Models
{
    public class RolePermissionDetailsDto
    {
        public string ApplyNo { get; set; }
        public string FlowProcNo { get; set; }
        public string FormType { get; set; }
        public string ApplyType { get; set; }
        public string SubmitBranchCode { get; set; }
        public string SubmitterId { get; set; }
        public string SubmitOuId { get; set; }
        public string ReviewStatus { get; set; }
        public string? DecideDate { get; set; }
        public string? DecideMark { get; set; }
    }
}