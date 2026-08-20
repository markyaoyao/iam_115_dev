using Med3Core.IAMNC.Business.Interfaces;

namespace Med3Core.IAMNC.Business.Queries.IAMNC2031
{
    public class UserAccountChangeApplyInsertDto : IApplyFlowSource
    {
        public bool IsNewFlowCase { get; set; } = true;
        /// <summary>
        /// 申請表單類別
        /// </summary>
        public string FormType { get; set; }
        /// <summary>
        /// 申請類型
        /// </summary>
        public string ApplyType { get; set; }
         
        public string ApplyDate { get; set; }        
        public string? ApplyDesc { get; set; }
        public string AgentBranchCode { get; set; }
        public string AgentUserId { get; set; }
        public string AgentOuId { get; set; }         
        /// <summary>多人申請註記</summary>
        public string? MultiUserMark { get; set; }

        /// <summary>會審註記</summary>
        public string? JointTrailMark { get; set; }  
       
        /// <summary>批核層級</summary>
        public string ApproLevel { get; set; }

        /// <summary>審核流程說明</summary>
        public string FlowStatus { get; set; }
        
        /// <summary>審核註記</summary>
        public string? ReviewMark { get; set; }

        /// <summary>審核意見</summary>
        public string? ReviewDesc { get; set; }

        /// <summary>本審查單位</summary>
        public string? ReviewOuId { get; set; }
        /// <summary>此Reviewer的分行代碼</summary>
        public string? ReviewBranchCode { get; set; }

        
        /// <summary>決行註記</summary>
        public string? ExecureMark { get; set; }

        /// <summary>下一關審核人員帳號</summary>
        public string NextReviewId { get; set; }

        /// <summary>下一關批核層級</summary>
        public string NextApproLevel { get; set; }

        /// <summary>下一關審核人員組織單位</summary>
        public string? NextOuId { get; set; }

        /// <summary>下一關審核人員業務組別</summary>
        public string? NextBranchCode { get; set; }

        /// <summary>代理人</summary>       //
        public string? ProxyId { get; set; }

        public string? CreateUser { get; set; }
        /// <summary>
        /// USER_DETAIL 資料集合
        /// </summary>
        public List<UserDetailInsertDto> UserDetailList { get; set; } = new List<UserDetailInsertDto>();

        /// <summary>
        /// ApplyAcctReset
        /// 2030不需要
        /// </summary>
        public ApplyAcctResetDto ApplyAcctReset { get; set; } = new ApplyAcctResetDto();
    }

}
