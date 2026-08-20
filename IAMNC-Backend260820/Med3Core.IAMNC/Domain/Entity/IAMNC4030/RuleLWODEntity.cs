namespace Med3Core.IAMNC.Business.Queries.IAMNC4030
{
    public class RuleLWODEntity
    {
        /// <summary>
        /// 密碼最短長度限制    
        /// </summary>
        public int PASS_MIN_LEN { get; set; }

        /// <summary>
        /// 密碼最短長度限制    
        /// </summary>
        public string? PASS_NO_SAME_ID_NAME { get; set; }

        /// <summary>
        /// 密碼最短長度限制    
        /// </summary>
        public string? PASS_NO_SPEC_CHAR { get; set; }

        /// <summary>
        /// 密碼最短長度限制    
        /// </summary>
        public string? PASS_MIX_CHAR_NUM { get; set; }

        /// <summary>
        /// 變更之密碼不可與歷次記錄重複次數    
        /// </summary>
        public int PASS_NO_SAME_TIMES { get; set; }

        /// <summary>
        /// 密碼不可與預設密碼相同    
        /// </summary>
        public string? PASS_NO_DEFAULT { get; set; }

        /// <summary>
        /// 預設密碼    
        /// </summary>
        public string? LWOD { get; set; }

        /// <summary>
        /// 建立日期
        /// </summary>
        public string CREATE_DATE { get; set; }

        /// <summary>
        /// 建立人員
        /// </summary>
        public string CREATE_USER { get; set; } = string.Empty;

        /// <summary>
        /// 異動日期
        /// </summary>
        public string TXT_DATE { get; set; }

        /// <summary>
        /// 異動人員
        /// </summary>
        public string TXT_USER { get; set; } = string.Empty;
    }
}
