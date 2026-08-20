namespace Med3Core.IAMNC.Domain.Entity.IAMNC1050
{
    public class PasswordPolicyEntity
    {
        /// <summary>政策ID</summary>
        public string POLICY_ID { get; set; }
        /// <summary>密碼最小長度 (0=不檢查)</summary>
        public string PASS_MIN_LEN { get; set; }
        /// <summary>密碼不可同帳號/名稱 (Y=檢查, N=不檢查)</summary>
        public string PASS_NO_SAME_ID_NAME { get; set; }
        /// <summary>密碼不可含特殊字元 (Y=檢查, N=不檢查)</summary>
        public string PASS_NO_SPEC_CHAR { get; set; }
        /// <summary>密碼需文數字混合 (Y=檢查, N=不檢查)</summary>
        public string PASS_MIX_CHAR_NUM { get; set; }
        /// <summary>不可同最近 N 次密碼 (0=不檢查)</summary>
        public string PASS_NO_SAME_PAST_TIMES { get; set; }
        /// <summary>連續錯誤次數鎖定 (0=不檢查)</summary>
        public string ID_LOCK_IN_CONT_TIMES { get; set; }
        /// <summary>不連續錯誤次數停用 (0=不檢查)</summary>
        public string ID_DISABLE_IN_NONCONT_TIMES { get; set; }
    }
}