namespace Med3Core.IAMNC.Business.Queries
{
    public class SubmitReviewDecisionQuery
    {
        public required string SystemId { get; set; }
        public required string ApplyNo { get; set; }                // 申請單號
        public required string DecideMark { get; set; }             // 決定（同意/退回/駁回等）
        public string? ReviewComment { get; set; }          // 審查意見
        public required List<string> SelectedRoleList { get; set; } // 選擇的角色（如有）
        //public required List<string?> AppliedUserList { get; set; }
        public string? SelfApprovalMark { get; set; }         // 是否決行
        public string ThisReviewOrder { get;set; }
    }
}