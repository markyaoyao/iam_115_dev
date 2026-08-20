namespace Med3Core.IAMNC.Business.EF.Domain
{
    public class ApplyCurrentReviewFlowEntity
    {
        public string SUBMIT_USER_ID { get; set; } // 送件者 ID
        public string SUBMIT_OU_ID { get; set; } // 送件者 OU ID
        public string REVIEW_ORDER { get; set; } // 審核階段
        public string REVIEW_MGR_ID { get; set; } // 審核者ID
        public string REVIEW_ORG_LEVEL_ID { get; set; } // 審核者職等
        public string NEXT_REVIEW_BRANCH_CODE { get; set; } // 下一階段審核分區代碼
        public string NEXT_REVIEW_ORDER { get; set; } // 下一階段審核階段
        public string NEXT_REVIEW_MGR_ID { get; set; } // 下一階段審核主管 ID
        public string JOINT_REVIEW_MARK { get; set; } // 會審標記
    }
}