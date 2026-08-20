namespace Med3Core.IAMNC.Domain.Entity
{
    /// <summary>
    /// 權屬單位實體
    /// 資料表: IAMI_UNIT
    /// </summary>
    public class UnitEntity
    {
        /// <summary>
        /// 分區代碼
        /// </summary>
        public string BRANCH_CODE { get; set; }

        /// <summary>
        /// 單位代碼
        /// </summary>
        public string OU_ID { get; set; }

        /// <summary>
        /// 單位名稱
        /// </summary>
        public string OU_NAME { get; set; }
    }
}
