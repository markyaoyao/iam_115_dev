namespace Med3Core.IAMNC.Domain.Entity
{
    /// <summary>
    /// 代理人設定主表
    /// </summary>
    public class DelegateEntity
    {
        /// <summary>流水號</summary>
        public long ID { get; set; }

        /// <summary>功能ID</summary>
        public string FUN_ID { get; set; } = string.Empty;

        /// <summary>組別</summary>
        public string BRANCH_CODE { get; set; } = string.Empty;

        /// <summary>審查人員ID</summary>
        public string REVIEW_USER_ID { get; set; } = string.Empty;

        /// <summary>代理人ID</summary>
        public string AGENT_USER_ID { get; set; } = string.Empty;

        /// <summary>代理日期起日</summary>
        public string? VALID_S_DATE { get; set; }

        /// <summary>代理日期迄日</summary>
        public string? VALID_E_DATE { get; set; }

        /// <summary>審查流程階段</summary>
        public string? REVIEW_ORDER { get; set; }

        /// <summary>新增時間</summary>
        public string? TXT_DATE { get; set; }
    }
}
