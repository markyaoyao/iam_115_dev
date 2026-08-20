namespace Med3Core.IAMNC.Domain.Entity.IAMNC1050
{
    /// <summary>
    /// 使用者支援分區別
    /// </summary>
    public class SupportUserEntity
    {
        /// <summary>
        /// 支援分區別
        /// </summary>
        public string SUP_BRANCH_CODE { get; set; } = string.Empty;
        /// <summary>
        /// 使用者代碼
        /// </summary>
        public string USER_ID { get; set; } = string.Empty;
        /// <summary>
        /// 有效啟日
        /// </summary>
        public string SDATE { get; set; } = string.Empty;
        /// <summary>
        /// 有效訖日
        /// </summary>
        public string EDATE { get; set; } = string.Empty;
        /// <summary>
        /// 備註說明
        /// </summary>
        public string? USER_DESC { get; set; }
    }
}