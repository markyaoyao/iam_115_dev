namespace Med3Core.IAMNC.Domain.Entity
{
    /// <summary>
    /// 代理人設定明細表
    /// </summary>
    public class DelegateDtlEntity
    {
        /// <summary>流水號</summary>
        public long ID { get; set; }

        /// <summary>對應至 DelegateEntity.ID
        /// </summary>
        public long DELEGATE_ID { get; set; }

        /// <summary>功能ID</summary>
        public string FUN_ID { get; set; } = string.Empty;

        /// <summary>2010哪個資料，預設都是null，0自訂，1會審</summary>
        public int IS2010DEFAULT { get; set; }

        /// <summary>新增時間</summary>
        public string? TXT_DATE { get; set; }
    }
}
