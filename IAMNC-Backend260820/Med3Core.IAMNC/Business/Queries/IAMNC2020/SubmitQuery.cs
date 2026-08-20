namespace Med3Core.IAMNC.Business.Queries.IAMNC2020
{
    public class SubmitQuery
    {
        public string ApplyType { get; set; }
        public string BranchCode { get; set; }
        public string ApplyDesc { get; set; }
        public string SystemId { get; set; }
        public string ApplyerId { get; set; }
        public string ApplyerOuId { get; set; }
        public bool MultiUserMark { get; set; }
        public List<string>? SelectedUserList { get; set; }
        public List<string> SelectedRoleList { get; set; }
        public string SubmitterId { get; set; }
        public string SubmitBranchCode { get; set; }
        public string SubmitOuId { get; set; }
        public string? SubmitOrgLevelId { get; set; }
        public string UserRoleBranchCode { get; set; }
    }
}
