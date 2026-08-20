namespace Med3Core.IAMNC.Business.Queries
{
    public class UserAccountReviewDecisionQuery
    {
        /// <summary>
        /// 申請單號
        /// </summary>
        public required string ApplyNo { get; set; }
        /// <summary>
        /// 決定（1.同意/2.不同意）
        /// </summary>
        public required string DecideMark { get; set; }
        /// <summary>
        /// 審查意見
        /// </summary>
        public string? ReviewComment { get; set; }
        /// <summary>
        /// 是否決行
        /// </summary>
        public string? SelfApprovalMark { get; set; }
        /// <summary>
        /// 現行流程關卡
        /// </summary>
        public string ThisReviewOrder { get; set; }
        /// <summary>
        /// 執行人員分區別
        /// </summary>
        public string? ExecBranchCode { get; set; }
        /// <summary>
        /// 執行人員組織單位
        /// </summary>
        public string? ExecOuId { get; set; }
        /// <summary>
        /// 執行人員代號
        /// </summary>
        public string? ExecUserId { get; set; }

    }
}