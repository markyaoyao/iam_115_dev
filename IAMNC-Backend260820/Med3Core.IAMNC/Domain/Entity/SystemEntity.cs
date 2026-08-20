namespace Med3Core.IAMNC.Domain.Entity
{
    public class SystemEntity
    {
        public string SYSTEM_CODE { get; set; }
        public string SYSTEM_VERSION { get; set; }
        public string SYSTEM_NAME { get; set; }
        public string SYSTEM_TYPE { get; set; }
        public string SYSTEM_KIND { get; set; }
        public string SYSTEM_LOGO { get; set; }
        public string SYSTEM_DESC { get; set; }
        public string COMPANY_ID { get; set; }
        public string PRG_PATH { get; set; }
        public string SORT_ORDER { get; set; }
        public string IS_VISIBLE { get; set; }
        public string? EFFECTIVE_S_DATE { get; set; }  //增加啟用日期開始 2026/5/5
        public string? EFFECTIVE_E_DATE { get; set; }  //增加啟用日期結束 2026/5/5

        /// <summary>異動日期</summary>
        public string? TXT_DATE { get; set; } = string.Empty;
        /// <summary>異動人員</summary>
        public string? TXT_USER_ID { get; set; } = string.Empty;
        /// <summary>建立日期</summary>        
        public string? CREATE_DATE { get; set; } = string.Empty;
        /// <summary>建立人員 </summary>        
        public string? CREATE_USER_ID { get; set; } = string.Empty;



    }
}