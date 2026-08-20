using Med3Core.IAMNC.Business.Queries;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IApplyFlowSource
    {         
            public bool IsNewFlowCase { get; set; }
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

            /// <summary>本審查人員部門</summary
            public string? ReviewOuId { get; set; }
            // <summary>審核意見</summary>
            public string? ReviewDesc { get; set; }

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
        List<UserDetailInsertDto> UserDetailList { get; set; }

        /// <summary>
        /// ApplyAcctReset
        /// </summary>
        ApplyAcctResetDto ApplyAcctReset { get; set; }

    }
    /// <summary>
    /// USER_DETAIL 
    /// </summary>
    public class UserDetailInsertDto
    {

        /// <summary>使用者代號</summary>
        public string UserId { get; set; } = string.Empty;

        /// <summary>使用者名稱</summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>原隸屬業務組別</summary>
        public string BranchCode { get; set; } = string.Empty;

        /// <summary>組織單位</summary>
        public string OuId { get; set; } = string.Empty;

        /// <summary>批核層級</summary>
        public string? ApproLevel { get; set; } = string.Empty;

        /// <summary>主管代碼</summary>
        public string? MgrId { get; set; } = string.Empty;

        /// <summary>使用者電子郵件</summary>
        public string? UserEmail { get; set; }
        /// <summary>使用者類別</summary>
        public string UserKind { get; set; } = string.Empty;

        public string? PrinterGroup { get; set; } = string.Empty;

        /// <summary>白名單有效起日</summary>
        public string? ValidSDate { get; set; }

        /// <summary>白名單有效迄日</summary>
        public string? ValidEDate { get; set; }
        /// <summary>白名單註記</summary>
        public string WListMark { get; set; } = string.Empty;

        /// <summary>白名單有效起日</summary>
        public string? WListSDate { get; set; }

        /// <summary>白名單有效迄日</summary>
        public string? WListEDate { get; set; }

    }

    /// <summary>
    /// 使用者帳號恢復延長
    /// </summary>
    public class ApplyAcctResetDto
    {
        /// <summary>
        /// 應用系統
        /// </summary>
        public string? ApId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string[]? UserId { get; set; }

        /// <summary>
        /// 帳號解鎖（Y-解鎖）
        /// </summary>
        public string? UnLock { get; set; }

        /// <summary>
        /// 延長帳號使用期限（Y-選擇）
        /// </summary>
        public string? ExtAccount { get; set; }

        /// <summary>
        /// 帳號有效起日
        /// </summary>
        public string? ValidSDate { get; set; }

        /// <summary>
        /// 帳號有效迄日
        /// </summary>
        public string? ValidEDate { get; set; }

        /// <summary>
        /// 延長僅用密碼登入期限（Y-選擇）
        /// </summary>
        public string? ExtLogin { get; set; }

        /// <summary>
        /// 密碼有效起日
        /// </summary>
        public string? LoginSDate { get; set; }

        /// <summary>
        /// 密碼有效迄日
        /// </summary>
        public string? LoginEDate { get; set; }
    }
}
