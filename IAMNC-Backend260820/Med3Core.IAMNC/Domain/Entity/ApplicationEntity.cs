namespace Med3Core.IAMNC.Domain.Entity
{
    /// <summary>
    /// 系統應用程式實體
    /// </summary>
    public class ApplicationEntity
    {
        /// <summary>
        /// 系統代碼
        /// </summary>
        public string SYSTEM_CODE { get; set; }

        /// <summary>
        /// 系統名稱
        /// </summary>
        public string SYSTEM_NAME { get; set; }

        public string SYSTEM_DESC { get; set; }
        /// <summary>
        /// 是否可見
        /// </summary>
        public string IS_VISIBLE { get; set; }
        /// <summary>
        /// 排序編號
        /// </summary>
        public int? SORT_ORDER { get; set; }
    }
}
